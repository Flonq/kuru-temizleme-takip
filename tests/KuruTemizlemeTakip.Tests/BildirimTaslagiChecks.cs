using System.Net;
using System.Net.Http;
using System.Text.Json;
using KuruTemizlemeTakip.Services;

internal static class BildirimTaslagiChecks
{
    public static void Run(Action<bool, string> dogrula)
    {
        using var handler = new ModelHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1:1234/v1/") };
        var servis = new BildirimTaslagiService(http, null);
        string metin = servis.OlusturAsync(42, "Hazır", new DateOnly(2026, 12, 15), CancellationToken.None)
            .GetAwaiter().GetResult();
        using var istek = JsonDocument.Parse(handler.Istek);
        var govde = istek.RootElement;
        dogrula(handler.ModelIstendi && govde.GetProperty("model").GetString() == "test-sohbet" &&
            govde.GetProperty("max_tokens").GetInt32() == 850, "AI servisi sohbet modeli için 850 token ister");
        var mesajlar = govde.GetProperty("messages");
        var siparisMesaji = mesajlar[1];
        dogrula(mesajlar.GetArrayLength() == 2 && siparisMesaji.GetProperty("role").GetString() == "user" &&
            siparisMesaji.GetProperty("content").GetString() == "Sipariş: #42\nDurum: Hazır\nPlanlanan teslim: 15.12.2026",
            "AI isteğinde yalnızca sipariş numarası, durum ve planlanan tarih bulunur");
        dogrula(metin == "Merhaba, 42 numaralı siparişiniz hazır.", "AI servisi yalnızca modelin müşteri mesajını kullanır");
    }

    private sealed class ModelHandler : HttpMessageHandler
    {
        public bool ModelIstendi { get; private set; }
        public string Istek { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get && request.RequestUri?.AbsolutePath == "/v1/models")
            {
                ModelIstendi = true;
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("""{"data":[{"id":"text-embedding-test"},{"id":"test-sohbet"}]}""")
                };
            }
            if (request.Method != HttpMethod.Post || request.RequestUri?.AbsolutePath != "/v1/chat/completions")
                throw new InvalidOperationException("Beklenmeyen model isteği.");
            Istek = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"choices":[{"message":{"reasoning_content":"Müşteriye gösterilmemeli","content":"Merhaba, 42 numaralı siparişiniz hazır."}}]}""")
            };
        }
    }
}
