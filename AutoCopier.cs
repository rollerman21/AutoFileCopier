using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace AutoFileCopier
{
    internal class AutoCopier
    {
        readonly string sourceDirectory;
        readonly string destinationDirectory;
        readonly FileSystemWatcher watcher;
        uint _taskId = 0;
        readonly object _lockerTask = new object();
        readonly object _lockerIdTask = new object();

        public AutoCopier(string sourceDirectory, string destinationDirectory)
        {
            this.sourceDirectory = sourceDirectory;
            this.destinationDirectory = destinationDirectory;
            watcher = new FileSystemWatcher(sourceDirectory, "*.pdf");
        }

        public void Start()
        {
            MiniLogger.Trace($"Démarrage de la surveillance du répertoire source: {sourceDirectory}");
            watcher.NotifyFilter = NotifyFilters.Attributes
                                 | NotifyFilters.CreationTime
                                 | NotifyFilters.DirectoryName
                                 | NotifyFilters.FileName
                                 | NotifyFilters.LastAccess
                                 | NotifyFilters.LastWrite
                                 | NotifyFilters.Security
                                 | NotifyFilters.Size;

            watcher.Changed += OnChanged;
            watcher.Created += OnCreated;
            //watcher.Deleted += OnDeleted;
            watcher.Renamed += OnRenamed;
            watcher.Error += OnError;

            watcher.IncludeSubdirectories = true;
            watcher.EnableRaisingEvents = true;
        }

        public void Stop()
        {
            MiniLogger.Trace($"Arrêt de la surveillance du répertoire source: {sourceDirectory}");
            watcher.EnableRaisingEvents = false;
            watcher.Dispose();
        }

        private string GetDestinationPath(string sourcePath)
        {
            return sourcePath.Replace(sourceDirectory, destinationDirectory);
        }

        //Creer une copie du repertoire source dans le repertoire de destination
        private async Task CopierFichier()
        {
            await Task.Run(() =>
            {
                uint taskId;
                lock (_lockerIdTask)
                {
                    _taskId++;
                    taskId = _taskId;
                }
                MiniLogger.Trace($"Initialisation de la tâche d'analyse {taskId}");
                lock (_lockerTask)
                {
                    MiniLogger.Trace($"Début de l'analyse pour la tâche {taskId}");
                    foreach (var file in Directory.GetFiles(sourceDirectory, "*.pdf", SearchOption.AllDirectories))
                    {
                        var destPath = GetDestinationPath(file);
                        var destDir = Path.GetDirectoryName(destPath);
                        if (!Directory.Exists(destDir))
                        {
                            Directory.CreateDirectory(destDir!);
                        }
                        File.Copy(file, destPath, true);
                        MiniLogger.Trace($"Fichier copié: {file} => {destPath}");
                    }
                    MiniLogger.Trace($"Fin de l'analyse pour la tâche {taskId}");
                }
                MiniLogger.Trace($"Arrêt de la tâche d'analyse {taskId}");

            });
        }

        private void OnChanged(object sender, FileSystemEventArgs e)
        {
            if (e.ChangeType != WatcherChangeTypes.Changed) return;

            MiniLogger.Trace($"Changement detecté: {e.FullPath}");

            _ = CopierFichier();
        }

        private void OnCreated(object sender, FileSystemEventArgs e)
        {
            MiniLogger.Trace($"Nouveau fichier detecté: {e.FullPath}");

            _ = CopierFichier();
        }

        //private static void OnDeleted(object sender, FileSystemEventArgs e) =>
        //    Console.WriteLine($"Deleted: {e.FullPath}");

        private void OnRenamed(object sender, RenamedEventArgs e)
        {
            MiniLogger.Trace($"Renommage detecté: {e.OldFullPath} => {e.FullPath}");
            var currentDestPath = GetDestinationPath(e.OldFullPath);
            var newDestPath = GetDestinationPath(e.FullPath);

            try
            {
                File.Move(currentDestPath, newDestPath);
                MiniLogger.Trace($"Fichier renommé: {currentDestPath} => {newDestPath}");
            }
            catch (FileNotFoundException ex) { MiniLogger.Trace($"Fichier source non-trouve"); }
            _ = CopierFichier();
        }

        private static void OnError(object sender, ErrorEventArgs e) =>
            PrintException(e.GetException());

        private static void PrintException(Exception? ex)
        {
            if (ex != null)
            {
                var str = new StringBuilder();
                str.AppendLine($"[ERROR] Message: {ex.Message}");
                str.AppendLine("Stacktrace:");
                str.AppendLine(ex.StackTrace);
                if (ex.InnerException != null) PrintException(ex.InnerException);
                MiniLogger.Trace(str.ToString());
            }
        }
    }
}
