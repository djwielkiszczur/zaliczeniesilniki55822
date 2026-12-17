using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
public class Teleporter : MonoBehaviour
{
[Tooltip("Teleporter, do którego trafia gracz.")]
public Teleporter destination;
[Tooltip("Na ile sekund gracz traci sterowanie i fizykę podczas teleportacji.")]
public float lockDuration = 0.3f;
// Gracz, który właśnie przybył do tego teleportera: ignorowany, dopóki nie wyjdzie
    private Rigidbody2D justArrived;
    // Gdy coś wejdzie w teleporter: jeśli to gracz (i nie przybył tu przed chwilą), zaczyna 
// teleportację
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (destination == null) return;
        PlayerMotor player = other.GetComponentInParent<PlayerMotor>();
        if (player == null) return;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body == justArrived) return;
        StartCoroutine(Teleport(body, player.GetComponent<PlayerInput>()));
    }
    // Gdy gracz wyjdzie z teleportera: od teraz teleporter znowu na niego reaguje
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.attachedRigidbody != null && other.attachedRigidbody == justArrived)
        {
            justArrived = null;
        }
    }
    // Blokuje sterowanie i fizykę gracza, przenosi go do teleportera docelowego, czeka i 
// odblokowuje
    private IEnumerator Teleport(Rigidbody2D body, PlayerInput input)
    {
        // Cel ma zignorować gracza, który się w nim pojawi
        destination.justArrived = body;
        input.DeactivateInput();               // klawisze nic nie robią
        body.linearVelocity = Vector2.zero;
        body.simulated = false;                // fizyka i kolizje gracza wyłączone
        body.transform.position = destination.transform.position;
        yield return new WaitForSeconds(lockDuration);
        body.simulated = true;
        body.linearVelocity = Vector2.zero;
        input.ActivateInput();
    }
}

