using System;
using System.IO;
using System.Threading.Tasks;
using UpdateAllMyRepos2.Properties;

namespace UpdateAllMyRepos2
{
  internal class Program
  {
    static async Task Main()
    {

      string token = "github_pat_enter_your_token_here";
      //token = ReadTokenFile("token.txt");
      if (token == "github_pat_enter_your_token_here")
      {
        Console.WriteLine("Veuillez insérer votre token Github dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (string.IsNullOrWhiteSpace(token))
      {
        Console.WriteLine("Le token Github est vide. Veuillez insérer votre token Github dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (token.Length < 20)
      {
        Console.WriteLine("Le token Github est trop court. Veuillez insérer un token Github valide dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (token.Length > 100)
      {
        Console.WriteLine("Le token Github est trop long. Veuillez insérer un token Github valide dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (!token.StartsWith("ghp_") && !token.StartsWith("gho_") && !token.StartsWith("ghu_") && !token.StartsWith("ghs_") && !token.StartsWith("ghr_"))
      {
        Console.WriteLine("Le token Github ne semble pas valide. Veuillez insérer un token Github valide dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (token.Contains(" "))
      {
        Console.WriteLine("Le token Github ne doit pas contenir d'espaces. Veuillez insérer un token Github valide dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (token.Contains("\n") || token.Contains("\r"))
      {
        Console.WriteLine("Le token Github ne doit pas contenir de retour à la ligne. Veuillez insérer un token Github valide dans le fichier token.txt");
        Environment.Exit(1);
      }

      if (!File.Exists("token.txt"))
      {
        Console.WriteLine("Le fichier token.txt n'existe pas. Veuillez créer un fichier token.txt et y insérer votre token Github.");
        try
        {
          File.WriteAllText("token.txt", string.Empty);
        }
        catch (Exception exception)
        {
          Console.WriteLine($"Impossible de créer le fichier token.txt. Exception : {exception.Message}");
        }

        Environment.Exit(1);
      }

      token = ReadTokenFile("token.txt");

      string backupDirectory = Settings.Default.BackupGitDirectory; // @"D:\GitHubBackup";
      if (!Directory.Exists(backupDirectory))
      {
        try
        {
          Directory.CreateDirectory(backupDirectory);
        }
        catch (Exception)
        {
          Console.WriteLine($"Erreur pendant la création du répertoire {backupDirectory}");
          Environment.Exit(1);
        }
      }

      // on demande à l'utilisateur si le chemin de sauvegarde est correct
      Console.WriteLine($"Le chemin de sauvegarde est : {backupDirectory}");
      Console.WriteLine("Appuyez sur une touche pour continuer l'application ou Ctrl+C pour annuler ici et changer le chemin dans le fichier de config...");

      Console.ReadKey();

      using (var github = new GitHubClient(token))
      {
        Console.WriteLine("Récupération des repositories...");

        var repositories = await github.GetRepositoriesAsync();

        Console.WriteLine($"{repositories.Count} repositories trouvés.");

        var progress =
            new Progress<RepositorySyncProgress>(
                p =>
                {
                  Console.WriteLine(
                      $"[{p.Current}/{p.Total}] " +
                      $"{p.Repository.FullName} - " +
                      $"{p.Status} - " +
                      $"{p.Message}");
                });

        await github.SyncRepositoriesAsync(
            repositories,
            backupDirectory,
            maxParallelism: 3,
            progress: progress);

        Console.WriteLine();
        Console.WriteLine("Sauvegarde terminée.");
        Console.WriteLine("Pressez une touche pour quitter...");
        Console.ReadKey();
      }
    }

    private static string ReadTokenFile(string filename)
    {
      // read the file and return the token
      if (!File.Exists(filename))
      {
        Console.WriteLine($"Le fichier {filename} n'existe pas. Veuillez insérer votre token Github dans le fichier {filename}");
        // on crée le fichier vide
        try
        {
          File.WriteAllText(filename, string.Empty);
        }
        catch (Exception)
        {
          Console.WriteLine($"Impossible de créer le fichier {filename}. Veuillez vérifier les permissions.");
        }

        Environment.Exit(1);
      }

      return File.ReadAllText(filename).Trim();
    }
  }
}
