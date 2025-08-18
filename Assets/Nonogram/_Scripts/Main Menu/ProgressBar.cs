using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class ProgressBar : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _progressText;
    [SerializeField] private LocalizedString _progressString;

    private Slider _slider;

    private void Awake()
    {
        _slider = GetComponent<Slider>();

        _progressString.StringChanged += StringChangedHandler;
    }

    private void OnDestroy()
    {
        _progressString.StringChanged -= StringChangedHandler;
    }

    private void StringChangedHandler(string value)
    {
        _progressText.text = value;
    }

    public async void Setup(float progress)
    {
        _slider.value = progress;

        _progressString.Arguments =
            new object[] { (int)(progress * 100) };

        _progressText.text =
            await _progressString.GetLocalizedStringAsync();
    }
}
