using System;

namespace XOPulse.Core
{
    // Чистая модель игрового поля 3x3.
    //
    // Индексация ячеек:
    //   0 | 1 | 2
    //   3 | 4 | 5
    //   6 | 7 | 8
    public class BoardModel
    {
        public const int Size = 3;           // сторона поля
        public const int CellCount = Size * Size; // всего ячеек

        private readonly Mark[] _cells = new Mark[CellCount];
        private int _filledCount; // сколько ячеек занято (для быстрой проверки ничьи)

        // Все возможные выигрышные линии (3 ряда, 3 столбца, 2 диагонали).
        private static readonly int[][] WinLines =
        {
            new[] {0, 1, 2}, new[] {3, 4, 5}, new[] {6, 7, 8}, // ряды
            new[] {0, 3, 6}, new[] {1, 4, 7}, new[] {2, 5, 8}, // столбцы
            new[] {0, 4, 8}, new[] {2, 4, 6}                   // диагонали
        };

        // чтение метки в ячейке
        public Mark GetCell(int index)
        {
            ValidateIndex(index);
            return _cells[index];
        }

        // свободна ли ячейка
        public bool IsEmpty(int index)
        {
            ValidateIndex(index);
            return _cells[index] == Mark.None;
        }

        // Пытается поставить метку в ячейку.
        // Возвращает false, если ход невозможен (ячейка занята).
        public bool TryPlace(int index, Mark mark)
        {
            ValidateIndex(index);
            if (mark == Mark.None) return false;
            if (_cells[index] != Mark.None) return false;

            _cells[index] = mark;
            _filledCount++;
            return true;
        }

        // Анализирует текущее состояние поля и возвращает результат:
        // победа (с выигрышной линией), ничья или продолжение игры.
        public GameResult Evaluate()
        {
            foreach (var line in WinLines)
            {
                Mark a = _cells[line[0]];
                if (a == Mark.None) continue;

                if (a == _cells[line[1]] && a == _cells[line[2]])
                {
                    var outcome = a == Mark.X ? GameOutcome.XWin : GameOutcome.OWin;
                    return new GameResult(outcome, line);
                }
            }

            // победителя нет - проверка, осталось ли место.
            if (_filledCount >= CellCount)
                return new GameResult(GameOutcome.Draw);

            return new GameResult(GameOutcome.InProgress);
        }

        // очистка
        public void Reset()
        {
            Array.Clear(_cells, 0, _cells.Length);
            _filledCount = 0;
        }

        private static void ValidateIndex(int index)
        {
            if (index < 0 || index >= CellCount)
                throw new ArgumentOutOfRangeException(nameof(index),
                    $"Индекс ячейки должен быть в диапазоне 0..{CellCount - 1}.");
        }
    }
}
