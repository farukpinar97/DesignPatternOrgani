using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DesignPatternOrgani.DataAccess.Context;
using DesignPatternOrgani.Entities.Concrete;
using DesignPatternOrgani.Entities.Enums;

namespace DesignPatternOrgani.DataAccess.Seed;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var context = sp.GetRequiredService<AppDbContext>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();
        var roleManager = sp.GetRequiredService<RoleManager<AppRole>>();

        await context.Database.MigrateAsync();

        await SeedRolesAndAdminAsync(roleManager, userManager);
        await SeedCategoriesAsync(context);
        await SeedProductsAsync(context);
        await SeedCouponsAsync(context);
    }

    private static async Task SeedRolesAndAdminAsync(
        RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
    {
        string[] roles = { "Admin", "Customer" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new AppRole { Name = role, Description = $"{role} rolü" });
        }

        const string adminEmail = "admin@organic.com";
        if (await userManager.FindByEmailAsync(adminEmail) is null)
        {
            var admin = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Site Yöneticisi",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    private static async Task SeedCategoriesAsync(AppDbContext context)
    {
        if (await context.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "Sebze", Slug = "sebze", ImageUrl = "cat10.png", BadgeCssClass = "badge_meats", DisplayOrder = 1 },
            new() { Name = "Yeşillikler", Slug = "yesillikler", ImageUrl = "cat1.png", BadgeCssClass = "badge_meats", DisplayOrder = 2 },
            new() { Name = "Lahanagiller", Slug = "lahanagiller", ImageUrl = "cat7.png", BadgeCssClass = "badge_meats", DisplayOrder = 3 },
            new() { Name = "Kök Sebzeler", Slug = "kok-sebzeler", ImageUrl = "cat11.png", BadgeCssClass = "badge_meats", DisplayOrder = 4 },
            new() { Name = "Meyve", Slug = "meyve", ImageUrl = "cat9.png", BadgeCssClass = "badge_meats", DisplayOrder = 5 },
            new() { Name = "Tropik Meyveler", Slug = "tropik-meyveler", ImageUrl = "cat6.png", BadgeCssClass = "badge_meats", DisplayOrder = 6 },
            new() { Name = "Organik Sepetler", Slug = "organik-sepetler", ImageUrl = "cat2.png", BadgeCssClass = "badge_meats", DisplayOrder = 7 },
            new() { Name = "Reçel ve Turşu", Slug = "recel-tursu", ImageUrl = "cat5.png", BadgeCssClass = "badge_meats", DisplayOrder = 8 }
        };

        await context.Categories.AddRangeAsync(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedProductsAsync(AppDbContext context)
    {
        if (await context.Products.AnyAsync()) return;

        var cats = await context.Categories.ToDictionaryAsync(c => c.Slug, c => c.Id);

        var data = new (string Name, string Slug, string Cat, decimal Price, decimal? Sale, int Stock,
                        string Img, string? Hover, bool Featured, string Short)[]
        {
            ("Domates", "domates", "sebze", 32m, 26m, 60, "product10.png", "product48.png", true,
             "Tarla domatesi, sabah toplanır, aynı gün yola çıkar."),
            ("Salkım Domates", "salkim-domates", "sebze", 45m, null, 40, "product24.png", "product49.png", false,
             "Dalında olgunlaşmış salkım domates, kokusu yerinde."),
            ("Yeşil Dolmalık Biber", "yesil-dolmalik-biber", "sebze", 38m, 30m, 55, "product5.png", "product40.png", true,
             "Kalın etli, dolma ve közleme için ideal."),
            ("Sivri Yeşil Biber", "sivri-yesil-biber", "sebze", 29m, null, 70, "product11.png", null, false,
             "Hafif acılı sivri biber, kahvaltı ve ızgara için."),
            ("Karnabahar", "karnabahar", "sebze", 42m, 35m, 25, "product7.png", null, false,
             "Sıkı taçlı beyaz karnabahar, tek parça."),
            ("Tatlı Mısır", "tatli-misir", "sebze", 26m, null, 80, "product6.png", null, false,
             "Süt olum döneminde toplanmış tatlı mısır koçanı."),
            ("Brokoli", "brokoli", "yesillikler", 48m, 39m, 35, "product30.png", "product36.png", true,
             "Koyu yeşil, sıkı taçlı brokoli. Buharda 5 dakika yeter."),
            ("Taze Fesleğen", "taze-feslegen", "yesillikler", 22m, null, 90, "product13.png", "product14.png", false,
             "Kesik dal fesleğen, aroması güçlü."),
            ("Beyaz Lahana", "beyaz-lahana", "lahanagiller", 24m, 19m, 50, "product23.png", null, false,
             "Sıkı yapraklı beyaz lahana, salata ve sarma için."),
            ("Kırmızı Lahana", "kirmizi-lahana", "lahanagiller", 28m, null, 45, "product3.png", null, true,
             "Rengini pişirince de koruyan mor lahana."),
            ("Havuç Demeti", "havuc-demeti", "kok-sebzeler", 27m, 21m, 65, "product28.png", null, true,
             "Yapraklarıyla birlikte toplanmış taze havuç demeti."),
            ("Kırmızı Pancar", "kirmizi-pancar", "kok-sebzeler", 34m, null, 40, "product39.png", "product9.png", false,
             "Yaprakları da değerlendirilebilen taze pancar."),
            ("Patates", "patates", "kok-sebzeler", 23m, 18m, 120, "product4.png", null, false,
             "Orta boy, haşlama ve fırın için uygun patates."),
            ("Kültür Mantarı", "kultur-mantari", "kok-sebzeler", 56m, 45m, 30, "product8.png", null, true,
             "Beyaz şapkalı kültür mantarı, günlük toplama."),
            ("Kırmızı Elma", "kirmizi-elma", "meyve", 36m, 29m, 85, "product35.png", "product56.png", true,
             "Sulu ve gevrek kırmızı elma, çeşnisi dengeli."),
            ("Kiraz", "kiraz", "meyve", 95m, 79m, 18, "product22.png", "product52.png", true,
             "Napolyon kiraz, sapıyla toplanmış."),
            ("Muz", "muz", "meyve", 58m, null, 60, "product33.png", "product55.png", false,
             "Olgunlaşmaya bırakılmış, lekesiz muz."),
            ("Portakal", "portakal", "meyve", 41m, 33m, 75, "product26.png", "product54.png", false,
             "Sıkmalık ve yemeklik portakal, kabuğu ince."),
            ("Misket Limonu", "misket-limonu", "meyve", 62m, null, 35, "product46.png", null, false,
             "Aromatik misket limonu, kokteyl ve salata için."),
            ("Avokado", "avokado", "tropik-meyveler", 79m, 64m, 28, "product2.png", null, true,
             "Yumuşamaya hazır hass avokado, kremamsı dokulu."),
            ("Hindistan Cevizi", "hindistan-cevizi", "tropik-meyveler", 88m, null, 20, "product27.png", null, false,
             "Bütün hindistan cevizi ve suyu birlikte."),
            ("Mevsim Sebze Sepeti", "mevsim-sebze-sepeti", "organik-sepetler", 320m, 269m, 15, "product19.png", "product37.png", true,
             "Haftalık mevsim sebzelerinden oluşan hazır sepet."),
            ("Karışık Sebze Kasası", "karisik-sebze-kasasi", "organik-sepetler", 480m, 399m, 10, "product25.png", "product42.png", true,
             "Kalabalık haneler için büyük boy sebze kasası."),
            ("Haftalık Sebze Filesi", "haftalik-sebze-filesi", "organik-sepetler", 215m, null, 22, "product41.png", null, false,
             "Tek kişilik haftalık sebze filesi, israfsız porsiyon."),
            ("Mevsim Meyve Sepeti", "mevsim-meyve-sepeti", "organik-sepetler", 365m, 299m, 12, "product38.png", null, true,
             "Mevsimin en olgun meyvelerinden karma sepet."),
            ("Kök Sebze Sepeti", "kok-sebze-sepeti", "organik-sepetler", 240m, null, 18, "product29.png", "product45.png", false,
             "Patates, soğan ve kök sebzelerden kış sepeti."),
            ("Çilek Reçeli", "cilek-receli", "recel-tursu", 110m, 89m, 32, "product12.png", null, true,
             "Katkısız ev usulü çilek reçeli, 380 g cam kavanoz."),
            ("Acı Biber Turşusu", "aci-biber-tursusu", "recel-tursu", 74m, null, 44, "product32.png", null, false,
             "Sirkeli acı biber turşusu, çıtırlığını korur.")
        };

        var products = data.Select(p => new Product
        {
            Name = p.Name,
            Slug = p.Slug,
            ShortDescription = p.Short,
            Description = $"{p.Short} {p.Name} sözleşmeli üreticilerimizden temin edilir; katkı maddesi ve " +
                          "koruyucu içermez. Soğuk zincir kırılmadan adresinize teslim edilir, " +
                          "serin ve kuru yerde saklayınız.",
            Price = p.Price,
            DiscountPrice = p.Sale,
            Stock = p.Stock,
            MaxOrderQuantity = 10,
            ImageUrl = p.Img,
            HoverImageUrl = p.Hover,
            IsFeatured = p.Featured,
            CategoryId = cats[p.Cat]
        }).ToList();

        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();

        await SeedReviewsAsync(context, products);
    }

    private static async Task SeedReviewsAsync(AppDbContext context, List<Product> products)
    {
        var rnd = new Random(42);
        var authors = new[] { "Ahmet Yılmaz", "Elif Demir", "Mert Kaya", "Zeynep Şahin", "Can Aydın" };
        var comments = new[]
        {
            "Ürün çok taze geldi, tekrar alacağım.",
            "Fiyat performans olarak gayet iyi.",
            "Paketleme özenliydi, teşekkürler.",
            "Beklediğimden daha kaliteli çıktı.",
            "Kargo hızlıydı, ürün açıklamayla birebir."
        };

        var reviews = new List<Review>();
        foreach (var p in products)
        {
            var count = rnd.Next(2, 5);
            for (int i = 0; i < count; i++)
            {
                reviews.Add(new Review
                {
                    ProductId = p.Id,
                    AuthorName = authors[rnd.Next(authors.Length)],
                    Rating = rnd.Next(3, 6),
                    Comment = comments[rnd.Next(comments.Length)],
                    IsApproved = true
                });
            }
        }

        await context.Reviews.AddRangeAsync(reviews);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCouponsAsync(AppDbContext context)
    {
        if (await context.Coupons.AnyAsync()) return;

        await context.Coupons.AddRangeAsync(
            new Coupon { Code = "ORGANIC10", DiscountType = DiscountType.Percentage,  Value = 10m, MinimumCartAmount = 200m, ExpiryDate = DateTime.Now.AddMonths(6) },
            new Coupon { Code = "WELCOME50", DiscountType = DiscountType.FixedAmount, Value = 50m, MinimumCartAmount = 300m, ExpiryDate = DateTime.Now.AddMonths(3) },
            new Coupon { Code = "SUMMER25",  DiscountType = DiscountType.Percentage,  Value = 25m, MinimumCartAmount = 500m, ExpiryDate = DateTime.Now.AddMonths(1) }
        );

        await context.SaveChangesAsync();
    }
}
