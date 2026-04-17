# FightingTogetherRelationship — Copilot Instructions

## Project Overview

Bannerlord mod that adjusts relationships after battles between the player, allied nobles, companions, spouse, children, and optionally AI lords. The implementation is intentionally guided by the original Fighting Together Relationship mod and should preserve behavioral parity unless a deliberate fix is required.

## Reference Material

Local reverse-engineering reference files are available under:

- `downloaded_mod/FightingTogetherRelationship/SubModule.xml`
- `downloaded_mod/FightingTogetherRelationship/ModuleData/FTR_Config.xml`
- `downloaded_mod/FightingTogetherRelationship/ModuleData/Languages/eng_module_strings.xml`
- `downloaded_mod/FightingTogetherRelationship/bin/Win64_Shipping_Client/FightingTogetherRelationship.dll`

When changing formulas, event hooks, config parsing, or user-facing strings, inspect the downloaded DLL with ILSpy and compare against those files before making assumptions.

These downloaded files are for local analysis only and are ignored by git via `.gitignore`.

## Tech Stack

- **Language:** C# 9.0 targeting .NET Framework 4.7.2
- **Game SDK:** TaleWorlds.Core, TaleWorlds.Library, TaleWorlds.Localization, TaleWorlds.ObjectSystem, TaleWorlds.CampaignSystem, TaleWorlds.MountAndBlade
- **Runtime model:** Bannerlord `MBSubModuleBase` + `CampaignBehaviorBase`
- **Testing:** xUnit 2.6.6
- **Nullable:** Disabled project-wide

## Build, Test, Deploy

```powershell
# Build
dotnet build src\FightingTogetherRelationship\FightingTogetherRelationship.csproj -c Release

# Test
dotnet test tests\FightingTogetherRelationship.Tests\FightingTogetherRelationship.Tests.csproj

# Deploy
.\deploy.ps1
```

## Architecture

| File | Role |
|------|------|
| `SubModule.cs` | Module entry point, config initialization, behavior registration |
| `FightingTogetherRelationshipBehavior.cs` | Campaign behavior that wires battle events to runtime services |
| `Models/FightingTogetherRelationshipSettings.cs` | XML-backed settings surface mirroring the original mod |
| `Services/FightingTogetherRelationshipConfigLoader.cs` | XML parser for `FTR_Config.xml` |
| `Services/PlayerRelationCalculator.cs` | Pure player-facing relation formulas extracted from the original DLL |
| `Services/AIRelationCalculator.cs` | Pure AI relation formulas extracted from the original DLL |
| `Services/FightingTogetherRelationshipRuntimeService.cs` | Bannerlord-specific relation application and party selection logic |

## Key Design Decisions

- **Parity first:** The current formulas intentionally preserve the original mod's integer-division behavior and branching structure, including cases where a hard battle loss can still award relation.
- **Pure calculators:** Formula logic lives in pure services so it can be tested without a running campaign.
- **Thin Bannerlord glue:** Runtime-only code should stay in `FightingTogetherRelationshipRuntimeService` and the behavior class.
- **XML compatibility:** Keep `FTR_Config.xml` field names, defaults, and meaning aligned with the downloaded original mod.

## Code Conventions

- Use the root namespace `FightingTogetherRelationship`.
- Keep public and internal types/methods documented with XML `<summary>` comments.
- Prefer small pure helpers for new formula or parsing logic.
- Do not replace parity-preserving logic with cleaner math unless you also update tests and intentionally document the behavior change.

## Post-Change Workflow

After code changes, always do these in order:

1. Build: `dotnet build src\FightingTogetherRelationship\FightingTogetherRelationship.csproj -c Release`
2. Add or update tests for the changed behavior
3. Test: `dotnet test tests\FightingTogetherRelationship.Tests\FightingTogetherRelationship.Tests.csproj`
4. Deploy: `.\deploy.ps1`

Do not deploy if the build fails or the test suite fails.

## Testing Guidance

- Prefer testing extracted calculators and config parsing rather than trying to fake full Bannerlord runtime objects.
- Preserve tests that lock in the original integer-division behavior.
- Structural tests for `SubModule` and `FightingTogetherRelationshipBehavior` are expected and should remain in place.
