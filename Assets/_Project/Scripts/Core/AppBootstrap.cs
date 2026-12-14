using MovingShpheres.Analytics;
using MovingShpheres.Haptics;
using MovingShpheres.Localization;
using MovingShpheres.Monetization;
using MovingShpheres.Save;
using UnityEngine;

namespace MovingShpheres.Core
{
    public sealed class AppBootstrap : MonoBehaviour
    {
        public static ServiceRegistry Services { get; private set; }

        [SerializeField] private bool loadMainMenuOnStart = true;

        private void Awake()
        {
            if (Services != null)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject);
            Services = new ServiceRegistry();

            var saveService = new SaveService();
            saveService.Load();

            var purchaseService = new MockPurchaseService();

            Services.Register<ISaveService>(saveService);
            Services.Register<IHapticService>(new HapticService(saveService));
            Services.Register<IAnalyticsService>(new NullAnalyticsService());
            Services.Register<IEntitlementService>(purchaseService);
            Services.Register<IPurchaseService>(purchaseService);
            Services.Register(new LocalizationManager(saveService));

            if (loadMainMenuOnStart)
            {
                SceneLoader.Load(AppConstants.MainMenuSceneName);
            }
        }
    }
}
