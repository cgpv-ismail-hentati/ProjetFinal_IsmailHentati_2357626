using UnityEngine;

/// <summary>
/// Etat de la partie: le joueur bouge et le chrono descend.
/// </summary>
public class EtatEnJeu : EtatJeu
{
    private float tempsRestant;
    private bool arriveeAtteinte = false;

    /// <summary>
    /// Active le joueur, demarre le chrono et ecoute l'arrivee.
    /// </summary>
    /// <param name="jeu">Le jeu qui commence la partie</param>
    public override void OnEntrer(Jeu jeu)
    {
        jeu.ActiverJoueur(true);

        tempsRestant = jeu.TempsMaximum;
        jeu.AfficherChrono(tempsRestant);

        arriveeAtteinte = false;
        jeu.ZoneArrivee.ParcoursTermine += NoterArrivee;
    }

    /// <summary>
    /// Verifie l'arrivee (avec assez de points) et le temps, puis fait descendre le chrono.
    /// </summary>
    /// <param name="jeu">Le jeu en cours de partie</param>
    /// <returns>L'etat du jeu a la prochaine frame</returns>
    public override EtatJeu OnExecuter(Jeu jeu)
    {
        // le joueur a touche l'arrivee
        if(arriveeAtteinte == true)
        {
            if (jeu.AssezDePoints() == true)
            {
                return new EtatFin(true, jeu.TempsMaximum - tempsRestant);
            }
            else
            {
                // pas assez de points: on previent et la partie continue
                jeu.AfficherPointsManquants();
                arriveeAtteinte = false;
            }
        }

        tempsRestant = tempsRestant - Time.deltaTime;

        // le temps est ecoule
        if(tempsRestant <= 0)
        {
            return new EtatFin(false, jeu.TempsMaximum);
        }

        jeu.AfficherChrono(tempsRestant);
        return this;
    }

    /// <summary>
    /// Bloque le joueur et se desabonne de l'arrivee.
    /// </summary>
    /// <param name="jeu">Le jeu qui termine la partie</param>
    public override void OnSortir(Jeu jeu)
    {
        jeu.ActiverJoueur(false);
        jeu.ZoneArrivee.ParcoursTermine -= NoterArrivee;
    }

    /// <summary>
    /// Note que le joueur a atteint l'arrivee.
    /// </summary>
    private void NoterArrivee()
    {
        arriveeAtteinte = true;
    }
}
