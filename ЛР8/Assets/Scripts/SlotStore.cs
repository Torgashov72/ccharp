using System;
using System.IO;
namespace TrainingTrack8
{
    public sealed class SlotStore
    {
        private readonly string folder;
        private readonly float initialVolume;
        public string Folder { get { return folder; } }
        public SlotStore(string folder,float initialVolume)
        {
            if(string.IsNullOrWhiteSpace(folder)) throw new ArgumentException("Не задана папка.");
            this.folder=folder; this.initialVolume=initialVolume;
        }
        public string PathFor(int slot)
        { SaveRules.CheckSlot(slot); return Path.Combine(folder,"slot_"+(slot+1)+".json"); }
        public bool Exists(int slot) { return File.Exists(PathFor(slot)); }
        public SaveData Load(int slot)
        {
            string path = PathFor(slot);
            if (!File.Exists(path)) return null;

            string text = File.ReadAllText(path);
            SaveData data = SaveCodec.Decode(text, initialVolume);
            SaveRules.Validate(data);
            return data;
        }
        public void Save(int slot, SaveData data)
        {
            string path = PathFor(slot);
            SaveData snapshot = SaveRules.Copy(data);
            snapshot.savedUtc = DateTime.UtcNow.ToString("O");
            string text = SaveCodec.Encode(snapshot);

            Directory.CreateDirectory(folder);
            string tempPath = path + ".tmp";

            try
            {
                File.WriteAllText(tempPath, text);
                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, null);
                }
                else
                {
                    File.Move(tempPath, path);
                }
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }
            }
        }
        public void Delete(int slot)
        { string path=PathFor(slot); if(File.Exists(path)) File.Delete(path); }
    }
}
