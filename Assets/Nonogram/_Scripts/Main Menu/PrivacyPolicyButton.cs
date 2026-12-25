using UnityEngine;
using UnityEngine.UI;

// App stores require a link to the policy inside the app. Web platforms do not allow external links.
[RequireComponent(typeof(Button))]
public class PrivacyPolicyButton : MonoBehaviour
{
#if UNITY_ANDROID
    private const string POLICY_URL = "https://naxalker.github.io/Nonogram/privacy.html";

    private void Awake()
        => GetComponent<Button>().onClick.AddListener(() => Application.OpenURL(POLICY_URL));
#else
    private void Awake()
        => gameObject.SetActive(false);
#endif
}
