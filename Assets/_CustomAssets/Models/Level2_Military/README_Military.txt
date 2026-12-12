MILITARY PACK - "Merah Putih" Indonesian (TNI-style) jungle military camp, PS1 style (matches AssetCrates.blend)
=========================================================================================
Military_Assets.blend   Everything in one scene (5 collections), textures packed inside
Textures/               Shared textures: photo-style, shrunk to 32/64/128 px -> use Point filter
Previews/               Renders of each group

Flag_Objective/      Flag_MerahPutih - big red-white flag on a pole (final goal / raise the flag)
                     pole + 6-bone rig + cloth (Armature + Solidify 0.01, like the team flag)
                     wave animation "FlagWave_MerahPutih" (frames 1-120, loops) is in the FBX
Collectible_Flags/   Small Merah Putih flags to hide around the level (Slender-style "find them all"):
                     Flag_Stick (bamboo stick in the ground), Flag_Pinned (nailed to a wall/tree, pivot at the wall,
                     faces -Y in Blender), Flag_Folded (on ground/crate), Flag_Hanging (snagged on barbed wire),
                     Flag_Tied (tied to a post). All share material Mil_Flag_MerahPutih.
RadioTower_Enemy/    RadioTower_Enemy - 11 m lattice tower, red/white legs, ladder on the -Y side
                     -> child RadioTower_Head  : pivot at its base, rotate on Y in Unity to sweep
                     -> child RadioTower_Light : red warning light (Mil_Light_Red), blink it
                     -> child RadioTower_Beam  : searchlight cone down to the ground (Mil_Light_Beam).
                        Turns with the head. Make it transparent/additive, no shadows, and use its mesh
                        as the "caught" trigger (Mesh Collider, convex, Is Trigger).
Obstacles/           Sandbag_Wall, Sandbag_Curve, BarbedWire_Coil, BarbedWire_Fence, Tank_Trap,
                     Wooden_Barricade, Concrete_Barrier, Log_Barricade, Boom_Gate (child Boom_Gate_Arm, pivot at hinge)
Environment_Military/ Pos_Jaga (red-white guard booth with a small Merah Putih flag), Curb_MerahPutih,
                     Fence_Bamboo_MerahPutih, Tent_Army (loreng), Watchtower, Tin_Shack, Bunker_Sandbag, Camo_Net, Jeep_Military, Oil_Drum,
                     Oil_Drum_Group, Ammo_Crate, Ammo_Crate_Stack, Jerry_Can, Generator, Lamp_Post, Sign_Warning

Indonesian look: Mil_Loreng / Mil_Camo = loreng Malvinas-style camo (hijau tentara, coklat tua, krem),
Mil_Metal_Olive = hijau tentara paint, red-white painted posts/curbs/fence (Mil_RW_Bands), warning sign says "AWAS!".
No official TNI insignia or logos are used.

Team conventions: separate material per surface (all named Mil_*), tiny textures on Closest, flat shading,
scale 1, pivot at ground centre, Solidify on cloth/shell objects (applied in the FBX).

Unity
-----
1. Drag the whole Military_Pack folder into Assets/ (keep Textures/ next to the FBX folders).
2. Textures: Filter Mode = Point (no filter), Compression = None, Wrap = Repeat.
3. Flag_MerahPutih: Rig = Generic, Animation tab -> tick Loop Time on the FlagWave clip.
4. Mil_Light_Red / Mil_Light_Yellow: turn on Emission. Mil_Light_Beam: Transparent/additive, alpha ~0.2.
5. Little Nightmares scale tip: the world can be scaled up 1.5-2x so the kids feel tiny.
