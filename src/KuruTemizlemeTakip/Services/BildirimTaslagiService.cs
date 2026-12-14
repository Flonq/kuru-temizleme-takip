using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace KuruTemizlemeTakip.Services;

public interface IBildirimTaslagiService
{
    Task<string> OlusturAsync(int siparisNo, string durum, DateOnly planlananTeslim,
        CancellationToken iptal);
}

public sealed class BildirimTaslagiService : IBildirimTaslagiService
{
    private static readonly HttpClient YerelIstemci = new(new HttpClientHandler { UseProxy = false,
        AllowAutoRedirect = false })
    {
        BaseAddress = new Uri("http://127.0.0.1:1234/v1/"),
        Timeout = TimeSpan.FromSeconds(90)
    };

    private readonly HttpClient _http;
    private readonly string? _model;

    public BildirimTaslagiService() : this(YerelIstemci,
        Environment.GetEnvironmentVariable("KURU_TEMIZLEME_AI_MODEL")) { }

    public BildirimTaslagiService(HttpClient http, string? model)
    {
        _http = http;
        _model = model?.Trim();
    }

    public async Task<string> OlusturAsync(int siparisNo, string durum, DateOnly planlananTeslim,
        CancellationToken iptal)
    {
        string model = string.IsNullOrWhiteSpace(_model) ? await ModeliBulAsync(iptal) : _model;
        var istek = new
        {
            model,
            temperature = 0.2,
            max_tokens = 850,
            stream = false,
            messages = new[]
            {
                new { role = "system", content = "Bir kuru temizleme işletmesi adına Türkçe müşteri mesajı yaz. " +
                    "Yalnızca aşağıdaki biçimdeki kısa ve nazik mesajı döndür. Mesajı sadece verilen sipariş bilgilerine dayandır. " +
                    "İlk cümle: Merhaba, {sipariş numarası} numaralı siparişinizin durumu: {durum}. " +
                    "Durum Hazır veya Teslim edildi ise burada bitir. Diğer durumlarda ikinci cümle: Planlanan teslim tarihi: {tarih}. " +
                    "Yer tutucuların yerine verilen numarayı, durumu ve gerekiyorsa tarihi aynen yaz. " +
                    "Başka cümle, teslim alma yöntemi, mağazaya gelme yönlendirmesi, adres veya kesin teslim sözü ekleme." },
                new { role = "user", content =
                    $"Sipariş: #{siparisNo}\nDurum: {durum}\nPlanlanan teslim: {planlananTeslim:dd.MM.yyyy}" }
            }
        };
        using var response = await _http.PostAsJsonAsync("chat/completions", istek, iptal);
        response.EnsureSuccessStatusCode();
        var sonuc = await response.Content.ReadFromJsonAsync<ChatSonucu>(cancellationToken: iptal);
        string? metin = sonuc?.Choices?.FirstOrDefault()?.Message?.Content?.Trim();
        if (string.IsNullOrWhiteSpace(metin) || metin.Length > 1000)
            throw new InvalidOperationException("Model kullanılabilir bir mesaj taslağı döndürmedi.");
        return metin;
    }

    private async Task<string> ModeliBulAsync(CancellationToken iptal)
    {
        using var sonuc = await _http.GetFromJsonAsync<JsonDocument>("models", iptal);
        if (sonuc is null || !sonuc.RootElement.TryGetProperty("data", out var liste) ||
            liste.ValueKind != JsonValueKind.Array)
            throw new InvalidOperationException("LM Studio model listesi okunamadı.");
        var secenekler = liste.EnumerateArray()
            .Select(model => model.TryGetProperty("id", out var id) ? id.GetString() : null)
            .Where(id => !string.IsNullOrWhiteSpace(id) &&
                !id.Contains("embed", StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (secenekler.Count != 1)
            throw new InvalidOperationException(secenekler.Count == 0
                ? "LM Studio'da bir sohbet modeli yükleyin."
                : "Birden çok model var. KURU_TEMIZLEME_AI_MODEL ile sohbet modelini seçin.");
        return secenekler[0]!;
    }

    private sealed record ChatSonucu(ChatSecenegi[]? Choices);
    private sealed record ChatSecenegi(ChatMesaji? Message);
    private sealed record ChatMesaji(string? Content);
}
