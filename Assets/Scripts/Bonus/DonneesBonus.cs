using UnityEngine;

/// <summary>
/// Type de bonus (vitesse, saut).
/// Inspire des notes de cours sur les Scriptable Objects.
/// </summary>
[CreateAssetMenu(fileName = "DonneesBonus", menuName = "Jeu/Bonus")]
public class DonneesBonus : ScriptableObject
{
    [SerializeField, Tooltip("Multiplie la vitesse du joueur (1 = normal)")]
    private float multiplicateurVitesse = 1f;
    public float MultiplicateurVitesse => multiplicateurVitesse;

    [SerializeField, Tooltip("Multiplie la force du saut (1 = normal)")]
    private float multiplicateurSaut = 1f;
    public float MultiplicateurSaut => multiplicateurSaut;

    [SerializeField, Tooltip("Duree du bonus en secondes")]
    private float duree = 5f;
    public float Duree => duree;

    [SerializeField, Tooltip("Materiau (couleur) du bonus")]
    private Material materiau;
    public Material Materiau => materiau;
}