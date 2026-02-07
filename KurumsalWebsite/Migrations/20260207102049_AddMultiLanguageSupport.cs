using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KurumsalWebsite.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiLanguageSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Languages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NativeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FlagIcon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Languages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AboutUsTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AboutUsId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mission = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Vision = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AboutUsTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AboutUsTranslations_AboutUs_AboutUsId",
                        column: x => x.AboutUsId,
                        principalTable: "AboutUs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AboutUsTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServiceTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiceTranslations_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettingsTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteSettingsId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    SiteName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MetaDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MetaKeywords = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FooterText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettingsTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiteSettingsTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiteSettingsTranslations_SiteSettings_SiteSettingsId",
                        column: x => x.SiteSettingsId,
                        principalTable: "SiteSettings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SliderTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SliderId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ButtonText = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SliderTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SliderTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SliderTranslations_Sliders_SliderId",
                        column: x => x.SliderId,
                        principalTable: "Sliders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeamMemberTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeamMemberId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Position = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Bio = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamMemberTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeamMemberTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeamMemberTranslations_TeamMembers_TeamMemberId",
                        column: x => x.TeamMemberId,
                        principalTable: "TeamMembers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "Title", "UpdatedAt", "Vision" },
                values: new object[] { "Biz, kaliteli hizmet anlayisiyla musterilerimize en iyi cozumleri sunmayi hedefleyen bir ekibiz.", "Musteri memnuniyetini en ust duzeyde tutarak kaliteli hizmet sunmak.", "Hakkimizda", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3442), "Sektorumuzde lider konuma gelmek ve surekli gelismek." });

            migrationBuilder.UpdateData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "UpdatedAt" },
                values: new object[] { "Istanbul, Turkiye", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3472) });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "DisplayOrder", "FlagIcon", "IsActive", "IsDefault", "Name", "NativeName" },
                values: new object[,]
                {
                    { 1, "tr", 1, "flag-tr", true, true, "Turkish", "Turkce" },
                    { 2, "en", 2, "flag-en", true, false, "English", "English" },
                    { 3, "de", 3, "flag-de", false, false, "German", "Deutsch" }
                });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3489), "Modern ve kullanici dostu web siteleri tasarliyoruz.", "Web Tasarim" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3492), "iOS ve Android icin mobil uygulamalar gelistiriyoruz." });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3493), "Web sitenizin arama motorlarinda ust siralarda yer almasini sagliyoruz." });

            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "UpdatedAt" },
                values: new object[] { "(c) 2024 Kurumsal Website. Tum haklari saklidir.", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3408) });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3526), "Isinizi bir ust seviyeye tasiyoruz", "Profesyonel Cozumler" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3530), "Musteri memnuniyeti odakli calisiyoruz" });

            migrationBuilder.InsertData(
                table: "AboutUsTranslations",
                columns: new[] { "Id", "AboutUsId", "Content", "LanguageId", "Mission", "Title", "Vision" },
                values: new object[,]
                {
                    { 1, 1, "Biz, kaliteli hizmet anlayisiyla musterilerimize en iyi cozumleri sunmayi hedefleyen bir ekibiz.", 1, "Musteri memnuniyetini en ust duzeyde tutarak kaliteli hizmet sunmak.", "Hakkimizda", "Sektorumuzde lider konuma gelmek ve surekli gelismek." },
                    { 2, 1, "We are a team that aims to provide the best solutions to our customers with a quality service approach.", 2, "To provide quality service by keeping customer satisfaction at the highest level.", "About Us", "To become a leader in our sector and continuously improve." }
                });

            migrationBuilder.InsertData(
                table: "ServiceTranslations",
                columns: new[] { "Id", "Description", "LanguageId", "ServiceId", "Title" },
                values: new object[,]
                {
                    { 1, "Modern ve kullanici dostu web siteleri tasarliyoruz.", 1, 1, "Web Tasarim" },
                    { 2, "iOS ve Android icin mobil uygulamalar gelistiriyoruz.", 1, 2, "Mobil Uygulama" },
                    { 3, "Web sitenizin arama motorlarinda ust siralarda yer almasini sagliyoruz.", 1, 3, "SEO Hizmetleri" },
                    { 4, "We design modern and user-friendly websites.", 2, 1, "Web Design" },
                    { 5, "We develop mobile applications for iOS and Android.", 2, 2, "Mobile Application" },
                    { 6, "We help your website rank higher in search engines.", 2, 3, "SEO Services" }
                });

            migrationBuilder.InsertData(
                table: "SiteSettingsTranslations",
                columns: new[] { "Id", "FooterText", "LanguageId", "MetaDescription", "MetaKeywords", "SiteName", "SiteSettingsId" },
                values: new object[,]
                {
                    { 1, "(c) 2024 Kurumsal Website. Tum haklari saklidir.", 1, "Profesyonel kurumsal web sitesi", null, "Kurumsal Website", 1 },
                    { 2, "(c) 2024 Corporate Website. All rights reserved.", 2, "Professional corporate website", null, "Corporate Website", 1 }
                });

            migrationBuilder.InsertData(
                table: "SliderTranslations",
                columns: new[] { "Id", "ButtonText", "Description", "LanguageId", "SliderId", "Title" },
                values: new object[,]
                {
                    { 1, "Daha Fazla", "Isinizi bir ust seviyeye tasiyoruz", 1, 1, "Profesyonel Cozumler" },
                    { 2, "Hizmetlerimiz", "Musteri memnuniyeti odakli calisiyoruz", 1, 2, "Kaliteli Hizmet" },
                    { 3, "Learn More", "We take your business to the next level", 2, 1, "Professional Solutions" },
                    { 4, "Our Services", "We work with a focus on customer satisfaction", 2, 2, "Quality Service" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AboutUsTranslations_AboutUsId_LanguageId",
                table: "AboutUsTranslations",
                columns: new[] { "AboutUsId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AboutUsTranslations_LanguageId",
                table: "AboutUsTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Languages_Code",
                table: "Languages",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTranslations_LanguageId",
                table: "ServiceTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTranslations_ServiceId_LanguageId",
                table: "ServiceTranslations",
                columns: new[] { "ServiceId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettingsTranslations_LanguageId",
                table: "SiteSettingsTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SiteSettingsTranslations_SiteSettingsId_LanguageId",
                table: "SiteSettingsTranslations",
                columns: new[] { "SiteSettingsId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SliderTranslations_LanguageId",
                table: "SliderTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_SliderTranslations_SliderId_LanguageId",
                table: "SliderTranslations",
                columns: new[] { "SliderId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TeamMemberTranslations_LanguageId",
                table: "TeamMemberTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamMemberTranslations_TeamMemberId_LanguageId",
                table: "TeamMemberTranslations",
                columns: new[] { "TeamMemberId", "LanguageId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AboutUsTranslations");

            migrationBuilder.DropTable(
                name: "ServiceTranslations");

            migrationBuilder.DropTable(
                name: "SiteSettingsTranslations");

            migrationBuilder.DropTable(
                name: "SliderTranslations");

            migrationBuilder.DropTable(
                name: "TeamMemberTranslations");

            migrationBuilder.DropTable(
                name: "Languages");

            migrationBuilder.UpdateData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "Title", "UpdatedAt", "Vision" },
                values: new object[] { "Biz, kaliteli hizmet anlayışıyla müşterilerimize en iyi çözümleri sunmayı hedefleyen bir ekibiz.", "Müşteri memnuniyetini en üst düzeyde tutarak kaliteli hizmet sunmak.", "Hakkımızda", new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2875), "Sektörümüzde lider konuma gelmek ve sürekli gelişmek." });

            migrationBuilder.UpdateData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "UpdatedAt" },
                values: new object[] { "İstanbul, Türkiye", new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2891) });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2908), "Modern ve kullanıcı dostu web siteleri tasarlıyoruz.", "Web Tasarım" });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2911), "iOS ve Android için mobil uygulamalar geliştiriyoruz." });

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2912), "Web sitenizin arama motorlarında üst sıralarda yer almasını sağlıyoruz." });

            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "UpdatedAt" },
                values: new object[] { "© 2024 Kurumsal Website. Tüm hakları saklıdır.", new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "Description", "Title" },
                values: new object[] { new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2926), "İşinizi bir üst seviyeye taşıyoruz", "Profesyonel Çözümler" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "Description" },
                values: new object[] { new DateTime(2026, 2, 7, 9, 40, 58, 571, DateTimeKind.Utc).AddTicks(2929), "Müşteri memnuniyeti odaklı çalışıyoruz" });
        }
    }
}
