namespace XOPulse.Core
{
    /// <summary>
    /// Маленький класс, отвечающий ТОЛЬКО за очередь ходов.
    /// Вынесен из контроллера, чтобы тот не разрастался: смена игрока,
    /// сброс — отдельная ответственность.
    /// </summary>
    public class TurnManager
    {
        /// <summary>Кто ходит сейчас.</summary>
        public Mark Current { get; private set; }

        private readonly Mark _starting;

        /// <param name="starting">Кто ходит первым в партии (по умолчанию X).</param>
        public TurnManager(Mark starting = Mark.X)
        {
            _starting = starting;
            Current = starting;
        }

        /// <summary>Передаёт ход другому игроку.</summary>
        public void Switch()
        {
            Current = Current.Opposite();
        }

        /// <summary>Сбрасывает очередь к стартовому игроку.</summary>
        public void Reset()
        {
            Current = _starting;
        }
    }
}
