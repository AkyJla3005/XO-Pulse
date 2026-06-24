using System;
using UnityEngine;
using UnityEngine.UI;
using XOPulse.Core;
using XOPulse.Visual;

namespace XOPulse.View
{

    // визуальное представление одной ячейки поля (UI Button).
    // отвечает ТОЛЬКО за отображение и клики — никакой игровой логики

    [RequireComponent(typeof(Button))]
    public class CellView : MonoBehaviour
    {
        [Header("Ссылки на дочерние элементы")]
        [Tooltip("Картинка, отображающая X или O.")]
        [SerializeField] private Image markImage;

        [Tooltip("Спрайт крестика (фиолетовый неон).")]
        [SerializeField] private Sprite xSprite;

        [Tooltip("Спрайт нолика (бирюзовый неон).")]
        [SerializeField] private Sprite oSprite;

        [Header("Анимации (необязательно)")]
        [SerializeField] private SpawnPop spawnPop;   // эффект появления метки
        [SerializeField] private NeonPulse pulse;     // пульсация выигрышной линии

        // индекс ячейки на поле (0..8). Задаётся контроллером при инициализации
        public int Index { get; private set; }

        // текущая метка в ячейке
        public Mark CurrentMark { get; private set; } = Mark.None;

        // событие нажатия. Передаёт индекс нажатой ячейки
        public event Action<int> Clicked;

        private Button _button;
        private Vector3 _markBaseScale = Vector3.one;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.onClick.AddListener(OnButtonClicked);

            if (markImage != null)
                _markBaseScale = markImage.transform.localScale;

            // Пульсация по умолчанию выключена — включается только на выигрышной линии.
            if (pulse != null) pulse.enabled = false;
        }

        private void OnDestroy()
        {
            if (_button != null)
                _button.onClick.RemoveListener(OnButtonClicked);
        }

        // настраивает ячейку перед началом партии
        public void Initialize(int index)
        {
            Index = index;
            Clear();
        }

        private void OnButtonClicked()
        {
            // Пустой клик по занятой ячейке игнорируем визуально,
            // но решение всё равно принимает контроллер — отдаём событие.
            Clicked?.Invoke(Index);
        }

        // отрисовывает метку в ячейке и запускает анимацию появления
        public void SetMark(Mark mark, NeonPalette palette)
        {
            CurrentMark = mark;

            if (markImage == null) return;

            if (mark == Mark.None)
            {
                markImage.enabled = false;
                return;
            }

            markImage.enabled = true;
            markImage.sprite = mark == Mark.X ? xSprite : oSprite;

            // Цвет берём из общей палитры — неоновый оттенок.
            if (palette != null)
                markImage.color = palette.GetColor(mark);

            // Лёгкий "pop" при появлении.
            if (spawnPop != null)
                spawnPop.Play(_markBaseScale);
            else
                markImage.transform.localScale = _markBaseScale;
        }

        // подсвечивает ячейку как часть выигрышной линии (включает пульсацию)
        public void HighlightAsWinner()
        {
            if (pulse != null) pulse.enabled = true;
        }

        // можно ли сделать ход в эту ячейку
        public bool IsAvailable => CurrentMark == Mark.None;

        // влючает/выключает приём нажатий (например после конца игры)
        public void SetInteractable(bool value)
        {
            if (_button != null) _button.interactable = value;
        }

        // полностью очищает ячейку для новой партии
        public void Clear()
        {
            CurrentMark = Mark.None;
            if (pulse != null) pulse.enabled = false;
            if (markImage != null)
            {
                markImage.enabled = false;
                markImage.transform.localScale = _markBaseScale;
            }
            SetInteractable(true);
        }
    }
}
