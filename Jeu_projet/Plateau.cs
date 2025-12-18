using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection.Metadata;
using System.ComponentModel.Design;

namespace Jeu_Projet
{
    public class Plateau
    {
        public enum TypeDeFichier
        {
            Grille, Lettres //Je ne peux pas faire deux constructeur contenant un string uniquement. A la place j'en fais un seul et j'utilise enum.
        }
        private char[,] grille;
        private const int taille = 8; //pas indispensable mais permet d'utiliser la nouvelle fonctionalité
        private Dictionary<char, int> toutesLesLettres;
        List<(int, int)> motTrouve;//permet de retenir la position d'un mot trouvé que je vais supprimer
        // c'est une liste qui stocke deux entiers : un peut comme une matrice mais sans nombre de lignes fixe. Parfait pour stocker les positions des lettres, car le nombre de lettres par mot n'est pas fixe.

        // Je vais faire deux constructeur : l'un permettra de construire un plateau à partir du fichier contenant la grille, l'autre construira
        // le plateau à partir du fichier lettres. Mes constructeurs vont donc appeler des methodes que je vais coder en dessous.
        public Plateau(string chemin, TypeDeFichier type)
        {
            motTrouve = new List<(int, int)>();
            grille = new char[taille, taille];
            if (type == TypeDeFichier.Lettres)
            {
                toutesLesLettres = new Dictionary<char, int>();
                LireFichierLettres(chemin);// C:\Users\laure\Downloads\fichiers_projet.zip\fichiers_projet\Lettre.txt
                RemplirGrilleLettres();
            }
            else
            {
                ToRead(chemin);
            }
        }
        public Plateau()
        {
            motTrouve = new List<(int, int)>();
            grille = new char[taille, taille];
        }
        public char[,] Grille
        {
            get { return grille; }
            set { grille = value; } 
        }
        //-------------------- Methodes ---------------------

        public void LireFichierLettres(string chemin)
        {
            foreach (string ligne in File.ReadLines(chemin))
            {
                string[] parties = ligne.Split(',');
                char lettre = char.Parse(parties[0]);
                int nombre = int.Parse(parties[1]);
                toutesLesLettres[lettre] = nombre;
            }
        }
        public void RemplirGrilleLettres()
        {
            List<char> listedelettres = new List<char>();
            foreach (KeyValuePair<char, int> ele in toutesLesLettres) //juste une fonctionalité des dictionnaires.
            {
                char lalettre = ele.Key;                              // fonctionalité pour accéder à la clé du dico
                int apparition = ele.Value;                           //fonctionalité pour accéder à la valeur associé à cette clef.
                for (int i = 0; i < apparition; i++)
                {
                    listedelettres.Add(lalettre);
                }
            }
            listedelettres = MelangeFisherYates(listedelettres);
            int index = 0;
            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    grille[i, j] = listedelettres[index];
                    index++;
                }
            }
        }
        public List<char> MelangeFisherYates(List<char> Maliste) // Le mélange de Fisher-Yates est tres connu. J'ai expliqué son fonctionnement sur le notion/ pdf.
        {
            Random generateur = new Random();
            for (int i = Maliste.Count - 1; i > 0; i--)
            {
                int j = generateur.Next(i + 1);
                char temp = Maliste[j];
                Maliste[j] = Maliste[i];
                Maliste[i] = temp;
            }
            return Maliste;
        }
        public void ToRead(string chemin)
        {
            int j = 0;
            foreach (string ligne in File.ReadLines(chemin))
            {
                string[] parties = ligne.Split(';');
                for (int i = 0; i < taille; i++)
                {
                    grille[j, i] = char.Parse(parties[i].ToUpper());
                }
                j++;
            }
        }
        public override string ToString() // sans override Un Console.WriteLine(plateau) = Projet.plateau, ce qui est penible. (plateau est un Plateau)
        {
            string resultat = "";
            for (int i = 0; i < taille; i++)
            {
                for (int j = 0; j < taille; j++)
                {
                    resultat += grille[i, j];
                    if (j < taille) resultat += " ";
                }
                resultat += "\n";
            }
            return resultat;
        }
        public void ToFile(string chemin) //StreamWriter prend en parametre le chemin d'un ficheier et permet d'ecrire sur celui ci n'importe quelle valeur, variable, etc appelée. 
        {
            using (StreamWriter writer = new StreamWriter(chemin,true))
                for (int i = 0; i < taille; i++)
                {
                    for (int j = 0; j < taille; j++)
                    {
                        writer.Write(grille[i, j]);
                        if (j < taille) writer.Write(";");
                    }
                    writer.Write("\n");
                }
        } //Cette méthode est obligatoire donc je l'ai écrite. En revanche elle ne sera pas directement utilisée pour l'enregistrement car j'ai créer une autre méthode qui enregistre directement une partie.
        public bool Recherche_Mot(string mot)
        {
            if (string.IsNullOrEmpty(mot)) return false;
            mot = mot.ToLower();
            char[] tabmot = mot.ToCharArray();
            for (int i = 0; i < taille; i++)
            {
                if (grille[taille - 1, i] == tabmot[0])
                {
                    if (RRecursive(0, taille - 1, i, tabmot)) return true;
                }
            }
            return false;
        }
        public void Maj_Plateau(string mot, Joueur j, string cheminLettres) //Cette méthode est très important : elle trouve le mot, stocke
        {
            mot = mot.ToUpper();
            char[] tabmot = mot.ToCharArray();
            List<string[]> mat = MatDesLettres(cheminLettres);
            for (int i = 0; i < taille; i++)
            {
                if (grille[taille - 1, i] == tabmot[0])
                {
                    motTrouve.Clear(); //vide motTrouve
                    if (RRecursive(0, taille - 1, i, tabmot))
                    {
                        CalculScore(mat, j); //je calcule directement le score du joueur ici
                        j.MotTrouve.Add(mot.ToUpper()); //ce n'est pas le meme mottrouve, c'est celui de la classe joueur.
                        Effacer();
                        Glisser();
                        return; //évite de supprimer le mot deux fois ou plus
                    }
                }
            }

        }
        public bool RRecursive(int index, int ligne, int colonne, char[] tabmot)
        {
            if (tabmot.Length == index) return true;
            if (ligne < 0 || ligne >= taille || colonne < 0 || colonne >= taille) return false;
            //if (grille[ligne, colonne] == ' ') return false;
            if (grille[ligne, colonne] != tabmot[index]) return false;
            int[,] direction = new int[,] { { 0, 1 }, { 0, -1 }, { -1, 0 }, { -1, 1 }, { -1, -1 } };
            for (int d = 0; d < 5; d++) // pour eviter d'appeler de façon récursive 5 fois d'affilé la méthode, j'ai opté pour cette matrice qui répertorie les positions. 
            {
                int NouLigne = ligne + direction[d, 0];
                int NouCol = colonne + direction[d, 1];
                if (RRecursive(index + 1, NouLigne, NouCol, tabmot))
                {
                    motTrouve.Add((ligne, colonne));
                    return true;
                }
            }
            return false;
        }
        public void Effacer() //efface les lettres du mot 
        {
            foreach (var (ligne, col) in motTrouve)        //var permet au logiciel de choisir lui même le type de variable adptée.
            {
                grille[ligne, col] = ' ';
            }
        }
        public void Glisser() //fait glisser les lettres au dessus des ' ' vers le bas
        {
            for (int col = 0; col < 8; col++)
            {
                int IndexBas = 7;
                for (int li = 7; li >= 0; li--)
                {
                    if (grille[li, col] != ' ')
                    {
                        grille[IndexBas, col] = grille[li, col];
                        if (IndexBas != li) grille[li, col] = ' ';
                        IndexBas--;
                    }
                }
            }
        }
        //------------------------Méthodes qui stocke les scores de chaques lettres :
        public List<string[]> MatDesLettres(string cheminLettre)
        {
            List<string[]> listeLettres = new List<string[]>();
            foreach(string lines in File.ReadLines(cheminLettre))
            {
                string[]tablettres = lines.Split(',',StringSplitOptions.RemoveEmptyEntries);
                listeLettres.Add(tablettres);
            }
            return listeLettres;
        }
        public void CalculScore(List<string[]>leslettres,Joueur j) //Je viens de découvrir que je peux faire une liste de tableaux. Je me suis dis que c'était pratique pour stocker chaque lettres, son nombre d'apparition et son score. J'aurai pu utiliser une matrice egalement je pense.
        {
            foreach (var (ligne, col) in motTrouve)        //var permet au logiciel de choisir lui même le type de variable adptée.
            {
                for(int i = 0;i<26;i++)
                {
                    if (leslettres[i][0]==grille[ligne, col].ToString())
                    {
                        int point = 0;
                        point = int.Parse(leslettres[i][2]);
                        j.AddScore(point);
                    }
                }
            }
            //return j.Score;
        }
        public bool VerifGrilleVide() //cette méthode vérifie chaque case de la dernière  ligne : si toutes les cases sont vide (8), alors toutes les colonnes sont vide et la grille est vide.
        {
            int compteurColonnesVides = 0;
            for(int i=0;i<taille;i++)
            {
                if (grille[7, i] == ' ') compteurColonnesVides++;
            }
            if (compteurColonnesVides == 8) return true;
            return false;
        }
    }
}
