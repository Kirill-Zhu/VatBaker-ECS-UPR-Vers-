# VatBaker

[![npm version](https://badge.fury.io/js/ga.fuquna.vatbaker.svg)](https://badge.fury.io/js/ga.fuquna.vatbaker)
[![openupm](https://img.shields.io/npm/v/ga.fuquna.vatbaker?label=openupm&registry_uri=https://package.openupm.com)](https://openupm.com/packages/ga.fuquna.vatbaker/)

A tool to bake [VAT (Vertex Animation Texture)][VAT] from AnimationClip with sample shaders for Unity.

[VAT]:https://medium.com/tech-at-wildlife-studios/texture-animation-techniques-1daecb316657

![](Documentation~/vatbaker.webp)


# Installation

**Edit > ProjectSettings... > Package Manager > Scoped Registries**

Enter the following and click the Save button.

```
"name": "fuqunaga",
"url": "https://registry.npmjs.com",
"scopes": [ "ga.fuquna" ]
```
![](Documentation~/2022-04-12-17-29-38.png)


**Window > Package Manager**

Select `MyRegistries` in `Packages:`

![](Documentation~/2022-04-12-17-40-26.png)

Select `VatBaker` and click the Install button


# Usage

1. **Window > VatBaker**
1. Set a GamObject with Animation and SkinnedMeshRenderer.
1. (Optional) Set other parameters.
1. Push the Bake button.
1. Assets are created under `Assets/VatBakerOutput` and a VAT GameObject is put in the hierarchy.

![](Documentation~/vatbaker_window.webp)


# Use VAT on your shader

### Use VAT functions at the vertex shader.

```hlsl
#include `Packages/ga.fuquna.vatbaker/Shader/vat.hlsl`
```

vertex shader

```hlsl
float animationTime = CalcVatAnimationTime(<baseTime[sec]>);
float vertexPositionLocal = GetVatPosition(vertexId, animationTime);
float vertexNormalLocal = GetVatNormal(vertexId, animationTime);
```

See [VatUnlit.shader][VatUnlit], [VatSurfaceStandard.shader][VatSurfaceStandard]

[VatUnlit]:https://github.com/fuqunaga/VatBaker/blob/main/Packages/ga.fuquna.vatbaker/Shader/VatUnlit.shader

[VatSurfaceStandard]:https://github.com/fuqunaga/VatBaker/blob/main/Packages/ga.fuquna.vatbaker/Shader/VatSurfaceStandard.shader


### Set material properties for VAT.  

| Property name   | Value               |
| --------------- | ------------------- |
| _VatPositionTex | Assets/VatBakderOutput/*/*.posTex.asset |
| _VatNormalTex   | Assets/VatBakderOutput/*/*.normTex.asset   |
| _VatAnimFps   | Baked animation fps   |
| _VatAnimLength   | Baked animation length[sec]   |

It is recommended to duplicate the material under Assets/VatBakerOutput and change the shader so that the original property values can be used as they are.


# VAT with Unity Entities (ECS)

![](Documentation~/ECS.webp)

This fork includes `VatBaker/VatUnlit_DOTS`, a URP shader for rendering VAT-animated meshes with Unity Entities Graphics (DOTS instancing). The VAT animation is evaluated in the vertex shader; entities can share the same mesh and material.

## Requirements

The sample project uses Unity Editor `6000.4.7f1`, Universal Render Pipeline `17.4.0`, Entities `6.4.0`, and Entities Graphics `6.4.0` (see `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`).

## Run the ECS sample

Open `Assets/Scenes/PerformanceTest/PrefomanceTest.unity` in this project and run it. `PrefabsBaker` converts the Rhino prefab for Entities Graphics, and `SpawnSystem` creates a 20 × 50 grid (1,000 entities).


## Use the DOTS VAT shader

1. Bake the animation with VatBaker as described above.
2. Use the mesh that was baked with the VAT data. The shader reads vertex positions by `SV_VertexID`, so the mesh's vertex count and ordering must match the baked data.
3. Set the material shader to `VatBaker/VatUnlit_DOTS`, then assign `_MainTex`, `_VatPositionTex`, `_VatAnimFps`, and `_VatAnimLength` using the baked assets and animation settings.
4. Use this material on a prefab rendered through Entities Graphics, then bake and instantiate the prefab as an entity. The included `PrefabsBaker` and `SpawnSystem` show one example.

The DOTS shader is unlit and samples the VAT position texture; it does not sample `_VatNormalTex`. Animation time is based on `_Time.y + _AnimationTimeOffset` and wraps at `_VatAnimLength`. `_AnimationTimeOffset` is declared as a DOTS-instanced material property. The included sample does not assign a per-entity offset, so instances use the material's default offset unless you add an ECS material-property component for it.


# Example Asset

- [Rhino Animation Walk](https://sketchfab.com/3d-models/rhino-animation-walk-a915d9179fe6422b9d669a3a0d726b8e) © GremorySaiyan [(Licensed under CC BY 4.0)](https://creativecommons.org/licenses/by/4.0/)


# Reference
- [Texture Animation: Applying Morphing and Vertex Animation Techniques](https://medium.com/tech-at-wildlife-studios/texture-animation-techniques-1daecb316657)
- [VertexAnimator](https://github.com/nobnak/VertexAnimator)
- [Animation-Texture-Baker](https://github.com/sugi-cho/Animation-Texture-Baker)
