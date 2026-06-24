using System.Collections;
using UnityEngine;

namespace XOPulse.Visual
{
    // Короткая анимация появления метки (X или O):
    [DisallowMultipleComponent]
    public class SpawnPop : MonoBehaviour
    {
        [Tooltip("Длительность анимации появления, сек.")]
        [SerializeField] private float duration = 0.25f;

        [Tooltip("Сила 'перелёта' за целевой масштаб.")]
        [SerializeField] private float overshoot = 1.7f;

        // запускает анимацию появления к заданному целевому масштабу.
        public void Play(Vector3 targetScale)
        {
            StopAllCoroutines();
            StartCoroutine(PlayRoutine(targetScale));
        }

        private IEnumerator PlayRoutine(Vector3 targetScale)
        {
            float time = 0f;
            transform.localScale = Vector3.zero;

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.Clamp01(time / duration);
                float eased = EaseOutBack(t);
                transform.localScale = targetScale * eased;
                yield return null;
            }

            transform.localScale = targetScale;
        }

        // функция плавности с лёгким перелётом за единицу
        private float EaseOutBack(float t)
        {
            float c1 = overshoot;
            float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }
}
