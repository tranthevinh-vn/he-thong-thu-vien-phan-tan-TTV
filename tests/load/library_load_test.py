#!/usr/bin/env python3
"""Load test đơn giản cho Library Client/API, chỉ dùng thư viện chuẩn Python.

Ví dụ:
  python tests/load/library_load_test.py --requests 300 --concurrency 20
  python tests/load/library_load_test.py --scenario client --requests 500 --concurrency 50
  python tests/load/library_load_test.py --client-url http://localhost:8081 --api-url http://localhost:8080
"""

from __future__ import annotations

import argparse
import http.client
import math
import os
import sys
import threading
import time
from collections import Counter
from dataclasses import dataclass
from urllib.parse import urlsplit


@dataclass(frozen=True)
class Scenario:
    name: str
    base_url: str
    path: str
    headers: tuple[tuple[str, str], ...]


@dataclass
class Result:
    name: str
    requests: int
    concurrency: int
    statuses: Counter[int]
    errors: Counter[str]
    cache_statuses: Counter[str]
    latencies_ms: list[float]
    total_bytes: int
    elapsed_seconds: float

    @property
    def success(self) -> int:
        return sum(count for status, count in self.statuses.items() if 200 <= status < 400)

    @property
    def failed(self) -> int:
        return self.requests - self.success

    @property
    def rps(self) -> float:
        return self.requests / self.elapsed_seconds if self.elapsed_seconds > 0 else 0.0


def percentile(values: list[float], p: float) -> float:
    if not values:
        return 0.0
    ordered = sorted(values)
    position = (len(ordered) - 1) * p
    lower = math.floor(position)
    upper = math.ceil(position)
    if lower == upper:
        return ordered[lower]
    return ordered[lower] * (upper - position) + ordered[upper] * (position - lower)


def open_connection(base_url: str, timeout: float) -> tuple[http.client.HTTPConnection, str]:
    parsed = urlsplit(base_url)
    scheme = parsed.scheme or "http"
    host = parsed.hostname or "localhost"
    port = parsed.port or (443 if scheme == "https" else 80)
    if scheme == "https":
        return http.client.HTTPSConnection(host, port, timeout=timeout), f"https://{host}:{port}"
    return http.client.HTTPConnection(host, port, timeout=timeout), f"http://{host}:{port}"


def request_once(
    connection: http.client.HTTPConnection,
    path: str,
    headers: dict[str, str],
) -> tuple[int, int, str | None]:
    # Ensure the server closes the connection after the response
    headers["Connection"] = "close"
    connection.request("GET", path, headers=headers)
    response = connection.getresponse()
    payload = response.read()
    connection.close()
    return response.status, len(payload), response.getheader("X-OutputCache")


def run_worker(
    scenario: Scenario,
    worker_index: int,
    count: int,
    timeout: float,
    latencies: list[float],
    statuses: Counter[int],
    errors: Counter[str],
    cache_statuses: Counter[str],
    bytes_lock: threading.Lock,
    byte_total: list[int],
) -> None:
    headers = dict(scenario.headers)
    connection, _ = open_connection(scenario.base_url, timeout)
    local_bytes = 0
    try:
        for _ in range(count):
            started = time.perf_counter()
            try:
                status, size, cache_status = request_once(connection, scenario.path, headers)
                elapsed_ms = (time.perf_counter() - started) * 1000
                latencies.append(elapsed_ms)
                statuses[status] += 1
                local_bytes += size
                if cache_status:
                    cache_statuses[cache_status] += 1
            except Exception as exc:  # noqa: BLE001 - load test ghi nhận mọi lỗi kết nối
                elapsed_ms = (time.perf_counter() - started) * 1000
                errors[type(exc).__name__ + ": " + str(exc)] += 1
                try:
                    connection.close()
                except Exception:  # noqa: BLE001
                    pass
                connection, _ = open_connection(scenario.base_url, timeout)
    finally:
        connection.close()
        with bytes_lock:
            byte_total[0] += local_bytes


def run_scenario(scenario: Scenario, args: argparse.Namespace) -> Result:
    headers = dict(scenario.headers)
    warmup_connection, _ = open_connection(scenario.base_url, args.timeout)
    try:
        for _ in range(args.warmup):
            try:
                request_once(warmup_connection, scenario.path, headers)
            except Exception:  # noqa: BLE001 - warmup không tính vào kết quả
                try:
                    warmup_connection.close()
                except Exception:  # noqa: BLE001
                    pass
                warmup_connection, _ = open_connection(scenario.base_url, args.timeout)
    finally:
        warmup_connection.close()

    latencies: list[float] = []
    statuses: Counter[int] = Counter()
    errors: Counter[str] = Counter()
    cache_statuses: Counter[str] = Counter()
    bytes_lock = threading.Lock()
    byte_total = [0]

    base_count, remainder = divmod(args.requests, args.concurrency)
    worker_counts = [base_count + (1 if index < remainder else 0) for index in range(args.concurrency)]
    worker_counts = [count for count in worker_counts if count > 0]

    threads: list[threading.Thread] = []
    started = time.perf_counter()
    for index, count in enumerate(worker_counts):
        thread = threading.Thread(
            target=run_worker,
            args=(
                scenario,
                index,
                count,
                args.timeout,
                latencies,
                statuses,
                errors,
                cache_statuses,
                bytes_lock,
                byte_total,
            ),
            daemon=True,
        )
        threads.append(thread)
        thread.start()

    for thread in threads:
        thread.join()
    elapsed = time.perf_counter() - started

    return Result(
        name=scenario.name,
        requests=args.requests,
        concurrency=args.concurrency,
        statuses=statuses,
        errors=errors,
        cache_statuses=cache_statuses,
        latencies_ms=latencies,
        total_bytes=byte_total[0],
        elapsed_seconds=elapsed,
    )


def print_results(results: list[Result]) -> None:
    print()
    print(
        f"{'Scenario':<22} {'Req':>5} {'Conc':>5} {'OK':>5} {'Err':>4} {'RPS':>8} "
        f"{'p50ms':>8} {'p95ms':>8} {'p99ms':>8} {'avgKB':>8} {'X-OutputCache':>20}"
    )
    print("-" * 112)
    for result in results:
        latencies = result.latencies_ms
        cache_summary = ", ".join(
            f"{status}={count}" for status, count in sorted(result.cache_statuses.items())
        )
        avg_kb = (result.total_bytes / result.requests / 1024) if result.requests else 0.0
        print(
            f"{result.name:<22} {result.requests:>5} {result.concurrency:>5} {result.success:>5} "
            f"{result.failed:>4} {result.rps:>8.1f} {percentile(latencies, 0.50):>8.1f} "
            f"{percentile(latencies, 0.95):>8.1f} {percentile(latencies, 0.99):>8.1f} "
            f"{avg_kb:>8.1f} {cache_summary:>20}"
        )
        if result.errors:
            for message, count in result.errors.most_common(5):
                print(f"  ! {message} x{count}")


def build_scenarios(args: argparse.Namespace) -> list[Scenario]:
    client_headers = (
        ("User-Agent", "library-load-test/1.0"),
        ("Accept", "text/html,application/xhtml+xml"),
        ("Accept-Encoding", "gzip"),
    )
    api_headers = (
        ("User-Agent", "library-load-test/1.0"),
        ("Accept", "application/json"),
        ("X-Api-Key", args.api_key),
    )
    client_scenarios = [
        Scenario("client-home", args.client_url, "/", client_headers),
        Scenario("client-books", args.client_url, "/Books", client_headers),
        Scenario("client-books-sort", args.client_url, "/Books?sort=year_desc", client_headers),
        Scenario(
            "client-book-detail",
            args.client_url,
            f"/Books/Details/{args.book_id}",
            client_headers,
        ),
    ]
    api_scenarios = [
        Scenario("api-statistics", args.api_url, "/statistics/public", api_headers),
        Scenario(
            "api-books",
            args.api_url,
            "/books?page=1&pageSize=12&availableOnly=false&includeArchived=false",
            api_headers,
        ),
    ]

    if args.scenario == "client":
        return client_scenarios
    if args.scenario == "api":
        return api_scenarios
    return client_scenarios + api_scenarios


def parse_args() -> argparse.Namespace:
    parser = argparse.ArgumentParser(description="Load test nhẹ cho Library Client/API")
    parser.add_argument(
        "--client-url",
        default=os.environ.get("LIBRARY_CLIENT_URL", "http://localhost:8081"),
    )
    parser.add_argument(
        "--api-url",
        default=os.environ.get("LIBRARY_API_URL", "http://localhost:8080"),
    )
    parser.add_argument(
        "--api-key",
        default=os.environ.get("LIBRARY_API_KEY", "dev-internal-key-change-me"),
    )
    parser.add_argument(
        "--book-id",
        default=os.environ.get("LIBRARY_BOOK_ID", "22222222-2222-2222-2222-222222222201"),
    )
    parser.add_argument("--scenario", choices=["all", "client", "api"], default="all")
    parser.add_argument("--requests", type=int, default=200)
    parser.add_argument("--concurrency", type=int, default=20)
    parser.add_argument("--warmup", type=int, default=5)
    parser.add_argument("--timeout", type=float, default=10.0)
    args = parser.parse_args()
    if args.requests < 1:
        parser.error("--requests phải lớn hơn 0")
    if args.concurrency < 1:
        parser.error("--concurrency phải lớn hơn 0")
    return args


def main() -> int:
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    if hasattr(sys.stderr, "reconfigure"):
        sys.stderr.reconfigure(encoding="utf-8", errors="replace")

    args = parse_args()
    scenarios = build_scenarios(args)
    print(
        f"Load test: {args.requests} requests/scenario, concurrency {args.concurrency}, "
        f"warmup {args.warmup}, timeout {args.timeout}s"
    )
    results = [run_scenario(scenario, args) for scenario in scenarios]
    print_results(results)
    failed = sum(result.failed for result in results)
    if failed:
        print(f"\nFAILED: {failed} requests failed.", file=sys.stderr)
        return 1
    print("\nOK: all requests succeeded.")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
