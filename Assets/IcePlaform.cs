using UnityEngine;
// Oznacza obiekt jako lód. PlayerMotor czyta te mnożniki, gdy gracz dotknie platformy
public class IcePlatform : MonoBehaviour
{
[Tooltip("Ile razy szybciej gracz przyspiesza i biega na lodzie oraz po skoku z niego.")]
public float speedMultiplier = 1.5f;
[Tooltip("Ile razy mocniejszy jest skok z lodu. 1,1 = skok o około 20% wyższy.")]
public float jumpMultiplier = 1.1f;
}