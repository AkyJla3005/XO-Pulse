using UnityEngine;
using TMPro;
using XOPulse.Core;
using XOPulse.Visual;

namespace XOPulse.UI
{
    // Индикатор текущего хода вверху экрана ("Ход X" / "Ход O").
    // Подписан на смену игрока через контроллер. Самостоятельный
    // небольшой компонент — отвечает только за текст и цвет.
    public class TurnIndicator : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private NeonPalette palette;

        // обновляет надпись под текущего игрока
        public void SetTurn(Mark mark)
        {
            if (label == null) return;

            label.text = mark == Mark.X ? "TURN: X" : "TURN: O";

            if (palette != null)
                label.color = palette.GetColor(mark);
        }
    }
}
