# A Goblin Reencarnada

Ela morreu como humana. Acordou como o monstro mais fraco da floresta.
Agora precisa caçar monstros **e** humanos, absorver essência, evoluir —
e provar que fraqueza é só o primeiro estágio.

**Gênero:** RPG Idle de arena · **Plataforma:** Android · **Engine:** Unity 2022.3.62f2 LTS
**Render:** Built-in 2D · **Orientação:** retrato 1080x1920 · **Sessão:** 2–5 min

Protagonista: **Nika**, garota reencarnada como goblin fêmea.
Referência de gênero/loop: Alien Invasion: RPG Idle Space — nenhum asset,
texto ou arte da referência foi usado.

## Como abrir

1. Unity Hub → Add → selecione esta pasta (a raiz do projeto Unity).
2. Versão: **Unity 2022.3.62f2 LTS**. Não abra com outra versão.
3. Abra `Assets/_Project/Scenes/Boot.unity` e dê Play.
4. Build Android: File → Build Settings → Android, retrato, package
   a definir antes da primeira build assinada (o save depende do package id).

## Mapa de pastas

```
Assets/_Project/
  Art/            sprites, animações, VFX (Characters, Enemies, Environment, UI)
  Audio/          1 loop de floresta, hit, derrota, level-up, evolução (placeholders)
  Data/           ScriptableObjects — TODO número de balanceamento vive aqui
    Player/       PlayerStatsSO, Weapon_Claw / Sword / Staff
    Evolution/    Evo_01 Goblinzinha, Evo_02 Batedora, Evo_03a Guerreira,
                  Evo_03b Xamã, Evo_04 Rainha (pós-protótipo)
    Enemies/      Enemy_Slime, Cogumelo, Lobo, GoblinRival, Ogro,
                  Aldeão, Caçador, Soldado, Bren
    Zones/        Zone_01 Clareira de Pedramole (MVP),
                  Zone_02 Estrada da Aldeia (esqueleto)
    Balance/      BalanceSO + 8 UpgradeSO
  Prefabs/        Player, Enemies, Pickups (EssenceOrb), UI (UpgradeCard)
  Scenes/         Boot.unity, Menu.unity, Arena.unity
  Scripts/
    Core/         GameManager, SaveSystem, EventBus, ObjectPool
    Player/       PlayerStats, PlayerController, PlayerCombat, EvolutionController
    Enemies/      EnemyBase, EnemyAI (+ IMoveBehaviour), Spawner, BossBren
    Systems/      EssenceSystem, LevelUpSystem, OfflineRewards, UpgradeSystem
    UI/           HUD, Joystick, UpgradePicker, EvolutionScreen, NestScreen
    Data/         PlayerStatsSO, WeaponSO, EnemySO, EvolutionSO, ZoneSO,
                  BalanceSO, UpgradeSO, SaveData
  Tests/          EditMode: GoblinLogicTests (dano, nível, save)
docs/GDD.md       ponteiro para o PDF do GDD (fonte da verdade)
Tools/LogicCheck.cs  checagem de lógica em C# puro, sem Unity
```

## GDD — passos 1 a 3 (status)

| Passo | Entrega | Status neste esqueleto |
|---|---|---|
| 1 | Arena vazia + Player com joystick e raio visível | **Estrutura pronta** — falta ligar Player/joystick na Arena e testar no Android |
| 2 | Slime com pooling + ataque automático + dano | **Estrutura pronta** — EnemyBase/Spawner/ObjectPool/PlayerCombat criados; falta montar os prefabs e testar "slime em 2 golpes" |
| 3 | Essência, nível e 3 cartas de upgrade | **Estrutura pronta** — EssenceSystem/LevelUpSystem/UpgradePicker/UpgradeSystem criados; falta montar UI e testar level-up em < 60 s |

Passos 4–8 (ondas, evolução 1→2, Bren, save/Ninho/offline, HUD final + APK)
ainda não implementados — a estrutura (scripts, dados e cenas) já está no lugar.

## Como testar o primeiro level-up (quando os prefabs estiverem montados)

1. Na Arena, arraste o `Player` (PlayerStats + PlayerController +
   PlayerCombat + EvolutionController) e o `Spawner` (Zone_01).
2. Ligue o `ObjectPool` de inimigos ao `Spawner` e o `EssenceSystem`.
3. Dê Play, mova com o joystick (mouse no editor) e deixe a goblin
   atacar slimes sozinha.
4. Esperado: 6+ derrotas e 1 nível em menos de 60 s; ao subir de nível,
   o jogo pausa e mostra 3 cartas. Se estiver lento, ajuste spawn e
   essência em `BalanceSO` / `Zone_01` — não o dano.
5. Critério do GDD §9: do abrir ao primeiro level-up em menos de 90 s.

## Regras de arquitetura (GDD §7–8)

- Números de balanceamento só em ScriptableObject — nada hardcoded.
- Inimigos, orbes e números de dano via `ObjectPool`.
- Eventos (`EventBus`), não referências cruzadas; sem `FindObjectOfType` em `Update`.
- Save em JSON (`SaveData`) em `persistentDataPath`, salvo ao subir de
  nível, evoluir, vencer chefe e ao pausar/fechar.
- Um `EnemyBase` + estratégias `IMoveBehaviour` — nunca um script por inimigo.
- Sem permadeath: ao morrer, mantém nível/evolução, perde só a essência
  não gasta da corrida. "Segunda vida, segunda chance."
