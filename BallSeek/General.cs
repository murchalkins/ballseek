class General
{
    public enum GameStatus
    {
        done,
        joiningmatch,
        leavingmatch,
        loadingscene
    }
    // Глобальные ссылки
    public static SceneContentManager scenecontentmanager = null!;
    public static Server server = null!;
    public static GameClient gameclient = null!;

    // Версия
    public static readonly int version = 4;

    // Статус игры
    public static GameStatus gamestatus;
}