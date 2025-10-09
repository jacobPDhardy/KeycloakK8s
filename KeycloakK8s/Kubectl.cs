using Csmd;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Compression;

namespace KeycloakK8s
{
    public class Kubectl
    {
        private bool kustomizeExtracted = false;
        private Kubectl(bool kustomizeExtracted)
        {
            this.kustomizeExtracted = kustomizeExtracted;
        }

        public static async Task<Kubectl> CreateAsync(CancellationTokenSource? cts = null)
        {
            bool kustomizeExtracted = await ExtractKustomizeAsync(cts);
            return new(kustomizeExtracted);
        }

        private static async Task<bool> ExtractKustomizeAsync(CancellationTokenSource? cts = null)
        {
            cts ??= new(TimeSpan.FromSeconds(30));
            byte[] kustomizeZip = Properties.Resources.KustomizeZip;
            using MemoryStream kustomizeZipStream = new(kustomizeZip);
            using ZipArchive kustomizeZipArchive = new(kustomizeZipStream);
            foreach (ZipArchiveEntry entry in kustomizeZipArchive.Entries)
            {
                string destinationPath = Path.Combine(AppContext.BaseDirectory, entry.FullName);

                if (string.IsNullOrEmpty(entry.Name))
                {
                    // Directory entry
                    Directory.CreateDirectory(destinationPath);
                    continue;
                }

                if (File.Exists(destinationPath))
                    continue;

                string? directoryPath = Path.GetDirectoryName(destinationPath);
                if (!string.IsNullOrEmpty(directoryPath))
                    Directory.CreateDirectory(directoryPath);

                using var entryStream = entry.Open();
                using var fileStream = File.Create(destinationPath);
                await entryStream.CopyToAsync(fileStream, cts.Token);
            }
            return true;
        }

        public async Task<CmdOperationResult> ApplyAsync()
        {
            if (kustomizeExtracted)
                return await Cmd.RunCommandAsync(@"kustomize\apply.bat");
            else
                throw new Exception("Cannot apply without kustomize extracted");
        }

        public async Task<CmdOperationResult> DeleteAsync()
        {
            if (kustomizeExtracted)
                return await Cmd.RunCommandAsync(@"kustomize\delete.bat");
            else
                throw new Exception("Cannot delete without kustomize extracted");
        }
    }
}
