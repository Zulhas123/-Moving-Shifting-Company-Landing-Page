using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PixelPivotBD.Domain.Entities;
using PixelPivotBD.Infrastructure.Identity;

namespace PixelPivotBD.Infrastructure.Data;

/// <summary>
/// Applies pending migrations and populates the database with production-shaped demo content
/// so a fresh checkout renders a complete landing page on first run.
/// Every table is seeded only when empty, so re-running is safe and never overwrites edits.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var db = sp.GetRequiredService<ApplicationDbContext>();
        var config = sp.GetRequiredService<IConfiguration>();

        logger.LogInformation("Applying database migrations...");
        await db.Database.MigrateAsync(ct);

        await SeedIdentityAsync(sp, config, logger, ct);
        await SeedContentAsync(db, logger, ct);

        logger.LogInformation("Database seeding complete.");
    }

    // ------------------------------------------------------------------ Identity

    private static async Task SeedIdentityAsync(
        IServiceProvider sp, IConfiguration config, ILogger logger, CancellationToken ct)
    {
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = config["SeedAdmin:Email"] ?? "admin@pixelpivotbd.com";
        var password = config["SeedAdmin:Password"] ?? "Admin@12345";

        if (await userManager.FindByEmailAsync(email) is not null) return;

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = "System Administrator",
            Designation = "Super Admin",
            IsActive = true
        };

        var result = await userManager.CreateAsync(admin, password);

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, AppRoles.Administrator);
            logger.LogWarning(
                "Seeded administrator account {Email}. Change this password immediately after first sign-in.",
                email);
        }
        else
        {
            logger.LogError("Could not seed administrator: {Errors}",
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    // ------------------------------------------------------------------ Content

    private static async Task SeedContentAsync(ApplicationDbContext db, ILogger logger, CancellationToken ct)
    {
        if (!await db.SiteSettings.AnyAsync(ct))
        {
            db.SiteSettings.Add(new SiteSettings
            {
                CompanyName = "Pixel Pivot BD",
                Tagline = "Bangladesh's Most Trusted Moving & Shifting Partner",
                ShortTagline = "Moving & Shifting Experts",
                LogoUrl = "/images/logo.svg",
                FaviconUrl = "/favicon.svg",
                PrimaryEmail = "hello@pixelpivotbd.com",
                SupportEmail = "support@pixelpivotbd.com",
                PrimaryPhone = "+880 1711-000000",
                SecondaryPhone = "+880 1811-000000",
                WhatsAppNumber = "8801711000000",
                AddressLine = "House 42, Road 11, Banani",
                City = "Dhaka",
                Country = "Bangladesh",
                PostalCode = "1213",
                GoogleMapsEmbedUrl = "https://www.google.com/maps?q=Banani,Dhaka,Bangladesh&output=embed",
                Latitude = "23.7936",
                Longitude = "90.4043",
                PrimaryColor = "#1B3A6B",
                SecondaryColor = "#0E2148",
                AccentColor = "#F5A524",
                HeadingFont = "Sora",
                BodyFont = "Inter",
                EnableExitIntentPopup = true,
                EnableUrgencyBanner = true,
                EnableLiveChat = true,
                EnableNewsletter = true,
                EnableThreeDEffects = true,
                UrgencyBannerText = "Monsoon Offer — Save 25% on every home shifting package booked this month.",
                UrgencyBannerExpiresAtUtc = DateTime.UtcNow.AddDays(21),
                BrochureFileUrl = "/documents/pixel-pivot-bd-brochure.pdf",
                FooterAbout = "Pixel Pivot BD has safely relocated more than 12,000 homes and offices across Bangladesh " +
                              "since 2013. Trained crews, insured cargo, transparent pricing and on-time delivery — every single move.",
                CopyrightText = "Pixel Pivot BD. All rights reserved."
            });
        }

        if (!await db.SeoSettings.AnyAsync(ct))
        {
            db.SeoSettings.AddRange(
                new SeoSetting
                {
                    PagePath = "/",
                    MetaTitle = "Pixel Pivot BD | Premium Home & Office Moving Services in Bangladesh",
                    MetaDescription = "Professional packers and movers in Dhaka. Insured home shifting, office relocation, " +
                                      "vehicle transport and secure storage. Free survey, transparent pricing, on-time delivery. Get a free quote today.",
                    MetaKeywords = "movers in dhaka, packers and movers bangladesh, house shifting dhaka, office relocation, " +
                                   "moving company bangladesh, home shifting service",
                    CanonicalUrl = "/",
                    RobotsDirective = "index, follow",
                    OgTitle = "Pixel Pivot BD | Premium Moving & Shifting Company",
                    OgDescription = "12,000+ successful moves. Insured, trained crews and transparent pricing across Bangladesh.",
                    OgImageUrl = "/images/og-cover.svg",
                    OgType = "website",
                    TwitterCard = "summary_large_image",
                    TwitterSite = "@pixelpivotbd",
                    TwitterTitle = "Pixel Pivot BD | Premium Moving & Shifting Company",
                    TwitterDescription = "Stress-free home and office relocation across Bangladesh. Free survey and instant quote.",
                    TwitterImageUrl = "/images/og-cover.svg"
                },
                new SeoSetting
                {
                    PagePath = "/blog",
                    MetaTitle = "Moving Tips & Company News | Pixel Pivot BD",
                    MetaDescription = "Packing guides, relocation checklists and company updates from Bangladesh's leading moving specialists.",
                    CanonicalUrl = "/blog",
                    RobotsDirective = "index, follow",
                    OgType = "website"
                });
        }

        if (!await db.HeroBanners.AnyAsync(ct))
        {
            db.HeroBanners.AddRange(
                new HeroBanner
                {
                    DisplayOrder = 1,
                    Eyebrow = "Trusted since 2013",
                    Headline = "Moving Made Effortless, Every Single Time",
                    HighlightedWords = "Effortless",
                    SubHeadline = "Fully insured packing, loading and delivery for homes and offices across Bangladesh. " +
                                  "Free on-site survey, fixed written pricing, zero hidden charges.",
                    BackgroundImageUrl = "/images/hero/hero-1.svg",
                    ForegroundImageUrl = "/images/hero/truck-3d.svg",
                    PrimaryCtaText = "Request a Free Quote",
                    PrimaryCtaUrl = "#contact",
                    SecondaryCtaText = "Book Now",
                    SecondaryCtaUrl = "#pricing"
                },
                new HeroBanner
                {
                    DisplayOrder = 2,
                    Eyebrow = "Nationwide coverage",
                    Headline = "Your Belongings Deserve Expert Hands",
                    HighlightedWords = "Expert Hands",
                    SubHeadline = "Certified crews, purpose-built vehicles and full transit insurance on every job — " +
                                  "from a single-room flat to a multi-floor corporate headquarters.",
                    BackgroundImageUrl = "/images/hero/hero-2.svg",
                    ForegroundImageUrl = "/images/hero/boxes-3d.svg",
                    PrimaryCtaText = "Get Started",
                    PrimaryCtaUrl = "#contact",
                    SecondaryCtaText = "Free Consultation",
                    SecondaryCtaUrl = "#contact"
                },
                new HeroBanner
                {
                    DisplayOrder = 3,
                    Eyebrow = "On-time guarantee",
                    Headline = "Same-Day Shifting Across Dhaka",
                    HighlightedWords = "Same-Day",
                    SubHeadline = "Call before noon and our rapid-response team can complete your move the very same day, " +
                                  "with live GPS tracking from pickup to handover.",
                    BackgroundImageUrl = "/images/hero/hero-3.svg",
                    ForegroundImageUrl = "/images/hero/route-3d.svg",
                    PrimaryCtaText = "Call Now",
                    PrimaryCtaUrl = "tel:+8801711000000",
                    SecondaryCtaText = "Contact Us",
                    SecondaryCtaUrl = "#contact"
                });
        }

        if (!await db.Services.AnyAsync(ct))
        {
            db.Services.AddRange(
                NewService("Home Shifting", "home-shifting", "bi-house-heart",
                    "Complete door-to-door household relocation with professional packing, dismantling and reassembly.",
                    "৳ 8,500", 1, true,
                    "Free pre-move survey\nMulti-layer packing materials\nFurniture dismantle & reassemble\nFull transit insurance"),
                NewService("Office Relocation", "office-relocation", "bi-building-gear",
                    "Weekend and after-hours corporate moves engineered so your team never loses a working day.",
                    "৳ 25,000", 2, true,
                    "Dedicated move manager\nIT & server handling\nAsset inventory tagging\nWeekend / night scheduling"),
                NewService("Packing & Unpacking", "packing-unpacking", "bi-box-seam",
                    "Museum-grade materials and trained packers for fragile, high-value and oversized items.",
                    "৳ 3,500", 3, true,
                    "Bubble & foam wrapping\nCustom wooden crating\nColour-coded labelling\nRoom-wise unpacking"),
                NewService("Vehicle Transportation", "vehicle-transportation", "bi-car-front",
                    "Enclosed carriers for cars and motorcycles, tracked end-to-end and delivered showroom-clean.",
                    "৳ 12,000", 4, false,
                    "Enclosed car carrier\nGPS live tracking\nDoor-to-door delivery\nComprehensive insurance"),
                NewService("Warehousing & Storage", "warehousing-storage", "bi-safe2",
                    "Climate-controlled, CCTV-monitored short and long-term storage with 24/7 access on request.",
                    "৳ 2,000 / month", 5, false,
                    "Climate controlled units\n24/7 CCTV & guards\nFlexible durations\nInventory portal access"),
                NewService("Corporate & Industrial", "corporate-industrial", "bi-truck-front",
                    "Heavy machinery, factory lines and laboratory equipment moved by certified rigging specialists.",
                    "Custom quote", 6, false,
                    "Certified riggers\nCrane & hydraulic support\nRisk assessment report\nCompliance documentation"));
        }

        if (!await db.WhyChooseUsItems.AnyAsync(ct))
        {
            db.WhyChooseUsItems.AddRange(
                Why("Fully Insured Every Move", "bi-shield-check", 1,
                    "Comprehensive transit cover on 100% of consignments. If anything is damaged, you are reimbursed — no arguments, no fine print."),
                Why("Fixed, Written Pricing", "bi-cash-coin", 2,
                    "The figure on your survey report is the figure on your invoice. No surge fees, no fuel add-ons, no surprises on moving day."),
                Why("Trained In-House Crews", "bi-people", 3,
                    "We never sub-contract. Every crew member is a background-checked employee with 120 hours of handling certification."),
                Why("On-Time or 10% Off", "bi-clock-history", 4,
                    "We commit to your delivery window in writing. Miss it by more than two hours and we take 10% off the invoice automatically."),
                Why("Live GPS Tracking", "bi-geo-alt", 5,
                    "Follow your consignment in real time from a private tracking link, shared with you the moment loading finishes."),
                Why("24/7 Support Desk", "bi-headset", 6,
                    "A named move coordinator plus a round-the-clock hotline, from first enquiry through to final unpacking."));
        }

        if (!await db.FeatureItems.AnyAsync(ct))
        {
            db.FeatureItems.AddRange(
                Feature("Free On-Site Survey", "bi-clipboard-check", 1,
                    "A surveyor visits within 24 hours, measures your inventory and issues a fixed quotation the same day."),
                Feature("Premium Packing Materials", "bi-box2-heart", 2,
                    "Five-ply cartons, anti-static wrap and custom crates — the same specification used for gallery artwork."),
                Feature("Zero Hidden Charges", "bi-patch-check", 3,
                    "Labour, materials, tolls, permits and insurance are all inside the quoted price from the beginning."),
                Feature("Flexible Scheduling", "bi-calendar2-week", 4,
                    "Evening, weekend and public-holiday slots at no premium, so your move fits around your life."),
                Feature("Digital Inventory Sheet", "bi-qr-code-scan", 5,
                    "Every carton is barcoded and photographed, giving you an auditable record from pickup to handover."),
                Feature("Eco-Friendly Practice", "bi-recycle", 6,
                    "Reusable crates and recycled fill material divert over 40 tonnes of packaging waste from landfill each year."));
        }

        if (!await db.ProcessSteps.AnyAsync(ct))
        {
            db.ProcessSteps.AddRange(
                Step("01", "Request Your Quote", "bi-chat-left-text", 1,
                    "Share your inventory by phone, WhatsApp or the form on this page. It takes under two minutes."),
                Step("02", "Free Survey & Fixed Price", "bi-clipboard-data", 2,
                    "A surveyor confirms volume, access and timing, then issues a written, fixed-price proposal."),
                Step("03", "Professional Packing", "bi-box-seam", 3,
                    "Our crew arrives with all materials, packs room by room and barcodes every carton."),
                Step("04", "Safe Transport", "bi-truck", 4,
                    "Purpose-built vehicles with air-ride suspension carry your goods, tracked live the whole way."),
                Step("05", "Placement & Unpacking", "bi-house-check", 5,
                    "We position furniture where you want it, reassemble everything and remove all packaging waste."));
        }

        if (!await db.BusinessStatistics.AnyAsync(ct))
        {
            db.BusinessStatistics.AddRange(
                new BusinessStatistic { Label = "Successful Moves", Value = 12480, Suffix = "+", IconClass = "bi-truck", DisplayOrder = 1 },
                new BusinessStatistic { Label = "Happy Customers", Value = 11960, Suffix = "+", IconClass = "bi-emoji-smile", DisplayOrder = 2 },
                new BusinessStatistic { Label = "Years of Experience", Value = 12, Suffix = "+", IconClass = "bi-award", DisplayOrder = 3 },
                new BusinessStatistic { Label = "Trained Professionals", Value = 180, Suffix = "+", IconClass = "bi-people", DisplayOrder = 4 },
                new BusinessStatistic { Label = "On-Time Delivery", Value = 99, Suffix = "%", IconClass = "bi-stopwatch", DisplayOrder = 5 },
                new BusinessStatistic { Label = "Districts Covered", Value = 64, Suffix = "", IconClass = "bi-geo", DisplayOrder = 6 });
        }

        if (!await db.TrustBadges.AnyAsync(ct))
        {
            db.TrustBadges.AddRange(
                new TrustBadge { Title = "Fully Insured", Subtitle = "Every consignment covered", IconClass = "bi-shield-fill-check", DisplayOrder = 1 },
                new TrustBadge { Title = "4.9 / 5 Rating", Subtitle = "From 2,400+ reviews", IconClass = "bi-star-fill", DisplayOrder = 2 },
                new TrustBadge { Title = "Govt. Licensed", Subtitle = "Reg. No. TRAD-DSCC-0942", IconClass = "bi-patch-check-fill", DisplayOrder = 3 },
                new TrustBadge { Title = "Secure Payment", Subtitle = "bKash, Nagad & card", IconClass = "bi-lock-fill", DisplayOrder = 4 });
        }

        if (!await db.PricingPlans.AnyAsync(ct))
        {
            db.PricingPlans.AddRange(
                new PricingPlan
                {
                    Name = "Essential", DisplayOrder = 1, Price = 8500, OldPrice = 11000,
                    BillingPeriod = "per single-room move", IconClass = "bi-box",
                    Description = "Ideal for bachelors, students and compact one-bedroom flats.",
                    Features = "Up to 1 room inventory\nStandard packing materials\n1 truck (up to 7 ft)\n4 trained crew members\nLoading & unloading\nBasic transit insurance\n-Furniture dismantling\n-Storage included",
                    CtaText = "Book Essential", CtaUrl = "#contact"
                },
                new PricingPlan
                {
                    Name = "Family", DisplayOrder = 2, Price = 18500, OldPrice = 24000,
                    BillingPeriod = "per household move", IconClass = "bi-house-heart",
                    Description = "Our most-booked package for 2–3 bedroom family homes.",
                    IsMostPopular = true, BadgeText = "Most Popular",
                    Features = "Up to 3 room inventory\nPremium 5-ply packing\n2 trucks (up to 14 ft)\n8 trained crew members\nFurniture dismantle & reassemble\nFull transit insurance\nRoom-wise unpacking\n7 days free storage",
                    CtaText = "Book Family Package", CtaUrl = "#contact"
                },
                new PricingPlan
                {
                    Name = "Corporate", DisplayOrder = 3, Price = 45000,
                    BillingPeriod = "per office relocation", IconClass = "bi-building",
                    Description = "Engineered for offices that cannot afford a day of downtime.",
                    Features = "Unlimited inventory\nCustom crating & IT handling\nDedicated fleet\nDedicated move manager\nWeekend / night execution\nComprehensive insurance\nAsset barcode inventory\n30 days free storage",
                    CtaText = "Request Corporate Quote", CtaUrl = "#contact"
                });
        }

        if (!await db.PortfolioItems.AnyAsync(ct))
        {
            db.PortfolioItems.AddRange(
                Project("Gulshan Penthouse Relocation", "gulshan-penthouse-relocation", "Residential", 1,
                    "A four-bedroom penthouse with a grand piano and a 60-piece art collection, moved overnight.",
                    "/images/portfolio/project-1.svg", "/images/portfolio/project-1-before.svg", "/images/portfolio/project-1-after.svg",
                    "Private Client", "Gulshan 2, Dhaka", true),
                Project("BRAC Regional Office Move", "brac-regional-office-move", "Corporate", 2,
                    "220 workstations and a live server room relocated across a single weekend with zero downtime.",
                    "/images/portfolio/project-2.svg", null, null,
                    "BRAC", "Mohakhali, Dhaka", true),
                Project("Chattogram Factory Line Shift", "chattogram-factory-line-shift", "Industrial", 3,
                    "Eleven garment production lines dismantled, transported 264 km and recommissioned in nine days.",
                    "/images/portfolio/project-3.svg", "/images/portfolio/project-3-before.svg", "/images/portfolio/project-3-after.svg",
                    "Confidential RMG Group", "Chattogram EPZ", false),
                Project("Uttara Villa Full Pack", "uttara-villa-full-pack", "Residential", 4,
                    "A three-storey villa packed, stored for six weeks and reinstated exactly as photographed.",
                    "/images/portfolio/project-4.svg", null, null,
                    "Private Client", "Uttara Sector 7, Dhaka", false),
                Project("Banani Clinic Equipment Move", "banani-clinic-equipment-move", "Healthcare", 5,
                    "Diagnostic imaging equipment relocated under manufacturer-supervised handling protocols.",
                    "/images/portfolio/project-5.svg", null, null,
                    "Popular Diagnostic", "Banani, Dhaka", false),
                Project("Sylhet Resort Furnishing", "sylhet-resort-furnishing", "Hospitality", 6,
                    "Forty-two guest rooms furnished and installed ahead of a resort's opening weekend.",
                    "/images/portfolio/project-6.svg", "/images/portfolio/project-6-before.svg", "/images/portfolio/project-6-after.svg",
                    "Grand Sylhet Resort", "Sylhet", true));
        }

        if (!await db.Testimonials.AnyAsync(ct))
        {
            db.Testimonials.AddRange(
                Review("Farhana Rahman", "Marketing Director", "Nexus Digital", "Gulshan, Dhaka", 5, 1,
                    "I have moved four times in Dhaka and this was the first time nothing was broken and nothing was late. " +
                    "The crew wrapped my mother's china individually and the final bill matched the quote exactly.",
                    "Home Shifting", "/images/testimonials/customer-1.svg", true),
                Review("Tanvir Ahmed", "Chief Operating Officer", "Bengal Logistics", "Motijheel, Dhaka", 5, 2,
                    "220 desks and a server room over one weekend, and Monday morning every workstation booted first time. " +
                    "Our move manager sent hourly updates. Genuinely the smoothest vendor experience we have had.",
                    "Office Relocation", "/images/testimonials/customer-2.svg", true),
                Review("Dr. Shaila Karim", "Consultant Physician", "Popular Diagnostic", "Banani, Dhaka", 5, 3,
                    "They moved calibrated imaging equipment worth more than my apartment. Documentation, handling protocol " +
                    "and insurance paperwork were all handled before I even asked.",
                    "Corporate & Industrial", "/images/testimonials/customer-3.svg", false),
                Review("Rashed Chowdhury", "Business Owner", "Chowdhury Traders", "Chattogram", 4, 4,
                    "Fair pricing and a hard-working team. Loading started 40 minutes late but they made the time back and " +
                    "still delivered inside the promised window.",
                    "Packing & Unpacking", "/images/testimonials/customer-4.svg", false),
                Review("Nusrat Jahan", "Software Engineer", "Therap BD", "Uttara, Dhaka", 5, 5,
                    "Booked at 9am, moved by 4pm the same day. The GPS link meant I could work from the new flat while my " +
                    "things were still in transit. Worth every taka.",
                    "Home Shifting", "/images/testimonials/customer-5.svg", true),
                Review("Imran Hossain", "Facilities Manager", "Grand Sylhet Resort", "Sylhet", 5, 6,
                    "Forty-two rooms furnished in four days, ahead of our opening. They coordinated directly with our " +
                    "suppliers so I never had to chase anyone.",
                    "Corporate & Industrial", "/images/testimonials/customer-6.svg", false));
        }

        if (!await db.TeamMembers.AnyAsync(ct))
        {
            db.TeamMembers.AddRange(
                Member("Arif Mahmud", "Founder & Managing Director", 1, 18,
                    "Founded Pixel Pivot BD in 2013 after a decade in international freight forwarding. Personally oversees every corporate account.",
                    "/images/team/team-1.svg"),
                Member("Sadia Islam", "Head of Operations", 2, 12,
                    "Runs crew scheduling and quality assurance nationwide. Built the barcode inventory system now used on every job.",
                    "/images/team/team-2.svg"),
                Member("Mizanur Rahman", "Chief Logistics Officer", 3, 15,
                    "Manages a 46-vehicle fleet and all route planning. Certified in hazardous goods and heavy rigging.",
                    "/images/team/team-3.svg"),
                Member("Nafisa Haque", "Customer Success Lead", 4, 8,
                    "Leads the 24/7 support desk and owns the post-move follow-up programme that keeps our rating above 4.9.",
                    "/images/team/team-4.svg"));
        }

        if (!await db.Faqs.AnyAsync(ct))
        {
            db.Faqs.AddRange(
                NewFaq("How far in advance should I book my move?", "Booking", 1, true,
                    "For weekday moves, three to five days is usually enough. Month-end and weekend slots fill quickly, so book " +
                    "two weeks ahead where possible. We also keep same-day capacity in Dhaka — call before noon and we will do our best."),
                NewFaq("How is the price calculated?", "Pricing", 2, false,
                    "Price depends on inventory volume, distance, floor level and lift availability, and any special handling. " +
                    "A surveyor visits free of charge and issues a fixed written quote. That figure does not change on moving day."),
                NewFaq("Are my belongings insured?", "Insurance", 3, false,
                    "Yes. Every consignment carries comprehensive transit insurance at no extra cost. Declared high-value items " +
                    "such as artwork or jewellery can be additionally covered at 0.5% of declared value."),
                NewFaq("Do you supply the packing materials?", "Service", 4, false,
                    "We bring everything: five-ply cartons, bubble wrap, stretch film, foam corners, wardrobe boxes and custom " +
                    "wooden crates for fragile items. Materials are included in every package price."),
                NewFaq("Can you move on a weekend or public holiday?", "Scheduling", 5, false,
                    "Yes, at no premium. Most of our corporate relocations run Friday night through Sunday specifically so our " +
                    "clients lose no working hours."),
                NewFaq("What payment methods do you accept?", "Payment", 6, false,
                    "bKash, Nagad, Rocket, bank transfer, all major cards and cash. Corporate clients can request 15-day credit " +
                    "terms after account verification."),
                NewFaq("Do you offer storage between moves?", "Service", 7, false,
                    "Yes. Our climate-controlled, CCTV-monitored warehouses take goods from a single carton to a full household. " +
                    "The Family package includes seven days free and Corporate includes thirty."),
                NewFaq("What if something is damaged?", "Insurance", 8, false,
                    "Report it within 48 hours with photographs. We assess within three working days and settle valid claims within " +
                    "fourteen. In twelve years our claim rate has stayed under 0.4% of consignments."));
        }

        if (!await db.ClientLogos.AnyAsync(ct))
        {
            db.ClientLogos.AddRange(
                new ClientLogo { Name = "BRAC", LogoUrl = "/images/clients/client-1.svg", DisplayOrder = 1 },
                new ClientLogo { Name = "Therap BD", LogoUrl = "/images/clients/client-2.svg", DisplayOrder = 2 },
                new ClientLogo { Name = "Popular Diagnostic", LogoUrl = "/images/clients/client-3.svg", DisplayOrder = 3 },
                new ClientLogo { Name = "Bengal Logistics", LogoUrl = "/images/clients/client-4.svg", DisplayOrder = 4 },
                new ClientLogo { Name = "Nexus Digital", LogoUrl = "/images/clients/client-5.svg", DisplayOrder = 5 },
                new ClientLogo { Name = "Grand Sylhet Resort", LogoUrl = "/images/clients/client-6.svg", DisplayOrder = 6 });
        }

        if (!await db.Certifications.AnyAsync(ct))
        {
            db.Certifications.AddRange(
                new Certification { Title = "ISO 9001:2015 Quality Management", Kind = "Certification", IssuedBy = "Bureau Veritas", IssuedYear = 2019, DisplayOrder = 1, ImageUrl = "/images/certifications/iso-9001.svg", Description = "Independently audited quality management across survey, packing, transit and handover." },
                new Certification { Title = "ISO 45001 Occupational Safety", Kind = "Certification", IssuedBy = "Bureau Veritas", IssuedYear = 2021, DisplayOrder = 2, ImageUrl = "/images/certifications/iso-45001.svg", Description = "Certified safety management protecting both our crews and your property." },
                new Certification { Title = "FIDI-FAIM Member", Kind = "Certification", IssuedBy = "FIDI Global Alliance", IssuedYear = 2022, DisplayOrder = 3, ImageUrl = "/images/certifications/fidi.svg", Description = "Member of the global alliance setting international moving-quality standards." },
                new Certification { Title = "Best Moving Company of the Year", Kind = "Award", IssuedBy = "Bangladesh Business Awards", IssuedYear = 2024, DisplayOrder = 4, ImageUrl = "/images/certifications/award-2024.svg", Description = "Recognised for service quality and customer satisfaction nationwide." },
                new Certification { Title = "Customer Choice Award", Kind = "Award", IssuedBy = "Dhaka Chamber of Commerce", IssuedYear = 2023, DisplayOrder = 5, ImageUrl = "/images/certifications/award-2023.svg", Description = "Voted top-rated relocation service by more than 8,000 verified customers." });
        }

        if (!await db.BusinessHours.AnyAsync(ct))
        {
            db.BusinessHours.AddRange(
                new BusinessHour { DayLabel = "Saturday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 1 },
                new BusinessHour { DayLabel = "Sunday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 2 },
                new BusinessHour { DayLabel = "Monday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 3 },
                new BusinessHour { DayLabel = "Tuesday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 4 },
                new BusinessHour { DayLabel = "Wednesday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 5 },
                new BusinessHour { DayLabel = "Thursday", OpenTime = "08:00 AM", CloseTime = "09:00 PM", DisplayOrder = 6 },
                new BusinessHour { DayLabel = "Friday", OpenTime = "02:00 PM", CloseTime = "09:00 PM", DisplayOrder = 7 });
        }

        if (!await db.SocialLinks.AnyAsync(ct))
        {
            db.SocialLinks.AddRange(
                new SocialLink { Platform = "Facebook", Url = "https://facebook.com/pixelpivotbd", IconClass = "bi-facebook", BrandColor = "#1877F2", DisplayOrder = 1 },
                new SocialLink { Platform = "LinkedIn", Url = "https://linkedin.com/company/pixelpivotbd", IconClass = "bi-linkedin", BrandColor = "#0A66C2", DisplayOrder = 2 },
                new SocialLink { Platform = "Instagram", Url = "https://instagram.com/pixelpivotbd", IconClass = "bi-instagram", BrandColor = "#E4405F", DisplayOrder = 3 },
                new SocialLink { Platform = "YouTube", Url = "https://youtube.com/@pixelpivotbd", IconClass = "bi-youtube", BrandColor = "#FF0000", DisplayOrder = 4 },
                new SocialLink { Platform = "WhatsApp", Url = "https://wa.me/8801711000000", IconClass = "bi-whatsapp", BrandColor = "#25D366", DisplayOrder = 5 });
        }

        if (!await db.BlogPosts.AnyAsync(ct))
        {
            db.BlogPosts.AddRange(
                Post("The Complete Dhaka Moving Checklist (Free Printable)", "complete-dhaka-moving-checklist", "Guides", 1, 7,
                    "Eight weeks of preparation compressed into one checklist — utilities, permits, packing order and moving-day logistics.",
                    BuildChecklistArticle(), "/images/blog/blog-1.svg", DateTime.UtcNow.AddDays(-4), true),
                Post("How to Pack Fragile Items So Nothing Breaks", "how-to-pack-fragile-items", "Packing Tips", 2, 6,
                    "The wrapping method our crews use on glassware, mirrors and electronics — and the three mistakes that cause most breakages.",
                    BuildFragileArticle(), "/images/blog/blog-2.svg", DateTime.UtcNow.AddDays(-11), true),
                Post("What Does Office Relocation Actually Cost in 2026?", "office-relocation-cost-2026", "Pricing", 3, 8,
                    "A transparent breakdown of every line item in a corporate move, with real ranges for Dhaka and Chattogram.",
                    BuildCostArticle(), "/images/blog/blog-3.svg", DateTime.UtcNow.AddDays(-19), false),
                Post("Moving With Pets: A Stress-Free Guide", "moving-with-pets-guide", "Guides", 4, 5,
                    "Vet paperwork, travel crates and how to settle a nervous animal into an unfamiliar home within 48 hours.",
                    BuildPetsArticle(), "/images/blog/blog-4.svg", DateTime.UtcNow.AddDays(-26), false),
                Post("Pixel Pivot BD Opens Its Chattogram Hub", "chattogram-hub-opening", "Company News", 5, 3,
                    "Our new 18,000 sq ft facility brings same-day service and climate-controlled storage to the port city.",
                    BuildNewsArticle(), "/images/blog/blog-5.svg", DateTime.UtcNow.AddDays(-33), false),
                Post("Storage Between Moves: When It Makes Sense", "storage-between-moves", "Guides", 6, 5,
                    "How to decide between short-term storage and a direct move when your dates do not line up.",
                    BuildStorageArticle(), "/images/blog/blog-6.svg", DateTime.UtcNow.AddDays(-40), false));
        }

        var written = await db.SaveChangesAsync(ct);
        if (written > 0) logger.LogInformation("Seeded {Count} content rows.", written);
    }

    // ------------------------------------------------------------------ Factory helpers

    private static Service NewService(string title, string slug, string icon, string description,
        string price, int order, bool featured, string highlights) => new()
    {
        Title = title, Slug = slug, IconClass = icon, ShortDescription = description,
        StartingPrice = price, DisplayOrder = order, IsFeatured = featured, Highlights = highlights,
        ImageUrl = $"/images/services/{slug}.jpg",
        FullDescription = description
    };

    private static WhyChooseUsItem Why(string title, string icon, int order, string description) =>
        new() { Title = title, IconClass = icon, DisplayOrder = order, Description = description };

    private static FeatureItem Feature(string title, string icon, int order, string description) =>
        new() { Title = title, IconClass = icon, DisplayOrder = order, Description = description };

    private static ProcessStep Step(string label, string title, string icon, int order, string description) =>
        new() { StepLabel = label, Title = title, IconClass = icon, DisplayOrder = order, Description = description };

    private static PortfolioItem Project(string title, string slug, string category, int order, string description,
        string image, string? before, string? after, string client, string location, bool featured) => new()
    {
        Title = title, Slug = slug, Category = category, DisplayOrder = order,
        ShortDescription = description, FullDescription = description,
        ImageUrl = image, BeforeImageUrl = before, AfterImageUrl = after,
        ClientName = client, Location = location, IsFeatured = featured,
        CompletedOn = DateTime.UtcNow.AddMonths(-order * 2)
    };

    private static Testimonial Review(string name, string designation, string company, string location,
        int rating, int order, string message, string service, string photo, bool featured) => new()
    {
        CustomerName = name, Designation = designation, Company = company, Location = location,
        Rating = rating, DisplayOrder = order, Message = message, ServiceUsed = service,
        PhotoUrl = photo, IsFeatured = featured, ReviewedOn = DateTime.UtcNow.AddDays(-order * 12)
    };

    private static TeamMember Member(string name, string designation, int order, int years, string bio, string photo) => new()
    {
        FullName = name, Designation = designation, DisplayOrder = order,
        YearsOfExperience = years, Bio = bio, PhotoUrl = photo,
        LinkedInUrl = "https://linkedin.com/company/pixelpivotbd",
        FacebookUrl = "https://facebook.com/pixelpivotbd",
        Email = $"{name.Split(' ')[0].ToLowerInvariant()}@pixelpivotbd.com"
    };

    private static Faq NewFaq(string question, string category, int order, bool open, string answer) =>
        new() { Question = question, Category = category, DisplayOrder = order, IsOpenByDefault = open, Answer = answer };

    private static BlogPost Post(string title, string slug, string category, int order, int readTime,
        string summary, string content, string cover, DateTime published, bool featured) => new()
    {
        Title = title, Slug = slug, Category = category, DisplayOrder = order,
        ReadTimeMinutes = readTime, Summary = summary, Content = content,
        CoverImageUrl = cover, PublishedOnUtc = published, IsFeatured = featured,
        AuthorName = "Pixel Pivot BD Editorial", Tags = category + ", moving, relocation, bangladesh",
        MetaTitle = title + " | Pixel Pivot BD", MetaDescription = summary,
        ViewCount = 300 - (order * 37)
    };

    // ------------------------------------------------------------------ Article bodies

    private static string BuildChecklistArticle() => """
        <h2>Eight weeks out</h2>
        <p>Start by deciding what is <em>not</em> coming with you. Every carton you do not pack is money you do not spend, and a household audit at this stage typically removes 15&ndash;20% of the total volume.</p>
        <ul><li>Book your survey and lock the moving date</li><li>Start a folder for warranties, deeds and rental agreements</li><li>Give notice to your current landlord</li></ul>
        <h2>Four weeks out</h2>
        <p>This is when utilities need attention. Electricity, gas, water, internet and cable each have their own transfer lead time in Dhaka, and internet is almost always the slowest.</p>
        <ul><li>Schedule utility transfers and final meter readings</li><li>Update your address with banks, insurers and your employer</li><li>Begin packing anything seasonal or rarely used</li></ul>
        <h2>One week out</h2>
        <p>Pack an "first night" box for each family member: medication, chargers, a change of clothes, toiletries and bedding. It travels in your own car, not on the truck.</p>
        <h2>Moving day</h2>
        <p>Be present for the walkthrough, keep documents and valuables with you, and photograph the meter readings before you leave. Sign the inventory sheet only after you have checked the carton count.</p>
        """;

    private static string BuildFragileArticle() => """
        <h2>The three mistakes that cause most breakages</h2>
        <p>In twelve years of claims data, almost every damaged item traces back to one of three errors: hollow space inside the carton, plates packed flat instead of on edge, and cartons stacked heavy-on-light.</p>
        <h2>Glassware</h2>
        <p>Wrap each piece individually in packing paper, never newspaper &mdash; the ink transfers. Fill the interior of stemware with crumpled paper before wrapping, then stand pieces upright in a cell-divided carton.</p>
        <h2>Plates and bowls</h2>
        <p>Plates travel <strong>on their edge</strong>, like records in a rack. A plate lying flat takes the full weight of everything above it through its weakest axis.</p>
        <h2>Mirrors and framed art</h2>
        <p>Tape a large X across the glass to hold fragments if it cracks, wrap in bubble film, then use a purpose-built mirror carton. Anything above 90 cm should be crated rather than boxed.</p>
        <h2>Electronics</h2>
        <p>Photograph the cable layout at the back of every device before disconnecting anything. Original boxes are ideal; failing that, use anti-static wrap, never plain bubble film, directly against circuit boards.</p>
        """;

    private static string BuildCostArticle() => """
        <h2>What actually drives the price</h2>
        <p>Corporate relocation quotes vary widely because four variables dominate: total volume, floor level and lift access at both ends, the amount of specialist IT handling, and whether the work happens inside or outside business hours.</p>
        <h2>Typical ranges in Dhaka, 2026</h2>
        <ul>
          <li><strong>Small office, up to 20 staff:</strong> ৳ 45,000 &ndash; ৳ 90,000</li>
          <li><strong>Mid-size, 20&ndash;100 staff:</strong> ৳ 90,000 &ndash; ৳ 320,000</li>
          <li><strong>Enterprise, 100+ staff with server room:</strong> ৳ 320,000 upwards</li>
        </ul>
        <h2>Line items to insist on seeing</h2>
        <p>A quote that does not itemise labour, materials, transport, insurance, permits and after-hours premium is a quote that can grow. Ask for the breakdown in writing before you sign anything.</p>
        <h2>Where teams overspend</h2>
        <p>Paying to move furniture that will not fit the new floor plan is the single most common waste. Do the space-planning exercise <em>before</em> the survey, not after.</p>
        """;

    private static string BuildPetsArticle() => """
        <h2>Two weeks before</h2>
        <p>Visit your vet for a health check and copies of vaccination records. If you are moving between districts, confirm whether a travel certificate is required.</p>
        <h2>Crate training</h2>
        <p>Introduce the travel crate a fortnight early with the door open and treats inside. An animal that already associates the crate with safety travels far better than one meeting it for the first time on moving day.</p>
        <h2>On the day</h2>
        <p>Keep pets in one closed room with food, water and a familiar blanket, and put a sign on the door. Doors propped open for movers are how pets get lost.</p>
        <h2>The first 48 hours</h2>
        <p>Set up one "safe room" in the new home with their existing bed, bowls and litter tray before letting them explore. Unwashed bedding carrying the old home's scent settles animals faster than anything else.</p>
        """;

    private static string BuildNewsArticle() => """
        <h2>18,000 sq ft in the port city</h2>
        <p>Our new Chattogram hub opened this month, bringing same-day moving service and climate-controlled storage to the south-east for the first time.</p>
        <h2>What it means for customers</h2>
        <ul>
          <li>Same-day home shifting within Chattogram metropolitan area</li>
          <li>Climate-controlled storage from a single carton to a full household</li>
          <li>Direct EPZ access for industrial and RMG relocations</li>
          <li>Forty new trained crew positions filled locally</li>
        </ul>
        <p>The facility runs the same barcode inventory system as our Dhaka operation, so consignments moving between the two cities stay on one tracking record end to end.</p>
        """;

    private static string BuildStorageArticle() => """
        <h2>When storage is the cheaper option</h2>
        <p>If your handover and move-in dates are more than three days apart, storage almost always costs less than a hotel plus a second half-move. It also removes the pressure to accept a bad lease just because the dates line up.</p>
        <h2>What to look for in a facility</h2>
        <ul><li>Climate control, not just a dry roof &mdash; humidity ruins furniture</li><li>CCTV plus staffed access control</li><li>An inventory system you can query without visiting</li><li>Flexible exit, with no penalty for leaving early</li></ul>
        <h2>What not to store</h2>
        <p>Perishables, aerosols, batteries, paint and anything flammable stay out. Most insurers void cover on the entire unit if prohibited items are found inside it.</p>
        """;
}
