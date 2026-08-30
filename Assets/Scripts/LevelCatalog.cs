namespace JumpItemGame
{
    /// <summary>ステージ一覧。番号は 1 始まり。</summary>
    public static class LevelCatalog
    {
        public const int Count = 2;

        public static LevelData Build(int stage) => stage switch
        {
            2 => Stage2Layout.Build(),
            _ => Stage1Layout.Build(),
        };
    }
}
