using System;

namespace MovingShpheres.Monetization
{
    [Serializable]
    public sealed class ProductDefinition
    {
        public string id;
        public string localizationKey;
        public bool premium;
    }
}

