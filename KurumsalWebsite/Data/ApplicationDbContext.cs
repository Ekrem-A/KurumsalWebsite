using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KurumsalWebsite.Models;

namespace KurumsalWebsite.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Core
        public DbSet<Language> Languages { get; set; }
        public DbSet<SiteSettings> SiteSettings { get; set; }
        public DbSet<SiteSettingsTranslation> SiteSettingsTranslations { get; set; }

        // Content
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceTranslation> ServiceTranslations { get; set; }
        public DbSet<AboutUs> AboutUs { get; set; }
        public DbSet<AboutUsTranslation> AboutUsTranslations { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<SliderTranslation> SliderTranslations { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<TeamMemberTranslation> TeamMemberTranslations { get; set; }

        // E-Commerce
        public DbSet<Category> Categories { get; set; }
        public DbSet<CategoryTranslation> CategoryTranslations { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductTranslation> ProductTranslations { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductSpecification> ProductSpecifications { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Unique constraint for language code
            builder.Entity<Language>()
                .HasIndex(l => l.Code)
                .IsUnique();

            // Translation unique constraints
            builder.Entity<ServiceTranslation>()
                .HasIndex(t => new { t.ServiceId, t.LanguageId })
                .IsUnique();

            builder.Entity<AboutUsTranslation>()
                .HasIndex(t => new { t.AboutUsId, t.LanguageId })
                .IsUnique();

            builder.Entity<SliderTranslation>()
                .HasIndex(t => new { t.SliderId, t.LanguageId })
                .IsUnique();

            builder.Entity<TeamMemberTranslation>()
                .HasIndex(t => new { t.TeamMemberId, t.LanguageId })
                .IsUnique();

            builder.Entity<SiteSettingsTranslation>()
                .HasIndex(t => new { t.SiteSettingsId, t.LanguageId })
                .IsUnique();

            builder.Entity<CategoryTranslation>()
                .HasIndex(t => new { t.CategoryId, t.LanguageId })
                .IsUnique();

            builder.Entity<ProductTranslation>()
                .HasIndex(t => new { t.ProductId, t.LanguageId })
                .IsUnique();

            // Product slug unique
            builder.Entity<Product>()
                .HasIndex(p => p.Slug)
                .IsUnique();

            // Order number unique
            builder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // Category self-referencing relationship
            builder.Entity<Category>()
                .HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed languages
            builder.Entity<Language>().HasData(
                new Language { Id = 1, Code = "tr", Name = "Turkish", NativeName = "Turkce", FlagIcon = "flag-tr", IsDefault = true, IsActive = true, DisplayOrder = 1 },
                new Language { Id = 2, Code = "en", Name = "English", NativeName = "English", FlagIcon = "flag-en", IsDefault = false, IsActive = true, DisplayOrder = 2 }
            );

            // Seed site settings
            builder.Entity<SiteSettings>().HasData(new SiteSettings
            {
                Id = 1,
                SiteName = "TechParts - Bilgisayar Bilesenleri",
                MetaDescription = "En kaliteli bilgisayar bilesenleri, ekran kartlari, islemciler, RAM ve daha fazlasi",
                FooterText = "(c) 2024 TechParts. Tum haklari saklidir."
            });

            builder.Entity<SiteSettingsTranslation>().HasData(
                new SiteSettingsTranslation { Id = 1, SiteSettingsId = 1, LanguageId = 1, SiteName = "TechParts - Bilgisayar Bilesenleri", MetaDescription = "En kaliteli bilgisayar bilesenleri, ekran kartlari, islemciler, RAM ve daha fazlasi", FooterText = "(c) 2024 TechParts. Tum haklari saklidir." },
                new SiteSettingsTranslation { Id = 2, SiteSettingsId = 1, LanguageId = 2, SiteName = "TechParts - Computer Components", MetaDescription = "Highest quality computer components, graphics cards, processors, RAM and more", FooterText = "(c) 2024 TechParts. All rights reserved." }
            );

            // Seed about us
            builder.Entity<AboutUs>().HasData(new AboutUs
            {
                Id = 1,
                Title = "Hakkimizda",
                Content = "TechParts olarak 2010 yilindan beri bilgisayar bilesenleri sektorunde hizmet vermekteyiz. Turkiye'nin onde gelen markalariyla calisarak musterilerimize en kaliteli urunleri sunuyoruz.",
                Mission = "Teknoloji tutkunlarina en kaliteli bilgisayar bilesenlerini uygun fiyatlarla ulastirmak.",
                Vision = "Turkiye'nin en guvenilir bilgisayar bilesenleri tedarikçisi olmak."
            });

            builder.Entity<AboutUsTranslation>().HasData(
                new AboutUsTranslation { Id = 1, AboutUsId = 1, LanguageId = 1, Title = "Hakkimizda", Content = "TechParts olarak 2010 yilindan beri bilgisayar bilesenleri sektorunde hizmet vermekteyiz.", Mission = "Teknoloji tutkunlarina en kaliteli bilgisayar bilesenlerini uygun fiyatlarla ulastirmak.", Vision = "Turkiye'nin en guvenilir bilgisayar bilesenleri tedarikçisi olmak." },
                new AboutUsTranslation { Id = 2, AboutUsId = 1, LanguageId = 2, Title = "About Us", Content = "As TechParts, we have been serving in the computer components sector since 2010.", Mission = "To deliver the highest quality computer components to technology enthusiasts at affordable prices.", Vision = "To become Turkey's most trusted computer components supplier." }
            );

            // Seed contact
            builder.Entity<Contact>().HasData(new Contact
            {
                Id = 1,
                Address = "Teknoloji Caddesi No:42, Sisli, Istanbul",
                Phone = "+90 212 555 44 33",
                Email = "info@techparts.com.tr",
                WorkingHours = "Pazartesi - Cumartesi: 09:00 - 19:00"
            });

            // Seed brands
            builder.Entity<Brand>().HasData(
                new Brand { Id = 1, Name = "NVIDIA", LogoUrl = "/images/brands/nvidia.png", DisplayOrder = 1 },
                new Brand { Id = 2, Name = "AMD", LogoUrl = "/images/brands/amd.png", DisplayOrder = 2 },
                new Brand { Id = 3, Name = "Intel", LogoUrl = "/images/brands/intel.png", DisplayOrder = 3 },
                new Brand { Id = 4, Name = "ASUS", LogoUrl = "/images/brands/asus.png", DisplayOrder = 4 },
                new Brand { Id = 5, Name = "MSI", LogoUrl = "/images/brands/msi.png", DisplayOrder = 5 },
                new Brand { Id = 6, Name = "Corsair", LogoUrl = "/images/brands/corsair.png", DisplayOrder = 6 },
                new Brand { Id = 7, Name = "Kingston", LogoUrl = "/images/brands/kingston.png", DisplayOrder = 7 },
                new Brand { Id = 8, Name = "Samsung", LogoUrl = "/images/brands/samsung.png", DisplayOrder = 8 }
            );

            // Seed categories
            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Ekran Kartlari", Icon = "fa-tv", DisplayOrder = 1 },
                new Category { Id = 2, Name = "Islemciler", Icon = "fa-microchip", DisplayOrder = 2 },
                new Category { Id = 3, Name = "Anakartlar", Icon = "fa-server", DisplayOrder = 3 },
                new Category { Id = 4, Name = "RAM", Icon = "fa-memory", DisplayOrder = 4 },
                new Category { Id = 5, Name = "SSD & HDD", Icon = "fa-hdd", DisplayOrder = 5 },
                new Category { Id = 6, Name = "Guc Kaynaklari", Icon = "fa-bolt", DisplayOrder = 6 },
                new Category { Id = 7, Name = "Kasalar", Icon = "fa-desktop", DisplayOrder = 7 },
                new Category { Id = 8, Name = "Sogutma", Icon = "fa-fan", DisplayOrder = 8 }
            );

            builder.Entity<CategoryTranslation>().HasData(
                // Turkish
                new CategoryTranslation { Id = 1, CategoryId = 1, LanguageId = 1, Name = "Ekran Kartlari", Description = "NVIDIA ve AMD ekran kartlari" },
                new CategoryTranslation { Id = 2, CategoryId = 2, LanguageId = 1, Name = "Islemciler", Description = "Intel ve AMD islemciler" },
                new CategoryTranslation { Id = 3, CategoryId = 3, LanguageId = 1, Name = "Anakartlar", Description = "Gaming ve profesyonel anakartlar" },
                new CategoryTranslation { Id = 4, CategoryId = 4, LanguageId = 1, Name = "RAM", Description = "DDR4 ve DDR5 bellek modulleri" },
                new CategoryTranslation { Id = 5, CategoryId = 5, LanguageId = 1, Name = "SSD & HDD", Description = "NVMe SSD ve SATA diskler" },
                new CategoryTranslation { Id = 6, CategoryId = 6, LanguageId = 1, Name = "Guc Kaynaklari", Description = "Moduler ve standart PSU'lar" },
                new CategoryTranslation { Id = 7, CategoryId = 7, LanguageId = 1, Name = "Kasalar", Description = "ATX, mATX ve ITX kasalar" },
                new CategoryTranslation { Id = 8, CategoryId = 8, LanguageId = 1, Name = "Sogutma", Description = "Hava ve sivi sogutma cozumleri" },
                // English
                new CategoryTranslation { Id = 9, CategoryId = 1, LanguageId = 2, Name = "Graphics Cards", Description = "NVIDIA and AMD graphics cards" },
                new CategoryTranslation { Id = 10, CategoryId = 2, LanguageId = 2, Name = "Processors", Description = "Intel and AMD processors" },
                new CategoryTranslation { Id = 11, CategoryId = 3, LanguageId = 2, Name = "Motherboards", Description = "Gaming and professional motherboards" },
                new CategoryTranslation { Id = 12, CategoryId = 4, LanguageId = 2, Name = "RAM", Description = "DDR4 and DDR5 memory modules" },
                new CategoryTranslation { Id = 13, CategoryId = 5, LanguageId = 2, Name = "SSD & HDD", Description = "NVMe SSD and SATA drives" },
                new CategoryTranslation { Id = 14, CategoryId = 6, LanguageId = 2, Name = "Power Supplies", Description = "Modular and standard PSUs" },
                new CategoryTranslation { Id = 15, CategoryId = 7, LanguageId = 2, Name = "Cases", Description = "ATX, mATX and ITX cases" },
                new CategoryTranslation { Id = 16, CategoryId = 8, LanguageId = 2, Name = "Cooling", Description = "Air and liquid cooling solutions" }
            );

            // Seed sample products
            builder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "NVIDIA GeForce RTX 4090", SKU = "GPU-RTX4090", ShortDescription = "24GB GDDR6X, 16384 CUDA Core", Price = 89999.99m, OldPrice = 94999.99m, CategoryId = 1, BrandId = 1, MainImageUrl = "/images/products/rtx4090.jpg", Slug = "nvidia-geforce-rtx-4090", StockQuantity = 15, IsFeatured = true },
                new Product { Id = 2, Name = "AMD Ryzen 9 7950X", SKU = "CPU-7950X", ShortDescription = "16 Core, 32 Thread, 5.7GHz", Price = 24999.99m, CategoryId = 2, BrandId = 2, MainImageUrl = "/images/products/ryzen9.jpg", Slug = "amd-ryzen-9-7950x", StockQuantity = 25, IsFeatured = true },
                new Product { Id = 3, Name = "Intel Core i9-14900K", SKU = "CPU-14900K", ShortDescription = "24 Core, 32 Thread, 6.0GHz", Price = 27999.99m, CategoryId = 2, BrandId = 3, MainImageUrl = "/images/products/i9-14900k.jpg", Slug = "intel-core-i9-14900k", StockQuantity = 20, IsNewArrival = true },
                new Product { Id = 4, Name = "ASUS ROG Strix Z790-E", SKU = "MB-Z790E", ShortDescription = "Intel Z790, DDR5, WiFi 6E", Price = 19999.99m, OldPrice = 22999.99m, CategoryId = 3, BrandId = 4, MainImageUrl = "/images/products/rog-z790.jpg", Slug = "asus-rog-strix-z790-e", StockQuantity = 30, IsFeatured = true },
                new Product { Id = 5, Name = "Corsair Vengeance DDR5 32GB", SKU = "RAM-DDR5-32", ShortDescription = "32GB (2x16GB) DDR5-6000MHz CL36", Price = 7499.99m, CategoryId = 4, BrandId = 6, MainImageUrl = "/images/products/corsair-ddr5.jpg", Slug = "corsair-vengeance-ddr5-32gb", StockQuantity = 50, IsBestSeller = true },
                new Product { Id = 6, Name = "Samsung 990 Pro 2TB", SKU = "SSD-990PRO-2T", ShortDescription = "NVMe M.2, 7450MB/s Okuma", Price = 8999.99m, CategoryId = 5, BrandId = 8, MainImageUrl = "/images/products/samsung-990pro.jpg", Slug = "samsung-990-pro-2tb", StockQuantity = 40, IsBestSeller = true }
            );

            builder.Entity<ProductTranslation>().HasData(
                // Turkish
                new ProductTranslation { Id = 1, ProductId = 1, LanguageId = 1, Name = "NVIDIA GeForce RTX 4090", ShortDescription = "24GB GDDR6X, 16384 CUDA Core - En guclu ekran karti", FullDescription = "NVIDIA GeForce RTX 4090, en zorlu oyunlari ve profesyonel uygulamalari kolayca calistirin." },
                new ProductTranslation { Id = 2, ProductId = 2, LanguageId = 1, Name = "AMD Ryzen 9 7950X", ShortDescription = "16 Core, 32 Thread, 5.7GHz - Ustun performans", FullDescription = "AMD Ryzen 9 7950X ile multitasking ve oyun performansinizi zirveye tasiyin." },
                new ProductTranslation { Id = 3, ProductId = 3, LanguageId = 1, Name = "Intel Core i9-14900K", ShortDescription = "24 Core, 32 Thread, 6.0GHz - Yeni nesil guc", FullDescription = "Intel'in en guclu masaustu islemcisi." },
                new ProductTranslation { Id = 4, ProductId = 4, LanguageId = 1, Name = "ASUS ROG Strix Z790-E Gaming", ShortDescription = "Intel Z790, DDR5, WiFi 6E - Premium anakart", FullDescription = "Oyuncular icin tasarlanan premium anakart." },
                new ProductTranslation { Id = 5, ProductId = 5, LanguageId = 1, Name = "Corsair Vengeance DDR5 32GB", ShortDescription = "32GB (2x16GB) DDR5-6000MHz - Yuksek hiz", FullDescription = "Yuksek performansli DDR5 RAM kiti." },
                new ProductTranslation { Id = 6, ProductId = 6, LanguageId = 1, Name = "Samsung 990 Pro 2TB", ShortDescription = "NVMe M.2, 7450MB/s - Ultra hizli depolama", FullDescription = "Samsung'un en hizli tuketici SSD'si." },
                // English
                new ProductTranslation { Id = 7, ProductId = 1, LanguageId = 2, Name = "NVIDIA GeForce RTX 4090", ShortDescription = "24GB GDDR6X, 16384 CUDA Cores - Most powerful GPU", FullDescription = "Run the most demanding games and professional applications with ease." },
                new ProductTranslation { Id = 8, ProductId = 2, LanguageId = 2, Name = "AMD Ryzen 9 7950X", ShortDescription = "16 Core, 32 Thread, 5.7GHz - Superior performance", FullDescription = "Take your multitasking and gaming performance to the peak." },
                new ProductTranslation { Id = 9, ProductId = 3, LanguageId = 2, Name = "Intel Core i9-14900K", ShortDescription = "24 Core, 32 Thread, 6.0GHz - Next-gen power", FullDescription = "Intel's most powerful desktop processor." },
                new ProductTranslation { Id = 10, ProductId = 4, LanguageId = 2, Name = "ASUS ROG Strix Z790-E Gaming", ShortDescription = "Intel Z790, DDR5, WiFi 6E - Premium motherboard", FullDescription = "Premium motherboard designed for gamers." },
                new ProductTranslation { Id = 11, ProductId = 5, LanguageId = 2, Name = "Corsair Vengeance DDR5 32GB", ShortDescription = "32GB (2x16GB) DDR5-6000MHz - High speed", FullDescription = "High performance DDR5 RAM kit." },
                new ProductTranslation { Id = 12, ProductId = 6, LanguageId = 2, Name = "Samsung 990 Pro 2TB", ShortDescription = "NVMe M.2, 7450MB/s - Ultra fast storage", FullDescription = "Samsung's fastest consumer SSD." }
            );

            // Seed sliders for TechParts
            builder.Entity<Slider>().HasData(
                new Slider { Id = 1, Title = "RTX 40 Serisi", Description = "Yeni nesil oyun deneyimi", ImageUrl = "/images/slider/rtx40-banner.jpg", ButtonText = "Incele", ButtonUrl = "/Products?category=1", DisplayOrder = 1 },
                new Slider { Id = 2, Title = "AMD Ryzen 7000", Description = "Gucun yeni tanimi", ImageUrl = "/images/slider/ryzen7000-banner.jpg", ButtonText = "Kesfet", ButtonUrl = "/Products?category=2", DisplayOrder = 2 }
            );

            builder.Entity<SliderTranslation>().HasData(
                new SliderTranslation { Id = 1, SliderId = 1, LanguageId = 1, Title = "RTX 40 Serisi", Description = "Yeni nesil oyun deneyimi", ButtonText = "Incele" },
                new SliderTranslation { Id = 2, SliderId = 2, LanguageId = 1, Title = "AMD Ryzen 7000", Description = "Gucun yeni tanimi", ButtonText = "Kesfet" },
                new SliderTranslation { Id = 3, SliderId = 1, LanguageId = 2, Title = "RTX 40 Series", Description = "Next-gen gaming experience", ButtonText = "Explore" },
                new SliderTranslation { Id = 4, SliderId = 2, LanguageId = 2, Title = "AMD Ryzen 7000", Description = "The new definition of power", ButtonText = "Discover" }
            );
        }
    }
}
