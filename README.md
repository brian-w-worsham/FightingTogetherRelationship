# Fighting Together Relationship

Battle-driven relationship changes for Mount & Blade II: Bannerlord, modeled after the original Fighting Together Relationship mod.

This version keeps the same XML settings surface and closely mirrors the original gain and loss formulas recovered from the downloaded DLL.

## Features

- Gain relation with allied lords after fighting together.
- Gain or lose relation with companions, spouse, and adult children based on the same battle outcome.
- Optionally lose relation with hostile AI nobles you fought against.
- Optionally enable AI-to-AI relationship changes for allied and hostile lords.
- Configure thresholds, caps, multipliers, and notification style through XML.

## How It Works

The mod listens to two campaign events:

1. `OnPlayerBattleEndEvent` for player-facing relationship changes.
2. `MapEventEnded` for optional AI-to-AI relationship changes.

The formulas use the same core inputs as the original mod:

- allied troop count
- enemy troop count
- allied casualties
- enemy casualties
- player contribution rate
- whether the player won or lost

Some losses can still produce positive relation changes when your side performed well in a difficult battle. That is intentional and matches the original mod's recovered logic.

## Project Structure

```text
FightingTogetherRelationship/
├── FightingTogetherRelationship.sln
├── deploy.ps1
├── Module/
│   ├── SubModule.xml
│   └── ModuleData/
│       ├── FTR_Config.xml
│       └── Languages/
│           └── eng_module_strings.xml
├── src/
│   └── FightingTogetherRelationship/
│       ├── FightingTogetherRelationship.csproj
│       ├── SubModule.cs
│       ├── FightingTogetherRelationshipBehavior.cs
│       ├── Models/
│       └── Services/
└── tests/
    └── FightingTogetherRelationship.Tests/
```

## Build, Test, Deploy

```powershell
dotnet build src\FightingTogetherRelationship\FightingTogetherRelationship.csproj -c Release
dotnet test tests\FightingTogetherRelationship.Tests\FightingTogetherRelationship.Tests.csproj
.\deploy.ps1
```

You can also deploy to a custom Bannerlord path:

```powershell
.\deploy.ps1 -GameFolder "D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord"
```

## Installation

1. Build the project in `Release`.
2. Run `.\deploy.ps1`.
3. Launch Bannerlord.
4. Enable `Fighting Together Relationship` in the launcher.
5. Start or load a campaign.

## Settings

Edit the settings file here after deployment:

```text
<Bannerlord>\Modules\FightingTogetherRelationship\ModuleData\FTR_Config.xml
```

Restart Bannerlord after changing the XML.

### Important setting groups

| XML section | Default | Effect |
|---|---:|---|
| `Custom_Values` | `false` | Enables custom thresholds and relation cap. If left `false`, the defaults below are used. |
| `Minimum_Enemies` | `50` | Minimum enemy troop count required before the mod changes relation. |
| `Minimum_Allies` | `30` | Minimum allied troop count required before the mod changes relation. |
| `Relation_Cap` | `100` | Maximum relation this mod can raise a hero to. |
| `Relationship_Loss` | `true` | Enables relation loss after losing battles. |
| `Loss_Multiplier` | `1.0` | Scales negative relation changes. |
| `Relationship_Gain` | `true` | Enables relation gain after battles. |
| `Gain_Multiplier` | `1.0` | Scales positive relation changes. |
| `Relationship_Player_HostileAI` | `false` | Lets the player lose relation with enemy nobles fought in battle. |
| `Companions` | `true` | Enables companion relation changes. |
| `Companions/Base_Value` | `0` | Flat bonus added to companion relation changes. |
| `Spouse` | `true` | Enables spouse relation changes. |
| `Spouse/Base_Value` | `0` | Flat bonus added to spouse relation changes. |
| `Children` | `true` | Enables adult child relation changes. |
| `Children/Base_Value` | `0` | Flat bonus added to child relation changes. |
| `Chatlog_Output` | `false` | Uses chat log messages instead of popup notifications. |
| `Relationship_Between_AI` | `false` | Enables AI-to-AI relation changes after battles. |
| `Relationship_Between_AI/Relationship_Loss` | `false` | Enables AI relation loss on the defeated side. |
| `Relationship_Between_AI/Relationship_Gain` | `false` | Enables AI relation gain on the winning side. |
| `Relationship_Between_AI/Relationship_Change_Hostile_AI` | `false` | Enables hostile AI lords to lose relation with each other. |

## How To Confirm It Works In Game

Use one or more of these checks:

1. Join an allied lord battle where there are at least 30 allied troops and 50 enemies.
2. Win the battle and look for a relation notification naming the allied lord you fought beside.
3. Open the ally's encyclopedia page before and after the battle and confirm the relation value changed.
4. Bring companions, your spouse, or adult children into the same battle and verify their relation changes too.
5. Turn on `Relationship_Player_HostileAI`, fight enemy nobles, and confirm you lose relation with them after the battle.
6. Turn on `Chatlog_Output` if you want the result to appear in the message log instead of popup notifications.
7. Turn on the `Relationship_Between_AI` section if you want non-player AI lords to build or lose relations from their own battles.

## Testing

The automated test suite covers:

- default settings parity with the original config
- XML parsing for all major setting groups
- extracted player relation formulas
- extracted AI relation formulas
- structural checks for the Bannerlord submodule and campaign behavior

Run tests with:

```powershell
dotnet test tests\FightingTogetherRelationship.Tests\FightingTogetherRelationship.Tests.csproj
```
