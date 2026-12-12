LEVEL 1 - PAPUA ENVIRONMENT PACK (Merah Putih: One For All game)
================================================================
Level1_Papua.blend  -> everything, sorted into collections, textures packed
<Category>/*.fbx    -> one FBX per object, textures in ../Textures

CATEGORIES
 Houses   : Honai_Dome, Honai_Squat, Honai_Cone, Honai_Stilt, Longhouse
 Trees    : Tree_Buttress, Sago_Palm, SawitTree_PS1, Pandanus, Tree_Fern,
            Banana_Plant, Banana_Young, Banana_Tall, Banana_Clump, Banana_Dry,
            Bamboo_Clump, Vine_Hanging
 Plants   : Taro_Plant, Fern, Alang_Grass, Grass_Tuft, Cordyline_Red/Green,
            Heliconia, Wild_Ginger, Mushrooms, SweetPotato_Patch
 Bushes   : Bush, Bush_Berry, Hibiscus, Melastoma_Berry, Lantana, Croton, Bush_Leafy
 Props    : Stump, Log, Log_Mossy, Firewood_Pile, Branch, Fence_Stick, Log_Posts
 Rocks    : Rock_Large/Ore/Small/Little/Slab/Chunky/Standing/Mossy/Boulder,
            Pebbles, River_Rocks
 Backdrop : L1_* single pieces (Buttress A/B/C/Giant, FG_Buttress_Frame, Sago,
            TreeFern, Pandanus, Bamboo, Banana_Big, Treeline_Card A/B)

WHAT CHANGED
 - Houses rebuilt: plank walls + door, layered thatch with ragged eaves,
   rope bands, finial; Longhouse has gable thatch + steps
 - Bushes rebuilt with real leaves (no more blobs) + flowers/berries
 - Buttress trees rebuilt as rainforest giants: wide umbrella crown, real
   branches, big buttress root fins, hanging lianas. Every L1_Buttress_*
   has its own shape (B leans, C extra wide, Giant 6 roots). ~3k tris each
 - Banana rebuilt: layered pseudostem, torn oblong leaves with midrib, dead
   hanging leaves, fruit bunch (hands + purple heart), baby suckers;
   own textures Banana_Leaf/Stem/Dead/Fruit/Fruit_Ripe/Heart
 - Banana variants: Young (small, no fruit), Tall (ragged, ripe yellow
   bunch), Clump (3 trunks), Dry (half-dead leaves, spooky)
 - All textures redone photo-style (team AssetCrates look, 32-64 px)
 - Removed non-Papua stuff: pines, larch, autumn trees, lily pads
 - Old Papua_Assets.blend kept on your PC as backup

UNITY SETTINGS
 - Textures: Filter Mode = Point, Compression = None
 - Leaves/cards: URP Lit, Alpha Clipping ON, Render Face = Both
 - Import scale 1 (already applied), normals = Import
 - Fog on (Lighting > Environment) for the Little Nightmares depth look
 - Put Backdrop pieces in layers far -> near for parallax depth

PERFORMANCE (single-sided leaves)
 - All leaves/fronds/petals are now SINGLE-SIDED (~half the tris).
 - IMPORTANT in Unity: every Leaf / Banana / Petal / card material needs
   Render Face = Both (URP Lit > Surface Options), or the leaves will look
   see-through from behind.
 - Far backdrop L1_Buttress_A/B/C are thinned (~1.6-2.1k tris) for fog;
   L1_Buttress_Giant + L1_FG_Buttress_Frame keep the full canopy (~3-3.4k).
 - Examples: Tree_Buttress 7.0k -> 3.1k, Sawit 5.5k -> 3.8k,
   Banana_Plant 4.7k -> 3.5k, whole backdrop set 53k -> 29k tris.

LODs - FOR PLACING LOTS OF TREES
 - Every tree in Trees/ and Backdrop/ (26 FBX) contains 3 meshes:
     <Name>_LOD0  full detail      (close)
     <Name>_LOD1  ~45-55% tris     (mid)
     <Name>_LOD2  ~15-30% tris     (far)
   Unity sees the _LOD0/1/2 names and adds a LOD Group automatically on import.
   Example Tree_Buttress: 2.8k / 1.4k / 0.7k tris.
 - In Blender the LOD1/LOD2 meshes are in the collection
   "LODs (exported with trees)" (hidden, tick it on to look at them).
 - Suggested LOD Group transitions: LOD0 60% / LOD1 25% / LOD2 6% / culled <2%.
   With fog you can cull even earlier.
