using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(1000)]
public sealed class FixedDistanceSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bottlePrefab;
    [SerializeField] private bool bottlePlacementEnabled;
    [SerializeField] private bool officeOnly = true;
    [SerializeField, Min(0)] private int startingBottles = 0;
    [SerializeField, Min(1f)] private float throwSpeed = 12f;
    [SerializeField, Min(0.1f)] private float stunSeconds = 3f;
    private const float SpawnDistance = 3f;
    private int bottles;
    private float nextThrow;
    private bool spawnRequested;
    private Transform player;
    private bool Available => bottlePlacementEnabled &&
        (!officeOnly || SceneManager.GetActiveScene().name == "Office(finalScene)");

    private void Awake()
    {
        bottles = Mathf.Max(0, startingBottles);
        GameObject found = GameObject.FindGameObjectWithTag("Player");
        if (found != null) player = found.transform;
    }

    public void AddBottles(int amount)
    {
        bottles += Mathf.Max(0, amount);
        bottlePlacementEnabled = true;
    }

    private void Update()
    {
        spawnRequested = Available && !SubtitleDialogue.InteractionBlocked &&
            Mouse.current?.leftButton.wasPressedThisFrame == true;
    }

    private void LateUpdate()
    {
        if (!Available || !spawnRequested || bottlePrefab == null || Time.time < nextThrow) return;
        spawnRequested = false;
        LightResources supplies = LightResources.FindOrCreate();
        if (bottles <= 0)
        {
            if (supplies != null) supplies.ShowMessage("No bottles left.");
            return;
        }
        // This is Fixed-Z: always instantiate exactly 3 units ahead, before applying motion.
        // Refuse the throw if the fixed spawn point would put the bottle through a wall.
        foreach (RaycastHit hit in Physics.RaycastAll(transform.position, transform.forward,
            SpawnDistance + 0.2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (player != null && (hit.transform == player || hit.transform.IsChildOf(player))) continue;
            if (supplies != null) supplies.ShowMessage("Need 3 metres of clear space to throw. Step back.");
            return;
        }
        Vector3 position = transform.position + transform.forward * SpawnDistance;
        GameObject bottle = Instantiate(bottlePrefab, position, Quaternion.identity);
        BottleProjectile projectile = bottle.GetComponent<BottleProjectile>();
        if (projectile == null) projectile = bottle.AddComponent<BottleProjectile>();
        projectile.Launch(player, transform.forward * throwSpeed + Vector3.up, stunSeconds);
        bottles--;
        nextThrow = Time.time + 0.6f;
    }

    private void OnGUI()
    {
        if (Available)
            GUI.Label(new Rect(20f, Screen.height - 42f, 600f, 28f),
                "Left click: throw bottle (" + bottles + ")  |  Right click: place torch (1 battery)");
    }
}
