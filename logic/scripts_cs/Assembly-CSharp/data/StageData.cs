namespace data;

public class StageData : BaseData
{
	public int[][][] objects_;

	public int[][][] referTable_;

	public int[] altitude_;

	public int distance_;

	public int lines_;

	public const int OBJP_ID = 0;

	public const int OBJP_X = 1;

	public const int OBJP_Z = 2;

	public const int OBJP_STEP = 3;

	public const int OBJP_COORD = 4;

	public const int ROADP_STGOBJECT = 0;

	public const int ROADP_POSITION = 1;

	public const int ROADP_DISTANCE = 2;

	public const int ROADP_FLAG = 3;

	public const int ROADP_END = 4;

	public int[][] roadList_;

	public const int ROADFLAG_BATTLE = 1;

	public const int ROADFLAG_SNEAK = 2;

	private static int[] getFormationPosition_tmp;

	public StageData()
	{
	}

	public StageData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}

	public int[] GetFormationPosition(int xi, int yi, int dir, int lines, bool warMode)
	{
		return null;
	}

	public int[] GetFormationPosition(int xi, int yi, int dir, int lines, bool warMode, int percent)
	{
		return null;
	}

	public int GetDistanceMeter()
	{
		return 0;
	}

	public static int GetDistanceMeter(int distance)
	{
		return 0;
	}
}
