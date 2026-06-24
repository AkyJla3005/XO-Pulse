using UnityEngine;

namespace XOPulse.Visual
{
    // Лёгкая анимация "пульсации" неонового объекта:
    // плавно меняет масштаб и прозрачность по синусоиде.
    // Вешается на любой UI-элемент с Graphic (Image/Text) или
    // на спрайт. Работает автономно — не знает об игровой логике,
    // поэтому не превращает игру в God-объект.
    [DisallowMultipleComponent]
    public class NeonPulse : MonoBehaviour
    {
        [Header("Пульсация масштаба")]
        [Tooltip("Скорость пульсации (циклов в секунду * 2pi).")]
        [SerializeField] private float speed = 2.5f;

        [Tooltip("Размах изменения масштаба от базового (например 0.05 = ±5%).")]
        [SerializeField] private float scaleAmplitude = 0.05f;

        [Header("Пульсация прозрачности (необязательно)")]
        [SerializeField] private bool pulseAlpha = true;

        [Tooltip("Минимальная и максимальная прозрачность при пульсации.")]
        [SerializeField] private float minAlpha = 0.75f;
        [SerializeField] private float maxAlpha = 1f;

        private Vector3 _baseScale;
        private float _phaseOffset;          // случайная фаза, чтобы элементы пульсировали не синхронно
        private CanvasGroup _canvasGroup;     // для управления альфой UI
        private SpriteRenderer _spriteRenderer; // для управления альфой спрайта

        private void Awake()
        {
            _baseScale = transform.localScale;
            _phaseOffset = Random.Range(0f, Mathf.PI * 2f);

            // Если нужно пульсировать прозрачностью — пробуем найти подходящий компонент.
            if (pulseAlpha)
            {
                _canvasGroup = GetComponent<CanvasGroup>();
                _spriteRenderer = GetComponent<SpriteRenderer>();

                // Для UI без CanvasGroup добавим его автоматически.
                if (_canvasGroup == null && _spriteRenderer == null)
                    _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }

        private void OnEnable()
        {
            // Сбрасываем масштаб при включении, чтобы не накапливалось искажение.
            transform.localScale = _baseScale;
        }

        private void Update()
        {
            // Нормализованная синусоида 0..1.
            float t = (Mathf.Sin(Time.time * speed + _phaseOffset) + 1f) * 0.5f;

            // Масштаб.
            float scaleFactor = 1f + (t - 0.5f) * 2f * scaleAmplitude;
            transform.localScale = _baseScale * scaleFactor;

            // Прозрачность.
            if (pulseAlpha)
            {
                float alpha = Mathf.Lerp(minAlpha, maxAlpha, t);
                ApplyAlpha(alpha);
            }
        }

        private void ApplyAlpha(float alpha)
        {
            if (_canvasGroup != null)
                _canvasGroup.alpha = alpha;

            if (_spriteRenderer != null)
            {
                Color c = _spriteRenderer.color;
                c.a = alpha;
                _spriteRenderer.color = c;
            }
        }

        // позволяет внешне переопределить базовый масштаб (после смены спрайта)
        public void SetBaseScale(Vector3 scale)
        {
            _baseScale = scale;
        }
    }
}
