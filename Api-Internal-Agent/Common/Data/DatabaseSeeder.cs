using Api_Internal_Agent.Common.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api_Internal_Agent.Common.Data;

public static class DatabaseSeeder
{
    private static readonly string[] _customerNames =
    [
        "أحمد محمود", "محمد حسن", "سارة إبراهيم", "محمود عبد الله", "مريم طارق",
        "يوسف خالد", "نورهان علي", "كريم مصطفى", "آية سامي", "عمر حسين",
        "هدى أشرف", "مصطفى عادل", "ياسمين هاني", "طارق نبيل", "إسراء أحمد",
        "حسام الدين محمد", "دينا جمال", "علي رضا", "منة الله وائل", "رامي كمال"
    ];

    private static readonly string[] _timeSlots =
    [
        "10:00 ص", "12:00 م", "02:00 م", "04:00 م", "06:00 م", "08:00 م"
    ];

    public static async Task SeedAsync(ApplicationDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        await SeedServicesAsync(db);
        await SeedBookingsAsync(db);
    }

    private static async Task SeedServicesAsync(ApplicationDbContext db)
    {
        if (await db.Services.AnyAsync())
            return;

        db.Services.AddRange(
            // 1. صيانة منزلية وأجهزة (1 - 12)
            new ServiceItem { Code = "SRV-01", NameAr = "صيانة تكييف سبليت", NameEn = "Split AC Maintenance", Category = "صيانة منزلية", Price = 350m },
            new ServiceItem { Code = "SRV-02", NameAr = "شحن فريون تكييف", NameEn = "AC Freon Recharge", Category = "صيانة منزلية", Price = 450m },
            new ServiceItem { Code = "SRV-03", NameAr = "تنظيف وفك وتركيب تكييف", NameEn = "AC Deep Wash & Remount", Category = "صيانة منزلية", Price = 550m },
            new ServiceItem { Code = "SRV-04", NameAr = "صيانة غسالة ملابس أوتوماتيك", NameEn = "Automatic Washing Machine Repair", Category = "أجهزة منزلية", Price = 300m },
            new ServiceItem { Code = "SRV-05", NameAr = "صيانة ثلاجة وفريزر", NameEn = "Refrigerator & Freezer Repair", Category = "أجهزة منزلية", Price = 400m },
            new ServiceItem { Code = "SRV-06", NameAr = "صيانة بوتاجاز وأفران غاز", NameEn = "Stove & Gas Oven Repair", Category = "أجهزة منزلية", Price = 280m },
            new ServiceItem { Code = "SRV-07", NameAr = "صيانة سخان كهرباء أو غاز", NameEn = "Water Heater Repair", Category = "أجهزة منزلية", Price = 250m },
            new ServiceItem { Code = "SRV-08", NameAr = "صيانة ميكروويف وفرن كهربائي", NameEn = "Microwave & Electric Oven Repair", Category = "أجهزة منزلية", Price = 220m },
            new ServiceItem { Code = "SRV-09", NameAr = "صيانة شفاط مطبخ", NameEn = "Kitchen Range Hood Repair", Category = "أجهزة منزلية", Price = 200m },
            new ServiceItem { Code = "SRV-10", NameAr = "تركيب شاشة تلفزيون حائطية", NameEn = "TV Wall Mount Installation", Category = "صيانة منزلية", Price = 180m },
            new ServiceItem { Code = "SRV-11", NameAr = "فك وتركيب أثاث وغرف نوم", NameEn = "Furniture Disassembly & Assembly", Category = "صيانة منزلية", Price = 400m },
            new ServiceItem { Code = "SRV-12", NameAr = "صيانة أبواب وكوالين ونجارة سريعة", NameEn = "Door Locks & Minor Carpentry", Category = "صيانة منزلية", Price = 220m },

            // 2. سباكة وكهرباء (13 - 20)
            new ServiceItem { Code = "SRV-13", NameAr = "فحص كهرباء المنزل وتحديد الأعطال", NameEn = "Home Electrical Inspection", Category = "سباكة وكهرباء", Price = 250m },
            new ServiceItem { Code = "SRV-14", NameAr = "تركيب نجف وإضاءة سبوت لايت", NameEn = "Chandelier & Spotlight Installation", Category = "سباكة وكهرباء", Price = 300m },
            new ServiceItem { Code = "SRV-15", NameAr = "تأسيس أو تعديل لوحة توزيع الكهرباء", NameEn = "Electrical Breaker Panel Work", Category = "سباكة وكهرباء", Price = 750m },
            new ServiceItem { Code = "SRV-16", NameAr = "تسليك مجاري وصرف صحي", NameEn = "Drain Unclogging & Plumbing", Category = "سباكة وكهرباء", Price = 350m },
            new ServiceItem { Code = "SRV-17", NameAr = "تركيب خلاطات وحنفيات وأحواض", NameEn = "Faucets, Mixers & Sink Installation", Category = "سباكة وكهرباء", Price = 250m },
            new ServiceItem { Code = "SRV-18", NameAr = "إصلاح تسريب مياه وفحص ضغط", NameEn = "Water Leak Repair & Pressure Test", Category = "سباكة وكهرباء", Price = 300m },
            new ServiceItem { Code = "SRV-19", NameAr = "تركيب موتور مياه وأوتوماتيك", NameEn = "Water Pump & Switch Installation", Category = "سباكة وكهرباء", Price = 400m },
            new ServiceItem { Code = "SRV-20", NameAr = "تركيب فلتر مياه متعدد المراحل", NameEn = "Multi-Stage Water Filter Setup", Category = "سباكة وكهرباء", Price = 250m },

            // 3. تنظيف وتعقيم (21 - 28)
            new ServiceItem { Code = "SRV-21", NameAr = "تنظيف شامل للشقق", NameEn = "Deep Apartment Cleaning", Category = "تنظيف", Price = 600m },
            new ServiceItem { Code = "SRV-22", NameAr = "تنظيف فلل ومنازل دوبلكس", NameEn = "Villa & Duplex Cleaning", Category = "تنظيف", Price = 1400m },
            new ServiceItem { Code = "SRV-23", NameAr = "تنظيف ما بعد التشطيب والدهانات", NameEn = "Post-Renovation Deep Cleaning", Category = "تنظيف", Price = 1800m },
            new ServiceItem { Code = "SRV-24", NameAr = "تنظيف سجاد وموكيت بالبخار", NameEn = "Steam Carpet & Rug Cleaning", Category = "تنظيف", Price = 350m },
            new ServiceItem { Code = "SRV-25", NameAr = "تنظيف كنب ومجالس بالبخار", NameEn = "Steam Sofa & Upholstery Cleaning", Category = "تنظيف", Price = 400m },
            new ServiceItem { Code = "SRV-26", NameAr = "تنظيف مراتب وتطهير ضد الحساسية", NameEn = "Mattress Sanitization & Cleaning", Category = "تنظيف", Price = 300m },
            new ServiceItem { Code = "SRV-27", NameAr = "تنظيف وتعقيم خزانات المياه", NameEn = "Water Tank Cleaning & Disinfection", Category = "تنظيف", Price = 550m },
            new ServiceItem { Code = "SRV-28", NameAr = "مكافحة حشرات وقوارض بضمان", NameEn = "Pest & Rodent Control with Warranty", Category = "تنظيف", Price = 500m },

            // 4. برمجة وتطوير وتقنية (29 - 38)
            new ServiceItem { Code = "SRV-29", NameAr = "تطوير صفحة ويب سريعة", NameEn = "Landing Page Web Development", Category = "برمجة وتقنية", Price = 4500m },
            new ServiceItem { Code = "SRV-30", NameAr = "تطوير موقع ويب متكامل للأعمال", NameEn = "Full Business Website Development", Category = "برمجة وتقنية", Price = 9500m },
            new ServiceItem { Code = "SRV-31", NameAr = "إنشاء متجر إلكتروني متكامل", NameEn = "E-Commerce Store Development", Category = "برمجة وتقنية", Price = 12000m },
            new ServiceItem { Code = "SRV-32", NameAr = "بناء واجهة برمجية API (.NET / REST)", NameEn = "Backend REST API Development", Category = "برمجة وتقنية", Price = 7000m },
            new ServiceItem { Code = "SRV-33", NameAr = "تطوير تطبيق ويب تفاعلي (React / Angular)", NameEn = "Interactive SPA Web App Development", Category = "برمجة وتقنية", Price = 8500m },
            new ServiceItem { Code = "SRV-34", NameAr = "تطوير تطبيق موبايل (Android / iOS)", NameEn = "Mobile App Development", Category = "برمجة وتقنية", Price = 15000m },
            new ServiceItem { Code = "SRV-35", NameAr = "إصلاح أخطاء برمجية وتحسين الأداء", NameEn = "Bug Fixing & Performance Optimization", Category = "برمجة وتقنية", Price = 2500m },
            new ServiceItem { Code = "SRV-36", NameAr = "تصميم وإدارة قواعد البيانات", NameEn = "Database Design & Tuning", Category = "برمجة وتقنية", Price = 3500m },
            new ServiceItem { Code = "SRV-37", NameAr = "ضبط شبكة إنترنت وراوتر وتمديد كابلات", NameEn = "Home/Office Network & Cabling Setup", Category = "برمجة وتقنية", Price = 450m },
            new ServiceItem { Code = "SRV-38", NameAr = "تركيب وصيانة كاميرات مراقبة", NameEn = "CCTV Security Camera Installation", Category = "برمجة وتقنية", Price = 1600m },

            // 5. تصميم وجرافيك ومحتوى (39 - 44)
            new ServiceItem { Code = "SRV-39", NameAr = "تصميم هوية بصرية وشعار احترافي", NameEn = "Logo & Brand Identity Design", Category = "تصميم وجرافيك", Price = 2200m },
            new ServiceItem { Code = "SRV-40", NameAr = "تصميم منشورات سوشيال ميديا وإعلانات", NameEn = "Social Media & Ad Creatives Design", Category = "تصميم وجرافيك", Price = 1200m },
            new ServiceItem { Code = "SRV-41", NameAr = "تصميم واجهات مستخدم UI/UX", NameEn = "UI/UX Wireframes & Prototypes", Category = "تصميم وجرافيك", Price = 5000m },
            new ServiceItem { Code = "SRV-42", NameAr = "مونتاج فيديو قصير وإعلاني", NameEn = "Short-Form & Promo Video Editing", Category = "تصميم وجرافيك", Price = 1500m },
            new ServiceItem { Code = "SRV-43", NameAr = "كتابة محتوى تسويقي ومقالات", NameEn = "Copywriting & SEO Content Writing", Category = "تصميم وجرافيك", Price = 1000m },
            new ServiceItem { Code = "SRV-44", NameAr = "ترجمة تقنية وعامة (عربي / إنجليزي)", NameEn = "Technical & General Translation (AR/EN)", Category = "تصميم وجرافيك", Price = 900m },

            // 6. نقل عفش وتشطيبات وخدمات متنوعة (45 - 50)
            new ServiceItem { Code = "SRV-45", NameAr = "نقل عفش وتغليف داخل المدينة", NameEn = "Local Moving & Packing Service", Category = "نقل وعفش", Price = 2500m },
            new ServiceItem { Code = "SRV-46", NameAr = "نقل عفش بين المحافظات", NameEn = "Intercity Moving & Logistics", Category = "نقل وعفش", Price = 5500m },
            new ServiceItem { Code = "SRV-47", NameAr = "دهان غرفة أو حوائط داخلية", NameEn = "Interior Wall Painting Service", Category = "صيانة منزلية", Price = 1200m },
            new ServiceItem { Code = "SRV-48", NameAr = "تركيب سيراميك أو بورسلين وإصلاح بلاط", NameEn = "Tile Installation & Floor Repair", Category = "صيانة منزلية", Price = 950m },
            new ServiceItem { Code = "SRV-49", NameAr = "تنسيق حدائق وتشذيب أشجار منزلية", NameEn = "Garden Landscaping & Tree Trimming", Category = "صيانة منزلية", Price = 700m },
            new ServiceItem { Code = "SRV-50", NameAr = "فحص شامل للمنزل قبل الشراء أو الإيجار", NameEn = "Pre-Purchase / Pre-Lease Home Inspection", Category = "صيانة منزلية", Price = 800m }
        );

        await db.SaveChangesAsync();
    }

    private static async Task SeedBookingsAsync(ApplicationDbContext db)
    {
        if (await db.Bookings.AnyAsync())
            return;

        var services = await db.Services.ToListAsync();
        if (services.Count == 0)
            return;

        // آخر 3 شهور من 16 سبتمبر 2026 إلى 16 ديسمبر 2026
        var nowUtc = DateTime.UtcNow;
        var startUtc = nowUtc.AddMonths(-3);
        var totalSeconds = Math.Max(1, (int)(nowUtc - startUtc).TotalSeconds);

        var random = new Random(20261216); // Seed ثابت للحصول على توزيع متكرر ومرتب
        var bookings = new List<Booking>(200);

        for (int i = 1; i <= 200; i++)
        {
            var service = services[random.Next(services.Count)];
            var createdAt = startUtc.AddSeconds(random.Next(totalSeconds));

            // توزيع الحالات: ~60% مؤكد، ~25% بانتظار الدفع، ~15% ملغي
            var roll = random.Next(100);
            var status = roll switch
            {
                < 60 => BookingStatus.Confirmed,
                < 85 => BookingStatus.PendingPayment,
                _ => BookingStatus.Cancelled
            };

            var scheduledDate = createdAt.AddDays(random.Next(1, 8));
            var timeSlot = _timeSlots[random.Next(_timeSlots.Length)];

            bookings.Add(new Booking
            {
                BookingCode = $"BK-{2000 + i}",
                ServiceItemId = service.Id,
                CustomerName = _customerNames[random.Next(_customerNames.Length)],
                PreferredDate = $"{scheduledDate:yyyy-MM-dd} ({timeSlot})",
                Amount = service.Price,
                Status = status,
                CreatedAtUtc = createdAt,
                PaidAtUtc = status == BookingStatus.Confirmed
                    ? createdAt.AddMinutes(random.Next(5, 180))
                    : null
            });
        }

        db.Bookings.AddRange(bookings);
        await db.SaveChangesAsync();
    }
}