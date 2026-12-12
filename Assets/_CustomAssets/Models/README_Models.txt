MODEL OBJECT - "Merah Putih: One For All" game (Little Nightmares style)
=========================================================================
Model team asset pack. PS1 style: small photo-style textures (32-64 px),
Point filter, flat shading, scale applied, pivot at ground centre.

  Model_Object.blend    BOTH levels in one file, textures packed inside.
                        Collections: Level1_Papua (L1_*) and Level2_Military (L2_*),
                        laid out in labelled rows ("Labels" collection = not for export).

  Level1_Papua/         Level 1 - Papua village & jungle            (68 FBX)
     Houses/  Trees/  Plants/  Bushes/  Props/  Rocks/  Backdrop/
     Textures/  Previews/  Level1_Papua.blend  README_Papua.txt

  Level2_Military/      Level 2 - TNI-style military camp            (33 FBX)
     Flag_Objective/  Collectible_Flags/  RadioTower_Enemy/
     Obstacles/  Environment_Military/
     Textures/  Previews/  Level2_Military.blend  README_Military.txt

GAMEPLAY PIECES
  Collectible_Flags  -> the "find all the flags" pickups (Slender style)
  RadioTower_Enemy   -> the enemy; RadioTower_Beam = searchlight / "caught" trigger
  Flag_Objective     -> big waving Merah Putih (animation FlagWave_MerahPutih)

UNITY QUICK SETUP
  1. Drag Level1_Papua/ and Level2_Military/ into Assets/ (keep each Textures/
     folder next to its FBX folders).
  2. All textures: Filter Mode = Point, Compression = None.
  3. Leaf / Banana / petal / card / cloth materials: Alpha Clipping ON and
     Render Face = Both  (leaves are single-sided for performance!).
  4. Flag_MerahPutih: Rig = Generic, tick Loop Time on the FlagWave clip.
  5. Mil_Light_*: Emission on. Mil_Light_Beam: transparent/additive.
  6. Fog on for the Little Nightmares depth look.


PERFORMANCE - LOTS OF TREES (Unity tips)
  - Trees come with LOD0/LOD1/LOD2 (auto LOD Group). Leave it on.
  - Tick "Enable GPU Instancing" on the tree/leaf materials, or keep the
    URP SRP Batcher on (default) - the same tree placed 100x becomes cheap.
  - Mark trees that never move as Static (batching + occlusion culling).
  - LOD2 + far backdrop trees: Cast Shadows = Off.
  - Camera Far Clip + fog: anything hidden in fog can be culled.
  - Leaves are single-sided: material Render Face = Both.
More detail per level in README_Papua.txt and README_Military.txt.
