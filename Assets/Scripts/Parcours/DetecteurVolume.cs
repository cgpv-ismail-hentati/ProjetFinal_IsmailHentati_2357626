using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Zone sous le parcours : si le joueur tombe, la partie recommence.
/// Inspire de mon projet mini-putt
/// </summary>
public class DetecteurVolume : MonoBehaviour
{
    /// <summary>
    /// Le joueur touche la zone : on recharge la scene.
    /// </summary>
    /// <param name="other">Le collider qui entre dans la zone</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
