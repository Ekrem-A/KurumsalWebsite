using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KurumsalWebsite.Migrations
{
    /// <inheritdoc />
    public partial class AddEcommerceModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Languages",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ServiceTranslations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.CreateTable(
                name: "Brands",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebsiteUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Brands", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Carts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carts_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ParentCategoryId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Categories_ParentCategoryId",
                        column: x => x.ParentCategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CustomerEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerPhone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ShippingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ShippingCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ShippingDistrict = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingPostalCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    BillingSameAsShipping = table.Column<bool>(type: "bit", nullable: false),
                    BillingAddress = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BillingCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShippingCost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TaxAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PaymentTransactionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippingMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TrackingNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShippedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CustomerNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AdminNote = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CategoryTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryTranslations_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategoryTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SKU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FullDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    MinStockQuantity = table.Column<int>(type: "int", nullable: false),
                    TrackInventory = table.Column<bool>(type: "bit", nullable: false),
                    AllowOutOfStockOrders = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    BrandId = table.Column<int>(type: "int", nullable: true),
                    MainImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    IsNewArrival = table.Column<bool>(type: "bit", nullable: false),
                    IsBestSeller = table.Column<bool>(type: "bit", nullable: false),
                    MetaTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Slug = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    SoldCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Brands_BrandId",
                        column: x => x.BrandId,
                        principalTable: "Brands",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CartItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CartItems_Carts_CartId",
                        column: x => x.CartId,
                        principalTable: "Carts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CartItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProductSKU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ProductImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AltText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsMain = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductImages_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductSpecifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSpecifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductSpecifications_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProductTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FullDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MetaTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MetaDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductTranslations_Languages_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Languages",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ProductTranslations_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "UpdatedAt", "Vision" },
                values: new object[] { "TechParts olarak 2010 yilindan beri bilgisayar bilesenleri sektorunde hizmet vermekteyiz. Turkiye'nin onde gelen markalariyla calisarak musterilerimize en kaliteli urunleri sunuyoruz.", "Teknoloji tutkunlarina en kaliteli bilgisayar bilesenlerini uygun fiyatlarla ulastirmak.", new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2078), "Turkiye'nin en guvenilir bilgisayar bilesenleri tedarikçisi olmak." });

            migrationBuilder.UpdateData(
                table: "AboutUsTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "Vision" },
                values: new object[] { "TechParts olarak 2010 yilindan beri bilgisayar bilesenleri sektorunde hizmet vermekteyiz.", "Teknoloji tutkunlarina en kaliteli bilgisayar bilesenlerini uygun fiyatlarla ulastirmak.", "Turkiye'nin en guvenilir bilgisayar bilesenleri tedarikçisi olmak." });

            migrationBuilder.UpdateData(
                table: "AboutUsTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "Mission", "Vision" },
                values: new object[] { "As TechParts, we have been serving in the computer components sector since 2010.", "To deliver the highest quality computer components to technology enthusiasts at affordable prices.", "To become Turkey's most trusted computer components supplier." });

            migrationBuilder.InsertData(
                table: "Brands",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayOrder", "IsActive", "LogoUrl", "Name", "WebsiteUrl" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2123), null, 1, true, "/images/brands/nvidia.png", "NVIDIA", null },
                    { 2, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2126), null, 2, true, "/images/brands/amd.png", "AMD", null },
                    { 3, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2127), null, 3, true, "/images/brands/intel.png", "Intel", null },
                    { 4, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2128), null, 4, true, "/images/brands/asus.png", "ASUS", null },
                    { 5, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2129), null, 5, true, "/images/brands/msi.png", "MSI", null },
                    { 6, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2130), null, 6, true, "/images/brands/corsair.png", "Corsair", null },
                    { 7, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2130), null, 7, true, "/images/brands/kingston.png", "Kingston", null },
                    { 8, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2131), null, 8, true, "/images/brands/samsung.png", "Samsung", null }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayOrder", "Icon", "ImageUrl", "IsActive", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2149), null, 1, "fa-tv", null, true, "Ekran Kartlari", null },
                    { 2, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2153), null, 2, "fa-microchip", null, true, "Islemciler", null },
                    { 3, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2154), null, 3, "fa-server", null, true, "Anakartlar", null },
                    { 4, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2155), null, 4, "fa-memory", null, true, "RAM", null },
                    { 5, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2157), null, 5, "fa-hdd", null, true, "SSD & HDD", null },
                    { 6, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2158), null, 6, "fa-bolt", null, true, "Guc Kaynaklari", null },
                    { 7, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2159), null, 7, "fa-desktop", null, true, "Kasalar", null },
                    { 8, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2160), null, 8, "fa-fan", null, true, "Sogutma", null }
                });

            migrationBuilder.UpdateData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Email", "Phone", "UpdatedAt", "WorkingHours" },
                values: new object[] { "Teknoloji Caddesi No:42, Sisli, Istanbul", "info@techparts.com.tr", "+90 212 555 44 33", new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2107), "Pazartesi - Cumartesi: 09:00 - 19:00" });

            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "MetaDescription", "SiteName", "UpdatedAt" },
                values: new object[] { "(c) 2024 TechParts. Tum haklari saklidir.", "En kaliteli bilgisayar bilesenleri, ekran kartlari, islemciler, RAM ve daha fazlasi", "TechParts - Bilgisayar Bilesenleri", new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2040) });

            migrationBuilder.UpdateData(
                table: "SiteSettingsTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "MetaDescription", "SiteName" },
                values: new object[] { "(c) 2024 TechParts. Tum haklari saklidir.", "En kaliteli bilgisayar bilesenleri, ekran kartlari, islemciler, RAM ve daha fazlasi", "TechParts - Bilgisayar Bilesenleri" });

            migrationBuilder.UpdateData(
                table: "SiteSettingsTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FooterText", "MetaDescription", "SiteName" },
                values: new object[] { "(c) 2024 TechParts. All rights reserved.", "Highest quality computer components, graphics cards, processors, RAM and more", "TechParts - Computer Components" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Incele", "Yeni nesil oyun deneyimi", "RTX 40 Serisi" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Kesfet", "Gucun yeni tanimi", "AMD Ryzen 7000" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Explore", "Next-gen gaming experience", "RTX 40 Series" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Discover", "The new definition of power", "AMD Ryzen 7000" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ButtonText", "ButtonUrl", "CreatedAt", "Description", "ImageUrl", "Title" },
                values: new object[] { "Incele", "/Products?category=1", new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2295), "Yeni nesil oyun deneyimi", "/images/slider/rtx40-banner.jpg", "RTX 40 Serisi" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ButtonText", "ButtonUrl", "CreatedAt", "Description", "ImageUrl", "Title" },
                values: new object[] { "Kesfet", "/Products?category=2", new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2298), "Gucun yeni tanimi", "/images/slider/ryzen7000-banner.jpg", "AMD Ryzen 7000" });

            migrationBuilder.InsertData(
                table: "CategoryTranslations",
                columns: new[] { "Id", "CategoryId", "Description", "LanguageId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "NVIDIA ve AMD ekran kartlari", 1, "Ekran Kartlari" },
                    { 2, 2, "Intel ve AMD islemciler", 1, "Islemciler" },
                    { 3, 3, "Gaming ve profesyonel anakartlar", 1, "Anakartlar" },
                    { 4, 4, "DDR4 ve DDR5 bellek modulleri", 1, "RAM" },
                    { 5, 5, "NVMe SSD ve SATA diskler", 1, "SSD & HDD" },
                    { 6, 6, "Moduler ve standart PSU'lar", 1, "Guc Kaynaklari" },
                    { 7, 7, "ATX, mATX ve ITX kasalar", 1, "Kasalar" },
                    { 8, 8, "Hava ve sivi sogutma cozumleri", 1, "Sogutma" },
                    { 9, 1, "NVIDIA and AMD graphics cards", 2, "Graphics Cards" },
                    { 10, 2, "Intel and AMD processors", 2, "Processors" },
                    { 11, 3, "Gaming and professional motherboards", 2, "Motherboards" },
                    { 12, 4, "DDR4 and DDR5 memory modules", 2, "RAM" },
                    { 13, 5, "NVMe SSD and SATA drives", 2, "SSD & HDD" },
                    { 14, 6, "Modular and standard PSUs", 2, "Power Supplies" },
                    { 15, 7, "ATX, mATX and ITX cases", 2, "Cases" },
                    { 16, 8, "Air and liquid cooling solutions", 2, "Cooling" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "AllowOutOfStockOrders", "BrandId", "CategoryId", "Cost", "CreatedAt", "FullDescription", "IsActive", "IsBestSeller", "IsFeatured", "IsNewArrival", "MainImageUrl", "MetaDescription", "MetaTitle", "MinStockQuantity", "Name", "OldPrice", "Price", "SKU", "ShortDescription", "Slug", "SoldCount", "StockQuantity", "TrackInventory", "UpdatedAt", "ViewCount" },
                values: new object[,]
                {
                    { 1, false, 1, 1, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2207), null, true, false, true, false, "/images/products/rtx4090.jpg", null, null, 5, "NVIDIA GeForce RTX 4090", 94999.99m, 89999.99m, "GPU-RTX4090", "24GB GDDR6X, 16384 CUDA Core", "nvidia-geforce-rtx-4090", 0, 15, true, null, 0 },
                    { 2, false, 2, 2, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2239), null, true, false, true, false, "/images/products/ryzen9.jpg", null, null, 5, "AMD Ryzen 9 7950X", null, 24999.99m, "CPU-7950X", "16 Core, 32 Thread, 5.7GHz", "amd-ryzen-9-7950x", 0, 25, true, null, 0 },
                    { 3, false, 3, 2, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2242), null, true, false, false, true, "/images/products/i9-14900k.jpg", null, null, 5, "Intel Core i9-14900K", null, 27999.99m, "CPU-14900K", "24 Core, 32 Thread, 6.0GHz", "intel-core-i9-14900k", 0, 20, true, null, 0 },
                    { 4, false, 4, 3, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2244), null, true, false, true, false, "/images/products/rog-z790.jpg", null, null, 5, "ASUS ROG Strix Z790-E", 22999.99m, 19999.99m, "MB-Z790E", "Intel Z790, DDR5, WiFi 6E", "asus-rog-strix-z790-e", 0, 30, true, null, 0 },
                    { 5, false, 6, 4, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2246), null, true, true, false, false, "/images/products/corsair-ddr5.jpg", null, null, 5, "Corsair Vengeance DDR5 32GB", null, 7499.99m, "RAM-DDR5-32", "32GB (2x16GB) DDR5-6000MHz CL36", "corsair-vengeance-ddr5-32gb", 0, 50, true, null, 0 },
                    { 6, false, 8, 5, null, new DateTime(2026, 2, 7, 10, 43, 58, 335, DateTimeKind.Utc).AddTicks(2248), null, true, true, false, false, "/images/products/samsung-990pro.jpg", null, null, 5, "Samsung 990 Pro 2TB", null, 8999.99m, "SSD-990PRO-2T", "NVMe M.2, 7450MB/s Okuma", "samsung-990-pro-2tb", 0, 40, true, null, 0 }
                });

            migrationBuilder.InsertData(
                table: "ProductTranslations",
                columns: new[] { "Id", "FullDescription", "LanguageId", "MetaDescription", "MetaTitle", "Name", "ProductId", "ShortDescription" },
                values: new object[,]
                {
                    { 1, "NVIDIA GeForce RTX 4090, en zorlu oyunlari ve profesyonel uygulamalari kolayca calistirin.", 1, null, null, "NVIDIA GeForce RTX 4090", 1, "24GB GDDR6X, 16384 CUDA Core - En guclu ekran karti" },
                    { 2, "AMD Ryzen 9 7950X ile multitasking ve oyun performansinizi zirveye tasiyin.", 1, null, null, "AMD Ryzen 9 7950X", 2, "16 Core, 32 Thread, 5.7GHz - Ustun performans" },
                    { 3, "Intel'in en guclu masaustu islemcisi.", 1, null, null, "Intel Core i9-14900K", 3, "24 Core, 32 Thread, 6.0GHz - Yeni nesil guc" },
                    { 4, "Oyuncular icin tasarlanan premium anakart.", 1, null, null, "ASUS ROG Strix Z790-E Gaming", 4, "Intel Z790, DDR5, WiFi 6E - Premium anakart" },
                    { 5, "Yuksek performansli DDR5 RAM kiti.", 1, null, null, "Corsair Vengeance DDR5 32GB", 5, "32GB (2x16GB) DDR5-6000MHz - Yuksek hiz" },
                    { 6, "Samsung'un en hizli tuketici SSD'si.", 1, null, null, "Samsung 990 Pro 2TB", 6, "NVMe M.2, 7450MB/s - Ultra hizli depolama" },
                    { 7, "Run the most demanding games and professional applications with ease.", 2, null, null, "NVIDIA GeForce RTX 4090", 1, "24GB GDDR6X, 16384 CUDA Cores - Most powerful GPU" },
                    { 8, "Take your multitasking and gaming performance to the peak.", 2, null, null, "AMD Ryzen 9 7950X", 2, "16 Core, 32 Thread, 5.7GHz - Superior performance" },
                    { 9, "Intel's most powerful desktop processor.", 2, null, null, "Intel Core i9-14900K", 3, "24 Core, 32 Thread, 6.0GHz - Next-gen power" },
                    { 10, "Premium motherboard designed for gamers.", 2, null, null, "ASUS ROG Strix Z790-E Gaming", 4, "Intel Z790, DDR5, WiFi 6E - Premium motherboard" },
                    { 11, "High performance DDR5 RAM kit.", 2, null, null, "Corsair Vengeance DDR5 32GB", 5, "32GB (2x16GB) DDR5-6000MHz - High speed" },
                    { 12, "Samsung's fastest consumer SSD.", 2, null, null, "Samsung 990 Pro 2TB", 6, "NVMe M.2, 7450MB/s - Ultra fast storage" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_CartId",
                table: "CartItems",
                column: "CartId");

            migrationBuilder.CreateIndex(
                name: "IX_CartItems_ProductId",
                table: "CartItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Carts_UserId",
                table: "Carts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_ParentCategoryId",
                table: "Categories",
                column: "ParentCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTranslations_CategoryId_LanguageId",
                table: "CategoryTranslations",
                columns: new[] { "CategoryId", "LanguageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTranslations_LanguageId",
                table: "CategoryTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_ProductId",
                table: "OrderItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderNumber",
                table: "Orders",
                column: "OrderNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductId",
                table: "ProductImages",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_BrandId",
                table: "Products",
                column: "BrandId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true,
                filter: "[Slug] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSpecifications_ProductId",
                table: "ProductSpecifications",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTranslations_LanguageId",
                table: "ProductTranslations",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTranslations_ProductId_LanguageId",
                table: "ProductTranslations",
                columns: new[] { "ProductId", "LanguageId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CartItems");

            migrationBuilder.DropTable(
                name: "CategoryTranslations");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "ProductImages");

            migrationBuilder.DropTable(
                name: "ProductSpecifications");

            migrationBuilder.DropTable(
                name: "ProductTranslations");

            migrationBuilder.DropTable(
                name: "Carts");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Brands");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.UpdateData(
                table: "AboutUs",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "UpdatedAt", "Vision" },
                values: new object[] { "Biz, kaliteli hizmet anlayisiyla musterilerimize en iyi cozumleri sunmayi hedefleyen bir ekibiz.", "Musteri memnuniyetini en ust duzeyde tutarak kaliteli hizmet sunmak.", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3442), "Sektorumuzde lider konuma gelmek ve surekli gelismek." });

            migrationBuilder.UpdateData(
                table: "AboutUsTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "Mission", "Vision" },
                values: new object[] { "Biz, kaliteli hizmet anlayisiyla musterilerimize en iyi cozumleri sunmayi hedefleyen bir ekibiz.", "Musteri memnuniyetini en ust duzeyde tutarak kaliteli hizmet sunmak.", "Sektorumuzde lider konuma gelmek ve surekli gelismek." });

            migrationBuilder.UpdateData(
                table: "AboutUsTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "Mission", "Vision" },
                values: new object[] { "We are a team that aims to provide the best solutions to our customers with a quality service approach.", "To provide quality service by keeping customer satisfaction at the highest level.", "To become a leader in our sector and continuously improve." });

            migrationBuilder.UpdateData(
                table: "Contacts",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "Email", "Phone", "UpdatedAt", "WorkingHours" },
                values: new object[] { "Istanbul, Turkiye", "info@kurumsalwebsite.com", "+90 212 123 45 67", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3472), "Pazartesi - Cuma: 09:00 - 18:00" });

            migrationBuilder.InsertData(
                table: "Languages",
                columns: new[] { "Id", "Code", "DisplayOrder", "FlagIcon", "IsActive", "IsDefault", "Name", "NativeName" },
                values: new object[] { 3, "de", 3, "flag-de", false, false, "German", "Deutsch" });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "CreatedAt", "Description", "DisplayOrder", "Icon", "ImageUrl", "IsActive", "Title", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3489), "Modern ve kullanici dostu web siteleri tasarliyoruz.", 1, "fa-globe", null, true, "Web Tasarim", null },
                    { 2, new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3492), "iOS ve Android icin mobil uygulamalar gelistiriyoruz.", 2, "fa-mobile", null, true, "Mobil Uygulama", null },
                    { 3, new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3493), "Web sitenizin arama motorlarinda ust siralarda yer almasini sagliyoruz.", 3, "fa-search", null, true, "SEO Hizmetleri", null }
                });

            migrationBuilder.UpdateData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "MetaDescription", "SiteName", "UpdatedAt" },
                values: new object[] { "(c) 2024 Kurumsal Website. Tum haklari saklidir.", "Profesyonel kurumsal web sitesi", "Kurumsal Website", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3408) });

            migrationBuilder.UpdateData(
                table: "SiteSettingsTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "FooterText", "MetaDescription", "SiteName" },
                values: new object[] { "(c) 2024 Kurumsal Website. Tum haklari saklidir.", "Profesyonel kurumsal web sitesi", "Kurumsal Website" });

            migrationBuilder.UpdateData(
                table: "SiteSettingsTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FooterText", "MetaDescription", "SiteName" },
                values: new object[] { "(c) 2024 Corporate Website. All rights reserved.", "Professional corporate website", "Corporate Website" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Daha Fazla", "Isinizi bir ust seviyeye tasiyoruz", "Profesyonel Cozumler" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Hizmetlerimiz", "Musteri memnuniyeti odakli calisiyoruz", "Kaliteli Hizmet" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Learn More", "We take your business to the next level", "Professional Solutions" });

            migrationBuilder.UpdateData(
                table: "SliderTranslations",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ButtonText", "Description", "Title" },
                values: new object[] { "Our Services", "We work with a focus on customer satisfaction", "Quality Service" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ButtonText", "ButtonUrl", "CreatedAt", "Description", "ImageUrl", "Title" },
                values: new object[] { "Daha Fazla", "/Home/About", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3526), "Isinizi bir ust seviyeye tasiyoruz", "/images/slider/slide1.jpg", "Profesyonel Cozumler" });

            migrationBuilder.UpdateData(
                table: "Sliders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ButtonText", "ButtonUrl", "CreatedAt", "Description", "ImageUrl", "Title" },
                values: new object[] { "Hizmetlerimiz", "/Home/Services", new DateTime(2026, 2, 7, 10, 20, 49, 473, DateTimeKind.Utc).AddTicks(3530), "Musteri memnuniyeti odakli calisiyoruz", "/images/slider/slide2.jpg", "Kaliteli Hizmet" });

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
        }
    }
}
