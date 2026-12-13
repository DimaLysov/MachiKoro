using System;

[Serializable]
public class SessionData
{
    public string Date;
    public string Winner;
    public PlayerData[] Players;

    public static SessionData FromSession(GameSession session)
    {
        SessionData data = new SessionData()
        {
            Date = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"),
            Winner = session.CurrentPlayer.Name,
            Players = new PlayerData[session.Players.Count]
        };

        for (int i = 0; i < session.Players.Count; i++)
        {
            data.Players[i] = PlayerData.FromPlayer(session.Players[i]);
        }

        return data;
    }
}
