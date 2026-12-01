using System;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ET
{
    public static class AptoidePurchaseValidator
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };

        public static async Task ValidateAsync(string product, string token, string order)
        {
            string url = "https://api.catappult.io/productv2/8.20250505/google/inapp/v3/applications/" +
                AptoidePaymentConfig.PackageName + "/purchases/products/" + Uri.EscapeDataString(product) +
                "/tokens/" + Uri.EscapeDataString(token);
            using (HttpResponseMessage response = await Client.GetAsync(url))
            {
                response.EnsureSuccessStatusCode();
                ValidateResponse(await response.Content.ReadAsStringAsync(), product, token, order);
            }
        }

        public static void ValidateResponse(string json, string product, string token, string order)
        {
            if (!AptoidePaymentConfig.TryGetRechargeAmount(product, out _) ||
                string.IsNullOrWhiteSpace(token) || token.Length > 1024 ||
                string.IsNullOrWhiteSpace(order) || order.Length > 160)
                throw new InvalidDataException("Invalid Aptoide purchase parameters.");

            using (JsonDocument document = JsonDocument.Parse(json))
            {
                JsonElement root = document.RootElement;
                if (!root.TryGetProperty("purchaseState", out JsonElement state) || !state.TryGetInt32(out int value) || value != 0 ||
                    !Matches(root, "productId", product) || !Matches(root, "purchaseToken", token) ||
                    !Matches(root, "developerPayload", order) ||
                    !root.TryGetProperty("orderId", out JsonElement orderId) || orderId.ValueKind != JsonValueKind.String ||
                    string.IsNullOrWhiteSpace(orderId.GetString()))
                    throw new InvalidDataException("Aptoide purchase is unpaid, cancelled or does not match the server order.");
            }
        }

        private static bool Matches(JsonElement root, string name, string expected)
        {
            return root.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String &&
                string.Equals(value.GetString(), expected, StringComparison.Ordinal);
        }
    }
}
