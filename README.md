# game-mod-menus

Private repo: mod menus for single-player / offline games.

## Games
### Dragon Legend Z (`Dragon_Legend_Z.apk`)
- Engine: Unity, IL2CPP (v29.1), arm64-v8a + armeabi-v7a
- Offline fighting game; local save, ads + IAP only. No multiplayer, no anti-cheat found.
- Dump produced with Il2CppDumper (game_classes.cs = only the game's own types).

Hook targets (arm64 RVA in libil2cpp.so):
- GetData.AddCoins(int)       0xA0B290
- GetData.WithDrawCoins(int)  0xA0B2A0
- GetData.AddKeys / WithDrawKeys  0xA0B3EC / 0xA0B3FC
- GetData.GetCoins()          0xA0B470
- Data fields: coins@0x10 keys@0x14 (local save)
- HealthManager fields: currentHP@0x44 maxHP@0x48 currentKi@0x4C maxKi@0x50 isPlayer@0x18
HealthManager methods of interest:
- public float GetCurrentTransformKi()  0xA0CC7C
- public float GetMaxTransformKi()  0xA0CC84
- public void ResetTransformKi()  0xA0CC8C
- public void TransformSet(int newHP, int newKi, int newTKi)  0xA0CE5C
- public void TakeDamage(int dmgAmount)  0xA0D784
- public void ConsumKi(int kiAmount)  0xA0DDB0
- public void ConsumKiNTKi(int kiAmount, float rate)  0xA0DDE4
- public int GetCurrentHealth()  0xA0DE38
- public int GetMaxHealth()  0xA0DE40
- public int GetCurrentKi()  0xA0DE48
- public int GetCurrentTKi()  0xA0DE50
- public int GetMaxKi()  0xA0DE58
- public void RecorKi(int kiAmount)  0xA0A6D0

## Tools used
Apktool, Il2CppDumper, uber-apk-signer.
