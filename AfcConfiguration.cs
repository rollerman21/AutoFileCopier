using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoFileCopier
{
    internal sealed class AfcConfiguration
    {
        #region Singleton
        private static readonly Lazy<AfcConfiguration> lazy =
        new Lazy<AfcConfiguration>(() => new AfcConfiguration());

        public static AfcConfiguration Instance { get { return lazy.Value; } }

        private AfcConfiguration()
        {
        }
        #endregion

        public DirectoryInfo? SourceDirectory { get; private set; }
        public DirectoryInfo? DestinationDirectory { get; private set; }

        public void Charger()
        {
            MiniLogger.Trace("Chargement des paramètres de configuration...");
            SourceDirectory = new DirectoryInfo(ConfigurationManager.AppSettings["source"] ?? string.Empty);
            MiniLogger.Trace(ControlPathToString(SourceDirectory, "Source"));
            DestinationDirectory = new DirectoryInfo(ConfigurationManager.AppSettings["destination"] ?? string.Empty);
            MiniLogger.Trace(ControlPathToString(DestinationDirectory, "Destination"));
            MiniLogger.Trace("Chargement des paramètres de configuration terminé.");
        }

        public bool EstContexteValide()
        {
            return SourceDirectory != null && SourceDirectory.Exists &&
                   DestinationDirectory != null && DestinationDirectory.Exists;
        }

        public override string ToString()
        {
            var strBuilder = new StringBuilder();
            strBuilder.AppendLine(ControlPathToString(SourceDirectory, "Source"));
            strBuilder.AppendLine(ControlPathToString(DestinationDirectory, "Destination"));
            return strBuilder.ToString();
        }

        private static string EstValideToString(DirectoryInfo? elem)
        {
            return elem != null && elem.Exists ? "  Ok " : "Error ";
        }

        private static string ControlPathToString(DirectoryInfo? elem, string nom)
        {
            return $"[ {EstValideToString(elem)} ] {nom}: {elem}";
        }
    }
}
