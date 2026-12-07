using UnityEngine;

/// <summary>
/// Zone a la fin du parcours: previent quand le joueur arrive.
/// </summary>
[RequireComponent(typeof(Collider))]
public class ZoneArrivee : MonoBehaviour
{
    /// <summary>
    /// Le joueur vient de terminer le parcours.
    /// </summary>
    public event System.Action ParcoursTermine;

    /// <summary>
    /// Le joueur entre dans la zone : on annonce qu'il est arrive.
    /// </summary>
    /// <param name="other">Le collider qui entre dans la zone</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ParcoursTermine?.Invoke();
        }
    }
}
