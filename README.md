# Лабораторна робота №12. Патерн Observer

**Мета:** реалізувати систему подій і підписок без прямих залежностей між об'єктами.

Сцена: `Assets/Lab12_Observer/Scenes/Lab12_Observer.unity`. Керування: `Space` — шкода, `E` — підібрати предмет (або кнопки).

## Що реалізовано
- `ScoreObserver.cs` — класичний Observer на інтерфейсах (`IObserver`, `ScoreManager`, `ScoreUI`).
- `Player.cs` — видавець: `static event Action<int> OnHealthChanged` та (самостійна робота) `OnItemCollected`.
- `Subscribers.cs`: `HealthUI` (підписка в `OnEnable`, відписка в `OnDisable`), `HitSound` (звук при зменшенні HP), `ItemCollectionObservers` (UI, звук, статистика, журнал усіх подій).
- `ObserverBenchmark.cs` — вимірює різницю між прямим викликом методу і викликом через подію (1 000 000 ітерацій; результат у Console, на цьому ПК обидва ≈ 2 мс).

## Переваги підходу
Гравець не знає про UI та звук; нових спостерігачів додаємо без змін `Player`. Відписка в `OnDisable` запобігає витокам і викликам знищених об'єктів.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab12_Observer/Scenes` і натиснути **Play**.
