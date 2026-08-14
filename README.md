# Pixel Pivot BD — Moving & Shifting Company Landing Page

A premium, conversion-focused, fully responsive landing page with a complete administration
panel. Built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core (Code First)**,
**SQL Server**, **Bootstrap 5**, **jQuery**, **Clean Architecture** and **SOLID** principles.

Every word, price, image, colour and link on the public site is stored in the database and
editable from the admin panel — the same application can be re-branded for healthcare,
education, construction, real estate, law, finance, travel, e-commerce, restaurants,
technology, agencies or manufacturing without touching a line of code.

---

## Table of Contents

1. [Feature Overview](#1-feature-overview)
2. [Architecture](#2-architecture)
3. [Prerequisites](#3-prerequisites)
4. [Quick Start (Local)](#4-quick-start-local)
5. [Database Commands](#5-database-commands)
6. [Docker & Docker Compose](#6-docker--docker-compose)
7. [Configuration Reference](#7-configuration-reference)
8. [Application URLs](#8-application-urls)
9. [Default Credentials](#9-default-credentials)
10. [Project Structure](#10-project-structure)
11. [3D Animation System](#11-3d-animation-system)
12. [SEO & Performance](#12-seo--performance)
13. [Security](#13-security)
14. [Production Deployment](#14-production-deployment)
15. [Troubleshooting](#15-troubleshooting)
16. [User Manual](#16-user-manual)

---

## 1. Feature Overview

### Public landing page — 17 sections

| Section | Highlights |
|---|---|
| Urgency banner | Dismissible offer bar with a live countdown to expiry |
| Sticky navigation | Glassmorphism header, smooth scroll, active-section spy, mobile drawer |
| Hero | Auto-rotating slides, image **or** video background, dual CTAs, rating, trust badges, 3D parallax artwork |
| Statistics strip | Animated count-up counters on a gradient card |
| About | Depth-stacked 3D photo cluster, differentiators, brochure download |
| Core services | Pointer-tilt 3D cards, icons, bullets, prices, detail pages |
| Why choose us | Glassmorphism cards on a dark gradient |
| Features & benefits | Benefit grid beside a rotating 3D cube |
| Work process | Connected timeline with flipping numbered medallions |
| Mid-page CTA | Always-on conversion band |
| Pricing | Comparison table, highlighted recommended plan, struck-through discounts |
| Portfolio | Filterable gallery, hover overlays, case-study pages |
| Before & after | Drag-to-compare sliders (auto-appears when both images exist) |
| Testimonials | Review carousel with star ratings and photos |
| Team | 3D flip cards revealing bio and social links |
| Client logos | Infinite marquee, pauses on hover |
| Certifications & awards | Credibility grid |
| FAQ | Single-open accordion, also emitted as `FAQPage` structured data |
| Blog | Latest 3 on the landing page, full archive with search and categories |
| Contact | 10-field validated form, business hours, social links, embedded Google Map |
| Footer | Company summary, link columns, newsletter, social icons, legal links |
| Floating actions | WhatsApp, Call Now, Live Chat, Back-to-Top |
| Exit-intent popup | Discount offer with a short lead form |

### Admin panel

- **Analytics dashboard** — 6 KPI tiles, 30-day lead and traffic trends, breakdowns by source, status, page and device, conversion rate
- **Lead inbox** — filter by term/status/source/read state, 7-stage pipeline, internal notes, one-click call/email/WhatsApp, filtered CSV export
- **15 content managers** — full CRUD with drag-to-reorder, show/hide toggles, search and pagination
- **Media library** — foldered uploads with previews, one-click URL copy, type and size validation
- **Live theming** — brand colours and Google Fonts applied site-wide with no rebuild
- **SEO manager** — per-route meta, Open Graph, Twitter Cards, canonical URLs, custom JSON-LD
- **Newsletter subscribers** — searchable list with CSV export
- **Error log** — recorded exceptions with full stack traces (Administrator only)
- **Roles** — `Administrator` and `Editor`

---

## 2. Architecture

Clean Architecture with strictly inward-pointing dependencies:

```
┌─────────────────────────────────────────────────────────────┐
│  PixelPivotBD.Web            MVC controllers, Razor views,   │
│                              Areas/Admin, middleware          │
├─────────────────────────────────────────────────────────────┤
│  PixelPivotBD.Infrastructure DbContext, Identity, EF Core    │
│                              repositories, UnitOfWork,        │
│                              file storage, seeding            │
├─────────────────────────────────────────────────────────────┤
│  PixelPivotBD.Application    DTOs, service interfaces &       │
│                              implementations, Result<T>       │
├─────────────────────────────────────────────────────────────┤
│  PixelPivotBD.Domain         Entities, enums, repository      │
│                              interfaces  (zero dependencies)  │
└─────────────────────────────────────────────────────────────┘
```

**Domain** knows nothing. **Application** depends only on Domain. **Infrastructure** implements
Domain's interfaces. **Web** composes everything at startup.

### SOLID in practice

| Principle | Where |
|---|---|
| **S**ingle responsibility | One service per concern — `LeadService`, `AnalyticsService`, `SitemapService`, `ErrorLogService`, `FileStorageService` |
| **O**pen/closed | Adding a manageable content type = a 4-line controller + 2 views; no existing code changes |
| **L**iskov substitution | Every `IRepository<T>` implementation is interchangeable; `AdminContentController<T>` works with any `BaseEntity` |
| **I**nterface segregation | Narrow, purpose-built interfaces rather than one god-interface |
| **D**ependency inversion | Application depends on `IRepository<T>` / `IUnitOfWork` declared in Domain, never on EF Core |

### Patterns used

Repository, Unit of Work, Dependency Injection, Options, Result object, generic base
controller, open-generic service registration (`IContentService<>` covers ~20 entities from one
implementation), and cache-aside for the landing-page model.

---

## 3. Prerequisites

**Local development**

| Requirement | Version |
|---|---|
| .NET SDK | 10.0 or later |
| SQL Server | LocalDB, Express, Developer, or a remote instance |
| dotnet-ef tool | 10.x (`dotnet tool install --global dotnet-ef`) |

**Docker route** — Docker Desktop / Docker Engine with Compose v2. Nothing else needed.

Verify:

```bash
dotnet --version          # expect 10.x
sqllocaldb info           # Windows: expect MSSQLLocalDB
docker --version
```

---

## 4. Quick Start (Local)

```bash
# 1. Restore and build
dotnet restore
dotnet build

# 2. Start SQL Server LocalDB (Windows only; skip for a full SQL Server instance)
sqllocaldb start MSSQLLocalDB

# 3. Run — migrations apply and demo content seeds automatically on first start
dotnet run --project src/PixelPivotBD.Web
```

Open **<https://localhost:7080>** (or **<http://localhost:5080>**).

> On first run the application creates the `PixelPivotBD` database, applies all migrations and
> seeds ~95 rows of production-shaped demo content plus the administrator account. Subsequent
> runs only apply new migrations — seeding is skipped for any table that already has rows, so
> your edits are never overwritten.

### Run on a specific URL

```bash
dotnet run --project src/PixelPivotBD.Web --urls "http://localhost:5080"
```

### Watch mode (hot reload)

```bash
dotnet watch --project src/PixelPivotBD.Web run
```

---

## 5. Database Commands

The project uses **EF Core Code First**. The migration lives in
`src/PixelPivotBD.Infrastructure/Data/Migrations`.

### Install the EF tool (once)

```bash
dotnet tool install --global dotnet-ef
dotnet tool update  --global dotnet-ef     # if already installed
```

### Create the database

The database is created automatically on first run. To create it explicitly without starting
the site:

```bash
dotnet ef database update --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### Add a migration after changing an entity

```bash
dotnet ef migrations add DescriptiveNameHere --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web --output-dir Data/Migrations
```

### Apply migrations

```bash
dotnet ef database update --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### Roll back to a specific migration

```bash
dotnet ef database update InitialCreate --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### Remove the last (unapplied) migration

```bash
dotnet ef migrations remove --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### List migrations

```bash
dotnet ef migrations list --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### Generate a deployment SQL script (recommended for production)

```bash
# Full script, safe to run against an empty or existing database
dotnet ef migrations script --idempotent --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web --output ./deploy/migrate.sql
```

### Drop the database (destroys all data)

```bash
dotnet ef database drop --force --project src/PixelPivotBD.Infrastructure --startup-project src/PixelPivotBD.Web
```

### Create the database manually with T-SQL

If your DBA requires the database to exist before the application connects:

```sql
IF DB_ID('PixelPivotBD') IS NULL
BEGIN
    CREATE DATABASE [PixelPivotBD]
    COLLATE SQL_Latin1_General_CP1_CI_AS;
END
GO

ALTER DATABASE [PixelPivotBD] SET RECOVERY SIMPLE;
GO

-- Least-privilege application login
IF SUSER_ID('ppbd_app') IS NULL
    CREATE LOGIN [ppbd_app] WITH PASSWORD = 'Ch4nge-Me!2026';
GO

USE [PixelPivotBD];
GO

IF USER_ID('ppbd_app') IS NULL
    CREATE USER [ppbd_app] FOR LOGIN [ppbd_app];
GO

ALTER ROLE db_datareader ADD MEMBER [ppbd_app];
ALTER ROLE db_datawriter ADD MEMBER [ppbd_app];
-- Required only while AutoMigrateOnStartup is true:
ALTER ROLE db_ddladmin  ADD MEMBER [ppbd_app];
GO
```

Then apply the schema with `dotnet ef database update` or the generated `migrate.sql`.

### Database schema (24 tables + 7 Identity tables)

| Group | Tables |
|---|---|
| Configuration | `SiteSettings`, `SeoSettings` |
| Page content | `HeroBanners`, `Services`, `WhyChooseUsItems`, `FeatureItems`, `ProcessSteps`, `BusinessStatistics`, `TrustBadges`, `PricingPlans`, `PortfolioItems`, `Testimonials`, `TeamMembers`, `Faqs`, `ClientLogos`, `Certifications`, `BlogPosts` |
| Business info | `BusinessHours`, `SocialLinks` |
| Operations | `Leads`, `NewsletterSubscribers`, `MediaAssets`, `PageVisits`, `ErrorLogs` |
| Identity | `Users`, `Roles`, `UserRoles`, `UserClaims`, `UserLogins`, `UserTokens`, `RoleClaims` |

Every content table inherits `Id`, `IsActive`, `IsDeleted`, `DisplayOrder`, `CreatedAtUtc`,
`CreatedBy`, `UpdatedAtUtc`, `UpdatedBy`, with a global soft-delete query filter and indexes on
the columns the site sorts and filters by.

---

## 6. Docker & Docker Compose

### One command to run everything

```bash
# Copy and edit the environment file first
cp .env.example .env

# Build and start SQL Server + the web application
docker compose up -d --build
```

Open **<http://localhost:8080>**.

The web container waits for SQL Server's health check to pass, then applies migrations and
seeds automatically.

### Everyday commands

```bash
docker compose logs -f web           # follow application logs
docker compose logs -f db            # follow database logs
docker compose ps                    # container status and health
docker compose restart web           # restart just the app
docker compose exec web sh           # shell into the app container
docker compose down                  # stop, keep the database volume
docker compose down -v               # stop and DELETE all data
docker compose up -d --build web     # rebuild after a code change
```

### Connect to the containerised database

```bash
docker compose exec db /opt/mssql-tools18/bin/sqlcmd \
  -S localhost -U sa -P "$DB_PASSWORD" -C \
  -Q "SELECT name FROM sys.databases"
```

From the host, connect any SQL client to `localhost,1433` with user `sa`.

### Build the image on its own

```bash
docker build -t pixelpivotbd/web:latest .

docker run -d --name ppbd -p 8080:8080 \
  -e ConnectionStrings__DefaultConnection="Server=host.docker.internal,1433;Database=PixelPivotBD;User Id=sa;Password=YourPassword;TrustServerCertificate=True;Encrypt=False" \
  pixelpivotbd/web:latest
```

### Image notes

- Multi-stage build: SDK for compile, `aspnet:10.0` runtime for the final image
- Runs as a **non-root** user (`appuser`, uid 1001)
- Uploads and documents live on named volumes, so they survive container rebuilds
- `HEALTHCHECK` hits `/health` every 30 seconds

### Health endpoints

| Endpoint | Checks | Use for |
|---|---|---|
| `/health` | Process is alive (no database call) | Liveness probe |
| `/health/ready` | Process **and** database reachable | Readiness probe / load-balancer |

Liveness deliberately does not touch the database, so a database blip does not cause an
orchestrator to kill otherwise-healthy containers.

---

## 7. Configuration Reference

Set via `appsettings.json`, environment variables, or `.env` for Compose. Environment
variables use `__` (double underscore) as the nesting separator.

| Key | Default | Purpose |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | LocalDB | SQL Server connection string |
| `Database:AutoMigrateOnStartup` | `true` | Apply migrations and seed on start. Set `false` when a release pipeline runs migrations. |
| `Database:EnableDetailedErrors` | `false` | Verbose EF errors. **Never enable in production** — it logs parameter values. |
| `SeedAdmin:Email` | `admin@pixelpivotbd.com` | Administrator created on first run |
| `SeedAdmin:Password` | `Admin@12345` | **Change immediately.** |
| `SiteOptions:BaseUrl` | `https://localhost:7080` | Public base URL for sitemap and canonicals |

Example for production:

```bash
export ConnectionStrings__DefaultConnection="Server=sql.internal;Database=PixelPivotBD;User Id=ppbd_app;Password=…;TrustServerCertificate=False;Encrypt=True"
export Database__AutoMigrateOnStartup=false
export SeedAdmin__Email="ops@yourcompany.com"
export SeedAdmin__Password="a-long-unique-password"
export ASPNETCORE_ENVIRONMENT=Production
```

For local secrets, prefer the .NET secret manager over editing `appsettings.json`:

```bash
cd src/PixelPivotBD.Web
dotnet user-secrets init
dotnet user-secrets set "SeedAdmin:Password" "your-strong-password"
```

---

## 8. Application URLs

| URL | Description |
|---|---|
| `/` | Landing page |
| `/services/{slug}` | Service detail page |
| `/portfolio/{slug}` | Project case study |
| `/blog` | Blog archive with search and category filters |
| `/blog/{slug}` | Article |
| `/privacy-policy` | Privacy policy |
| `/terms` | Terms of service |
| `/documentation` | **In-app user manual (A–Z operating guide)** |
| `/sitemap.xml` | Auto-generated sitemap |
| `/robots.txt` | Auto-generated robots file |
| `/health`, `/health/ready` | Health probes |
| `/account/login` | Admin sign-in |
| `/admin` | Admin dashboard |
| `/admin/leads` | Lead inbox |
| `/admin/settings` | Site settings and branding |
| `/admin/media` | Media library |
| `/admin/seo` | SEO settings |

---

## 9. Default Credentials

```
Email:    admin@pixelpivotbd.com
Password: Admin@12345
```

> **Change this before the site is reachable from the internet.** Sign in, open the account
> menu in the top-right, choose *Change Password*. Alternatively set `SeedAdmin:Email` and
> `SeedAdmin:Password` **before** the first run so the default is never created.

---

## 10. Project Structure

```
.
├── Dockerfile                      Multi-stage production image
├── docker-compose.yml              SQL Server + web application
├── .env.example                    Compose environment template
├── PixelPivotBD.slnx
└── src
    ├── PixelPivotBD.Domain
    │   ├── Common/BaseEntity.cs            Auditing, soft delete, ordering
    │   ├── Entities/                       24 entities
    │   ├── Enums/
    │   └── Interfaces/                     IRepository<T>, IUnitOfWork
    │
    ├── PixelPivotBD.Application
    │   ├── Common/Result.cs                Result<T>, PagedResult<T>
    │   ├── DTOs/                           View models, form DTOs, dashboard DTO
    │   ├── Interfaces/                     Service contracts
    │   ├── Services/                       Landing, Lead, Newsletter, Analytics,
    │   │                                   Content<T>, Sitemap, ErrorLog
    │   └── DependencyInjection.cs
    │
    ├── PixelPivotBD.Infrastructure
    │   ├── Data/ApplicationDbContext.cs    Code First, global filters, indexes
    │   ├── Data/DbSeeder.cs                Migrations + demo content
    │   ├── Data/Migrations/                EF Core migrations
    │   ├── Identity/ApplicationUser.cs
    │   ├── Repositories/                   Repository<T>, UnitOfWork
    │   ├── Services/FileStorageService.cs
    │   └── DependencyInjection.cs
    │
    └── PixelPivotBD.Web
        ├── Program.cs                      Composition root and pipeline
        ├── Controllers/                    Home, Blog, Seo, Error, Account
        ├── Areas/Admin/                    Admin controllers and views
        ├── Middleware/                     Error logging, security headers, analytics
        ├── Models/                         View models and Razor helpers
        ├── Views/                          Layout, sections, pages
        └── wwwroot/
            ├── css/site.css                Design system (~2,000 lines)
            ├── css/admin.css               Admin panel styling
            ├── css/docs.css                User-manual styling
            ├── js/site.js                  3D engine, forms, sliders, counters
            ├── js/admin.js                 CRUD, drag-reorder, uploads
            └── images/                     Vector placeholder artwork
```

---

## 11. 3D Animation System

All effects are CSS transforms plus a small amount of vanilla JavaScript — **no Three.js, no
GSAP, no WebGL**. Total animation payload is a few kilobytes.

| Effect | Implementation | Where |
|---|---|---|
| Pointer tilt | `rotateX/rotateY` driven by pointer position, updated in `requestAnimationFrame`; children lift on `translateZ` | Service, feature, certification, why-choose-us and project cards |
| Specular gloss | Radial gradient that tracks the pointer across the card face | All tilt cards |
| Photo lift | `scale + translateZ` on hover with a blurred depth shadow beneath | Every content image |
| Card flip | `rotateY(180deg)` on a `preserve-3d` container, front/back `backface-visibility: hidden` | Team members |
| Hero parallax | Layers translate at depth-scaled rates from pointer position | Hero artwork and floating badges |
| Scroll parallax | Layer offset computed from viewport progress | Decorative layers |
| Depth stack | Two images at different `translateZ` values that converge on hover | About section |
| Rotating cube | Six faces positioned with `rotateY/rotateX + translateZ(42px)` | Features section |
| Flipping medallion | `rotateY(180deg) translateZ(20px)` revealing the step icon | Work process |
| Float | Keyframed `translate3d + rotateX/rotateY` loop | Trust badges, hero art |
| Reveal on scroll | `IntersectionObserver` with staggered delays | Every section |
| Counters | `requestAnimationFrame` with easeOutExpo | Statistics strip |
| Comparison slider | `clip-path: inset()` driven by pointer/touch | Before & after |

### Accessibility and performance guarantees

- Everything is disabled under `prefers-reduced-motion: reduce`
- Pointer-driven effects are skipped entirely on coarse pointers (touch), where they would fight scrolling
- Only `transform` and `opacity` are animated, so effects stay on the compositor
- All effects can be switched off from **Admin → Site Settings → 3D effects**
- Keyboard users get the same depth cues via `:focus-within`

---

## 12. SEO & Performance

### Generated automatically from your content

- **Schema.org JSON-LD `@graph`** — `MovingCompany`/LocalBusiness with address, geo coordinates, opening hours and `sameAs` links; `WebSite` with `SearchAction`; `FAQPage`; individual `Review` entries; `AggregateRating`; `OfferCatalog` of services; `BreadcrumbList`; and `BlogPosting` on article pages
- **`/sitemap.xml`** — rebuilt from live pages, services, projects and posts with `lastmod`, `changefreq` and `priority`
- **`/robots.txt`** — points crawlers at the sitemap, excludes `/admin` and `/account`
- **Open Graph** and **Twitter Card** tags on every page, editable per route
- **Canonical URLs** on every page

### Core Web Vitals work already done

| Technique | Detail |
|---|---|
| LCP | Hero image `preload`ed with `fetchpriority="high"`; fonts load non-blocking |
| CLS | Explicit `width`/`height` on images, `aspect-ratio` on media containers |
| INP | Throttled/rAF-batched scroll and pointer handlers; compositor-only animations |
| Transfer | Brotli + Gzip on HTML, CSS, JS, JSON and SVG |
| Caching | 1-year `max-age` on static assets with `asp-append-version` cache-busting |
| Server render | Whole landing model cached in memory for 10 minutes; invalidated on any admin save |
| Images | Lazy loading below the fold, `decoding="async"`, WebP/AVIF accepted on upload |

### Accessibility (WCAG)

Skip link, full keyboard operability with visible focus rings, semantic landmarks, descriptive
alt text, `aria-hidden` on decorative graphics, real form labels with announced errors,
AA-targeted contrast with a stronger palette under `prefers-contrast: more`.

---

## 13. Security

| Area | Measure |
|---|---|
| CSRF | `AutoValidateAntiforgeryToken` on every non-GET request, globally |
| Authentication | ASP.NET Core Identity, HttpOnly + SameSite cookies, 8-hour sliding expiry |
| Brute force | Account lockout for 15 minutes after 5 failed attempts |
| Passwords | 8+ characters requiring upper, lower, digit and symbol |
| Authorisation | Role-based (`Administrator`, `Editor`) on every admin action |
| Headers | CSP, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`, `Cross-Origin-Opener-Policy`, HSTS with preload |
| Input validation | Data annotations plus client-side validation on every form |
| SQL injection | EF Core parameterised queries throughout; no string-concatenated SQL |
| Spam | Off-screen honeypot field and a 2-minute duplicate-submission throttle |
| Uploads | Extension allow-list, folder allow-list, 10 MB cap, server-generated filenames |
| Transport | HTTPS redirection, HSTS, `X-Forwarded-*` honoured behind a proxy |
| Errors | Persisted to the database for admins; never surfaced to visitors |

### Production hardening checklist

- [ ] Change the seeded administrator password
- [ ] Set `Database:EnableDetailedErrors` to `false`
- [ ] Set `Database:AutoMigrateOnStartup` to `false` and run migrations from the pipeline
- [ ] Use a least-privilege SQL login (see section 5), not `sa`
- [ ] Terminate TLS at the proxy and enable `Encrypt=True` on the connection string
- [ ] Restrict `AllowedHosts` in `appsettings.json` to your real domains
- [ ] Do not publish port 1433 in `docker-compose.yml`
- [ ] Take regular database backups

---

## 14. Production Deployment

### Publish a self-contained folder

```bash
dotnet publish src/PixelPivotBD.Web -c Release -o ./publish
```

### IIS (Windows Server)

1. Install the **ASP.NET Core Hosting Bundle** for .NET 10.
2. Create a site pointing at `./publish`, with the app pool set to **No Managed Code**.
3. Set environment variables (connection string, `ASPNETCORE_ENVIRONMENT=Production`) on the app pool.
4. Grant the app pool identity write access to `wwwroot/uploads`.

### Linux + systemd behind nginx

```ini
# /etc/systemd/system/pixelpivotbd.service
[Unit]
Description=Pixel Pivot BD Landing Page
After=network.target

[Service]
WorkingDirectory=/var/www/pixelpivotbd
ExecStart=/usr/bin/dotnet /var/www/pixelpivotbd/PixelPivotBD.Web.dll
Restart=always
RestartSec=10
User=www-data
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000

[Install]
WantedBy=multi-user.target
```

```nginx
server {
    listen 443 ssl http2;
    server_name yourdomain.com;

    location / {
        proxy_pass         http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header   Upgrade $http_upgrade;
        proxy_set_header   Connection keep-alive;
        proxy_set_header   Host $host;
        proxy_set_header   X-Real-IP $remote_addr;
        proxy_set_header   X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header   X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

The application already calls `UseForwardedHeaders()`, so client IPs and the HTTPS scheme are
correct behind this proxy.

### Docker in production

```bash
docker compose -f docker-compose.yml up -d --build
```

Remove the `db` service's published port, point `ConnectionStrings__DefaultConnection` at a
managed SQL Server (Azure SQL, RDS), and terminate TLS at your load balancer.

---

## 15. Troubleshooting

| Problem | Fix |
|---|---|
| `Cannot open database "PixelPivotBD"` | SQL Server is not running, or the connection string is wrong. Start LocalDB with `sqllocaldb start MSSQLLocalDB`. |
| `A network-related or instance-specific error` | Verify the server name. For Docker use `Server=db,1433`, not `localhost`. |
| `Login failed for user 'sa'` | The password does not meet SQL Server complexity rules, or `.env` and the running container disagree. Run `docker compose down -v` and start again. |
| Migration fails with "already exists" | The database has the tables but not the `__EFMigrationsHistory` rows. Drop and recreate, or generate an idempotent script. |
| `Your startup project doesn't reference Microsoft.EntityFrameworkCore.Design` | Run `dotnet add src/PixelPivotBD.Web package Microsoft.EntityFrameworkCore.Design`. |
| Port already in use | Change the port: `dotnet run --urls "http://localhost:5099"`, or `WEB_PORT` in `.env`. |
| Build fails: file locked by `PixelPivotBD.Web` | The site is still running. Stop it (`Ctrl+C`) or `taskkill /F /IM PixelPivotBD.Web.exe`. |
| Forms return "Your session expired" | The page was open too long and the antiforgery token expired. Refresh and resubmit. |
| Admin changes do not appear on the site | The landing model is cached for 10 minutes but every admin save invalidates it. Hard-refresh with `Ctrl+F5`. |
| Images are broken | Confirm the file exists in **Admin → Media Library** and that the path in the content field matches. |
| Compose: web starts before the database is ready | Already handled by the health check and `depends_on: condition: service_healthy`. If it still happens, raise the health check's `start_period`. |

---

## 16. User Manual

A complete, non-technical **A-to-Z operating manual** is built into the application at:

**`/documentation`**

It covers, in 23 sections: what the application is, a 5-minute quick start, signing in and
security, an admin panel tour, managing leads, subscribers, reading the dashboard, how every
content screen works, per-screen guides for hero banners, services, pricing, portfolio,
testimonials, team, clients, blog and media, site settings and branding, SEO and social
sharing, the marketing and conversion tools, the 3D animation system, a complete feature
reference, accessibility and performance notes, troubleshooting, and an administrator FAQ.

It is linked from the site footer, from the admin sidebar and from the account menu, and it is
print-friendly if you need a paper copy.

---

## Licence & Credits

Built with ASP.NET Core, Entity Framework Core, Bootstrap 5, Bootstrap Icons, jQuery and
Google Fonts (Sora + Inter). All placeholder artwork is generated vector SVG produced for this
project, so the repository ships with no third-party image licensing obligations. Replace it
with your own photography from the admin Media Library.
