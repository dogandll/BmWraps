using System.Globalization;
using System.Text;
using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class ExtraServiceService : IExtraServiceService
{
    private readonly BmWrapsDbContext _db;

    public ExtraServiceService(BmWrapsDbContext db) => _db = db;

    public async Task<IReadOnlyList<ExtraServiceDto>> ListPublicAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().Where(x => x.IsActive).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ExtraServiceDto>> ListAdminAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        return await Query().ToListAsync(cancellationToken);
    }

    public async Task<ExtraServiceDto?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var key = (slug ?? string.Empty).Trim().ToLowerInvariant();
        return await Query().FirstOrDefaultAsync(x => x.IsActive && x.Slug == key, cancellationToken);
    }

    public async Task<ExtraServiceDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => await Query().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<(bool Success, string? Error)> CreateAsync(ExtraServiceDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var error = Validate(dto, requireImage: true);
        if (error is not null) return (false, error);

        var slug = await UniqueSlugAsync(dto.Slug, dto.Title, null, cancellationToken);
        if (slug is null) return (false, "Başlıktan geçerli bir adres üretilemedi.");

        var order = dto.DisplayOrder > 0
            ? dto.DisplayOrder
            : (await _db.ExtraServices.MaxAsync(x => (int?)x.DisplayOrder, cancellationToken) ?? 0) + 1;

        _db.ExtraServices.Add(new ExtraService
        {
            Title = dto.Title.Trim(),
            Slug = slug,
            BadgeLabel = Clean(dto.BadgeLabel),
            ImagePath = dto.ImagePath.Trim(),
            HeroImagePath = Clean(dto.HeroImagePath),
            Summary = dto.Summary.Trim(),
            DetailText = dto.DetailText.Trim(),
            IncludedItems = NormalizeLines(dto.IncludedItems),
            DisplayOrder = order,
            IsActive = dto.IsActive
        });
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(ExtraServiceDto dto, CancellationToken cancellationToken = default)
    {
        var error = Validate(dto, requireImage: true);
        if (error is not null) return (false, error);

        var entity = await _db.ExtraServices.FirstOrDefaultAsync(x => x.Id == dto.Id, cancellationToken);
        if (entity is null) return (false, "Hizmet bulunamadı.");

        var slug = await UniqueSlugAsync(dto.Slug, dto.Title, dto.Id, cancellationToken);
        if (slug is null) return (false, "Başlıktan geçerli bir adres üretilemedi.");

        entity.Title = dto.Title.Trim();
        entity.Slug = slug;
        entity.BadgeLabel = Clean(dto.BadgeLabel);
        entity.ImagePath = dto.ImagePath.Trim();
        entity.HeroImagePath = Clean(dto.HeroImagePath);
        entity.Summary = dto.Summary.Trim();
        entity.DetailText = dto.DetailText.Trim();
        entity.IncludedItems = NormalizeLines(dto.IncludedItems);
        entity.DisplayOrder = dto.DisplayOrder > 0 ? dto.DisplayOrder : entity.DisplayOrder;
        entity.IsActive = dto.IsActive;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.ExtraServices.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null) return (false, "Hizmet bulunamadı.");

        entity.IsDeleted = true;
        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    public async Task MoveAsync(int id, int direction, CancellationToken cancellationToken = default)
    {
        var items = await _db.ExtraServices
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .ToListAsync(cancellationToken);

        var index = items.FindIndex(x => x.Id == id);
        var target = index + direction;
        if (index < 0 || target < 0 || target >= items.Count)
            return;

        (items[index].DisplayOrder, items[target].DisplayOrder) = (items[target].DisplayOrder, items[index].DisplayOrder);
        if (items[index].DisplayOrder == items[target].DisplayOrder)
        {
            for (var i = 0; i < items.Count; i++)
                items[i].DisplayOrder = i + 1;
            (items[index].DisplayOrder, items[target].DisplayOrder) = (items[target].DisplayOrder, items[index].DisplayOrder);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    private IQueryable<ExtraServiceDto> Query() =>
        _db.ExtraServices.AsNoTracking()
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Id)
            .Select(x => new ExtraServiceDto
            {
                Id = x.Id,
                Title = x.Title,
                Slug = x.Slug,
                BadgeLabel = x.BadgeLabel,
                ImagePath = x.ImagePath,
                HeroImagePath = x.HeroImagePath,
                Summary = x.Summary,
                DetailText = x.DetailText,
                IncludedItems = x.IncludedItems,
                DisplayOrder = x.DisplayOrder,
                IsActive = x.IsActive
            });

    private async Task<string?> UniqueSlugAsync(string? requested, string title, int? excludeId, CancellationToken cancellationToken)
    {
        var baseSlug = Slugify(string.IsNullOrWhiteSpace(requested) ? title : requested);
        if (string.IsNullOrEmpty(baseSlug))
            return null;

        var slug = baseSlug;
        var n = 2;
        while (await _db.ExtraServices.AnyAsync(x => x.Slug == slug && x.Id != excludeId, cancellationToken))
        {
            var suffix = "-" + n++;
            var trimmed = baseSlug.Length + suffix.Length > 160
                ? baseSlug[..(160 - suffix.Length)]
                : baseSlug;
            slug = trimmed + suffix;
        }

        return slug;
    }

    internal static string Slugify(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var lower = value.Trim().ToLower(new CultureInfo("tr-TR"));
        lower = lower
            .Replace('ı', 'i')
            .Replace('ğ', 'g')
            .Replace('ü', 'u')
            .Replace('ş', 's')
            .Replace('ö', 'o')
            .Replace('ç', 'c');

        var builder = new StringBuilder(lower.Length);
        var dash = false;
        foreach (var ch in lower.Normalize(NormalizationForm.FormD))
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            if (ch is >= 'a' and <= 'z' or >= '0' and <= '9')
            {
                builder.Append(ch);
                dash = false;
            }
            else if (!dash && builder.Length > 0)
            {
                builder.Append('-');
                dash = true;
            }
        }

        var slug = builder.ToString().Trim('-');
        return slug.Length <= 160 ? slug : slug[..160].Trim('-');
    }

    private static string? Validate(ExtraServiceDto dto, bool requireImage)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return "Başlık zorunludur.";
        if (dto.Title.Trim().Length > 200)
            return "Başlık en fazla 200 karakter olabilir.";
        if (string.IsNullOrWhiteSpace(dto.Summary))
            return "Kısa açıklama zorunludur.";
        if (dto.Summary.Trim().Length > 600)
            return "Kısa açıklama en fazla 600 karakter olabilir.";
        if (string.IsNullOrWhiteSpace(dto.DetailText))
            return "Detay metni zorunludur.";
        if (dto.DetailText.Trim().Length > 8000)
            return "Detay metni en fazla 8000 karakter olabilir.";
        if ((dto.IncludedItems ?? string.Empty).Length > 2000)
            return "Dahil olanlar en fazla 2000 karakter olabilir.";
        if (requireImage && string.IsNullOrWhiteSpace(dto.ImagePath))
            return "Kart görseli zorunludur.";
        if (!string.IsNullOrWhiteSpace(dto.BadgeLabel) && dto.BadgeLabel.Trim().Length > 20)
            return "Numara en fazla 20 karakter olabilir.";
        return null;
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeLines(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var lines = value
            .Replace("\r\n", "\n")
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return string.Join('\n', lines);
    }

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (await _db.ExtraServices.IgnoreQueryFilters().AnyAsync(cancellationToken))
            return;

        var seeds = new (string Title, string Badge, string Image, string Summary, string Detail, string Included)[]
        {
            (
                "Exterior Hand Wash & Wax",
                "01",
                "/theme/images/services-2/1.webp",
                "Dış yüzeyi boyaya zarar vermeden yıkar, kurulayıp ince bir koruma katmanı bırakırız.",
                "BMWraps atölyesinde dış yıkama, köpüğü sıkıp bırakmak değildir. Yol filmi, böcek izi ve jant tozu boyanın üzerine yapışır. PPF veya cam filmi öncesi bu katman temizlenmezse kaplama düzgün oturmaz.\n\nYüzeyi pH dengeli ürünlerle yıkar, panelleri lekesiz kurularız. İsteyen araçlara wax veya sealant uygularız; suyu iter, günlük kiri azaltır. Seramik ve boya koruma filmi ayrı işlerdir, yıkama onların yerine geçmez.",
                "Kontrollü ön yıkama ve köpük\nJant, eşik ve kapı boşluğu temizliği\nLekesiz kurulama\nİnce wax veya sealant katmanı"
            ),
            (
                "Interior Deep Cleaning",
                "02",
                "/theme/images/services-2/2.webp",
                "Koltuk, halı, tavan ve havalandırma çevresini derinlemesine temizleyip kabini tazeleriz.",
                "İç mekân kaplamanın görünmediği yerdir ama aracın değerini ilk bakışta belli eder. Kum, evcil hayvan tüyü ve klima kokusu zamanla kumaşa ve deriye işler.\n\nDöşemeyi, paspasları ve bagajı vakumlarız. Kumaş ile deri için ayrı ürün kullanır, elektronik ve emniyet kemeri bölgelerine fazla su vermeyiz. İşlem PPF günüyle birlikte planlanabilir; kabin kuruyana kadar camları kısa süre aralık bırakmanızı öneririz.",
                "Derin vakum ve paspas temizliği\nKumaş veya deri bakımı\nTavan, konsol ve kapı cepleri\nCam içi ve koku giderme"
            ),
            (
                "Paint Correction",
                "03",
                "/theme/images/services-2/3.webp",
                "Matlık, hare ve hafif çizikleri polisajla alır, PPF öncesi boyayı düzgün hale getiririz.",
                "Boya düzeltme, kaplama öncesi en kritik hazırlıktır. Hare izleri ve oksitlenmiş vernik, şeffaf filmin altında da görünür. Filmi bozuk yüzeye yapıştırmak hatayı kalıcı hale getirir.\n\nÖnce boya kalınlığını ölçer, panele göre tek veya çok kademeli polisaj seçeriz. Amaç verniği güvenli sınırda düzeltmektir. Derin taş izi her zaman çıkmaz; o durumda PPF veya lokal boya öneririz.",
                "Boya kalınlığı kontrolü\nYüzey temizliği\nMakine ile polisaj\nPanel kontrolü ve teslim notu"
            ),
            (
                "Ceramic Coating Protection",
                "04",
                "/theme/images/services-2/4.webp",
                "Boya veya PPF üzerine hidrofobik seramik katman uygular, parlaklığı ve temizliği uzatırız.",
                "Seramik kaplama, boyanın veya uyguladığımız boya koruma filminin üzerinde duran ince bir tabakadır. Su ve kir daha az tutunur, yıkama kolaylaşır. Taş darbesine karşı asıl kalkan PPF’dir; seramik onun yerine geçmez, üzerine eklenebilir.\n\nUygulama öncesi yüzeyi yağdan arındırır, panel panel sürer ve kürlenme süresine uyarız. İlk günlerde otomatik yıkama ve sert kimyasal önermeyiz. Cam filmi ayrı bir cam işidir, seramik onun yerine kullanılmaz.",
                "Yüzey yağdan arındırma\nSeramik uygulaması\nKürlenme bilgisi\nİlk yıkama takvimi"
            ),
            (
                "Engine Bay Detailing",
                "05",
                "/theme/images/services-2/5.webp",
                "Motor bölgesindeki yağ ve tozu kontrollü temizler, bakım ve ikinci el görünümünü toparlarız.",
                "Motor bölümü vitrin değildir ama serviste ve satışta ilk bakılan yerlerden biridir. Yağ buharı ve toz, hortumların üzerinde mat bir film bırakır.\n\nElektrik aksamını ve açık hava filtrelerini koruyarak düşük basınç ve uygun çözücülerle çalışırız. Sensörlerin üzerine yüksek basınç tutmayız. Amaç showroom parıltısı değil, kontrol edilebilir temiz bir motor bölgesidir. Bu işlem PPF planından bağımsızdır.",
                "Kuru temizlik ve fırçalama\nYağ çözücü uygulama\nDüşük basınçlı durulama\nKoruma ve son kontrol"
            ),
            (
                "Headlight Restoration",
                "06",
                "/theme/images/services-2/6.webp",
                "Matlaşmış far camını açar, gece görüşünü ve aracın ön görünümünü toparlarız.",
                "Sararmış far hem görünümü yaşlandırır hem gece ışığını dağıtır. Far yüzeyini kademeli zımpara ve polisajla açar, ardından UV’ye karşı bir koruma bırakırız.\n\nÇatlak veya içi buğulu farlarda parlatma yetmez; far değişimini söyleriz. Far filmi, taş çarpmasına karşı ayrı bir seçenektir ve restorasyondan sonra düşünülebilir. Cam filmi yan camlar içindir, far camına uygulanmaz.",
                "Yüzey kontrolü ve maskeleme\nKademeli zımpara ve polisaj\nUV koruma katmanı\nIşık ve kenar kontrolü"
            )
        };

        var order = 1;
        foreach (var seed in seeds)
        {
            _db.ExtraServices.Add(new ExtraService
            {
                Title = seed.Title,
                Slug = Slugify(seed.Title),
                BadgeLabel = seed.Badge,
                ImagePath = seed.Image,
                Summary = seed.Summary,
                DetailText = seed.Detail,
                IncludedItems = seed.Included,
                DisplayOrder = order++,
                IsActive = true
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
