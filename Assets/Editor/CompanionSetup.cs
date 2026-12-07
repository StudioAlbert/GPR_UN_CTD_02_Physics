using System.Collections.Generic;
using Chapter1MassAndDrag;
using Chapter2FixedUpdate;
using Chapter3Walkers;
using Chapter4ForceModes;
using Chapter5Vehicle;
using Chapter8Tunneling;
using Chapter9Triggers;
using Chapter10ContactInfo;
using Chapter11CollisionMatrix;
using Chapter12Explodable;
using Shared;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Builds the twelve demo scenes from scratch. Run it from the menu, or in batch
/// mode with -executeMethod CompanionSetup.BuildAll.
/// Colours: grey is static, blue is dynamic, orange is kinematic, green is
/// what you drive.
/// </summary>
public static class CompanionSetup
{
    private const string ScenesFolder = "Assets/01 - Scenes";
    private const string ArtFolder = "Assets/02 - Art";
    private const string PhysicsMaterialsFolder = "Assets/04 - Physics Materials";

    private static readonly Color Grey = new Color(0.55f, 0.55f, 0.58f);
    private static readonly Color DarkGrey = new Color(0.35f, 0.35f, 0.38f);
    private static readonly Color Blue = new Color(0.3f, 0.6f, 1f);
    private static readonly Color Orange = new Color(1f, 0.6f, 0.2f);
    private static readonly Color Green = new Color(0.3f, 0.8f, 0.4f);
    private static readonly Color Yellow = new Color(1f, 0.85f, 0.2f);
    private static readonly Color Red = new Color(0.9f, 0.2f, 0.2f);

    [MenuItem("Companion/Rebuild the demo scenes")]
    public static void BuildAll()
    {
        var scenes = new List<EditorBuildSettingsScene>
        {
            new EditorBuildSettingsScene(BuildMassAndDrag(), true),
            new EditorBuildSettingsScene(BuildFixedUpdate(), true),
            new EditorBuildSettingsScene(BuildWalkers(), true),
            new EditorBuildSettingsScene(BuildForceModes(), true),
            new EditorBuildSettingsScene(BuildVehicle(), true),
            new EditorBuildSettingsScene(BuildColliderShapes(), true),
            new EditorBuildSettingsScene(BuildPhysicsMaterials(), true),
            new EditorBuildSettingsScene(BuildTunneling(), true),
            new EditorBuildSettingsScene(BuildTriggers(), true),
            new EditorBuildSettingsScene(BuildContactInfo(), true),
            new EditorBuildSettingsScene(BuildCollisionMatrix(), true),
            new EditorBuildSettingsScene(BuildExplodable(), true)
        };
        EditorBuildSettings.scenes = scenes.ToArray();

        AssetDatabase.SaveAssets();
        Debug.Log("CompanionSetup: " + scenes.Count + " scenes written in " + ScenesFolder + ".");
    }

    // Five bodies, one kick: only their Rigidbody settings differ.
    private static string BuildMassAndDrag()
    {
        Scene scene = FreshScene(new Vector3(-14f, 9f, -14f), new Vector3(0f, 2f, 4f));
        Floor(40f);

        Rigidbody reference = Launchable("Reference", -6f);
        Rigidbody heavy = Launchable("Heavy (mass 4)", -3f);
        heavy.mass = 4f;
        Rigidbody damped = Launchable("Damped (linear damping 2)", 0f);
        damped.linearDamping = 2f;
        Rigidbody spinDamped = Launchable("Spin damped (angular damping 5)", 3f);
        spinDamped.angularDamping = 5f;
        Rigidbody floating = Launchable("No gravity", 6f);
        floating.useGravity = false;

        var launcher = new GameObject("Launcher").AddComponent<Launcher>();
        SetObjects(launcher, "bodies", reference, heavy, damped, spinDamped, floating);

        return Save(scene, "01 - Mass and drag");
    }

    private static Rigidbody Launchable(string name, float x)
    {
        GameObject cube = Block(name, new Vector3(x, 0.5f, -6f), Vector3.one, Blue);
        var trail = cube.AddComponent<TrailRenderer>();
        trail.time = 4f;
        trail.widthMultiplier = 0.1f;
        trail.sharedMaterial = UnlitMaterial("Trail", Color.white);
        cube.AddComponent<NameLabel>();
        cube.AddComponent<ResetOnKey>();
        return cube.AddComponent<Rigidbody>();
    }

    // Three pairs: the wrong place and the right place for each call.
    private static string BuildFixedUpdate()
    {
        Scene scene = FreshScene(new Vector3(0f, 11f, -17f), new Vector3(0f, 1f, 0f));
        Floor(40f);
        new GameObject("Frame Rate").AddComponent<FrameRate>();

        Floating("Push in Update", new Vector3(-10f, 1f, 6f)).AddComponent<PushInUpdate>();
        Floating("Push in FixedUpdate", new Vector3(-10f, 1f, 4f)).AddComponent<PushInFixedUpdate>();

        Grounded("Jump read in FixedUpdate", new Vector3(-1.5f, 0.5f, 0f)).AddComponent<JumpReadInFixedUpdate>();
        Grounded("Jump read in Update", new Vector3(1.5f, 0.5f, 0f)).AddComponent<JumpReadInUpdate>();

        GameObject still = Floating("No interpolation", new Vector3(0f, 1f, -4f));
        still.AddComponent<Shuttle>();
        GameObject smooth = Floating("Interpolate", new Vector3(0f, 1f, -6f));
        smooth.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;
        smooth.AddComponent<Shuttle>();

        return Save(scene, "02 - Fixed update");
    }

    private static GameObject Floating(string name, Vector3 position)
    {
        GameObject go = Grounded(name, position);
        var body = go.GetComponent<Rigidbody>();
        body.useGravity = false;
        body.linearDamping = 1f;
        return go;
    }

    private static GameObject Grounded(string name, Vector3 position)
    {
        GameObject go = Block(name, position, Vector3.one, Blue);
        go.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        go.AddComponent<NameLabel>();
        go.AddComponent<ResetOnKey>();
        return go;
    }

    // Four walkers, the same input, four ways to move. Each one has a wall
    // ahead (W), a slope behind (S) and a crate on its left (A).
    private static string BuildWalkers()
    {
        Scene scene = FreshScene(new Vector3(0f, 15f, -21f), new Vector3(0f, 0f, -1f));
        Floor(48f);

        Walker("Transform", -12f, false).AddComponent<TransformWalker>();
        Walker("MovePosition", -4f, true).AddComponent<MovePositionWalker>();
        Walker("linearVelocity", 4f, true).AddComponent<VelocityWalker>();
        Walker("AddForce", 12f, true).AddComponent<ForceWalker>();

        return Save(scene, "03 - Walkers");
    }

    private static GameObject Walker(string name, float x, bool withBody)
    {
        Block("Wall", new Vector3(x, 1.5f, 4f), new Vector3(4f, 3f, 0.5f), DarkGrey);
        Block("Slope", new Vector3(x, 0.8f, -7f), new Vector3(3f, 0.5f, 8f), Grey)
            .transform.rotation = Quaternion.Euler(15f, 0f, 0f);
        GameObject crate = Block("Crate", new Vector3(x - 2.5f, 0.5f, 0f), Vector3.one, Blue);
        crate.AddComponent<Rigidbody>();
        crate.AddComponent<ResetOnKey>();

        GameObject walker = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        walker.name = name;
        walker.transform.position = new Vector3(x, 1f, 0f);
        walker.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Green", Green);
        walker.AddComponent<NameLabel>();
        walker.AddComponent<ResetOnKey>();
        if (withBody)
        {
            walker.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        }

        return walker;
    }

    // Four modes on a light cube, the same four on a heavy one.
    private static string BuildForceModes()
    {
        Scene scene = FreshScene(new Vector3(0f, 12f, -15f), new Vector3(0f, 0f, -1f));
        Floor(40f);

        ForceMode[] modes = { ForceMode.Force, ForceMode.Acceleration, ForceMode.Impulse, ForceMode.VelocityChange };
        for (int i = 0; i < modes.Length; i++)
        {
            Pushed(modes[i], 1f, 4.5f - 1.5f * i);
            Pushed(modes[i], 4f, -2f - 1.5f * i);
        }

        return Save(scene, "04 - Force modes");
    }

    private static void Pushed(ForceMode mode, float mass, float z)
    {
        GameObject cube = Block(mode + ", mass " + mass, new Vector3(-8f, 1f, z), Vector3.one * (mass > 1f ? 1.2f : 0.8f), Blue);
        var body = cube.AddComponent<Rigidbody>();
        body.mass = mass;
        body.useGravity = false;
        var so = new SerializedObject(cube.AddComponent<ModePusher>());
        so.FindProperty("mode").enumValueIndex = System.Array.IndexOf(System.Enum.GetValues(typeof(ForceMode)), mode);
        so.ApplyModifiedPropertiesWithoutUndo();
        cube.AddComponent<NameLabel>();
        cube.AddComponent<ResetOnKey>();
    }

    // An arena: grey static walls and ramp, blue crates, orange kinematic
    // obstacles (one still, one sweeping), and the green vehicle.
    private static string BuildVehicle()
    {
        Scene scene = FreshScene(new Vector3(0f, 26f, -24f), Vector3.zero);
        Floor(30f);
        Block("Wall North", new Vector3(0f, 0.75f, 15f), new Vector3(30f, 1.5f, 0.5f), DarkGrey);
        Block("Wall South", new Vector3(0f, 0.75f, -15f), new Vector3(30f, 1.5f, 0.5f), DarkGrey);
        Block("Wall East", new Vector3(15f, 0.75f, 0f), new Vector3(0.5f, 1.5f, 30f), DarkGrey);
        Block("Wall West", new Vector3(-15f, 0.75f, 0f), new Vector3(0.5f, 1.5f, 30f), DarkGrey);
        Block("Ramp", new Vector3(8f, 0.6f, -4f), new Vector3(4f, 0.5f, 6f), Grey)
            .transform.rotation = Quaternion.Euler(-15f, 0f, 0f);

        for (int i = 0; i < 3; i++)
        {
            GameObject crate = Block("Crate", new Vector3(-6f + 1.2f * i, 0.5f, 2f), Vector3.one, Blue);
            crate.AddComponent<Rigidbody>();
            crate.AddComponent<ResetOnKey>();
        }

        GameObject pillar = Block("Kinematic Pillar", new Vector3(-8f, 1f, -6f), new Vector3(1.5f, 2f, 1.5f), Orange);
        pillar.AddComponent<Rigidbody>().isKinematic = true;

        GameObject sweeper = Block("Sweeper", new Vector3(-10f, 0.75f, 9f), new Vector3(4f, 1.5f, 1f), Orange);
        var sweeperBody = sweeper.AddComponent<Rigidbody>();
        sweeperBody.isKinematic = true;
        sweeperBody.interpolation = RigidbodyInterpolation.Interpolate;
        var so = new SerializedObject(sweeper.AddComponent<Sweeper>());
        so.FindProperty("travel").vector3Value = new Vector3(20f, 0f, 0f);
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject vehicle = Block("Vehicle", new Vector3(0f, 0.5f, -8f), new Vector3(1.6f, 0.8f, 3f), Green);
        var body = vehicle.AddComponent<Rigidbody>();
        body.linearDamping = 1f;
        body.angularDamping = 3f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        vehicle.AddComponent<Vehicle>();
        vehicle.AddComponent<ResetOnKey>();

        return Save(scene, "05 - Vehicle");
    }

    // Four identical cubes, four collider shapes, one tilted plate.
    private static string BuildColliderShapes()
    {
        Scene scene = FreshScene(new Vector3(0f, 6f, -12f), new Vector3(0f, 1f, 0f));
        Floor(40f);
        Block("Plate", new Vector3(0f, 0.5f, 0f), new Vector3(12f, 0.5f, 6f), Grey)
            .transform.rotation = Quaternion.Euler(8f, 0f, 0f);

        GameObject box = Dropped("Box Collider", -4.5f);
        box.AddComponent<Rigidbody>();

        GameObject sphere = Dropped("Sphere Collider", -1.5f);
        Object.DestroyImmediate(sphere.GetComponent<BoxCollider>());
        sphere.AddComponent<SphereCollider>();
        sphere.AddComponent<Rigidbody>();

        GameObject capsule = Dropped("Capsule Collider", 1.5f);
        Object.DestroyImmediate(capsule.GetComponent<BoxCollider>());
        var capsuleCollider = capsule.AddComponent<CapsuleCollider>();
        capsuleCollider.radius = 0.3f;
        capsuleCollider.height = 1f;
        capsule.AddComponent<Rigidbody>();

        GameObject mesh = Dropped("Mesh Collider (convex)", 4.5f);
        Object.DestroyImmediate(mesh.GetComponent<BoxCollider>());
        mesh.AddComponent<MeshCollider>().convex = true;
        mesh.AddComponent<Rigidbody>();

        return Save(scene, "06 - Collider shapes");
    }

    private static GameObject Dropped(string name, float x)
    {
        GameObject cube = Block(name, new Vector3(x, 4f, 0f), Vector3.one, Blue);
        cube.transform.rotation = Quaternion.Euler(25f, 40f, 15f);
        cube.AddComponent<NameLabel>();
        cube.AddComponent<ResetOnKey>();
        return cube;
    }

    // Three crates on a 30° ramp (friction), three balls on the floor (bounce).
    private static string BuildPhysicsMaterials()
    {
        Scene scene = FreshScene(new Vector3(13f, 8f, -13f), new Vector3(0f, 2f, 0f));
        Floor(40f);

        Quaternion tilt = Quaternion.Euler(30f, 0f, 0f);
        var rampCenter = new Vector3(-4f, 2.5f, 0f);
        Block("Ramp", rampCenter, new Vector3(8f, 0.5f, 10f), Grey).transform.rotation = tilt;

        // Up the slope, and away from its surface.
        Vector3 upSlope = tilt * Vector3.back;
        Vector3 normal = tilt * Vector3.up;
        Crate("Ice", rampCenter + new Vector3(-2.5f, 0f, 0f) + upSlope * 3f + normal * 0.76f, tilt,
            Friction("Ice", 0f, PhysicsMaterialCombine.Minimum));
        Crate("Wood", rampCenter + upSlope * 3f + normal * 0.76f, tilt,
            Friction("Wood", 0.2f, PhysicsMaterialCombine.Minimum));
        Crate("Rubber", rampCenter + new Vector3(2.5f, 0f, 0f) + upSlope * 3f + normal * 0.76f, tilt,
            Friction("Rubber", 1f, PhysicsMaterialCombine.Maximum));

        Ball("Bounciness 0", 3f, Bounce("Bounce 0", 0f));
        Ball("Bounciness 0.5", 5f, Bounce("Bounce 0.5", 0.5f));
        Ball("Bounciness 1", 7f, Bounce("Bounce 1", 1f));

        return Save(scene, "07 - Physics materials");
    }

    private static void Crate(string name, Vector3 position, Quaternion rotation, PhysicsMaterial material)
    {
        GameObject crate = Block(name, position, Vector3.one, Blue);
        crate.transform.rotation = rotation;
        crate.GetComponent<Collider>().sharedMaterial = material;
        crate.AddComponent<Rigidbody>();
        crate.AddComponent<NameLabel>();
        crate.AddComponent<ResetOnKey>();
    }

    private static void Ball(string name, float x, PhysicsMaterial material)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        ball.transform.position = new Vector3(x, 5f, 0f);
        ball.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Blue", Blue);
        ball.GetComponent<Collider>().sharedMaterial = material;
        ball.AddComponent<Rigidbody>();
        ball.AddComponent<NameLabel>();
        ball.AddComponent<ResetOnKey>();
    }

    // The floor has no physics material: friction 0.6, bounciness 0. The
    // combine mode decides which of the two values wins: with Average, the
    // floor's 0.6 would hold Ice and Wood in place.
    private static PhysicsMaterial Friction(string name, float friction, PhysicsMaterialCombine combine)
    {
        PhysicsMaterial material = PhysicsMaterialAsset(name);
        material.staticFriction = friction;
        material.dynamicFriction = friction;
        material.frictionCombine = combine;
        return material;
    }

    private static PhysicsMaterial Bounce(string name, float bounciness)
    {
        PhysicsMaterial material = PhysicsMaterialAsset(name);
        material.bounciness = bounciness;
        material.bounceCombine = PhysicsMaterialCombine.Maximum;
        return material;
    }

    private static PhysicsMaterial PhysicsMaterialAsset(string name)
    {
        string path = PhysicsMaterialsFolder + "/" + name + ".physicMaterial";
        var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path);
        if (material == null)
        {
            material = new PhysicsMaterial(name);
            System.IO.Directory.CreateDirectory(PhysicsMaterialsFolder);
            AssetDatabase.CreateAsset(material, path);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    // Four bullets fired at a wall: too fast, too thin, wrong mode.
    private static string BuildTunneling()
    {
        Scene scene = FreshScene(new Vector3(0f, 9f, -17f), new Vector3(0f, 0f, 0f));
        Floor(60f);

        Lane("Fast - Discrete", -4.5f, 150f, CollisionDetectionMode.Discrete, false);
        Lane("Fast - Continuous", -1.5f, 150f, CollisionDetectionMode.Continuous, false);
        Lane("Fast - Discrete - thick wall", 1.5f, 150f, CollisionDetectionMode.Discrete, true);
        Lane("Slow - Discrete", 4.5f, 15f, CollisionDetectionMode.Discrete, false);

        return Save(scene, "08 - Tunneling");
    }

    private static void Lane(string name, float x, float speed, CollisionDetectionMode detection, bool thickWall)
    {
        if (thickWall)
        {
            Block("Thick Wall", new Vector3(x, 1f, 9f), new Vector3(2f, 2f, 6f), DarkGrey);
        }
        else
        {
            Block("Thin Wall", new Vector3(x, 1f, 6f), new Vector3(2f, 2f, 0.1f), DarkGrey);
        }

        GameObject bullet = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bullet.name = name;
        bullet.transform.position = new Vector3(x, 1f, -8f);
        bullet.transform.localScale = Vector3.one * 0.3f;
        bullet.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Yellow", Yellow);
        var body = bullet.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.collisionDetectionMode = detection;
        var so = new SerializedObject(bullet.AddComponent<Bullet>());
        so.FindProperty("speed").floatValue = speed;
        so.ApplyModifiedPropertiesWithoutUndo();
        bullet.AddComponent<NameLabel>();
        bullet.AddComponent<ResetOnKey>();
    }

    // Who wakes a trigger up: at least one of the two needs a Rigidbody.
    private static string BuildTriggers()
    {
        Scene scene = FreshScene(new Vector3(0f, 11f, -15f), new Vector3(0f, 1f, -1f));
        Floor(40f);

        Mover("Mover (no Rigidbody)", 3f, false);
        Zone("Zone 1 (no Rigidbody)", new Vector3(-4f, 0f, 3f), false);
        Zone("Zone 2 (kinematic Rigidbody)", new Vector3(4f, 0f, 3f), true);

        Mover("Mover (kinematic Rigidbody)", -1f, true);
        Zone("Zone 3 (no Rigidbody)", new Vector3(-4f, 0f, -1f), false);
        Zone("Zone 4 (kinematic Rigidbody)", new Vector3(4f, 0f, -1f), true);

        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Ball (dynamic Rigidbody)";
        ball.transform.position = new Vector3(0f, 7f, -5f);
        ball.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Blue", Blue);
        ball.AddComponent<Rigidbody>();
        ball.AddComponent<NameLabel>();
        ball.AddComponent<ResetOnKey>();
        Zone("Zone 5 (no Rigidbody)", new Vector3(0f, 2.5f, -5f), false);

        return Save(scene, "09 - Triggers");
    }

    private static void Mover(string name, float z, bool withBody)
    {
        GameObject mover = Block(name, new Vector3(0f, 0.5f, z), Vector3.one * 0.8f, withBody ? Orange : DarkGrey);
        if (withBody)
        {
            mover.AddComponent<Rigidbody>().isKinematic = true;
        }

        mover.AddComponent<Oscillator>();
        mover.AddComponent<NameLabel>();
    }

    private static void Zone(string name, Vector3 position, bool withBody)
    {
        var zone = new GameObject(name);
        zone.transform.position = position;
        var box = zone.AddComponent<BoxCollider>();
        box.isTrigger = true;
        // Lifted off the floor, or the floor itself would enter the zone.
        box.center = new Vector3(0f, 1.1f, 0f);
        box.size = new Vector3(2f, 1.8f, 2f);
        if (withBody)
        {
            zone.AddComponent<Rigidbody>().isKinematic = true;
        }

        GameObject pad = Block("Pad", position + new Vector3(0f, 0.03f, 0f), new Vector3(2f, 0.05f, 2f), Color.white);
        Object.DestroyImmediate(pad.GetComponent<BoxCollider>());
        pad.transform.SetParent(zone.transform, true);

        var so = new SerializedObject(zone.AddComponent<TriggerZone>());
        so.FindProperty("pad").objectReferenceValue = pad.GetComponent<MeshRenderer>();
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // Two balls thrown at two tilted blocks: what OnCollisionEnter receives,
    // drawn at the contact. Only the block tagged Hazard turns its ball red.
    private static string BuildContactInfo()
    {
        AddTag("Wall");
        AddTag("Hazard");
        Scene scene = FreshScene(new Vector3(-9f, 9f, -12f), new Vector3(0f, 1f, 1f));
        Floor(30f);

        GameObject wall = Block("Wall", new Vector3(-3f, 1.5f, 4f), new Vector3(4f, 3f, 0.5f), DarkGrey);
        wall.transform.rotation = Quaternion.Euler(0f, 30f, 0f);
        wall.tag = "Wall";
        wall.AddComponent<NameLabel>();
        GameObject hazard = Block("Spikes", new Vector3(3f, 1.5f, 4f), new Vector3(4f, 3f, 0.5f), Red);
        hazard.transform.rotation = Quaternion.Euler(0f, -20f, 0f);
        hazard.tag = "Hazard";
        hazard.AddComponent<NameLabel>();

        ProbeBall("Ball A", new Vector3(-3f, 1.5f, -6f));
        ProbeBall("Ball B", new Vector3(3f, 1.5f, -6f));

        return Save(scene, "10 - Contact info");
    }

    private static void ProbeBall(string name, Vector3 position)
    {
        GameObject ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = name;
        ball.transform.position = position;
        ball.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Blue", Blue);
        ball.GetComponent<Collider>().sharedMaterial = Bounce("Bounce 1", 1f);
        var body = ball.AddComponent<Rigidbody>();
        body.useGravity = false;
        ball.AddComponent<Thrower>();
        var so = new SerializedObject(ball.AddComponent<ContactProbe>());
        so.FindProperty("body").objectReferenceValue = ball.GetComponent<MeshRenderer>();
        so.ApplyModifiedPropertiesWithoutUndo();
        ball.AddComponent<NameLabel>();
    }

    // Two lanes, one volley. The projectiles go through the ally (layer
    // Player) and knock the enemy over (layer Enemy): the matrix decides.
    private static string BuildCollisionMatrix()
    {
        int player = AddLayer("Player");
        int enemy = AddLayer("Enemy");
        int projectile = AddLayer("Projectile");
        Physics.IgnoreLayerCollision(projectile, player, true);
        Physics.IgnoreLayerCollision(projectile, projectile, true);

        Scene scene = FreshScene(new Vector3(-12f, 8f, -12f), new Vector3(0f, 0.5f, 1f));
        Floor(30f);
        Block("Back Wall", new Vector3(0f, 1.5f, 9f), new Vector3(12f, 3f, 0.5f), DarkGrey);

        GameObject ally = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        ally.name = "Ally (layer Player)";
        ally.transform.position = new Vector3(-2.5f, 1f, 2f);
        ally.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Green", Green);
        ally.layer = player;
        ally.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
        ally.AddComponent<NameLabel>();
        ally.AddComponent<ResetOnKey>();

        GameObject foe = Block("Enemy (layer Enemy)", new Vector3(2.5f, 1f, 2f), new Vector3(1f, 2f, 1f), Red);
        foe.layer = enemy;
        foe.AddComponent<Rigidbody>();
        foe.AddComponent<NameLabel>();
        foe.AddComponent<ResetOnKey>();

        GameObject shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shot.name = "Projectile (layer Projectile)";
        shot.transform.localScale = Vector3.one * 0.4f;
        shot.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Yellow", Yellow);
        shot.layer = projectile;
        var shotBody = shot.AddComponent<Rigidbody>();
        shotBody.useGravity = false;
        shotBody.mass = 3f;
        shotBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        shot.SetActive(false);

        var gun = new GameObject("Gun");
        var left = new GameObject("Muzzle Left").transform;
        left.position = new Vector3(-2.5f, 1f, -6f);
        left.SetParent(gun.transform, true);
        var right = new GameObject("Muzzle Right").transform;
        right.position = new Vector3(2.5f, 1.5f, -6f);
        right.SetParent(gun.transform, true);
        var so = new SerializedObject(gun.AddComponent<ProjectileGun>());
        so.FindProperty("projectile").objectReferenceValue = shotBody;
        so.ApplyModifiedPropertiesWithoutUndo();
        SetObjects(gun.GetComponent<ProjectileGun>(), "muzzles", left, right);

        return Save(scene, "11 - Collision matrix");
    }

    // Barrels and grenades share one component, Explodable. Crates do not
    // have it: the blast pushes them, and they never go off.
    private static string BuildExplodable()
    {
        Scene scene = FreshScene(new Vector3(-10f, 9f, -10f), new Vector3(0f, 0f, 3f));
        Floor(30f);

        Barrel("Barrel", new Vector3(-0.8f, 0f, 3.5f));
        Barrel("Barrel", new Vector3(0.8f, 0f, 3.5f));
        Barrel("Barrel", new Vector3(0f, 0f, 5f));
        Barrel("Barrel (chain)", new Vector3(2f, 0f, 7f));
        Barrel("Barrel (chain)", new Vector3(4f, 0f, 9f));
        for (int i = 0; i < 4; i++)
        {
            GameObject crate = Block("Crate", new Vector3(-2.2f, 0.5f + i, 4.5f), Vector3.one, Blue);
            crate.AddComponent<Rigidbody>();
            crate.AddComponent<NameLabel>();
        }

        GameObject grenade = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        grenade.name = "Grenade";
        grenade.transform.localScale = Vector3.one * 0.35f;
        grenade.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Dark Grey", DarkGrey);
        var grenadeBody = grenade.AddComponent<Rigidbody>();
        grenade.AddComponent<Explodable>();
        grenade.AddComponent<Grenade>();
        grenade.SetActive(false);

        var thrower = new GameObject("Grenade Thrower");
        thrower.transform.position = new Vector3(0f, 1.5f, -8f);
        var so = new SerializedObject(thrower.AddComponent<GrenadeThrower>());
        so.FindProperty("grenade").objectReferenceValue = grenadeBody;
        so.ApplyModifiedPropertiesWithoutUndo();

        return Save(scene, "12 - Explodable");
    }

    private static void Barrel(string name, Vector3 position)
    {
        GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        barrel.name = name;
        barrel.transform.position = position + Vector3.up * 0.75f;
        barrel.transform.localScale = new Vector3(0.9f, 0.75f, 0.9f);
        barrel.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial("Red", Red);
        barrel.AddComponent<Explodable>();
        barrel.AddComponent<NameLabel>();
    }

    private static void AddTag(string tag)
    {
        var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tags = manager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag)
            {
                return;
            }
        }

        tags.arraySize++;
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        manager.ApplyModifiedPropertiesWithoutUndo();
    }

    // Puts the layer in the first free user slot (8 and up), or finds it there.
    private static int AddLayer(string layer)
    {
        int existing = LayerMask.NameToLayer(layer);
        if (existing >= 0)
        {
            return existing;
        }

        var manager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = manager.FindProperty("layers");
        for (int i = 8; i < layers.arraySize; i++)
        {
            if (string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue))
            {
                layers.GetArrayElementAtIndex(i).stringValue = layer;
                manager.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
        }

        throw new System.InvalidOperationException("No free layer slot for " + layer);
    }

    private static void Floor(float size)
    {
        Block("Floor", new Vector3(0f, -0.5f, 0f), new Vector3(size, 1f, size), Grey);
    }

    private static GameObject Block(string name, Vector3 position, Vector3 scale, Color color)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = name;
        cube.transform.position = position;
        cube.transform.localScale = scale;
        cube.GetComponent<MeshRenderer>().sharedMaterial = LitMaterial(ColorName(color), color);
        return cube;
    }

    private static string ColorName(Color color)
    {
        if (color == Grey) return "Grey";
        if (color == DarkGrey) return "Dark Grey";
        if (color == Blue) return "Blue";
        if (color == Orange) return "Orange";
        if (color == Green) return "Green";
        if (color == Yellow) return "Yellow";
        if (color == Red) return "Red";
        return "White";
    }

    private static Material LitMaterial(string name, Color color)
    {
        return MaterialAsset(name, "Universal Render Pipeline/Lit", color);
    }

    private static Material UnlitMaterial(string name, Color color)
    {
        return MaterialAsset(name, "Universal Render Pipeline/Unlit", color);
    }

    private static Material MaterialAsset(string name, string shader, Color color)
    {
        string path = ArtFolder + "/" + name + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find(shader));
            material.SetColor("_BaseColor", color);
            System.IO.Directory.CreateDirectory(ArtFolder);
            AssetDatabase.CreateAsset(material, path);
        }

        return material;
    }

    private static void SetObjects(Object target, string property, params Object[] values)
    {
        var so = new SerializedObject(target);
        SerializedProperty array = so.FindProperty(property);
        array.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // The default camera and directional light, the camera moved to frame the demo.
    private static Scene FreshScene(Vector3 cameraPosition, Vector3 lookAt)
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera camera = Camera.main;
        camera.transform.position = cameraPosition;
        camera.transform.LookAt(lookAt);
        return scene;
    }

    private static string Save(Scene scene, string name)
    {
        string directory = ScenesFolder + "/" + name;
        System.IO.Directory.CreateDirectory(directory);
        string path = directory + "/" + name + ".unity";
        EditorSceneManager.SaveScene(scene, path);
        return path;
    }
}
