using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class Building
{
	private static AppData apdat_;

	private static ChipModel[] chipModels_;

	public ChipModel model_;

	public int frame_;

	public int buildWait_;

	public int buildMaxWait_;

	public MapChip mapchip_;

	public MapChip[][] mapchips_;

	public Human human_;

	private int productItem_;

	public int productTime_;

	public int saleItem_;

	public int[] stock_;

	public int additinalValue_;

	public int points_;

	public bool invalidAroundInfluence_;

	public string name_;

	public bool isNameChange_;

	public int lastMonthProfit_;

	public int thisMonthProfit_;

	public int[] visitors_;

	public const int AROUND_RANGE = 2;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public int drawFukidashiTime_;

	public int drawFukidashiTimeMax_;

	public int drawFukidashiNo_;

	public const int FUKIDASHI_HEIGHT = 30;

	public const int WOODPARAM_LOGGING = 0;

	public const int WOODPARAM_STOCK = 1;

	public const int WOODPARAM_FRAME = 2;

	public const int WOODPARAM_END = 3;

	public const int MINEPARAM_MINING = 0;

	public const int MINEPARAM_STOCK = 1;

	public const int MINEPARAM_FRAME = 2;

	public const int MINEPARAM_END = 3;

	public const int TAIKOPARAM_FRAME = 0;

	public const int TAIKOPARAM_END = 1;

	public const int FIREPARAM_FRAME = 0;

	public const int FIREPARAM_TYPE = 1;

	public const int FIREPARAM_MODE = 2;

	public const int FIREPARAM_SHOTFRAME = 3;

	public const int FIREPARAM_END = 4;

	public const int SHOPPARAM_EMPTY = 0;

	public const int SHOPPARAM_END = 1;

	public const int WORKPARAM_EMPTY = 0;

	public const int WORKPARAM_END = 1;

	public int[] param_;

	private object[][] aroundWorkshop_;

	private object[][] aroundBuildings_;

	public int lastFactoryItem_;

	public static int fukidashiCount_;

	private static int[] getAroundRect_tmp;

	private static int[] getAroundChips_tmp;

	private static bool[][] getAroundChips_check;

	public Building()
	{
	}

	public Building(int xi, int yi)
	{
	}

	private void Init(int xi, int yi)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void SetModelId(int id)
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public void SetFrame(int frame)
	{
	}

	public void BuildEnd()
	{
	}

	public void BuildEnd(bool skip)
	{
	}

	public void DestructEnd()
	{
	}

	public int GetUpkeep()
	{
		return 0;
	}

	public int GetDestructCost()
	{
		return 0;
	}

	public bool Check(int flag)
	{
		return false;
	}

	public bool IsConstructing()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream var_is, Vector buf)
	{
	}

	public void DeserializeFinal(Vector buf)
	{
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public bool CheckEnable()
	{
		return false;
	}

	private int[] GetAroundRect(int range)
	{
		return null;
	}

	public static int[] GetAroundRect(ChipModel model, int x, int y, int frame, int range)
	{
		return null;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public void SetFukidashi(int id, int time, bool draw)
	{
	}

	public int GetHeight()
	{
		return 0;
	}

	public int[] GetAroundChips()
	{
		return null;
	}

	public int[] GetAroundChips(int range)
	{
		return null;
	}

	public int[] GetAroundChips(int range, bool excludeDouble)
	{
		return null;
	}

	public static int GetAttractionEffectPower(int x, int y, int w, int h)
	{
		return 0;
	}

	public void UpdateAroundInfluence(bool show)
	{
	}

	public void Dispose()
	{
	}

	public string GetName()
	{
		return null;
	}

	public bool IsUpdatePossible()
	{
		return false;
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
	}

	public int GetRotateDirect()
	{
		return 0;
	}

	public bool CheckDestruction()
	{
		return false;
	}

	public int GetStockTotal()
	{
		return 0;
	}

	public int GetStockMax()
	{
		return 0;
	}

	public int GetStockSpace()
	{
		return 0;
	}

	public int GetProductTimeMax()
	{
		return 0;
	}

	public int GetProductTimeMax(int item)
	{
		return 0;
	}

	public void AddStock(int item, int num)
	{
	}

	public void SubStock(int item, int num)
	{
	}

	public bool CheckStockEnable()
	{
		return false;
	}

	public bool CheckStockEnable(ChipModel model)
	{
		return false;
	}

	public int GetCharge()
	{
		return 0;
	}

	public object[][] GetAroundWorkshop()
	{
		return null;
	}

	public object[][] GetAroundBuildings()
	{
		return null;
	}

	public int GetProductItem()
	{
		return 0;
	}

	public void SetProductItem(int item)
	{
	}

	public int GetSpec(int spec)
	{
		return 0;
	}

	public int GetProductSpeedRatio()
	{
		return 0;
	}

	public int GetProductSpeedRatio(int work)
	{
		return 0;
	}

	public int GetHeal()
	{
		return 0;
	}

	public int GetPurchaseNum(Character chara)
	{
		return 0;
	}

	public int GetPurchaseRatio()
	{
		return 0;
	}

	public int UpdateEffectValue(bool show)
	{
		return 0;
	}

	public Vector GetEffectValueList()
	{
		return null;
	}

	public TerritoryData GetTerritoryData()
	{
		return null;
	}

	public void ClearAroundBuildingsCache()
	{
	}

	public int GetVisitorNum()
	{
		return 0;
	}
}
