using System.Collections.Generic;

public enum TypeBalle { Blanche, Pleine, Rayee, Huit }
public enum Groupe { Aucun, Pleines, Rayees }
public enum Faute { Aucune, BlancheEmpochee, AucuneBalleTouchee }
public enum IssueTir { Rejoue, TourPasse, FinPartie }

// Infos du tir
public class Tir
{
    public bool BalleTouchee;
    public bool BlancheEmpochee;
    public readonly List<TypeBalle> Empochees = new List<TypeBalle>();
}

// Resultat du tir
public struct ResultatTir
{
    public IssueTir Issue;
    public Faute Faute;
    public bool GroupesAssignes;
    public bool ReplacerHuit;
    public string RaisonFin;
}

// Regles
public class Regles
{
    public const int BallesParGroupe = 7;

    public int JoueurActif { get; private set; }
    public int Gagnant { get; private set; } = -1;
    public bool PartieTerminee => Gagnant >= 0;

    private bool casseFaite;
    private readonly Groupe[] groupes = new Groupe[2];
    private readonly int[] restantes = { 0, BallesParGroupe, BallesParGroupe };

    public Groupe GroupeDe(int joueur) => groupes[joueur];
    public int Restantes(Groupe groupe) => restantes[(int)groupe];
    public bool SurLaHuit(int joueur) => groupes[joueur] != Groupe.Aucun && Restantes(groupes[joueur]) == 0;

    public ResultatTir Evaluer(Tir tir)
    {
        var resultat = new ResultatTir();
        if (PartieTerminee)
        {
            resultat.Issue = IssueTir.FinPartie;
            return resultat;
        }

        bool casse = !casseFaite;
        bool surLaHuit = SurLaHuit(JoueurActif); // Avant ce tir
        casseFaite = true;

        foreach (TypeBalle type in tir.Empochees)
        {
            Groupe groupe = GroupeDuType(type);
            if (groupe != Groupe.Aucun)
                restantes[(int)groupe]--;
        }

        resultat.Faute = tir.BlancheEmpochee ? Faute.BlancheEmpochee
                       : !tir.BalleTouchee ? Faute.AucuneBalleTouchee
                       : Faute.Aucune;
        bool sansFaute = resultat.Faute == Faute.Aucune;
        bool huitEmpochee = tir.Empochees.Contains(TypeBalle.Huit);

        // La 8 finit la partie sauf a la casse
        if (huitEmpochee && !casse)
        {
            bool victoire = surLaHuit && sansFaute;
            Gagnant = victoire ? JoueurActif : 1 - JoueurActif;
            resultat.Issue = IssueTir.FinPartie;
            resultat.RaisonFin = victoire ? "La 8 est empochée."
                               : !surLaHuit ? "La 8 a été empochée trop tôt."
                               : "La 8 a été empochée avec une faute.";
            return resultat;
        }
        resultat.ReplacerHuit = huitEmpochee;

        if (sansFaute && !casse && groupes[JoueurActif] == Groupe.Aucun)
            resultat.GroupesAssignes = AssignerGroupes(tir);

        bool rejoue = sansFaute && (casse ? tir.Empochees.Count > 0 : EmpocheSonGroupe(tir));
        if (rejoue)
        {
            resultat.Issue = IssueTir.Rejoue;
        }
        else
        {
            resultat.Issue = IssueTir.TourPasse;
            JoueurActif = 1 - JoueurActif;
        }
        return resultat;
    }

    // Assigner les groupes
    private bool AssignerGroupes(Tir tir)
    {
        foreach (TypeBalle type in tir.Empochees)
        {
            Groupe groupe = GroupeDuType(type);
            if (groupe == Groupe.Aucun)
                continue;

            groupes[JoueurActif] = groupe;
            groupes[1 - JoueurActif] = groupe == Groupe.Pleines ? Groupe.Rayees : Groupe.Pleines;
            return true;
        }
        return false;
    }

    private bool EmpocheSonGroupe(Tir tir)
    {
        Groupe groupe = groupes[JoueurActif];
        return groupe != Groupe.Aucun && tir.Empochees.Exists(type => GroupeDuType(type) == groupe);
    }

    private static Groupe GroupeDuType(TypeBalle type) =>
        type == TypeBalle.Pleine ? Groupe.Pleines
        : type == TypeBalle.Rayee ? Groupe.Rayees
        : Groupe.Aucun;
}
