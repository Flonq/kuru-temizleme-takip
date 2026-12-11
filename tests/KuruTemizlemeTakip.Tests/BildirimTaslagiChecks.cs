using System.Net;
using System.Net.Http;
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
        dogrula(handler.ModelIstendi && handler.Istek.Contains("test-sohbet", StringComparison.Ordinal) &&
            handler.Istek.Contains("42", StringComparison.Ordinal) &&
            !handler.Istek.Contains("Telefon:", StringComparison.Ordinal) &&
            metin == "Merhaba, 42 numaralı siparişiniz hazır.", "AI servisi yerel modelden dönen taslağı kullanır");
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
                Content = new StringContent("""{"choices":[{"message":{"content":"Merhaba, 42 numaralı siparişiniz hazır."}}]}""")
            };
        }
    }
}
