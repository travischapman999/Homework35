namespace Enumerators
{
	public class Enums
	{
		[Flags]
		public enum Abilities
		{
			None = 0,
			Jump = 1,
			Run = 2,
			Swim = 4,
			Fly = 8,
			Invisible = 16
		}
	}
}
