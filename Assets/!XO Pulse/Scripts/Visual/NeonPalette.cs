using UnityEngine;
using XOPulse.Core;

namespace XOPulse.Visual
{
    // Централизованная неоновая палитра проекта.
    // ScriptableObject — чтобы цвета настраивались в инспекторе и
    // переиспользовались разными компонентами без дублирования.
    [CreateAssetMenu(fileName = "NeonPalette", menuName = "XO Pulse/Neon Palette")]
    public class NeonPalette : ScriptableObject
    {
        [Header("Основные неоновые цвета")]
        [Tooltip("Фиолетовый неон для X")]
        public Color xColor = new Color(0.66f, 0.20f, 1f, 1f);   // #A833FF

        [Tooltip("Бирюзовый неон для O")]
        public Color oColor = new Color(0.12f, 1f, 0.85f, 1f);   // #1FFFD9

        [Header("Фон и сетка")]
        public Color backgroundColor = new Color(0.04f, 0.03f, 0.09f, 1f); // тёмно-фиолетовый
        public Color gridColor = new Color(0.40f, 0.45f, 0.85f, 0.6f);     // линии сетки

        [Header("Параметры свечения")]
        [Tooltip("Множитель интенсивности неона (HDR/Bloom).")]
        [Range(1f, 6f)] public float glowIntensity = 2.5f;

        // <summary>Возвращает базовый цвет по метке.</summary>
        public Color GetColor(Mark mark)
        {
            switch (mark)
            {
                case Mark.X: return xColor;
                case Mark.O: return oColor;
                default: return Color.white;
            }
        }

        // Возвращает HDR-цвет (с усиленной яркостью) по метке.
        // Используется для эффекта свечения через Bloom-постобработку.
        public Color GetGlowColor(Mark mark)
        {
            return GetColor(mark) * glowIntensity;
        }
    }
}
