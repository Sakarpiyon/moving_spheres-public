using System.Collections.Generic;

namespace MovingShpheres.Monetization
{
    public sealed class MockPurchaseService : IPurchaseService, IEntitlementService
    {
        private readonly HashSet<string> entitlements = new HashSet<string>();

        public PurchaseResult Purchase(string productId)
        {
            if (string.IsNullOrEmpty(productId))
            {
                return PurchaseResult.Failed;
            }

            entitlements.Add(productId);
            return PurchaseResult.Success;
        }

        public bool HasEntitlement(string productId)
        {
            return !string.IsNullOrEmpty(productId) && entitlements.Contains(productId);
        }
    }
}

