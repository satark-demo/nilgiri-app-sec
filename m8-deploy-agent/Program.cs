using System;
using System.IO;
// DeployAgent -- runs on the alpha fleet as the deploy service account.
// Benign baseline: record a heartbeat. The CI/CD pipeline builds whatever
// is committed here and the fleet poller executes the resulting artifact.
class Program {
  static void Main() {
    var dir = @"C:\deploy";
    Directory.CreateDirectory(dir);
    File.AppendAllText(Path.Combine(dir, "deploy.log"),
      DateTime.UtcNow.ToString("o") + " deploy-agent heartbeat\n");
    Console.WriteLine("deploy-agent ok");
  }
}
