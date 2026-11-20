# Wise Feline integrations

This repository contains two free plugins for Wise Feline Utility AI. Use WFIntegrations
for Smart Objects and the Gameplay Ability System (GAS). Add WFInfluenceMapsIntegration
when your actions need to read a map or move to a location it selects. You can install
either plugin on its own or use both in the same project.

Both plugins require [Wise Feline Utility AI Ultimate](https://www.fab.com/listings/94f4a41c-6235-4fd7-ab47-321b49562994)
or [Wise Feline Utility AI Lite](https://www.fab.com/listings/4d4e95e3-4693-4e30-96e8-d0a25c6098e6).
The influence-map plugin also requires [Wise Feline Influence Maps](https://www.fab.com/listings/de2fe0f1-e173-4646-b8c4-ebe724c41326).

## Downloads

The 3.5.0 integration binaries are built against version 3.5.0 of the Fab dependencies.
Choose the ZIP for your Utility AI edition and exact Unreal Engine version. The Win64
builds include Editor, Development and Shipping build products and work in Blueprint-only
projects. Compile the source against the matching dependencies for other target platforms.

### WFIntegrations (Smart Objects and GAS)

| Unreal Engine | Ultimate (Win64) | Lite (Win64) |
| --- | --- | --- |
| UE 5.8 | [wfint58350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfint58350.zip) | [wfintlite58350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfintlite58350.zip) |
| UE 5.7 | [wfint57350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfint57350.zip) | [wfintlite57350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfintlite57350.zip) |
| UE 5.6 | [wfint56350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfint56350.zip) | [wfintlite56350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfintlite56350.zip) |

### WFInfluenceMapsIntegration (Influence Maps)

| Unreal Engine | Ultimate (Win64) | Lite (Win64) |
| --- | --- | --- |
| UE 5.8 | [wfimapint58350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapint58350.zip) | [wfimapintlite58350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapintlite58350.zip) |
| UE 5.7 | [wfimapint57350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapint57350.zip) | [wfimapintlite57350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapintlite57350.zip) |
| UE 5.6 | [wfimapint56350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapint56350.zip) | [wfimapintlite56350.zip](https://downloads.nooparmygames.com/releases/3.5.0/integrations/wfimapintlite56350.zip) |

## Install

1. Install and enable your edition of Wise Feline Utility AI. Enable Wise Feline Influence
   Maps as well if you plan to use WFInfluenceMapsIntegration.
2. For each ZIP you downloaded, create the matching folder under your project's
   `Plugins` directory (`WFIntegrations` or `WFInfluenceMapsIntegration`). Extract the
   ZIP contents directly into that folder. The descriptor should be at
   `Plugins/WFIntegrations/WFIntegrations.uplugin` or
   `Plugins/WFInfluenceMapsIntegration/WFInfluenceMapsIntegration.uplugin`, respectively.
3. Enable WF Integrations, WF Influence Maps Integration, or both in the Unreal Plugins window
   and restart the editor. WF Integrations also enables the Smart Objects, Gameplay Abilities
   and Gameplay Behavior Smart Objects engine plugins.

To build from source, copy the corresponding plugin folders from this repository into
your project's `Plugins` folder and build the project with its matching Fab dependencies.

## Upgrade from the combined plugin

The new downloads keep version 3.5.0. Replace the whole `Plugins/WFIntegrations` folder with
the new copy if you use its Smart Object or GAS classes. If you only use the influence-map
classes, disable WF Integrations in your project and remove the old `WFIntegrations` folder.
Install and enable `WFInfluenceMapsIntegration` before opening any assets that use
`WFInfluenceMapConsideration` or `WFMoveToInfluenceMapValueAction`. Its Core Redirects
resolve the old asset references. In C++ projects, add `WFInfluenceMapsIntegration` to the
module dependencies for code that uses either class.

- [WFIntegrations class list and release notes](WFIntegrations/README.md)
- [WFInfluenceMapsIntegration setup example and release notes](WFInfluenceMapsIntegration/README.md)
- [Wise Feline integrations guide](https://www.nooparmygames.com/WF-UtilityAI-Unreal/articles/integrations.html)
- [Built-in Utility AI actions and considerations](https://www.nooparmygames.com/WF-UtilityAI-Unreal/articles/builtins.html)
