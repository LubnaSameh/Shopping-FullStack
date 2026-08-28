using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shoping.DAL.Context;
using Shoping.DAL.Entities;

namespace Shoping.DAL.Seeder;

public static class DbInitializer
{
    public static async Task SeedAsync(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        // Ensure Database is created
        await context.Database.EnsureCreatedAsync();

        // 1. Seed Roles
        string[] roles = { "Admin", "Customer" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2. Seed Admin User
        var adminEmail = "admin@shoping.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "Alex Rivera (Admin)",
                EmailConfirmed = true,
                PhoneNumber = "+1 (555) 019-2834",
                Address = "100 Silicon Vista Way, Suite 400",
                City = "San Francisco",
                PostalCode = "94105",
                AvatarUrl = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=200&auto=format&fit=crop&q=80",
                CreatedAt = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 3. Seed Customer User
        var customerEmail = "user@shoping.com";
        var customerUser = await userManager.FindByEmailAsync(customerEmail);
        if (customerUser == null)
        {
            customerUser = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                FullName = "Jordan Hayes (Customer)",
                EmailConfirmed = true,
                PhoneNumber = "+1 (555) 382-9912",
                Address = "742 Evergreen Terrace",
                City = "Austin",
                PostalCode = "78701",
                AvatarUrl = "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=200&auto=format&fit=crop&q=80",
                CreatedAt = DateTime.UtcNow
            };
            var result = await userManager.CreateAsync(customerUser, "User@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(customerUser, "Customer");
            }
        }

        // 4. Seed Categories
        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new Category
                {
                    Name = "Laptops & Computing",
                    Description = "Ultra-performance laptops, workstations, and high-speed processors for creators and pros.",
                    ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-laptop",
                    IsFeatured = true
                },
                new Category
                {
                    Name = "Smartphones & Tablets",
                    Description = "Next-gen flagship smartphones featuring neural AI processing and ultra-retina displays.",
                    ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-phone",
                    IsFeatured = true
                },
                new Category
                {
                    Name = "Audio & Acoustics",
                    Description = "Studio-grade wireless headphones, noise-cancelling earbuds, and spatial audio speakers.",
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-headphones",
                    IsFeatured = true
                },
                new Category
                {
                    Name = "Smartwatches & Wearables",
                    Description = "Precision titanium smartwatches with biometric tracking, GPS, and health monitoring.",
                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-smartwatch",
                    IsFeatured = true
                },
                new Category
                {
                    Name = "Gaming & VR Tech",
                    Description = "Next-generation gaming consoles, mechanical keyboards, and immersive OLED displays.",
                    ImageUrl = "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-controller",
                    IsFeatured = true
                },
                new Category
                {
                    Name = "Smart Home & Power",
                    Description = "Fast GaN chargers, intelligent ambient lighting, and interconnected IoT automation devices.",
                    ImageUrl = "https://images.unsplash.com/photo-1558002038-1055907df827?w=600&auto=format&fit=crop&q=80",
                    IconClass = "bi-house-gear",
                    IsFeatured = false
                }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        // 5. Seed Products
        if (!await context.Products.AnyAsync())
        {
            var catLaptops = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Laptops"));
            var catPhones = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Smartphones"));
            var catAudio = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Audio"));
            var catWatch = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Smartwatches"));
            var catGaming = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Gaming"));
            var catSmartHome = await context.Categories.FirstOrDefaultAsync(c => c.Name.Contains("Smart Home"));

            var products = new List<Product>
            {
                new Product
                {
                    Name = "MacBook Pro 16-inch M3 Max (2026 Edition)",
                    ShortDescription = "Apple M3 Max 16-core CPU, 40-core GPU, 36GB Unified RAM, 1TB NVMe SSD with Liquid Retina XDR.",
                    Description = "The ultimate workstation powerhouse built for heavy creative workloads, Machine Learning, and seamless 8K video rendering. Features up to 22 hours of battery life, studio-grade microphones, and 120Hz ProMotion display.",
                    Price = 3499,
                    DiscountPrice = 3199,
                    StockQuantity = 25,
                    SKU = "APL-MBP16-M3MAX",
                    ImageUrl = "https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catLaptops?.Id ?? 1
                },
                new Product
                {
                    Name = "iPhone 16 Pro Max 512GB Natural Titanium",
                    ShortDescription = "Grade 5 Titanium finish, A18 Pro Bionic AI Chip, 48MP Fusion Camera with 5x Telephoto Zoom.",
                    Description = "Experience the next milestone in smartphone innovation. Powered by Apple Intelligence, featuring dedicated Camera Control, action button customization, and 4K 120fps ProRes video recording.",
                    Price = 1399,
                    DiscountPrice = 1299,
                    StockQuantity = 40,
                    SKU = "APL-IP16PM-512",
                    ImageUrl = "https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catPhones?.Id ?? 2
                },
                new Product
                {
                    Name = "Samsung Galaxy S25 Ultra 512GB Titanium Silver",
                    ShortDescription = "Built-in S-Pen, Dynamic AMOLED 2X 120Hz, 200MP Quad Telephoto with Galaxy AI Assistant.",
                    Description = "Uncompromising power meets bespoke design. Powered by Snapdragon 8 Elite, providing real-time call translation, generative photo editing, and armor aluminum durability.",
                    Price = 1419,
                    DiscountPrice = 1299,
                    StockQuantity = 30,
                    SKU = "SAM-S25U-512",
                    ImageUrl = "https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catPhones?.Id ?? 2
                },
                new Product
                {
                    Name = "Sony WH-1000XM6 Wireless Noise-Cancelling Headphones",
                    ShortDescription = "Industry-leading active noise cancellation with 10-mic array, Dual Audio Processors, and 40h battery.",
                    Description = "Immerse yourself in pristine high-resolution sound. Precision-engineered lightweight earcups, multipoint Bluetooth 5.4 connection, speak-to-chat automation, and ultra-fast USB-C charging.",
                    Price = 449,
                    DiscountPrice = 399,
                    StockQuantity = 50,
                    SKU = "SNY-WH1000XM6",
                    ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catAudio?.Id ?? 3
                },
                new Product
                {
                    Name = "Apple AirPods Pro 2 USB-C with MagSafe Case",
                    ShortDescription = "H2 chip architecture, 2x active noise cancellation, adaptive audio, and personalized spatial audio.",
                    Description = "Next-level active noise cancellation, adaptive transparency mode, and touch controls. IP54 dust, sweat, and water resistance with precision location finding.",
                    Price = 249,
                    DiscountPrice = 219,
                    StockQuantity = 60,
                    SKU = "APL-APP2-USBC",
                    ImageUrl = "https://images.unsplash.com/photo-1600294037681-c80b4cb5b434?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = false,
                    CategoryId = catAudio?.Id ?? 3
                },
                new Product
                {
                    Name = "Apple Watch Ultra 2 Titanium Case with Ocean Band",
                    ShortDescription = "Rugged 49mm aerospace titanium case, 3000 nits Retina display, dual-frequency precision GPS.",
                    Description = "Engineered for extreme endurance athletes and outdoor adventurers. Water resistance to 100 meters, depth gauge with water temperature sensor, and up to 72 hours in low power mode.",
                    Price = 799,
                    DiscountPrice = 749,
                    StockQuantity = 20,
                    SKU = "APL-WULTRA2-OCN",
                    ImageUrl = "https://images.unsplash.com/photo-1523275335684-37898b6baf30?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catWatch?.Id ?? 4
                },
                new Product
                {
                    Name = "PlayStation 5 Pro 2TB Digital Console Bundle",
                    ShortDescription = "Advanced Ray Tracing, PlayStation Spectral Super Resolution (PSSR), 2TB SSD, and 120fps 4K output.",
                    Description = "Unlock peak gaming fidelity. Experience stunning graphics with enhanced ray tracing and ultra-responsive DualSense wireless controller with dynamic haptic feedback.",
                    Price = 699,
                    DiscountPrice = 649,
                    StockQuantity = 35,
                    SKU = "SNY-PS5PRO-2TB",
                    ImageUrl = "https://images.unsplash.com/photo-1606813907291-d86efa9b94db?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catGaming?.Id ?? 5
                },
                new Product
                {
                    Name = "Keychron Q1 Pro Custom Wireless Mechanical Keyboard",
                    ShortDescription = "Full CNC aluminum body, QMK/VIA programmable, Gateron Jupiter switches, and RGB backlight.",
                    Description = "Premium acoustic typing experience with double-gasket design, hot-swappable sockets, south-facing RGB LEDs, and Bluetooth 5.1 seamless multi-device switching.",
                    Price = 219,
                    DiscountPrice = 189,
                    StockQuantity = 45,
                    SKU = "KCH-Q1PRO-WRLS",
                    ImageUrl = "https://images.unsplash.com/photo-1587829741301-dc798b83add3?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = false,
                    IsTrending = true,
                    CategoryId = catGaming?.Id ?? 5
                },
                new Product
                {
                    Name = "Ray-Ban Meta Smart Glasses Wayfarer Edition",
                    ShortDescription = "Built-in 12MP camera, open-ear spatial audio speakers, and Meta AI voice assistant.",
                    Description = "Iconic styling with futuristic intelligence. Livestream directly to social media, take high-res POV photos, and control hands-free playback with touch responsive temples.",
                    Price = 329,
                    DiscountPrice = 299,
                    StockQuantity = 25,
                    SKU = "RAY-META-WAYF",
                    ImageUrl = "https://images.unsplash.com/photo-1572635196237-14b3f281503f?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = true,
                    IsTrending = true,
                    CategoryId = catWatch?.Id ?? 4
                },
                new Product
                {
                    Name = "Anker Prime 240W 6-in-1 GaN Charging Station",
                    ShortDescription = "Ultra-compact 240W total output, smart digital power display, 4x USB-C and 2x USB-A ports.",
                    Description = "Charge multiple laptops, phones, and tablets simultaneously at maximum speed with GaNPrime multi-protection safety technology and real-time wattage monitor.",
                    Price = 149,
                    DiscountPrice = 119,
                    StockQuantity = 75,
                    SKU = "ANK-PRIME-240W",
                    ImageUrl = "https://images.unsplash.com/photo-1583863788434-e58a36330cf0?w=800&auto=format&fit=crop&q=80",
                    IsFeatured = false,
                    IsTrending = false,
                    CategoryId = catSmartHome?.Id ?? 6
                }
            };

            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();

            // Seed Reviews for Products
            if (customerUser != null)
            {
                var productList = await context.Products.ToListAsync();
                var reviews = new List<Review>();

                foreach (var prod in productList.Take(6))
                {
                    reviews.Add(new Review
                    {
                        ProductId = prod.Id,
                        UserId = customerUser.Id,
                        ReviewerName = customerUser.FullName,
                        Rating = 5,
                        Comment = "Phenomenal build quality and lightning-fast delivery! Exceeded all my expectations.",
                        CreatedAt = DateTime.UtcNow.AddDays(-3)
                    });
                }

                await context.Reviews.AddRangeAsync(reviews);
                await context.SaveChangesAsync();
            }

            // Seed Sample Orders for Admin Dashboard charts
            if (customerUser != null)
            {
                var product1 = await context.Products.FirstOrDefaultAsync();
                if (product1 != null)
                {
                    var sampleOrder = new Order
                    {
                        UserId = customerUser.Id,
                        OrderNumber = "ORD-2026-9081",
                        OrderDate = DateTime.UtcNow.AddDays(-1),
                        ShippingFullName = customerUser.FullName,
                        ShippingAddress = customerUser.Address ?? "742 Evergreen Terrace",
                        ShippingCity = customerUser.City ?? "Austin",
                        ShippingPhone = customerUser.PhoneNumber ?? "+1 (555) 382-9912",
                        ShippingPostalCode = "78701",
                        Status = OrderStatus.Processing,
                        PaymentMethod = PaymentMethod.CreditCard,
                        PaymentStatus = PaymentStatus.Paid,
                        TotalAmount = product1.EffectivePrice,
                        ShippingCost = 15,
                        FinalAmount = product1.EffectivePrice + 15,
                        Notes = "Please leave package at the front porch if unattended.",
                        OrderItems = new List<OrderItem>
                        {
                            new OrderItem
                            {
                                ProductId = product1.Id,
                                ProductName = product1.Name,
                                UnitPrice = product1.EffectivePrice,
                                Quantity = 1,
                                TotalPrice = product1.EffectivePrice
                            }
                        }
                    };

                    await context.Orders.AddAsync(sampleOrder);
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}
