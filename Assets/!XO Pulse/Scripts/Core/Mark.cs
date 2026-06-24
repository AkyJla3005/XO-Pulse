namespace XOPulse.Core
{
    // Метка в ячейке игрового поля.
    // None  - пустая ячейка.
    // X     - крестик
    // O     - нолик
    public enum Mark
    {
        None = 0,
        X = 1,
        O = 2
    }
    public static class MarkExtensions
    {
        // возвращает противоположную метку (X -> O, O -> X)
        public static Mark Opposite(this Mark mark)
        {
            return mark == Mark.X ? Mark.O : Mark.X;
        }
    }
}
