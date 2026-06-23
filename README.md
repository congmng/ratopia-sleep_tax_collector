# Ratopia Sleep Tax Collector

A BepInEx/Harmony mod for Ratopia.

When a citizen falls asleep in their own bed, the mod automatically collects that citizen's existing unpaid taxes once for that sleep session.

## Behavior

- Only triggers for home bed sleep, represented by `T_Citizen.ImFatigueSet(2)`.
- Does not trigger for floor sleep, guest beds, medical beds, canopy sleep, or other temporary rest states.
- Collects once per sleep session and resets when the citizen wakes up.
- Uses Ratopia's original `PolicyUI.TaxExecution` logic, so it only collects taxes that already exist in the citizen's unpaid tax list.

## Install

1. Install BepInEx 5 x64 for Ratopia.
2. Copy `SleepTaxCollector.dll` into `Ratopia/BepInEx/plugins/`.
3. Start the game.

## Build

The project expects to live beside the Ratopia install folder layout used during development, or you can adjust the hint paths in `SleepTaxCollector.csproj`.

```powershell
dotnet build SleepTaxCollector.csproj -c Release
```

The output DLL is written to `BepInEx/plugins` when built inside the game folder layout.
