using System.IO;
using Tycoon.Simulation;

namespace Tycoon.Save
{
    // Kaydı diske yazar ve okur. Bir önceki kaydı yedek olarak saklar.
    public class SaveFile
    {
        private readonly string path;
        private string BackupPath => path + ".yedek";
        private string TempPath => path + ".gecici";

        public SaveFile(string path)
        {
            this.path = path;
        }

        public bool Exists => File.Exists(path) || File.Exists(BackupPath);

        public void Save(GameState state)
        {
            // Önce geçici dosyaya yaz. Telefon tam bu anda kapanırsa asıl kayıt sağlam kalır.
            File.WriteAllText(TempPath, SaveSerializer.ToJson(state));

            if (File.Exists(path))
            {
                File.Copy(path, BackupPath, true);
                File.Delete(path);
            }
            File.Move(TempPath, path);
        }

        // Önce asıl kaydı, o okunamazsa yedeği dener.
        public bool TryLoad(out GameState state, out string error)
        {
            if (TryRead(path, out state, out error)) return true;
            string firstError = error;
            if (TryRead(BackupPath, out state, out error)) return true;
            error = firstError;
            return false;
        }

        // Okunamayan kaydı silmek yerine kenara koyar, üzerine yeni oyun yazılmasın.
        public void SetAside()
        {
            string broken = path + ".okunamadi";
            if (File.Exists(path)) File.Copy(path, broken, true);
            else if (File.Exists(BackupPath)) File.Copy(BackupPath, broken, true);
            Delete();
        }

        public void Delete()
        {
            File.Delete(path); // dosya yoksa hata vermez
            File.Delete(BackupPath);
        }

        private static bool TryRead(string file, out GameState state, out string error)
        {
            state = null;
            if (!File.Exists(file))
            {
                error = "Kayıt dosyası yok.";
                return false;
            }
            try
            {
                return SaveSerializer.TryFromJson(File.ReadAllText(file), out state, out error);
            }
            catch (IOException e)
            {
                error = "Dosya okunamadı: " + e.Message;
                return false;
            }
        }
    }
}
