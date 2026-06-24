namespace XOPulse.Core
{
    // Итог одной партии.
    public enum GameOutcome
    {
        InProgress = 0, // партия ещё идёт
        XWin = 1,       // победил X
        OWin = 2,       // победил O
        Draw = 3        // ничья (поле заполнено, победителя нет)
    }

    // Результат проверки состояния доски.
    // Содержит исход партии и (для победы) индексы выигрышной линии.
    // Это простая структура данных (DTO) без логики.
    public readonly struct GameResult
    {
        public readonly GameOutcome Outcome;

        // Индексы трёх ячеек выигрышной линии (0..8).
        // Для ничьи / продолжающейся игры массив пустой.
        public readonly int[] WinningLine;

        public GameResult(GameOutcome outcome, int[] winningLine = null)
        {
            Outcome = outcome;
            WinningLine = winningLine ?? System.Array.Empty<int>();
        }

        public bool IsFinished => Outcome != GameOutcome.InProgress;
        public bool HasWinner => Outcome == GameOutcome.XWin || Outcome == GameOutcome.OWin;

        // переводит исход в метку победителя (или None).
        public Mark WinnerMark
        {
            get
            {
                switch (Outcome)
                {
                    case GameOutcome.XWin: return Mark.X;
                    case GameOutcome.OWin: return Mark.O;
                    default: return Mark.None;
                }
            }
        }
    }
}
