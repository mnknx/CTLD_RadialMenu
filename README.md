# CITADEL: Radial Menu

A customizable radial (wheel) menu mod for **Mount & Blade II: Bannerlord**, for **singleplayer** and **multiplayer**.

Make your own wheels in the game: give each wheel a key, fill its slices with your own labels and icons, and let each slice press keys, run a key macro, send a chat message or open another wheel.

![Preview](docs/preview.png)

## Features

- **Up to 12 wheels**, each with its own key and an optional Ctrl / Shift / Alt modifier.
- **4 to 12 slices** per wheel.
- **Two ways to open:** press to open and press again to close, or hold, aim and release to choose.
- **Choose by direction:** move the mouse towards a slice. Left click selects; right click or the centre goes back; `Esc` closes.
- **Slice actions:**
  - **Press keys:** up to 8 steps. Each step is a key or a combination (Ctrl+F1, Shift+Mouse4...) with its own hold time and wait time. A macro can repeat up to 20 times.
  - **Chat message:** a ready message to everyone or to your team in multiplayer. In singleplayer it is shown on screen.
  - **Open another wheel:** submenus as deep as you like, with back navigation.
  - **Order troops:** 26 orders (charge, follow me, move to my position, hold, advance, fall back, shield wall, square, loose, fire at will, hold fire, mount, delegate command...) to all troops or one kind (infantry, archers, cavalry, horse archers, skirmishers, heavy infantry, light or heavy cavalry). Works in singleplayer and in multiplayer modes where you command troops.
  - **Console command:** runs any developer console command, for example `campaign.add_gold_to_hero 1000`, and shows the result. Cheat commands need cheat mode.
  - **Game function:** slow motion on / off, heal yourself, heal your mount, heal your troops (singleplayer), and battle info (troops left on each side).
- **Icons:** 40 Citadel icons plus the game's own icon sets (orders, formations, troops, troop types, equipment, items, weapon traits, general, mission, skills). Each slice can have its own icon colour.
- **Look:** wheel size, opacity, screen darkening, highlight colour, edge colour, icon colour, and whether slice labels, the title and the help line show.
- **Availability:** a wheel can be usable always, only on foot or only when mounted. It can also be limited to while you are alive.
- **In-game editor:** everything above is set in the game with a live preview. No other mods are needed: no Harmony, no MCM, no ButterLib.
- **Sharing:** copy your whole setup to the clipboard as text and paste someone else's.
- **Languages:** English and Turkish (`ModuleData/Languages/EN`, `TR`).

## Installation

There are two modules. Install the one you need, or both:

| Folder | Launcher tab | Name in the launcher | Module category |
|---|---|---|---|
| `Modules/CTLD_RadialMenu` | Singleplayer | CITADEL: Radial Menu | `Singleplayer` |
| `Modules/CTLD_RadialMenu.MP` | Multiplayer | CITADEL: Radial Menu (Multiplayer) | `MultiplayerOptional` (client only, servers do not need it) |

1. Copy the module folder into `Mount & Blade II Bannerlord\Modules\`.
2. Enable it in the launcher.

Both modules share one settings file, so wheels you make in singleplayer are also there in multiplayer. The game's launcher shows a module in only one tab (only Native is shown in both), which is why there are two.

## Using it

| Key | Action |
|---|---|
| `B` | Opens the default **Citadel** wheel. |
| `F10` | Opens the **editor** during a battle. It also works while a wheel is open. |

Both keys can be changed in the editor.

**Toggle mode:** move the mouse towards a slice and left click. Right click or the centre button goes back. Press the wheel key or `Esc` to close.

**Hold mode:** hold the wheel key, aim at a slice, release to choose. You can still left click while holding to enter a submenu.

### The editor

- **Wheels tab:** add, copy or delete wheels and set each one up:

  | Setting | What it does |
  |---|---|
  | Name | The wheel's title. |
  | Open key + modifier | The key that opens the wheel. Click the key button, then press the key. Hold Ctrl, Shift or Alt for a combination. `Backspace` clears it, `Esc` cancels. |
  | Mode | Toggle or hold. |
  | Slices | How many slices the wheel has. |
  | Usable | Always, on foot only or mounted only. |
  | Enabled | Turns the wheel on or off. |

  Pick a slice with the numbered buttons under the preview, then set:

  | Setting | What it does |
  |---|---|
  | Label | The text on the slice. |
  | Icon | Paged icon grid. The set button switches between the Citadel icons and the game's icon sets. Clicking the selected icon removes it. |
  | Icon colour | `A` uses the default colour. |
  | Action | See below. |

  Use `<` and `>` to move a slice around the wheel, and Copy, Paste and Clear to copy, paste or clear a slice.

- **Actions** (left click on the action button goes forward, right click goes back):
  - **Press keys:**
    - Click a step's key button and press a key or combination.
    - `+`/`-` changes how long it is held and how long to wait before the next step.
    - `^` moves the step up, `x` removes it.
    - **Add step** adds up to 8 steps; the repeat counter runs the whole macro again.
  - **Chat message:** type the message and choose *Everyone* or *Team*.
  - **Open another wheel:** cycles through your other wheels. A wheel without a key can be used purely as a submenu.
  - **Order troops:** pick the order (right click goes back) and which troops get it.
  - **Console command:** type the command; choose whether its result is shown in chat.
  - **Game function:** pick a function; a short note explains what it does.

- **Appearance & settings tab:**
  - Size, opacity, darkening and colours, with a live preview.
  - Labels, title and help line on or off.
  - The editor key.
  - The delay before an action starts.
  - Whether wheels only open while alive.
  - Sounds.

- **Bottom bar:**

  | Button | What it does |
  |---|---|
  | Copy all to clipboard / Paste from clipboard | Share setups as text. |
  | Reset to defaults | Click twice to confirm. |
  | Cancel / Save | Changes only apply after **Save**. `Esc` closes the editor without saving. |

### Settings file

Everything is saved to `Documents\Mount and Blade II Bannerlord\Configs\CTLD_RadialMenu\config.xml`. You can edit it by hand while the game is closed. If the file cannot be read, a copy is kept as `config.xml.broken` and the defaults are used.

## Multiplayer notes

- **Client only:** the multiplayer module only runs on your machine. Servers do not need it and other players do not need it.
- **What actions do:**
  - **Press keys** does exactly what you could do by pressing those keys yourself. It cannot do anything your keyboard cannot.
  - **Chat messages** go through the normal game chat, so they follow the server's chat rules. Messages are limited to one every 0.75 seconds.
- **Server rules:** follow the rules of the servers you play on about macros.

## How it works

- **Wheel art and icons** are in the module's own sprite sheet (`AssetPackages/CTLD_RadialMenu.tpac` with `GUI/CTLD_RadialMenuSpriteData.xml`). The wheel parts are white and are tinted with the colours you choose. Native icon sets are read from the game's own sprite data, so they follow the game version.
- **Key presses** come from a thin wrapper around the game's input manager. It adds the macro's presses to the real keyboard state for the frames they last; the real input is never blocked or changed.
- **The menu** is a normal `MissionView`, added to every mission on clients.

## Building from source

Requirements: the .NET SDK (any recent version) and Bannerlord installed.

```
dotnet build CTLD_RadialMenu.csproj -c Release
dotnet build CTLD_RadialMenu.csproj -c Release -p:BannerlordPath="D:\Games\Mount & Blade II Bannerlord"
dotnet build CTLD_RadialMenu.csproj -c Release -p:InstallToGame=true
```

| Output | Contents |
|---|---|
| `dist/CTLD_RadialMenu` | Singleplayer module |
| `dist/CTLD_RadialMenu.MP` | Multiplayer module |

`InstallToGame=true` also copies both modules into the game's `Modules` folder.

Built against Bannerlord v1.5.7.

### Source layout

| Path | Contents |
|---|---|
| `src/SubModule.cs` | Entry point. |
| `src/Config/` | Settings model, XML reading and writing, defaults. |
| `src/Input/` | Key press injection, key names, key capture helpers. |
| `src/Actions/` | Runs key macros and chat messages. |
| `src/Assets/` | Sprite names, wheel layouts, icon sets. |
| `src/Wheel/` | The wheel view and its view models. |
| `src/Editor/` | The in-game editor. |
| `Module/Common/` | Files both modules share: `AssetPackages/`, `GUI/` (sprite data, prefabs, brushes), `ModuleData/Languages`. |
| `Module/SP`, `Module/MP` | One `SubModule.xml` for each module. |

## Türkçe

Bannerlord için ayarlanabilir yuvarlak menü modu; tek oyunculu ve çok oyunculu çalışır.

**Kurulum:** İki modül var, istediğini ya da ikisini kur. `CTLD_RadialMenu` (tek oyunculu, başlatıcıda "CITADEL: Radial Menu") ve `CTLD_RadialMenu.MP` (çok oyunculu, "CITADEL: Radial Menu (Multiplayer)") klasörünü `Mount & Blade II Bannerlord\Modules\` içine kopyala ve başlatıcıda aç. Çok oyunculu modül yalnızca senin bilgisayarında çalışır; sunucuya kurulması gerekmez. İkisi aynı ayar dosyasını kullanır.

**Kullanım:**
- `B` varsayılan tekerleği açar, `F10` düzenleyiciyi açar. İkisi de değiştirilebilir.
- Düzenleyicide en fazla 12 tekerlek kurabilirsin. Her tekerleğin kendi tuşu ve isteğe bağlı Ctrl/Shift/Alt ek tuşu, 4–12 dilimi ve bas-aç ya da basılı-tut kullanımı var.
- Her dilime yazı, ikon ve ikon rengi verebilirsin. İkonlar: 40 Citadel ikonu ve oyunun kendi ikon setleri (emirler, birlikler, silahlar, ekipman, beceriler...).
- **Eylemler:**
  - Tuşlara basma: en fazla 8 adımlık makro; her adımın basılı tutma ve bekleme süresi ayrı, makro tekrar edebilir.
  - Sohbet mesajı: herkese ya da takıma.
  - Başka bir tekerleği açma: alt menü.
  - Birliklere emir: 26 emir (hücum, beni takip et, yanıma gel, tutun, kalkan duvarı, serbest atış...), tüm birliklere ya da tek bir türe.
  - Konsol komutu: herhangi bir geliştirici konsolu komutu (örneğin `campaign.add_gold_to_hero 1000`); hile komutları için hile modu gerekir.
  - Oyun işlevi: ağır çekim, kendini / atını / birliklerini iyileştirme (tek oyunculu) ve savaş bilgisi.

**Paylaşım:** Ayarlarını panoya metin olarak kopyalayıp başkasınınkini yapıştırabilirsin.

## License

MIT, see [LICENSE](LICENSE).
