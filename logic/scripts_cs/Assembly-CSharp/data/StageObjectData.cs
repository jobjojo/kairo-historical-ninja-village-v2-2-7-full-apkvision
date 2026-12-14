namespace data;

public class StageObjectData : BaseData
{
	public int type_;

	public int[] image_;

	public int scroll_;

	public int altitude_;

	public int[][][] fillColor_;

	public int[] coord_;

	public int lines_;

	public int slopeUp_;

	public int slopeDown_;

	public int width_;

	public int[] brect_;

	public int leftSpace_;

	public int rightSpace_;

	public const int FLAG_EXCLUDE_LIST = 1;

	public const int FLAG_SLOPE_LINE = 2;

	public const int FLAG_FILL = 4;

	public const int FLAG_BATTTLE = 8;

	public const int FLAG_SHELTER = 16;

	public const int TYPE_ROAD = 0;

	public const int TYPE_SKY = 1;

	public const int COORD_Y = 0;

	public const int COORD_Z = 1;

	public StageObjectData()
	{
	}

	public StageObjectData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}
}
