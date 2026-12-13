using System;

[Serializable]
public class PlayerData
{
    public string Name;
    public int Coins;
    public int TotalEarned;
    public int BuiltLandmarksCount;

    public static PlayerData FromPlayer(Player player)
    {
        PlayerData data = new PlayerData()
        {
            Name = player.Name, 
            Coins = player.Coins,
            TotalEarned = player.TotalEarned,
            BuiltLandmarksCount = player.BuiltLandmarksCount
        };

        return data;
    }
}
