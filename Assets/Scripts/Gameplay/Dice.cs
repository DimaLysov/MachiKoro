public class Dice
{
    private System.Random random = new System.Random();

    public int Roll()
    {
        return random.Next(1, 7);
    }
}
