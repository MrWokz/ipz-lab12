using System.Collections.Generic;
using UnityEngine;

namespace Lab12
{
    /// <summary>Підписник №1: інтерфейс показує здоров'я. Підписка в OnEnable, відписка в OnDisable.</summary>
    public class HealthUI : MonoBehaviour
    {
        private int shown = 100;

        private void OnEnable() => Player.OnHealthChanged += UpdateHealth;
        private void OnDisable() => Player.OnHealthChanged -= UpdateHealth; // без відписки — витоки та помилки

        void UpdateHealth(int value)
        {
            shown = value;
            Debug.Log("Player health: " + value);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 90, 300, 25), "HP: " + shown);
            GUI.Box(new Rect(10, 115, 200, 18), "");
            GUI.Box(new Rect(10, 115, 2f * shown, 18), "");
        }
    }

    /// <summary>Підписник №2: "AudioManager" відтворює звук при зменшенні HP.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class HitSound : MonoBehaviour
    {
        private AudioSource source;
        private int lastHealth = 100;

        void Awake()
        {
            source = GetComponent<AudioSource>();
            source.clip = MakeBeep();
        }

        private void OnEnable() => Player.OnHealthChanged += OnHealth;
        private void OnDisable() => Player.OnHealthChanged -= OnHealth;

        void OnHealth(int value)
        {
            if (value < lastHealth)
            {
                source.Play();
                Debug.Log("[Audio] hit sound");
            }
            lastHealth = value;
        }

        static AudioClip MakeBeep()
        {
            const int rate = 44100;
            var data = new float[rate / 5];
            for (int i = 0; i < data.Length; i++)
                data[i] = 0.3f * Mathf.Sin(2f * Mathf.PI * 440f * i / rate) * (1f - (float)i / data.Length);
            var clip = AudioClip.Create("Beep", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }

    /// <summary>Самостійна робота: система підбору предметів — UI, звук, статистика + лог усіх подій.</summary>
    public class ItemCollectionObservers : MonoBehaviour
    {
        private int collected;
        private readonly List<string> eventLog = new List<string>();

        private void OnEnable()
        {
            Player.OnItemCollected += ShowInUI;
            Player.OnItemCollected += PlaySound;
            Player.OnItemCollected += CountStatistics;
            Player.OnHealthChanged += LogHealth;
            Player.OnItemCollected += LogItem;
        }

        private void OnDisable()
        {
            Player.OnItemCollected -= ShowInUI;
            Player.OnItemCollected -= PlaySound;
            Player.OnItemCollected -= CountStatistics;
            Player.OnHealthChanged -= LogHealth;
            Player.OnItemCollected -= LogItem;
        }

        void ShowInUI(string item) => Debug.Log("[UI] Picked up: " + item);
        void PlaySound(string item) => Debug.Log("[Audio] pickup sound");
        void CountStatistics(string item) => collected++;
        void LogHealth(int hp) => Log("OnHealthChanged -> " + hp);
        void LogItem(string item) => Log("OnItemCollected -> " + item);

        void Log(string message)
        {
            eventLog.Add($"[{Time.time:F1}s] {message}");
            Debug.Log("[EventLog] " + message);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(10, 145, 300, 25), "Зібрано предметів: " + collected);
            int y = 170;
            for (int i = Mathf.Max(0, eventLog.Count - 6); i < eventLog.Count; i++, y += 20)
                GUI.Label(new Rect(10, y, 400, 22), eventLog[i]);
        }
    }

    /// <summary>Демонстрація класичного Observer на інтерфейсах.</summary>
    public class ClassicObserverDemo : MonoBehaviour
    {
        void Start()
        {
            var manager = new ScoreManager();
            manager.AddObserver(new ScoreUI());
            manager.AddScore(10);
            manager.AddScore(5);
        }
    }
}
