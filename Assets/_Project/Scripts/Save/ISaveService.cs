namespace MovingShpheres.Save
{
    public interface ISaveService
    {
        SaveData Data { get; }
        void Load();
        void Save();
    }
}

