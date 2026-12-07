using System.Collections;
using UnityEngine;

/// <summary>
/// Etat du compte a rebours 3, 2, 1, GO avant le depart.
/// </summary>
public class EtatCompteARebours : EtatJeu
{
    private bool compteFini = false;

    /// <summary>
    /// Bloque le joueur et lance le compte a rebours.
    /// </summary>
    /// <param name="jeu">Le jeu qui commence le compte a rebours</param>
    public override void OnEntrer(Jeu jeu)
    {
        jeu.ActiverJoueur(false);
        compteFini = false;
        jeu.StartCoroutine(CompteARebours(jeu));
    }

    /// <summary>
    /// Passe a la partie quand le compte a rebours est fini.
    /// </summary>
    /// <param name="jeu">Le jeu qui fait le compte a rebours</param>
    /// <returns>L'etat du jeu a la prochaine frame</returns>
    public override EtatJeu OnExecuter(Jeu jeu)
    {
        if (compteFini == true)
        {
            return new EtatEnJeu();
        }
        return this;
    }

    /// <summary>
    /// Affiche 3, 2, 1, GO une seconde a la fois.
    /// </summary>
    /// <param name="jeu">Le jeu qui affiche le compte a rebours</param>
    private IEnumerator CompteARebours(Jeu jeu)
    {
        for(int i = 3; i > 0; i--)
        {
            jeu.AfficherCompteARebours(i.ToString());
            yield return new WaitForSeconds(1f);
        }
        jeu.AfficherCompteARebours("GO!");
        compteFini =true;

        yield return new WaitForSeconds(0.5f);
        jeu.CacherCompteARebours();
    }
}
