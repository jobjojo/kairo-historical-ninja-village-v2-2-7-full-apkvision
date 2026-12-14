namespace game;

public class RouteNode
{
	public int cost_;

	public int hcost_;

	public sbyte x_;

	public sbyte y_;

	public sbyte fromX_;

	public sbyte fromY_;

	public sbyte flag_;

	public const sbyte FLAG_FIX = 1;

	public const sbyte FLAG_QUEUE = 2;

	public const sbyte FLAG_GOAL = 4;

	public const sbyte FLAG_LAST_GOAL = 8;

	public const sbyte FLAG_NEIGHBOR = 16;

	public RouteNode(int x, int y)
	{
	}
}
