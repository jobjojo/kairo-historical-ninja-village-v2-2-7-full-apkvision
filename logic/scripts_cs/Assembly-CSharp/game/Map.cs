using data;
using java.io;
using java.util;
using kairo.unity.m3d4.util3d;
using kairo.unity.ui;
using main;

namespace game;

public class Map
{
	private AppData apdat_;

	private Canvas canvas_;

	public const int STEP_X = 30;

	public const int STEP_Y = 15;

	public const int SIZE_W = 60;

	public const int SIZE_H = 29;

	public const int ALTITUDE_HEIGHT = 15;

	public int viewX_;

	public int viewY_;

	public int viewW_;

	public int viewH_;

	public int[] worldView_;

	public MapChip[][] mapchips_;

	public Vector[] modelTable_;

	public Vector[] modelTypeTable_;

	public Vector buildings_;

	public Vector updateBuildings_;

	public Vector invalidBuildings_;

	public bool loading_;

	public bool update_;

	public bool destructDust_;

	public static readonly int[][] MERGE_TABLE;

	public int lotLeft_;

	public int lotTop_;

	public int lotRight_;

	public int lotBottom_;

	public int highestAltitude_;

	public const int BSP_WIDTH = 60;

	public const int BSP_HEIGHT = 45;

	public Vector[][] bspList_;

	public const int C3TYPE_DEFAULT = 0;

	public const int C3TYPE_FORCE = 1;

	public int c3Type_;

	public const int ONE_STEP_COST = 10;

	public int NORMAL_ONE_STEP_TIME;

	private Vector cache_;

	private RouteNode[][] routeMap_;

	private RouteNode[] routeQueue_;

	private int routeQueueIndex_;

	private int routeQueueSize_;

	private static int[] riverPatternFrames_;

	private static int[][][] riverPatternBlocks_;

	public static readonly int[][] SLOPE_ALTITUDE;

	private static readonly int[][] SLOPE_INCIDIES;

	private static Vector3D[][] slopeVertices_;

	private static Vector3D[][] slopeNormals_;

	public const int HIDDEN_ALPHA = 96;

	public int mcViewLeft_;

	public int mcViewTop_;

	public int mcViewRight_;

	public int mcViewBottom_;

	public int[][] highway_;

	public int[][] entrance_;

	public int entrancePointTotal_;

	private int[] getViewRange_tmp;

	public Vector deserializeHumans_;

	private static int[][] getMergeFrame_tmp;

	private int[] getRouteMap_tmp;

	private int[] getCellLocation_tmp;

	private int[] getBspRect_tmp1;

	private int[] getMapChipPosition_tmp;

	private static Vector3D[] getHeight_tmp;

	public void Init(byte[] source)
	{
	}

	public void Setup()
	{
	}

	public void UpdateLotMap()
	{
	}

	public void LoadMap(byte[] source)
	{
	}

	public static void LoadRiverPattern(byte[] source)
	{
	}

	public void UpdateViewRange()
	{
	}

	private int[] GetViewRange(int l, int t, int r, int b)
	{
		return null;
	}

	public int GetWidthNum()
	{
		return 0;
	}

	public int GetHeightNum()
	{
		return 0;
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

	public void UpdateModelTable()
	{
	}

	public MapChip Build(int buildId, int xi, int yi, bool skipConstruction)
	{
		return null;
	}

	public MapChip Build(int buildId, int xi, int yi, bool skipConstruction, int frame)
	{
		return null;
	}

	public int GetMergeFrame(int xi, int yi, int modelId)
	{
		return 0;
	}

	public void Destruct(MapChip chip)
	{
	}

	public void Destruct(MapChip chip, bool notEmpty)
	{
	}

	public RouteNode[][] GetRouteMapDFS(int xi, int yi)
	{
		return null;
	}

	public RouteNode[][] GetRouteMapDFS(int xi, int yi, int max, RouteNode[][] nodeMap)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi, int yi)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi, int yi, int priorityDir)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi1, int yi1, int xi2, int yi2)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, bool force)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir, bool force)
	{
		return null;
	}

	public RouteNode[][] GetRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir, bool force, int[] goal)
	{
		return null;
	}

	private RouteNode[][] _getRouteMap(int xi1, int yi1, int xi2, int yi2, int priorityDir, int[] goal)
	{
		return null;
	}

	public Building[] GetMapChips(int flag)
	{
		return null;
	}

	public Building[] GetTypeMapChips(int type)
	{
		return null;
	}

	public bool CheckLot(int xi, int yi)
	{
		return false;
	}

	public bool CheckLot(MapChip mc)
	{
		return false;
	}

	public bool CheckLot(Building b)
	{
		return false;
	}

	public bool CheckDataRange(int xi, int yi)
	{
		return false;
	}

	public void ClearCache()
	{
	}

	public MapChip GetMapChip(float x, float y)
	{
		return null;
	}

	public MapChip GetMapChip(float x, float y, bool parent)
	{
		return null;
	}

	public Building GetBuilding(float x, float y)
	{
		return null;
	}

	public void UpdateNeighborChips()
	{
	}

	public void UpdateNeighborRouteCost()
	{
	}

	public void ChangeMapChip()
	{
	}

	public int[] GetCellLocation(float x, float y)
	{
		return null;
	}

	public int[] GetCellLocation(int x, int y)
	{
		return null;
	}

	public int GetCursorY()
	{
		return 0;
	}

	public int GetPointY(int x, int y)
	{
		return 0;
	}

	public void UpdateNeighborRouteCost(int x, int y, int w, int h)
	{
	}

	public byte[] ConvertToCache(RouteNode[][] routeMap)
	{
		return null;
	}

	public void ConvertFromCache(byte[] cache)
	{
	}

	public void Dispose()
	{
	}

	public void CreateBspList()
	{
	}

	public void RegistBsp(int x, int y, int width, int height)
	{
	}

	public void UnregistBsp(int x, int y, int width, int height)
	{
	}

	public void RegistBsp(MapChip mc)
	{
	}

	public void UnregistBsp(MapChip mc)
	{
	}

	private int[] GetBspRect(MapChip mc)
	{
		return null;
	}

	public int[] GetMapChipPosition(int deck, int xi, int yi)
	{
		return null;
	}

	public void UpdateBuildingList(Building b)
	{
	}

	public void UpdateAlpha()
	{
	}

	public int GetHeight(float x, float y)
	{
		return 0;
	}

	public int GetHeight(MapChip mc, float x, float y)
	{
		return 0;
	}

	private float GetPlaneHeight(float x, float z, Vector3D v1, Vector3D v2, Vector3D n)
	{
		return 0f;
	}

	public TerritoryData GetTerritory(int xi, int yi)
	{
		return null;
	}

	public void UpdateMapChipView()
	{
	}

	public void UpdateFindTerritory()
	{
	}

	public void UpdateGatePoint()
	{
	}

	public void UpdateEntrance()
	{
	}

	public void ClearAroundBuildingsCache()
	{
	}
}
