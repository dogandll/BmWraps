using BMWraps.Business.Abstract;
using BMWraps.Business.DTOs;
using BMWraps.DataAccess.Context;
using BMWraps.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace BMWraps.Business.Concrete;

public class CorporateContentService : ICorporateContentService
{
    private readonly BmWrapsDbContext _db;
    private readonly IShopContactService _shop;

    public CorporateContentService(BmWrapsDbContext db, IShopContactService shop)
    {
        _db = db;
        _shop = shop;
    }

    public async Task<IReadOnlyList<CorporatePageListItemDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var pages = await _db.CorporatePages.AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

        return pages
            .OrderBy(x => OrderOf(x.Key))
            .Select(x => new CorporatePageListItemDto { Key = x.Key, Title = x.Title })
            .ToList();
    }

    public async Task<CorporatePageDto?> GetForEditAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var page = await LoadAsync(key, cancellationToken);
        return page is null ? null : Map(page, shop: null);
    }

    public async Task<CorporatePageDto?> GetForPublicAsync(string key, CancellationToken cancellationToken = default)
    {
        await EnsureSeedAsync(cancellationToken);
        var page = await LoadAsync(key, cancellationToken);
        if (page is null)
            return null;

        var shop = await _shop.GetAsync(cancellationToken);
        return Map(page, shop);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(CorporatePageDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return (false, "Sayfa başlığı zorunludur.");

        var page = await _db.CorporatePages
            .Include(x => x.Sections)
            .FirstOrDefaultAsync(x => x.Key == dto.Key, cancellationToken);
        if (page is null)
            return (false, "Sayfa bulunamadı.");

        page.Title = dto.Title.Trim();
        page.Subtitle = Clean(dto.Subtitle);
        page.Heading = Clean(dto.Heading);
        page.Intro = Clean(dto.Intro);

        foreach (var section in page.Sections)
            section.IsDeleted = true;

        var order = 1;
        foreach (var incoming in dto.Sections ?? [])
        {
            var heading = Clean(incoming.Heading);
            var body = Clean(incoming.Body);
            if (heading is null && body is null)
                continue;

            page.Sections.Add(new CorporateSection
            {
                Heading = heading,
                Body = body ?? string.Empty,
                DisplayOrder = order++
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
        return (true, null);
    }

    private async Task<CorporatePage?> LoadAsync(string key, CancellationToken cancellationToken)
    {
        return await _db.CorporatePages
            .AsNoTracking()
            .Include(x => x.Sections)
            .FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
    }

    private async Task EnsureSeedAsync(CancellationToken cancellationToken)
    {
        if (await _db.CorporatePages.AnyAsync(cancellationToken))
            return;

        _db.CorporatePages.AddRange(BuildSeed());
        await _db.SaveChangesAsync(cancellationToken);
    }

    private static CorporatePageDto Map(CorporatePage page, ShopContactDto? shop)
    {
        string? Apply(string? value) => shop is null ? value : ApplyTokens(value, shop);

        return new CorporatePageDto
        {
            Id = page.Id,
            Key = page.Key,
            Title = Apply(page.Title) ?? page.Title,
            Subtitle = Apply(page.Subtitle),
            Heading = Apply(page.Heading),
            Intro = Apply(page.Intro),
            Shop = shop,
            Sections = page.Sections
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.DisplayOrder)
                .Select(x => new CorporateSectionDto
                {
                    Id = x.Id,
                    Heading = Apply(x.Heading),
                    Body = Apply(x.Body) ?? string.Empty,
                    DisplayOrder = x.DisplayOrder
                })
                .ToList()
        };
    }

    private static string? ApplyTokens(string? value, ShopContactDto shop)
    {
        if (string.IsNullOrEmpty(value))
            return value;

        return value
            .Replace("{{shopName}}", shop.ShopName, StringComparison.OrdinalIgnoreCase)
            .Replace("{{phone}}", shop.Phone, StringComparison.OrdinalIgnoreCase)
            .Replace("{{email}}", shop.Email, StringComparison.OrdinalIgnoreCase)
            .Replace("{{address}}", shop.Address, StringComparison.OrdinalIgnoreCase)
            .Replace("{{hours}}", shop.WorkingHoursText ?? string.Empty, StringComparison.OrdinalIgnoreCase);
    }

    private static string? Clean(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static int OrderOf(string key) => key switch
    {
        CorporatePage.AboutKey => 0,
        CorporatePage.PrivacyKey => 1,
        CorporatePage.KvkkKey => 2,
        _ => 9
    };

    private static IEnumerable<CorporatePage> BuildSeed()
    {
        yield return Page(CorporatePage.AboutKey, "Hakkımızda", "BMWraps", "Aracınızı Koruyun, Değerini Koruyun",
            """
            BMWraps, boya koruma filmi (PPF) ve cam filmi uygulamalarında hem sıfır hem ikinci el araçlara profesyonel çözümler sunar. Yüksek işçilik standardıyla boyayı çizilme, taş izi ve dış etkenlere karşı korur; cam filmi ile konfor, mahremiyet ve UV koruması sağlar.
            """,
            [
                ("Misyonumuz",
                    """
                    Güvenilir ve özenli araç koruma uygulamaları sunarak her müşterimizin aracına uzun ömürlü değer ve estetik kazandırmak. PPF ve cam filmi sürecinde şeffaf fiyat, temiz işçilik ve kalıcı sonuç hedefleriz. Kaliteli hizmet anlayışımızla araç koruma deneyimini bir adım ileriye taşımak isteriz.
                    """),
                ("Vizyonumuz",
                    """
                    Araç koruma alanında müşteri memnuniyeti ve işçilik kalitesiyle örnek gösterilen; güvenilirliğiyle ayrışan, sürdürülebilir bir uygulama merkezi olmak.
                    """),
                ("Atölyemiz",
                    """
                    Tekliften uygulamaya kadar süreci sizinle paylaşırız. Araç tipi, kaplama bölgesi ve filme göre fiyatı önceden görür, randevunuzu planlar ve uygulamayı atölyemizde tamamlarız.

                    {{shopName}} olarak {{address}} adresinde, {{hours}} saatleri arasında hizmet veririz. Bize {{phone}} numarasından veya {{email}} adresinden ulaşabilirsiniz.
                    """)
            ]);

        yield return Page(CorporatePage.PrivacyKey, "Gizlilik Politikası", null, "Gizlilik Politikası",
            """
            Bu bilgilendirme, 6698 sayılı Kişisel Verilerin Korunması Kanunu’nun 10. maddesi kapsamında ve yasal yükümlülük çerçevesinde hazırlanmıştır.

            Sitemiz üzerinden teklif, randevu veya iletişim formu doldurduğunuzda paylaştığınız bilgiler, veri sorumlusu sıfatıyla {{shopName}} tarafından işlenir. Amacımız size daha doğru bir hizmet sunmak, talebinizi sonuçlandırmak ve gerektiğinde sizinle iletişime geçmektir.
            """,
            [
                ("Kişisel verilerin işlenmesi",
                    """
                    Teklif ve iletişim formlarında ad, telefon, e-posta ve araca ilişkin bilgileriniz istenebilir. Bu veriler; fiyat teklifi hazırlamak, randevu planlamak, talebinize dönüş yapmak, hizmet kalitesini geliştirmek ve yasal yükümlülükleri yerine getirmek için kullanılır.

                    Bilgileriniz, açık bir yasal zorunluluk veya hizmetin ifası için gereken durumlar dışında üçüncü kişilerle pazarlama amacıyla paylaşılmaz. Çalışanlarımız, görevleri sırasında öğrendikleri bilgileri yalnızca işin gereği ve mevzuat kapsamında kullanmayı taahhüt eder.

                    Verileriniz, mevzuatın öngördüğü hallerde yetkili kamu kurumlarına ve hukuki yükümlülük kapsamında denetim ya da teknik hizmet sağlayıcılarına aktarılabilir.
                    """),
                ("Çerezler",
                    """
                    Siteyi daha kolay kullanmanız için tarayıcınıza küçük metin dosyaları (çerez) yazılabilir. Çerezler oturumunuzu hatırlamaya ve sayfaların düzgün çalışmasına yardımcı olur. Zorunlu çerezler dışında, tarayıcı ayarlarınızdan çerezleri silebilir veya engelleyebilirsiniz. Bazı çerezler kapatıldığında teklif sihirbazı veya yönetim girişi gibi işlevler beklenen şekilde çalışmayabilir.

                    Çerezler aracılığıyla toplanan teknik veriler üçüncü kişilere satılmaz.
                    """),
                ("Haklarınız",
                    """
                    Kanunun 11. maddesi uyarınca {{shopName}}’e başvurarak kişisel verilerinizin işlenip işlenmediğini öğrenebilir, işlenmişse buna ilişkin bilgi talep edebilir, işlenme amacını ve amaca uygun kullanılıp kullanılmadığını sorabilirsiniz. Eksik veya yanlış verilerin düzeltilmesini, sebeplerin ortadan kalkması halinde silinmesini ya da anonim hale getirilmesini isteyebilir; kanuna aykırı işleme nedeniyle zarara uğramanız halinde giderim talep edebilirsiniz.

                    Taleplerinizi {{email}} adresine veya iletişim sayfamız üzerinden iletebilirsiniz. Başvurular, talebin niteliğine göre en kısa sürede ve en geç otuz gün içinde sonuçlandırılır.

                    Bu metin, hizmet kapsamı değiştikçe panelden güncellenebilir. Sayfayı kullanmaya devam etmeniz, güncel metni okuduğunuz anlamına gelir.
                    """)
            ]);

        yield return Page(CorporatePage.KvkkKey, "Kişisel Verilerin Korunması", null, "Kişisel Verilerin Korunması",
            """
            Değerli misafirimiz,

            Özel hayatınızın gizliliğine saygı duyuyor ve önemsiyoruz. Bu nedenle 6698 sayılı Kişisel Verilerin Korunması Kanunu kapsamındaki haklarınızı ve verilerinizin nasıl kullanıldığını kısaca açıklamak istiyoruz.
            """,
            [
                ("Veri sorumlusu",
                    """
                    Kanun’da {{shopName}} “veri sorumlusu” sıfatıyla anılır. Veri işleme; kişisel verilerin otomatik yollarla ya da bir veri kayıt sisteminin parçası olmak kaydıyla elde edilmesi, kaydedilmesi, saklanması, güncellenmesi, sınıflandırılması ve mevzuatın izin verdiği kişi ve kurumlarla paylaşılması gibi her türlü işlemi kapsar.
                    """),
                ("Hukuki sebepler",
                    """
                    Teklif, randevu ve uygulama ilişkisi kapsamında verileriniz Kanunun 5. maddesindeki şu sebeplerle işlenebilir: kanunlarda açıkça öngörülmesi; sözleşmenin kurulması veya ifasıyla doğrudan ilgili olması; hukuki yükümlülüğün yerine getirilmesi; bir hakkın tesisi, kullanılması veya korunması; temel hak ve özgürlüklerinize zarar vermemek kaydıyla meşru menfaatimiz için zorunlu olması.

                    Sağlık verisi gibi özel nitelikli veri talep etmeyiz. Böyle bir veri ancak kanunun aradığı açık rıza veya diğer istisnai şartlar varsa işlenir.
                    """),
                ("Verilerinizi neden kullanıyoruz?",
                    """
                    Kimlik ve iletişim bilgilerinizi talebinizi eşleştirmek, size fiyat ve randevu bilgisini iletmek için kaydederiz. Araç tipi ve kaplama tercihleriniz teklifin doğru hesaplanması içindir. Atölye güvenliği için tesisimizde kamera kaydı tutulabilir. Ayrıca yasal yükümlülüklerimizi, randevu ve hizmet kaydımızı yerine getirmek için veriler gerekir.

                    Verileriniz, Kanunun izin verdiği kişi ve kurumlar dışında paylaşılmaz.
                    """),
                ("Kanun kapsamındaki haklarınız",
                    """
                    Başvurarak verilerinizin işlenip işlenmediğini, işlenme amacını ve amacına uygun kullanılıp kullanılmadığını öğrenebilirsiniz. Yurt içinde veya yurt dışında aktarıldığı üçüncü kişileri sorabilir, eksik ya da hatalı işlendiğini düşünüyorsanız düzeltilmesini isteyebilirsiniz. Kanunun 7. maddesindeki şartlar oluştuğunda silinmesini veya yok edilmesini talep edebilir, bu talebin aktarılan üçüncü kişilere bildirilmesini isteyebilirsiniz. Otomatik sistemlerle analiz nedeniyle aleyhinize bir sonuç doğmasına itiraz edebilir; kanuna aykırı kayıt veya kullanım nedeniyle zarara uğrarsanız giderim talep edebilirsiniz.

                    Başvurunuz ek bir maliyete yol açarsa, Kişisel Verileri Koruma Kurulu tarifesindeki ücret istenebilir. Talepleriniz en kısa sürede ve en geç 30 gün içinde sonuçlandırılır.
                    """),
                ("Başvuru",
                    """
                    Haklarınızı kullanmak için {{shopName}}’e yazılı olarak veya {{email}} adresinden başvurabilirsiniz. Kayıtlı elektronik posta, güvenli elektronik imza veya mobil imza gibi Kanunun kabul ettiği diğer yollar da kullanılabilir. Ayrıntılı bilgi için Kişisel Verileri Koruma Kurumu’nun internet sitesine bakabilirsiniz.

                    İletişim: {{address}} · {{phone}} · {{email}}

                    Kişisel veri envanterinde bir değişiklik olduğunda bu bilgilendirme güncellenir.
                    """)
            ]);
    }

    private static CorporatePage Page(
        string key,
        string title,
        string? subtitle,
        string heading,
        string intro,
        IReadOnlyList<(string Heading, string Body)> sections)
    {
        var page = new CorporatePage
        {
            Key = key,
            Title = title,
            Subtitle = subtitle,
            Heading = heading,
            Intro = intro.Trim()
        };

        var order = 1;
        foreach (var (sectionHeading, body) in sections)
        {
            page.Sections.Add(new CorporateSection
            {
                Heading = sectionHeading,
                Body = body.Trim(),
                DisplayOrder = order++
            });
        }

        return page;
    }
}
