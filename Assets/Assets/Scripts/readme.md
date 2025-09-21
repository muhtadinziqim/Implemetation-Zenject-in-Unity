📂 Struktur & Aturan MonoBehaviour
1. Boleh turunan dari MonoBehaviour (Unity-related / Glue Code)
Folder-folder yang berhubungan langsung dengan lifecycle Unity atau Scene/Prefab:
Entities/ → PlayerController, EnemyAI, Fruit, FruitMovement
UI/ → UIManager, HUD controllers, button scripts
Installer/ atau Bootstrap/ → GameInstaller, SceneLoader
Adapters/ → jembatan antara pure C# service ↔ Unity (misalnya InputAdapter, AudioManagerAdapter)
Intinya: Semua script yang perlu ditempel ke GameObject di Scene/Prefab → boleh MonoBehaviour.

2. Tidak boleh turunan dari MonoBehaviour (Pure C# / Business Logic)
Folder yang berisi logika murni, testable, tidak tergantung Unity API:
Core/ → GameManager, GameState, event system
Services/ → InputService (interface + implementasi pure C#), PersistenceService, AudioService (wrapper)
Data/ → model data, config loader
Domain/ (opsional, kalau project besar) → rules & use case game
Intinya: Semua yang bisa di-unit test di luar Unity → jangan turunan MonoBehaviour.