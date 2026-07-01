// See https://aka.ms/new-console-template for more information
using AutoFileCopier;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("Hello, World!");

//Lecture du fichier de configuration
AfcConfiguration.Instance.Charger();

//Si paramètres invalides, on arrête le programme
if (!AfcConfiguration.Instance.EstContexteValide())
{
    Console.WriteLine("Le contexte de configuration n'est pas valide. Veuillez vérifier les répertoires source et destination.");
    return;
}

//Lancement de la tâche d'analyse et de copie des fichiers
var autoCopier = new AutoCopier(AfcConfiguration.Instance.SourceDirectory!.FullName, AfcConfiguration.Instance.DestinationDirectory!.FullName);
autoCopier.Start();

Console.WriteLine("Press enter to exit.");
Console.ReadLine();
autoCopier.Stop();

MiniLogger.Trace("Fin du programme.");
