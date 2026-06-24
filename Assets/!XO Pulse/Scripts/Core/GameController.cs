using System.Collections.Generic;
using UnityEngine;
using XOPulse.UI;
using XOPulse.View;
using XOPulse.Visual;

namespace XOPulse.Core
{
    //Координатор игрового процесса.
    public class GameController : MonoBehaviour
    {
        [Header("Игровое поле")]
        [Tooltip("Девять ячеек поля по порядку: слева-направо, сверху-вниз (0..8).")]
        [SerializeField] private List<CellView> cells = new List<CellView>();

        [Header("UI")]
        [SerializeField] private ResultPanel resultPanel;
        [SerializeField] private TurnIndicator turnIndicator;

        [Header("Визуал")]
        [SerializeField] private NeonPalette palette;

        // Чистая логика (не MonoBehaviour) — переиспользуема и тестируема.
        private readonly BoardModel _board = new BoardModel();
        private readonly TurnManager _turns = new TurnManager(Mark.X);

        private bool _isGameOver;

        private void Start()
        {
            BindCells();

            if (resultPanel != null)
                resultPanel.RestartRequested += StartNewGame;

            StartNewGame();
        }

        private void OnDestroy()
        {
            // аккуратно отписываемся от всех событий, чтобы не было утечек.
            foreach (var cell in cells)
                if (cell != null) cell.Clicked -= OnCellClicked;

            if (resultPanel != null)
                resultPanel.RestartRequested -= StartNewGame;
        }

        // <summary>Связывает каждую ячейку с её индексом и подписывается на клики.</summary>
        private void BindCells()
        {
            for (int i = 0; i < cells.Count; i++)
            {
                var cell = cells[i];
                if (cell == null) continue;

                cell.Initialize(i);
                cell.Clicked += OnCellClicked;
            }
        }

        // <summary>Начинает новую партию: чистит модель, поле и UI.</summary>
        public void StartNewGame()
        {
            _board.Reset();
            _turns.Reset();
            _isGameOver = false;

            foreach (var cell in cells)
            {
                if (cell == null) continue;
                cell.Clear();
            }

            if (resultPanel != null) resultPanel.Hide();
            if (turnIndicator != null) turnIndicator.SetTurn(_turns.Current);
        }

        // обработка клика по ячейке (приходит из CellView)
        private void OnCellClicked(int index)
        {
            // Игнорируем клики после конца игры или по занятой ячейке.
            if (_isGameOver) return;
            if (!_board.IsEmpty(index)) return;

            Mark current = _turns.Current;

            // 1) Обновляем модель.
            if (!_board.TryPlace(index, current)) return;

            // 2) Обновляем визуал ячейки.
            cells[index].SetMark(current, palette);

            // 3) Проверяем исход у модели.
            GameResult result = _board.Evaluate();

            if (result.IsFinished)
            {
                FinishGame(result);
                return;
            }

            // 4) Передаём ход следующему игроку.
            _turns.Switch();
            if (turnIndicator != null) turnIndicator.SetTurn(_turns.Current);
        }

        // завершает партию: блокирует поле, подсвечивает линию, показывает результат
        private void FinishGame(GameResult result)
        {
            _isGameOver = true;

            // Блокируем дальнейшие нажатия.
            foreach (var cell in cells)
                if (cell != null) cell.SetInteractable(false);

            // Подсвечиваем выигрышную линию пульсацией.
            if (result.HasWinner)
            {
                foreach (int lineIndex in result.WinningLine)
                {
                    if (lineIndex >= 0 && lineIndex < cells.Count && cells[lineIndex] != null)
                        cells[lineIndex].HighlightAsWinner();
                }
            }

            // Показываем панель результата (с анимацией выезда).
            if (resultPanel != null)
                resultPanel.Show(result);
        }
    }
}
