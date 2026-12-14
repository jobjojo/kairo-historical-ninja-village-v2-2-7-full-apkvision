namespace data;

public class FlightData : BaseData
{
	public int type_;

	public int sebR_;

	public int sebL_;

	public int image_;

	public int speed_;

	public const int TYPE_ARROW = 0;

	public const int TYPE_SYURIKEN = 1;

	public const int TYPE_BULLET = 2;

	public const int TYPE_MISSILE = 3;

	public const int TYPE_BOMB = 4;

	public const int TYPE_BALL = 5;

	public const int FLAG_BULLET = 1;

	public FlightData()
	{
	}

	public FlightData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}

	public bool CheckExplosion()
	{
		return false;
	}
}
