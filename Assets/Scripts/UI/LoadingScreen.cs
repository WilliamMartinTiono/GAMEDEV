using System.Collections;
using Lexoria.Managers;
using Lexoria.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace Lexoria.UI
{
    /// <summary>First scene: waits for the dictionary, shows progress and a tip, then opens the Main Menu.</summary>
    [DisallowMultipleComponent]
    public sealed class LoadingScreen : MonoBehaviour
    {
        private const int TipCount = 5;

        [SerializeField] private Image _progressFill;
        [SerializeField] private Text _percentLabel;
        [SerializeField] private Text _tipLabel;
        [SerializeField] private RectTransform _spinner;

        [Min(0f)]
        [SerializeField] private float _minimumSeconds = 1.5f;

        private void Start()
        {
            if (_tipLabel != null)
            {
                _tipLabel.text = Loc.Get("loading.tip." + Random.Range(0, TipCount));
            }

            StartCoroutine(LoadRoutine());
        }

        private IEnumerator LoadRoutine()
        {
            float elapsed = 0f;
            float shown = 0f;
            while (true)
            {
                bool ready = DictionaryManager.Exists && DictionaryManager.Instance.IsReady;
                float target = DictionaryManager.Exists ? DictionaryManager.Instance.Progress : 0f;
                float timeShare = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, _minimumSeconds));
                shown = Mathf.MoveTowards(shown, Mathf.Min(target, timeShare), Time.deltaTime * 1.5f);
                SetProgress(shown);
                if (ready && elapsed >= _minimumSeconds && shown >= 0.999f)
                {
                    break;
                }

                if (_spinner != null)
                {
                    _spinner.Rotate(0f, 0f, -180f * Time.deltaTime);
                }

                elapsed += Time.deltaTime;
                yield return null;
            }

            SetProgress(1f);
            SceneManager.Instance.LoadScene(SceneNames.MainMenu);
        }

        private void SetProgress(float value)
        {
            if (_progressFill != null)
            {
                _progressFill.fillAmount = value;
            }

            if (_percentLabel != null)
            {
                _percentLabel.text = Mathf.RoundToInt(value * 100f) + "%";
            }
        }
    }
}
