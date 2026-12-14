using UnityEngine;

namespace MovingShpheres.UI
{
    public sealed class AboutPrivacyPlaceholderController : MonoBehaviour
    {
        [SerializeField] private string aboutTextKey = "about.text";
        [SerializeField] private string privacyTextKey = "privacy.text";

        public string AboutTextKey { get { return aboutTextKey; } }
        public string PrivacyTextKey { get { return privacyTextKey; } }
    }
}

