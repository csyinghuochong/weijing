using System;

namespace ET
{
    public static class AptoidePaymentConfig
    {
        public const string PackageName = "com.goinggame.weijing";
        public const string PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAr7fUdYYuMvcSTBaygprJpDx+6e/d+yHyG1uOd6u+ker8UipwsRVtMjEicl9NxY2WVWWQ3GXCV7+hxgHbEXxLrnwTXtimcnmZXN28MSAoy+4FVsNbqNTRLN8rVsHChVSE8dOgIZVSp/pheNEEjbCSOU5JRqkGCbgLqZs2oM2pVjo+zmu91YR9+3UiMR+j0jCf6gCwlJGioRF36zKP0OnPfcrMVdZYmz7Af4vzXhT9g1BS4D/gRUZlbxBBz7q9aBeQayznikLWdV0NNZlH6tceRljY70Y0DoDangdFDUwMkYShMvQtF5qwfx6DUBlag7vFTE1WHYYa4W1eEWjLz/x98wIDAQAB";

        // These are the existing Google Play SKUs, synchronized in Aptoide Connect.
        public static readonly int[] RechargeAmounts = { 1, 5, 10, 20, 30, 50, 80, 100 };

        public static bool TryGetRechargeAmount(string productId, out int amount)
        {
            foreach (int value in RechargeAmounts)
            {
                if (string.Equals(productId, "pay_" + value, StringComparison.Ordinal))
                {
                    amount = value;
                    return true;
                }
            }
            amount = 0;
            return false;
        }

        public static string RoleOrderPrefix(int zone, long roleId)
        {
            return "wj-aptoide:" + zone + ":" + roleId + ":";
        }
    }
}
