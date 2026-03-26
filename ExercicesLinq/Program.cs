using Domain;
using static System.Collections.Specialized.BitVector32;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Drawing;
using System.Net;

namespace ExercicesLinq;

internal class Program
{
    static void Main(string[] args)
    {
        DataContext dc = new DataContext();

        // Exercice 3.1 Pour chaque étudiant né avant 1955, donner le nom, le résultat annuel et le statut. 
        //Le statut prend la valeur « OK » si l’étudiant à obtenu au moins 12 comme résultat annuel
        //et « KO » dans le cas contraire.  

            var result = dc.Students
        .Where(s => s.BirthDate.Year < 1955)
        .Select(s => new
        {
            s.Last_Name,
            s.Year_Result,
            Status = s.Year_Result >= 12 ? "OK" : "KO"
        });

            foreach (var r in result)
            {
                Console.WriteLine($"{r.Last_Name} - {r.Year_Result} - {r.Status}");
            }

        //Exercice 3.2 Donner pour chaque étudiant entre 1955 et 1965 le nom, le résultat annuel et la
        //catégorie à laquelle il appartient.La catégorie est fonction du résultat annuel obtenu; un
        //résultat inférieur à 10 appartient à la catégorie « inférieure », un résultat égal à 10 appartient
        //à la catégorie « neutre », un résultat autre appartient à la catégorie « supérieure ». 

        //    var result = dc.Students
        //.Where(s => s.BirthDate.Year >= 1955 && s.BirthDate.Year <= 1965)
        //.Select(s => new
        //{
        //    s.Last_Name,
        //    s.Year_Result,
        //    Category = s.Year_Result < 10 ? "inférieure" :
        //               s.Year_Result == 10 ? "neutre" : "supérieure"
        //});

        //Exercice 3.3 Ecrire une requête pour présenter le nom, l’id de section et de tous les étudiants
        //qui ont un nom de famille qui termine par r. 
        //Page 1 / 4
        //LINQ: Syllabus d’exercices

        //    var result = dc.Students
        //.Where(s => s.Last_Name.EndsWith("r"))
        //.Select(s => new
        //{
        //    s.Last_Name,
        //    s.Section_ID
        //});


        //Exercice 3.4 Ecrire une requête pour présenter le nom et le résultat annuel classé par résultats
        //annuels décroissant de tous les étudiants qui ont obtenu un résultat annuel inférieur ou égal
        //à 3.

        //    var result = dc.Students
        //.Where(s => s.Year_Result <= 3)
        //.OrderByDescending(s => s.Year_Result)
        //.Select(s => new
        //{
        //    s.Last_Name,
        //    s.Year_Result
        //});


        //Exercice 3.5 Ecrire une requête pour présenter le nom complet(nom et prénom séparés par un
        //espace) et le résultat annuel classé par nom croissant sur le nom de tous les étudiants
        //        appartenant à la section 1110.

        //    var result = dc.Students
        //.Where(s => s.Section_ID == 1110)
        //.OrderBy(s => s.Last_Name)
        //.Select(s => new
        //{
        //    FullName = s.First_Name + " " + s.Last_Name,
        //    s.Year_Result
        //});

        //Exercice 3.6 Ecrire une requête pour présenter le nom, l’id de section et le résultat annuel
        //classé par ordre croissant sur la section de tous les étudiants appartenant aux sections 1010
        //et 1020 ayant un résultat annuel qui n’est pas compris entre 12 et 18.

        //    var result = dc.Students
        //.Where(s => (s.Section_ID == 1010 || s.Section_ID == 1020)
        //         && !(s.Year_Result >= 12 && s.Year_Result <= 18))
        //.OrderBy(s => s.Section_ID)
        //.Select(s => new
        //{
        //    s.Last_Name,
        //    s.Section_ID,
        //    s.Year_Result
        //});

        //Exercice 3.7 Ecrire une requête pour présenter le nom, l’id de section et le résultat annuel sur
        //100(nommer la colonne ‘result_100’) classé par ordre décroissant du résultat de tous les
        //étudiants appartenant aux sections commençant par 13 et ayant un résultat annuel sur 100
        //inférieur ou égal à 60.


        //    var result = dc.Students
        //.Where(s => s.Section_ID.ToString().StartsWith("13")
        //         && (s.Year_Result * 5) <= 60)
        //.OrderByDescending(s => s.Year_Result)
        //.Select(s => new
        //{
        //    s.Last_Name,
        //    s.Section_ID,
        //    result_100 = s.Year_Result * 5
        //});


    }
}
