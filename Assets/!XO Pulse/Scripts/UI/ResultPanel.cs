using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using XOPulse.Core;
using XOPulse.Visual;

namespace XOPulse.UI
{
    // Панель результата, которая "выезжает" в конце партии.
    // Показывает, кто победил (X или O) или ничью, и даёт кнопку рестарта.
    // Знает только об исходе игры — управляется контроллером, сама логику
    // игры не содержит.
    public class ResultPanel : MonoBehaviour
    {
        [Header("Ссылки UI")]
        [Tooltip("Корневой объект панели (его двигаем при анимации).")]
        [SerializeField] private RectTransform panelRoot;

        [Tooltip("Заголовок результата ('X WINS!', 'O WINS!', 'DRAW').")]
        [SerializeField] private TMP_Text titleText;

        [Tooltip("Кнопка 'Играть снова'.")]
        [SerializeField] private Button restartButton;

        [Header("Палитра")]
        [SerializeField] private NeonPalette palette;

        [Header("Анимация появления")]
        [Tooltip("Длительность выезда панели, сек.")]
        [SerializeField] private float slideDuration = 0.4f;

        [Tooltip("Позиция Y, на которой панель скрыта (за экраном снизу).")]
        [SerializeField] private float hiddenY = -1600f;

        [Tooltip("Позиция Y, на которой панель видна (по центру).")]
        [SerializeField] private float shownY = 0f;

        // событие нажатия кнопки рестарта.</summary>
        public event Action RestartRequested;

        private void Awake()
        {
            if (restartButton != null)
                restartButton.onClick.AddListener(() => RestartRequested?.Invoke());

            Hide(); // в начале партии панель скрыта
        }

        private void OnDestroy()
        {
            if (restartButton != null)
                restartButton.onClick.RemoveAllListeners();
        }

        // мгновенно прячет панель (без анимации)
        public void Hide()
        {
            gameObject.SetActive(false);
            if (panelRoot != null)
                panelRoot.anchoredPosition = new Vector2(panelRoot.anchoredPosition.x, hiddenY);
        }

        // показывает результат партии с анимацией выезда.
        public void Show(GameResult result)
        {
            gameObject.SetActive(true);

            ApplyTexts(result);
            StopAllCoroutines();
            StartCoroutine(SlideIn());
        }

        // заполняет заголовок и подбирает неоновый цвет
        private void ApplyTexts(GameResult result)
        {
            if (titleText == null) return;

            switch (result.Outcome)
            {
                case GameOutcome.XWin:
                    titleText.text = "X WINS!";
                    if (palette != null) titleText.color = palette.GetColor(Mark.X);
                    break;
                case GameOutcome.OWin:
                    titleText.text = "O WINS!";
                    if (palette != null) titleText.color = palette.GetColor(Mark.O);
                    break;
                default:
                    titleText.text = "DRAW";
                    titleText.color = Color.white;
                    break;
            }
        }

        // корутина плавного выезда панели снизу вверх
        private IEnumerator SlideIn()
        {
            if (panelRoot == null) yield break;

            float time = 0f;
            float startY = hiddenY;
            float x = panelRoot.anchoredPosition.x;

            while (time < slideDuration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / slideDuration);
                float eased = EaseOutCubic(t);
                float y = Mathf.Lerp(startY, shownY, eased);
                panelRoot.anchoredPosition = new Vector2(x, y);
                yield return null;
            }

            panelRoot.anchoredPosition = new Vector2(x, shownY);
        }

        private float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
    }
}
