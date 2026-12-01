using UnityEngine;

[System.Flags]
public enum Directions : byte
{
	None = 0,
	Up = 1,
	Right = 1 << 1,
	Down = 1 << 2,
	Left = 1 << 3
}

public static class Globals
{
	public static readonly Directions[] AllDir = { Directions.Up, Directions.Down, Directions.Left, Directions.Right };
}
