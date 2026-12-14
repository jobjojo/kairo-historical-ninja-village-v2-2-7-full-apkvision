using data;
using java.io;
using kairo.unity.ui;
using main;

namespace game;

public class MapChip
{
	private static AppData apdat_;

	public ChipModel model_;

	public int frame_;

	public Building building_;

	public int altitude_;

	private short[][] underStack_;

	public int territory_;

	public sbyte xi_;

	public sbyte yi_;

	public int drawX_;

	public int drawY_;

	public short groundModel_;

	public short groundFrame_;

	public bool inserted_;

	public bool tmp_;

	public int alpha_;

	public const int NEIGHBOR_BACK = 0;

	public const int NEIGHBOR_FRONT = 1;

	public const int NEIGHBOR_END = 2;

	public MapChip[][] neighborChips_;

	public const int NROUTE_DFS = 0;

	public const int NROUTE_DIJKSTRA = 1;

	public const int NROUTE_END = 2;

	public short[][] neighborRouteCost_;

	private static MapChip[][] getNeighborChips_chips;

	private static int[] getNeighborChips_num;

	private static readonly int[][][] NEIGHBOR_POS;

	private int[] geteRelationalOffset_tmp;

	public MapChip()
	{
	}

	public MapChip(int xi, int yi)
	{
	}

	private void Init(int xi, int yi)
	{
	}

	public void Reset(int xi, int yi)
	{
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public ChipModel GetModel(bool building)
	{
		return null;
	}

	public int GetModelId()
	{
		return 0;
	}

	public int GetModelId(bool building)
	{
		return 0;
	}

	public int GetModelType()
	{
		return 0;
	}

	public int GetModelType(bool building)
	{
		return 0;
	}

	public void SetModelId(int id)
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public Building GetBuilding()
	{
		return null;
	}

	public void SetBuilding(Building building)
	{
	}

	public int GetFrame()
	{
		return 0;
	}

	public int GetFrame(bool building)
	{
		return 0;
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

	public void UpdateAroundInfluence()
	{
	}

	public void ChangeNeighborChips()
	{
	}

	public void DestructEnd()
	{
	}

	public void MergeAround()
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

	public void Deserialize(InputStream var_is)
	{
	}

	public void DeserializeFinal()
	{
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public int[] GetCenter()
	{
		return null;
	}

	public int[] GetCenter(int ofsX, int ofsY)
	{
		return null;
	}

	public int GetHeight()
	{
		return 0;
	}

	public bool IsEmptyChip()
	{
		return false;
	}

	public void InsertUnderStack(int model, int frame, int index)
	{
	}

	public bool CheckEqualUnderStack(int model)
	{
		return false;
	}

	public void InsertUnderStack(int index)
	{
	}

	public void AddUnderStack(int model, int frame)
	{
	}

	public void UpdateGround()
	{
	}

	public void RemoveUnderStack(int index)
	{
	}

	public int GetUnderStackSize()
	{
		return 0;
	}

	public short[] GetUnderStack(int index)
	{
		return null;
	}

	public void ClearUnderStack()
	{
	}

	public int[][] GetMoveMap()
	{
		return null;
	}

	public int[][] GetEvadeMap()
	{
		return null;
	}

	public bool CheckChild()
	{
		return false;
	}

	public void UpdateNeighborChips()
	{
	}

	private void GetNeighborChips(int x, int y, MapChip[][] mapchips)
	{
	}

	public void UpdateNeighborRouteCost()
	{
	}

	public int GetDepth()
	{
		return 0;
	}

	public int GetDepth(int offset)
	{
		return 0;
	}

	public MapChip GetParent()
	{
		return null;
	}

	public bool CheckSpace()
	{
		return false;
	}

	public void Dispose()
	{
	}

	public int GetRotateDirect()
	{
		return 0;
	}

	public bool CheckDestruction()
	{
		return false;
	}

	public bool CheckSelect()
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

	public int[] GeteRelationalOffset()
	{
		return null;
	}

	public int GetSlopeIndex()
	{
		return 0;
	}

	public int GetSlopeFrame(int index)
	{
		return 0;
	}

	public int GetDrawX()
	{
		return 0;
	}

	public int GetDrawY()
	{
		return 0;
	}

	public int GetAltitudeHeight()
	{
		return 0;
	}

	public TerritoryData GetTerritoryData()
	{
		return null;
	}

	public string GetModelAndBuildingName()
	{
		return null;
	}
}
