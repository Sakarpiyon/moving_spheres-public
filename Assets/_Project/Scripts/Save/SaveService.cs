using System.IO;
using MovingShpheres.Core;
using UnityEngine;

namespace MovingShpheres.Save
{
    public sealed class SaveService : ISaveService
    {
        public SaveData Data { get; private set; }

        private string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, AppConstants.SaveFileName); }
        }

        public void Load()
        {
            if (!File.Exists(SavePath))
            {
                Data = new SaveData();
                Save();
                return;
            }

            Data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (Data == null)
            {
                Data = new SaveData();
            }
        }

        public void Save()
        {
            if (Data == null)
            {
                Data = new SaveData();
            }

            File.WriteAllText(SavePath, JsonUtility.ToJson(Data, true));
        }
    }
}

