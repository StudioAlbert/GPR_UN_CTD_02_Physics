# GPR-UN-CTD-02 — Déplacement par Rigidbody, forces et colliders

Companion for the session *Déplacement par Rigidbody — forces et colliders* (SAE Institute
Geneva, GP-926).

Not a game: one 3D scene per physics idea, primitives only. Grey is static, blue is dynamic,
orange is kinematic or runs the demo, green is what you drive. Turn on **Gizmos** in the Game view toolbar to
read the names above the objects (built-in label icons). **R** puts every moving object back where it started;
the key is a field of `Reset On Key`.

| | Unity 6000.4.10f1 · URP 3D |
|---|---|
| Rebuild the scenes | menu *Companion › Rebuild the demo scenes* |

```bash
git clone https://github.com/StudioAlbert/GPR_UN_CTD_02_Physics.git
```

## Eleven scenes

| Scene | Namespace | Keys | What it shows |
|---|---|---|---|
| `01 - Mass and drag` | `Chapter1MassAndDrag` | Space | five cubes get the same kick: reference, mass 4, linear damping 2, angular damping 5, no gravity. The trails draw the difference |
| `02 - Fixed update` | `Chapter2FixedUpdate` | Space | three pairs, the wrong place and the right one: a force added in `Update` or in `FixedUpdate`, a jump read in `FixedUpdate` or in `Update`, a shuttle with and without interpolation. Change *Frames Per Second* on `Frame Rate` during Play |
| `03 - Walkers` | `Chapter3Walkers` | WASD | four walkers, the same input: `Transform`, `MovePosition`, `linearVelocity`, `AddForce`. Each has a wall ahead (W), a slope behind (S), a crate on its left (A) |
| `04 - Force modes` | `Chapter4ForceModes` | Space, hold P | one cube, and the orange `Force Mode Demo` that runs it: pick the `ForceMode`, the mass and the amount on it in the Inspector, even during Play. Space applies the amount once, P every physics step |
| `06 - Collider shapes` | — | R | four identical cubes, four colliders, a tilted plate inside four walls: the box and the convex mesh stay, the sphere rolls off, the capsule topples |
| `07 - Physics materials` | — | R | on a 30° ramp, Ice slides, Wood creeps, Rubber holds. On the floor, three balls with bounciness 0, 0.5 and 1 |
| `08 - Tunneling` | `Chapter8Tunneling` | Space | four bullets at a wall: only the fast one with *Collision Detection: Discrete* against a thin wall goes through |
| `09 - Triggers` | `Chapter9Triggers` | — | trigger zones that log in the Console and turn green. Zone 1 never fires: neither it nor its mover has a Rigidbody |
| `10 - Contact info` | `Chapter10ContactInfo` | Space | two balls thrown at two tilted blocks. Each contact leaves a `ContactProbe` object where it happened, named after the object hit and its tag: the normal in green, the relative velocity in yellow. Only the block tagged `Hazard` turns its ball red |
| `11 - Collision matrix` | `Chapter11CollisionMatrix` | Space | one volley, two lanes: the projectile goes through the ally (layer `Player`) and knocks the enemy over (layer `Enemy`). See *Project Settings › Physics › Layer Collision Matrix* |
| `12 - Explodable` | `Chapter12Explodable` | Space | a numbered copy of the `Grenade` prefab thrown at numbered barrels. Grenade and barrels share one `Explodable` component, found with `TryGetComponent`; the Console tells who set off whom (`Barrel.04 exploded, set off by Barrel.03`). The crates are only pushed. Re-enter Play to start again |

What the walkers do, measured:

| | Wall | Slope | Crate |
|---|---|---|---|
| `Transform` | goes through | goes through | shoves it sideways, by overlap |
| `MovePosition` | stops | climbs | pushes it, sinking into it a little |
| `linearVelocity` | stops | climbs | pushes it |
| `AddForce` | stops | climbs, takes off at the top | pushes it, and drifts |

The physics rate is set in *Edit › Project Settings › Time › Fixed Timestep* (0.02 s). Raise
it to 0.1 to make the interpolation pair of `02 - Fixed update` obvious.
`02 - Art/` and `04 - Physics Materials/` are written by the rebuild menu.
