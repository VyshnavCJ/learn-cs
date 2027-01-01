var player = new Player();

player.AchivementUnclockd += Unlocked;
player.AddPoints(50);
player.AddPoints(50);

void Unlocked(int points)
{
	Console.WriteLine($"Achivement unlocked with {points} points!");
}

public class Player
{
	public int Points;
	public delegate void AchievmentUnlockerHandler(int points);

	public event AchievmentUnlockerHandler? AchivementUnclockd;

	public void AddPoints(int points)
	{
		Points += points;
		if (Points >= 100)
		{
			AchivementUnclockd?.Invoke(Points);
		}
	}
}
