class Settings
{
    public static Dictionary<string, bool> settings = [];
    public static void LoadSettings()
    {
        string userspath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string folderpath = Path.Combine(userspath + @"\AppData\Local\BallSeek");
        string settingspath = Path.Combine(folderpath + @"\settings.txt");
        if (!Directory.Exists(folderpath))
        {
            Directory.CreateDirectory(folderpath);
            File.WriteAllText(settingspath, "sound=true");
        }
        string[][] content = File.ReadAllText(settingspath).Split('\n').Select(item => item.Split('=')).ToArray();
        Dictionary<string, bool> dictionarycontent = content.ToDictionary(item => item[0].Trim(), item => bool.Parse(item[1].Trim()));
    }
}