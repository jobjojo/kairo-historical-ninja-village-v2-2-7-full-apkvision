using java.io;
using kairo.unity.ui;

namespace data;

public class ChipModel : BaseData
{
	public int sort_;

	public string name_;

	public int type_;

	public int category_;

	public int seb_;

	public int frame_;

	public int[][] rotate_;

	public int[] slope_;

	public int sizeWidth_;

	public int sizeHeight_;

	public int[][] moveMapFrames_;

	public int[][][] moveMapCells_;

	public int[][][] moveMapNodes_;

	public int height_;

	public int firstHaveNum_;

	public int stockShow_;

	public int viewOffset_;

	public string explain_;

	public int cost1_;

	public int cost2_;

	public int price_;

	public int upkeep_;

	public int removal_;

	public int buildWait_;

	public int capacity_;

	public int[] firstSpec_;

	public int[][] aroundEffects_;

	public int[] data_;

	public int[][] findScript_;

	public int execItem_;

	public int execItemNum_;

	public int[][] execScript_;

	private int[] spaceFrames_;

	public int[] buildGrounds_;

	public int[][] removalTermScript_;

	public bool new_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public const int FLAG_LOWEST = 2;

	public const int FLAG_GROUND = 4;

	public const int FLAG_BASE_SLOPE = 8;

	public const int FLAG_RIVER = 16;

	public const int FLAG_DESTRUCT = 32;

	public const int FLAG_SELECT = 64;

	public const int FLAG_UNIQUE = 128;

	public const int FLAG_MERGE = 256;

	public const int FLAG_CONTINUE = 512;

	public const int FLAG_ROAD_CHECK = 1024;

	public const int FLAG_BUILD_ENABLE = 2048;

	public const int FLAG_BUILDING = 4096;

	public const int FLAG_DESTRUCT_EFF = 8192;

	public const int FLAG_BUILD_OVER = 16384;

	public const int FLAG_WORKSHOP = 32768;

	public const int FLAG_ROAD_CONNECT = 65536;

	public const int FLAG_OUTDOOR = 131072;

	public const int FLAG_FIRE = 262144;

	public const int FLAG_SALE = 524288;

	public const int FLAG_VOTES = 1048576;

	public int haveNum_;

	public bool[] spaceTable_;

	public int[][][] moveMapTable_;

	public int[][][] nodeMapTable_;

	public bool checkHeight_;

	public int[] spec_;

	public int buildCount_;

	public int lastMonthProfit_;

	public int thisMonthProfit_;

	public const int DLAY_LAYER = 0;

	public const int DLAY_DEPTH = 1;

	public const int DLAY_END = 2;

	public int[][][] depthLayers_;

	public const int TYPE_ROAD = 0;

	public const int TYPE_HOUSE = 1;

	public const int TYPE_WAREHOUSE = 2;

	public const int TYPE_SHOP = 3;

	public const int TYPE_GATE = 4;

	public const int TYPE_PRODUCT = 5;

	public const int TYPE_FACTORY = 6;

	public const int TYPE_INTERIOR = 7;

	public const int TYPE_WOODS = 8;

	public const int TYPE_MINE = 9;

	public const int TYPE_CASKET = 10;

	public const int CATEGORY_ENVIRONMENT = 0;

	public const int CATEGORY_GATHER = 1;

	public const int CATEGORY_FACILITY = 2;

	public const int ROT_DIR = 0;

	public const int ROT_FRAME = 1;

	public const int ROT_PRIORITY = 2;

	private int[][] rotateFrameSize_;

	public int[] productItems_;

	public int[] saleItems_;

	private bool[] productItemChecks_;

	private bool[] saleItemChecks_;

	public const int SPEC_TYPE = 0;

	public const int SPEC_VALUE = 1;

	public const int SPECEFF_HEAL = 0;

	public const int SPECEFF_PRODUCT = 1;

	public const int SPECEFF_POPULARITY = 2;

	public const int SPECEFF_SPEED = 3;

	public static readonly string[] SPECEFFNAMES;

	public static readonly string[] SPECEFFNAMES_LONG;

	public ChipModel()
	{
	}

	public ChipModel(int no, string src)
	{
	}

	public void Load(int no, string src)
	{
	}

	public void NewGame()
	{
	}

	public void Deserialize(InputStream var_is)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetWidthNum(int frame)
	{
		return 0;
	}

	public int GetHeightNum(int frame)
	{
		return 0;
	}

	public bool IsEmptyChip()
	{
		return false;
	}

	public Seb GetSeb()
	{
		return null;
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public bool CheckSpace(int frame)
	{
		return false;
	}

	public bool CheckRotate()
	{
		return false;
	}

	public int GetRotateDirect(int frame)
	{
		return 0;
	}

	public bool CheckDestruction()
	{
		return false;
	}

	public int GetSlopeIndex(int frame)
	{
		return 0;
	}

	public int GetSlopeFrame(int index)
	{
		return 0;
	}

	public bool CheckProduct(int itemId)
	{
		return false;
	}

	public bool CheckSale(int itemId)
	{
		return false;
	}

	public bool CheckMaterialStock()
	{
		return false;
	}

	public int GetSpec(int spec)
	{
		return 0;
	}

	public int GetLoggingTime()
	{
		return 0;
	}

	public int GetGrowthTime()
	{
		return 0;
	}

	public int GetMiningTime()
	{
		return 0;
	}

	public int GetAroundEffect(int model)
	{
		return 0;
	}
}
