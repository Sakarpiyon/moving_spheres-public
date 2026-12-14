using MovingShpheres.Core;
using MovingShpheres.Monetization;
using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class StorePlaceholderController : MonoBehaviour
    {
        public PurchaseResult TryMockPurchase(string productId)
        {
            var purchaseService = AppBootstrap.Services != null ? AppBootstrap.Services.Resolve<IPurchaseService>() : null;
            return purchaseService != null ? purchaseService.Purchase(productId) : PurchaseResult.NotImplemented;
        }
    }
}

