using System;

namespace ET
{
    // 热更新层自己的数据，不向外暴露新安装包 Mono 层的类型。
    public sealed class AptoideProductInfo
    {
        public bool Supported;
        public bool CanPurchase;
        public string Price;
    }

    public sealed class AptoidePurchaseInfo
    {
        public string ProductId;
        public string PurchaseToken;
        public string OrderId;
    }

    namespace EventType
    {
        public sealed class AptoideBillingInitialize : DisposeObject
        {
            public bool StartConnection;
            public Action PendingChanged;
            public Action<string> Error;
        }

        public sealed class AptoideBillingRefresh : DisposeObject { }

        public sealed class AptoideBillingGetProduct : DisposeObject
        {
            public string ProductId;
            public Action<AptoideProductInfo> Result;
        }

        public sealed class AptoideBillingBuy : DisposeObject
        {
            public string ProductId;
            public string OrderId;
            public string AccountId;
        }

        public sealed class AptoideBillingGetPending : DisposeObject
        {
            public int ServerId;
            public long RoleId;
            public Action<AptoidePurchaseInfo[]> Result;
        }

        public sealed class AptoideBillingConsume : DisposeObject
        {
            public string PurchaseToken;
        }

        public sealed class AptoideBillingProductListener : DisposeObject
        {
            public bool Subscribe;
            public Action Changed;
        }
    }
}
