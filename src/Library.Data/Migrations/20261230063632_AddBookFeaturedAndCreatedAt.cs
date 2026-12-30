using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBookFeaturedAndCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Books",
                type: "timestamp with time zone",
                nullable: false,
                defaultValueSql: "NOW()");

            migrationBuilder.AddColumn<bool>(
                name: "IsFeatured",
                table: "Books",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Category", "Description", "Publisher", "Title" },
                values: new object[] { "V─ân hß╗ìc", "Tß║¡p truyß╗çn ngß║»n ti├¬u biß╗âu cß╗ºa Nam Cao vß╗ü ng╞░ß╗¥i n├┤ng d├ón bß╗ï tha h├│a trong x├ú hß╗Öi c┼⌐, nß╗òi bß║¡t vß╗¢i bi kß╗ïch Ch├¡ Ph├¿o v├á kh├ít vß╗ìng l├ám ng╞░ß╗¥i l╞░╞íng thiß╗çn.", "NXB V─ân hß╗ìc", "Ch├¡ Ph├¿o" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "T├┤ Ho├ái", "V─ân hß╗ìc", "Truyß╗çn ─æß╗ông thoß║íi kinh ─æiß╗ân cß╗ºa T├┤ Ho├ái kß╗â vß╗ü h├ánh tr├¼nh phi├¬u l╞░u cß╗ºa Dß║┐ M├¿n qua thß║┐ giß╗¢i lo├ái vß║¡t, gß╗¡i gß║»m b├ái hß╗ìc vß╗ü l├▓ng nh├ón ├íi v├á l├╜ t╞░ß╗ƒng sß╗æng.", "NXB Kim ─Éß╗ông", "Dß║┐ M├¿n phi├¬u l╞░u k├╜" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Nguyß╗àn Du", "V─ân hß╗ìc", "Kiß╗çt t├íc th╞í N├┤m cß╗ºa Nguyß╗àn Du xoay quanh cuß╗Öc ─æß╗¥i Th├║y Kiß╗üu, phß║ún ├ính th├ón phß║¡n con ng╞░ß╗¥i v├á kh├ít vß╗ìng c├┤ng l├╜, t├¼nh y├¬u, tß╗▒ do.", "Truyß╗çn Kiß╗üu (The Tale of Kiß╗üu)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", "Tiß╗âu thuyß║┐t tuß╗òi th╞í cß╗ºa Nguyß╗àn Nhß║¡t ├ünh vß╗ü l├áng qu├¬ ngh├¿o, t├¼nh anh em v├á nhß╗»ng rung ─æß╗Öng ─æß║ºu ─æß╗¥i trong trß║╗o.", "NXB Trß║╗", "T├┤i thß║Ñy hoa v├áng tr├¬n cß╗Å xanh" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", "Tiß╗âu thuyß║┐t Nguyß╗àn Nhß║¡t ├ünh vß╗ü mß╗æi t├¼nh ─æ╞ín ph╞░╞íng cß╗ºa Ngß║ín d├ánh cho H├á Lan, gß║»n vß╗¢i mß╗Öt l├áng qu├¬ v├á tuß╗òi trß║╗ nhiß╗üu tiß║┐c nuß╗æi.", "NXB Trß║╗", "Mß║»t biß║┐c" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Nguyß╗àn Nhß║¡t ├ünh", "V─ân hß╗ìc", "T├íc phß║⌐m Nguyß╗àn Nhß║¡t ├ünh kß╗â vß╗ü nh├│m bß║ín nhß╗Å mong lß╗¢n l├¬n, rß╗ôi khi lß╗¢n lß║íi muß╗æn trß╗ƒ vß╗ü tuß╗òi th╞í hß╗ôn nhi├¬n.", "Cho t├┤i xin mß╗Öt v├⌐ ─æi tuß╗òi th╞í (Ticket to Childhood)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lß╗ïch sß╗¡", "Tiß╗âu sß╗¡ cß╗ºa William J. Duiker vß╗ü Chß╗º tß╗ïch Hß╗ô Ch├¡ Minh, dß╗▒a tr├¬n nhiß╗üu nguß╗ôn t╞░ liß╗çu quß╗æc tß║┐, tß╗½ tuß╗òi th╞í ─æß║┐n vai tr├▓ l├únh ─æß║ío c├ích mß║íng Viß╗çt Nam." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lß╗ïch sß╗¡", "Nghi├¬n cß╗⌐u tiß╗âu sß╗¡ cß╗ºa Pierre Brocheux, khß║»c hß╗ìa Hß╗ô Ch├¡ Minh trong bß╗æi cß║únh lß╗ïch sß╗¡ Viß╗çt Nam v├á phong tr├áo cß╗Öng sß║ún quß╗æc tß║┐ thß║┐ kß╗╖ XX." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Hß╗ô Ch├¡ Minh", "Lß╗ïch sß╗¡", "Tß║¡p th╞í Nhß║¡t k├╜ trong t├╣ cß╗ºa Hß╗ô Ch├¡ Minh, ─æ╞░ß╗úc s├íng t├íc trong thß╗¥i gian bß╗ï giam giß╗» tß║íi Trung Quß╗æc, thß╗â hiß╗çn tinh thß║ºn ki├¬n c╞░ß╗¥ng v├á t├¼nh y├¬u thi├¬n nhi├¬n.", "Nhß║¡t k├╜ trong t├╣ (Prison Diary)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lß╗ïch sß╗¡", "C├┤ng tr├¼nh cß╗ºa Sophie Quinn-Judge tß║¡p trung v├áo giai ─æoß║ín 1919ΓÇô1941, g├│p phß║ºn l├ám r├╡ nhß╗»ng n─âm ├¡t ─æ╞░ß╗úc biß║┐t ─æß║┐n trong cuß╗Öc ─æß╗¥i Hß╗ô Ch├¡ Minh." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", "T├íc phß║⌐m phß╗ò biß║┐n khoa hß╗ìc cß╗ºa Stephen Hawking vß╗ü v┼⌐ trß╗Ñ hß╗ìc, hß╗æ ─æen, thß╗¥i gian v├á nguß╗ôn gß╗æc v┼⌐ trß╗Ñ.", "L╞░ß╗úc sß╗¡ thß╗¥i gian (A Brief History of Time)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", "T├íc phß║⌐m nß╗ün tß║úng cß╗ºa Charles Darwin tr├¼nh b├áy thuyß║┐t chß╗ìn lß╗ìc tß╗▒ nhi├¬n v├á c├ích c├íc lo├ái tiß║┐n h├│a qua thß╗¥i gian.", "Nguß╗ôn gß╗æc c├íc lo├ái (On the Origin of Species)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", "Bill Bryson dß║½n ng╞░ß╗¥i ─æß╗ìc qua nhß╗»ng c├óu hß╗Åi lß╗¢n cß╗ºa khoa hß╗ìc, tß╗½ Vß╗Ñ nß╗ò lß╗¢n ─æß║┐n sß╗▒ sß╗æng, bß║▒ng lß╗æi kß╗â chuyß╗çn d├¡ dß╗Åm, dß╗à hiß╗âu.", "L╞░ß╗úc sß╗¡ vß║ín vß║¡t (A Short History of Nearly Everything)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa hß╗ìc tß╗▒ nhi├¬n", "Cuß╗æn s├ích cß╗ºa Carl Sagan ─æ╞░a ─æß╗Öc giß║ú kh├ím ph├í v┼⌐ trß╗Ñ, sß╗▒ sß╗æng v├á vß╗ï tr├¡ cß╗ºa con ng╞░ß╗¥i trong d├▓ng chß║úy tiß║┐n h├│a tri thß╗⌐c.", "V┼⌐ trß╗Ñ (Cosmos)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", "S├ích kß╗╣ n─âng kinh ─æiß╗ân cß╗ºa Dale Carnegie vß╗ü giao tiß║┐p, ß╗⌐ng xß╗¡, x├óy dß╗▒ng quan hß╗ç v├á ß║únh h╞░ß╗ƒng t├¡ch cß╗▒c ─æß║┐n ng╞░ß╗¥i kh├íc.", "─Éß║»c nh├ón t├óm (How to Win Friends and Influence People)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", "Sean Covey chuyß╗ân h├│a 7 th├│i quen th├ánh ─æß║ít th├ánh lß╗¥i khuy├¬n gß║ºn g┼⌐i cho tuß╗òi teen vß╗ü hß╗ìc tß║¡p, quan hß╗ç v├á ─æß╗ïnh h╞░ß╗¢ng t╞░╞íng lai.", "7 th├│i quen cß╗ºa bß║ín trß║╗ th├ánh ─æß║ít (The 7 Habits of Highly Effective Teens)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", "Robert Kiyosaki kß╗â c├óu chuyß╗çn hai ng╞░ß╗¥i cha vß╗¢i hai c├ích nh├¼n vß╗ü tiß╗ün bß║íc, nhß║Ñn mß║ính gi├ío dß╗Ñc t├ái ch├¡nh v├á t╞░ duy ─æß║ºu t╞░.", "Cha gi├áu cha ngh├¿o (Rich Dad Poor Dad)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kß╗╣ n─âng sß╗æng", "James Clear tr├¼nh b├áy ph╞░╞íng ph├íp x├óy dß╗▒ng th├│i quen tß╗æt v├á loß║íi bß╗Å th├│i quen xß║Ñu bß║▒ng nhß╗»ng thay ─æß╗òi nhß╗Å, c├│ hß╗ç thß╗æng.", "Thay ─æß╗òi t├¡ hon, hiß╗çu quß║ú bß║Ñt ngß╗¥ (Atomic Habits)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", "Robert C. Martin chia sß║╗ nguy├¬n tß║»c viß║┐t m├ú nguß╗ôn dß╗à ─æß╗ìc, dß╗à bß║úo tr├¼, k├¿m nhiß╗üu v├¡ dß╗Ñ refactoring thß╗▒c tß║┐.", "Clean Code ΓÇô M├ú sß║ích v├á nghß╗ç thuß║¡t ph├ít triß╗ân phß║ºn mß╗üm" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", "Andrew Hunt v├á David Thomas ─æ├║c kß║┐t th├│i quen, nguy├¬n l├╜ v├á c├┤ng cß╗Ñ gi├║p lß║¡p tr├¼nh vi├¬n l├ám viß╗çc chuy├¬n nghiß╗çp, th├¡ch ß╗⌐ng nhanh.", "Lß║¡p tr├¼nh vi├¬n chuy├¬n nghiß╗çp (The Pragmatic Programmer)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", "Nh├│m GoF giß╗¢i thiß╗çu 23 mß║½u thiß║┐t kß║┐ h╞░ß╗¢ng ─æß╗æi t╞░ß╗úng kinh ─æiß╗ân, c├ích ├íp dß╗Ñng v├á ─æ├ính ─æß╗òi khi x├óy dß╗▒ng phß║ºn mß╗üm.", "Design Patterns ΓÇô Nhß╗»ng mß║½u thiß║┐t kß║┐ h╞░ß╗¢ng ─æß╗æi t╞░ß╗úng" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", "Gi├ío tr├¼nh thuß║¡t to├ín to├án diß╗çn cß╗ºa CLRS, tr├¼nh b├áy nß╗ün tß║úng l├╜ thuyß║┐t v├á nhiß╗üu thuß║¡t to├ín quan trß╗ìng k├¿m ph├ón t├¡ch ─æß╗Ö phß╗⌐c tß║íp.", "Cß║Ñu tr├║c dß╗» liß╗çu v├á giß║úi thuß║¡t (Introduction to Algorithms)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "C├┤ng nghß╗ç th├┤ng tin", "Gene Kim v├á cß╗Öng sß╗▒ kß╗â c├óu chuyß╗çn vß╗ü mß╗Öt doanh nghiß╗çp ─æang gß║╖p khß╗ºng hoß║úng IT, qua ─æ├│ minh hß╗ìa DevOps, Lean v├á quß║ún trß╗ï luß╗ông c├┤ng viß╗çc.", "Dß╗▒ ├ín Ph╞░ß╗úng Ho├áng (The Phoenix Project)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", "T├íc phß║⌐m kinh ─æiß╗ân cß╗ºa E. H. Gombrich vß╗ü lß╗ïch sß╗¡ nghß╗ç thuß║¡t thß║┐ giß╗¢i, tß╗½ tranh hang ─æß╗Öng ─æß║┐n nghß╗ç thuß║¡t hiß╗çn ─æß║íi.", "C├óu chuyß╗çn nghß╗ç thuß║¡t (The Story of Art)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", "James Gurney h╞░ß╗¢ng dß║½n hß╗ìa s─⌐ quan s├ít v├á sß╗¡ dß╗Ñng m├áu sß║»c, ├ính s├íng trong vß║╜ tranh thß╗▒c tß║┐ v├á minh hß╗ìa.", "M├áu sß║»c v├á ├ính s├íng (Color and Light)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghß╗ç thuß║¡t", "John Berger ph├ón t├¡ch c├ích con ng╞░ß╗¥i nh├¼n v├á cß║úm nhß║¡n h├¼nh ß║únh, mß╗æi quan hß╗ç giß╗»a nghß╗ç thuß║¡t, quß║úng c├ío v├á quyß╗ün lß╗▒c.", "C├ích nh├¼n sß╗▒ vß║¡t (Ways of Seeing)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Danh nh├ón", "Tiß╗âu sß╗¡ Steve Jobs cß╗ºa Walter Isaacson dß╗▒a tr├¬n nhiß╗üu cuß╗Öc phß╗Ång vß║Ñn, t├íi hiß╗çn con ng╞░ß╗¥i v├á di sß║ún cß╗ºa nh├á ─æß╗ông s├íng lß║¡p Apple." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Danh nh├ón", "Walter Isaacson kß╗â vß╗ü cuß╗Öc ─æß╗¥i Albert Einstein, tß╗½ nhß╗»ng n─âm thi├¬n t├ái vß║¡t l├╜ ─æß║┐n vai tr├▓ c├┤ng d├ón v├á nh├á hoß║ít ─æß╗Öng h├▓a b├¼nh.", "Einstein: Cuß╗Öc ─æß╗¥i v├á v┼⌐ trß╗Ñ (Einstein: His Life and Universe)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Danh nh├ón", "Tiß╗âu sß╗¡ cß╗ºa Walter Isaacson vß╗ü Leonardo da Vinci, ng╞░ß╗¥i nghß╗ç s─⌐ ΓÇô nh├á ph├ít minh ΓÇô nh├á khoa hß╗ìc vß╗¢i tr├¡ t├▓ m├▓ bß║Ñt tß║¡n." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Danh nh├ón", "Tiß╗âu sß╗¡ cß╗ºa Susan Quinn vß╗ü Marie Curie, nh├á khoa hß╗ìc ti├¬n phong vß╗¢i hai giß║úi Nobel v├á cuß╗Öc ─æß╗¥i nghi├¬n cß╗⌐u ph├│ng xß║í ─æß║ºy thß╗¡ th├ích.", "Marie Curie: Mß╗Öt cuß╗Öc ─æß╗¥i (Marie Curie: A Life)" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555501"),
                columns: new[] { "Address", "Name" },
                values: new object[] { "Sß╗æ 1 ─Éß║íi Cß╗ô Viß╗çt, H├á Nß╗Öi", "Chi nh├ính Trung t├óm" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444401"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç VH01", "T├íc phß║⌐m v─ân hß╗ìc, truyß╗çn ngß║»n, th╞í ca Viß╗çt Nam.", "V─ân hß╗ìc Viß╗çt Nam" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444402"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B ΓÇô Kß╗ç KH02", "To├ín, l├╜, h├│a, sinh v├á s├ích tham khß║úo khoa hß╗ìc.", "Khoa hß╗ìc tß╗▒ nhi├¬n" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444403"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç KN03", "Ph├ít triß╗ân bß║ún th├ón, giao tiß║┐p, t├ái ch├¡nh c├í nh├ón.", "Kß╗╣ n─âng sß╗æng" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444404"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C ΓÇô Kß╗ç BH04", "S├ích vß╗ü Chß╗º tß╗ïch Hß╗ô Ch├¡ Minh, lß╗ïch sß╗¡ v├á truyß╗ün thß╗æng c├ích mß║íng.", "Tß╗º s├ích B├íc Hß╗ô" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444405"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B ΓÇô Kß╗ç ST05", "C├┤ng nghß╗ç, kß╗╣ thuß║¡t, tin hß╗ìc v├á c├íc dß╗▒ ├ín s├íng tß║ío.", "STEM & S├íng tß║ío" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444406"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C ΓÇô Kß╗ç NT06", "Hß╗Öi hß╗ìa, ├óm nhß║íc, thiß║┐t kß║┐ v├á mß╗╣ thuß║¡t ß╗⌐ng dß╗Ñng.", "Nghß╗ç thuß║¡t" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444407"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A ΓÇô Kß╗ç DN07", "Tiß╗âu sß╗¡, c├óu chuyß╗çn vß╗ü c├íc danh nh├ón v├á nh├á khoa hß╗ìc.", "Danh nh├ón thß║┐ giß╗¢i" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                column: "Name",
                value: "Nguyß╗àn V─ân An");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                column: "Name",
                value: "Trß║ºn Thß╗ï B├¼nh");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                column: "Name",
                value: "L├¬ V─ân C╞░ß╗¥ng");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"),
                column: "Name",
                value: "Quß║ún trß╗ï vi├¬n");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "IsFeatured",
                table: "Books");

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222201"),
                columns: new[] { "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Văn học", "Tập truyện ngắn tiêu biểu của Nam Cao về người nông dân bị tha hóa trong xã hội cũ, nổi bật với bi kịch Chí Phèo và khát vọng làm người lương thiện.", "NXB Văn học", "Chí Phèo" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222202"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Tô Hoài", "Văn học", "Truyện đồng thoại kinh điển của Tô Hoài kể về hành trình phiêu lưu của Dế Mèn qua thế giới loài vật, gửi gắm bài học về lòng nhân ái và lý tưởng sống.", "NXB Kim Đồng", "Dế Mèn phiêu lưu ký" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222203"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Nguyễn Du", "Văn học", "Kiệt tác thơ Nôm của Nguyễn Du xoay quanh cuộc đời Thúy Kiều, phản ánh thân phận con người và khát vọng công lý, tình yêu, tự do.", "Truyện Kiều (The Tale of Kiều)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222204"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "Tiểu thuyết tuổi thơ của Nguyễn Nhật Ánh về làng quê nghèo, tình anh em và những rung động đầu đời trong trẻo.", "NXB Trẻ", "Tôi thấy hoa vàng trên cỏ xanh" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222205"),
                columns: new[] { "Author", "Category", "Description", "Publisher", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "Tiểu thuyết Nguyễn Nhật Ánh về mối tình đơn phương của Ngạn dành cho Hà Lan, gắn với một làng quê và tuổi trẻ nhiều tiếc nuối.", "NXB Trẻ", "Mắt biếc" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222206"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Nguyễn Nhật Ánh", "Văn học", "Tác phẩm Nguyễn Nhật Ánh kể về nhóm bạn nhỏ mong lớn lên, rồi khi lớn lại muốn trở về tuổi thơ hồn nhiên.", "Cho tôi xin một vé đi tuổi thơ (Ticket to Childhood)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222207"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lịch sử", "Tiểu sử của William J. Duiker về Chủ tịch Hồ Chí Minh, dựa trên nhiều nguồn tư liệu quốc tế, từ tuổi thơ đến vai trò lãnh đạo cách mạng Việt Nam." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222208"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lịch sử", "Nghiên cứu tiểu sử của Pierre Brocheux, khắc họa Hồ Chí Minh trong bối cảnh lịch sử Việt Nam và phong trào cộng sản quốc tế thế kỷ XX." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222209"),
                columns: new[] { "Author", "Category", "Description", "Title" },
                values: new object[] { "Hồ Chí Minh", "Lịch sử", "Tập thơ Nhật ký trong tù của Hồ Chí Minh, được sáng tác trong thời gian bị giam giữ tại Trung Quốc, thể hiện tinh thần kiên cường và tình yêu thiên nhiên.", "Nhật ký trong tù (Prison Diary)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222210"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Lịch sử", "Công trình của Sophie Quinn-Judge tập trung vào giai đoạn 1919–1941, góp phần làm rõ những năm ít được biết đến trong cuộc đời Hồ Chí Minh." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222211"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", "Tác phẩm phổ biến khoa học của Stephen Hawking về vũ trụ học, hố đen, thời gian và nguồn gốc vũ trụ.", "Lược sử thời gian (A Brief History of Time)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222212"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", "Tác phẩm nền tảng của Charles Darwin trình bày thuyết chọn lọc tự nhiên và cách các loài tiến hóa qua thời gian.", "Nguồn gốc các loài (On the Origin of Species)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222213"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", "Bill Bryson dẫn người đọc qua những câu hỏi lớn của khoa học, từ Vụ nổ lớn đến sự sống, bằng lối kể chuyện dí dỏm, dễ hiểu.", "Lược sử vạn vật (A Short History of Nearly Everything)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222214"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Khoa học tự nhiên", "Cuốn sách của Carl Sagan đưa độc giả khám phá vũ trụ, sự sống và vị trí của con người trong dòng chảy tiến hóa tri thức.", "Vũ trụ (Cosmos)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222215"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", "Sách kỹ năng kinh điển của Dale Carnegie về giao tiếp, ứng xử, xây dựng quan hệ và ảnh hưởng tích cực đến người khác.", "Đắc nhân tâm (How to Win Friends and Influence People)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222216"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", "Sean Covey chuyển hóa 7 thói quen thành đạt thành lời khuyên gần gũi cho tuổi teen về học tập, quan hệ và định hướng tương lai.", "7 thói quen của bạn trẻ thành đạt (The 7 Habits of Highly Effective Teens)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222217"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", "Robert Kiyosaki kể câu chuyện hai người cha với hai cách nhìn về tiền bạc, nhấn mạnh giáo dục tài chính và tư duy đầu tư.", "Cha giàu cha nghèo (Rich Dad Poor Dad)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222218"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Kỹ năng sống", "James Clear trình bày phương pháp xây dựng thói quen tốt và loại bỏ thói quen xấu bằng những thay đổi nhỏ, có hệ thống.", "Thay đổi tí hon, hiệu quả bất ngờ (Atomic Habits)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222219"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", "Robert C. Martin chia sẻ nguyên tắc viết mã nguồn dễ đọc, dễ bảo trì, kèm nhiều ví dụ refactoring thực tế.", "Clean Code – Mã sạch và nghệ thuật phát triển phần mềm" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222220"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", "Andrew Hunt và David Thomas đúc kết thói quen, nguyên lý và công cụ giúp lập trình viên làm việc chuyên nghiệp, thích ứng nhanh.", "Lập trình viên chuyên nghiệp (The Pragmatic Programmer)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222221"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", "Nhóm GoF giới thiệu 23 mẫu thiết kế hướng đối tượng kinh điển, cách áp dụng và đánh đổi khi xây dựng phần mềm.", "Design Patterns – Những mẫu thiết kế hướng đối tượng" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", "Giáo trình thuật toán toàn diện của CLRS, trình bày nền tảng lý thuyết và nhiều thuật toán quan trọng kèm phân tích độ phức tạp.", "Cấu trúc dữ liệu và giải thuật (Introduction to Algorithms)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222223"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Công nghệ thông tin", "Gene Kim và cộng sự kể câu chuyện về một doanh nghiệp đang gặp khủng hoảng IT, qua đó minh họa DevOps, Lean và quản trị luồng công việc.", "Dự án Phượng Hoàng (The Phoenix Project)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222224"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghệ thuật", "Tác phẩm kinh điển của E. H. Gombrich về lịch sử nghệ thuật thế giới, từ tranh hang động đến nghệ thuật hiện đại.", "Câu chuyện nghệ thuật (The Story of Art)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222225"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghệ thuật", "James Gurney hướng dẫn họa sĩ quan sát và sử dụng màu sắc, ánh sáng trong vẽ tranh thực tế và minh họa.", "Màu sắc và ánh sáng (Color and Light)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222226"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Nghệ thuật", "John Berger phân tích cách con người nhìn và cảm nhận hình ảnh, mối quan hệ giữa nghệ thuật, quảng cáo và quyền lực.", "Cách nhìn sự vật (Ways of Seeing)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222227"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Danh nhân", "Tiểu sử Steve Jobs của Walter Isaacson dựa trên nhiều cuộc phỏng vấn, tái hiện con người và di sản của nhà đồng sáng lập Apple." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222228"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Danh nhân", "Walter Isaacson kể về cuộc đời Albert Einstein, từ những năm thiên tài vật lý đến vai trò công dân và nhà hoạt động hòa bình.", "Einstein: Cuộc đời và vũ trụ (Einstein: His Life and Universe)" });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222229"),
                columns: new[] { "Category", "Description" },
                values: new object[] { "Danh nhân", "Tiểu sử của Walter Isaacson về Leonardo da Vinci, người nghệ sĩ – nhà phát minh – nhà khoa học với trí tò mò bất tận." });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222230"),
                columns: new[] { "Category", "Description", "Title" },
                values: new object[] { "Danh nhân", "Tiểu sử của Susan Quinn về Marie Curie, nhà khoa học tiên phong với hai giải Nobel và cuộc đời nghiên cứu phóng xạ đầy thử thách.", "Marie Curie: Một cuộc đời (Marie Curie: A Life)" });

            migrationBuilder.UpdateData(
                table: "Branches",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555501"),
                columns: new[] { "Address", "Name" },
                values: new object[] { "Số 1 Đại Cồ Việt, Hà Nội", "Chi nhánh Trung tâm" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444401"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ VH01", "Tác phẩm văn học, truyện ngắn, thơ ca Việt Nam.", "Văn học Việt Nam" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444402"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B – Kệ KH02", "Toán, lý, hóa, sinh và sách tham khảo khoa học.", "Khoa học tự nhiên" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444403"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ KN03", "Phát triển bản thân, giao tiếp, tài chính cá nhân.", "Kỹ năng sống" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444404"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C – Kệ BH04", "Sách về Chủ tịch Hồ Chí Minh, lịch sử và truyền thống cách mạng.", "Tủ sách Bác Hồ" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444405"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu B – Kệ ST05", "Công nghệ, kỹ thuật, tin học và các dự án sáng tạo.", "STEM & Sáng tạo" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444406"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu C – Kệ NT06", "Hội họa, âm nhạc, thiết kế và mỹ thuật ứng dụng.", "Nghệ thuật" });

            migrationBuilder.UpdateData(
                table: "Shelves",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444407"),
                columns: new[] { "AreaCode", "Description", "Name" },
                values: new object[] { "Khu A – Kệ DN07", "Tiểu sử, câu chuyện về các danh nhân và nhà khoa học.", "Danh nhân thế giới" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111101"),
                column: "Name",
                value: "Nguyễn Văn An");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111102"),
                column: "Name",
                value: "Trần Thị Bình");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111103"),
                column: "Name",
                value: "Lê Văn Cường");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111104"),
                column: "Name",
                value: "Quản trị viên");
        }
    }
}
