using Enumerators;
using static Enumerators.Enums;
public class Program
{
	static void Main()
	{
		Abilities character = Abilities.Fly | Abilities.Run | Abilities.Invisible;
		Console.WriteLine($"Character Abilities: {character}");
		Console.Write("Can Fly? ");
		if ((character & Abilities.Fly) == Abilities.Fly)
		{
			Console.WriteLine("Yes");
		}
		else Console.WriteLine("No");
		Console.Write("Can Swim? ");
		if ((character & Abilities.Swim) == Abilities.Swim)
		{
			Console.WriteLine("Yes");
		}
		else Console.WriteLine("No");
		Console.Write("Is Invisible? ");
		if ((character & Abilities.Invisible) == Abilities.Invisible)
		{
			Console.WriteLine("Yes");
		}
		else Console.WriteLine("No");
	}
}