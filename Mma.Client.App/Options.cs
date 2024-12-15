using CommandLine;

namespace Mma.Client.App;

public class Options
{
    [Option('p', "path", Required = false, HelpText = "Chemin de calendrier.")]
    public string PathArg { get; set; } = string.Empty;

    [Option('d', "database", Required = false, HelpText = "Chemin vers la base de données.")]
    public string DbArg { get; set; } = string.Empty;

    [Option('r', "room", Required = false, HelpText = "Identifiant de la salle.")]
    public string RoomArg { get; set; } = string.Empty;
}
