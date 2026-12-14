using data;
using game;
using java.util;
using kairo.unity.graphics;
using kairo.unity.m3d4.util3d;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace form;

public class GameForm : MyFormBase
{
	public const int STATE_MAIN = 0;

	public const int STATE_BUILD = 1;

	public const int STATE_BUILD_ROAD = 2;

	public const int STATE_DESTRUCT = 3;

	public const int STATE_REPLACE = 4;

	public const int STATE_CATCH = 5;

	public const int STATE_TERRITORY = 6;

	public const int STATE_WORLD = 7;

	public const int STATE_WORLD_OPEN = 8;

	public const int STATE_WORLD_APPEAR = 9;

	public const int STATE_WORLD_ANIMAL = 10;

	public const int STATE_CAPTURE = 11;

	public const int STATE_JOIN = 12;

	public const int STATE_CASKET = 13;

	public const int STATE_TERRITORY_ENABLE = 14;

	public int state_;

	private static readonly int[][] softLabels_;

	public const int BOTTOM_INFO_BAR = 0;

	public static int VIEW_X;

	public static int VIEW_Y;

	public static int VIEW_W;

	public static int VIEW_H;

	private int buildNo_;

	private int buildFrame_;

	private bool[][] buildPermissions_;

	private int[][] buildPerInfo_;

	private int constructBlinkWait_;

	private bool[][] buildAreaPermissions_;

	public int buildEffectX_;

	public int buildEffectY_;

	public int buildEffectWait_;

	private int buildRoadStartX_;

	private int buildRoadStartY_;

	private int replaceFromX_;

	private int replaceFromY_;

	private bool buildRotate_;

	private int buildTouchFrame_;

	private int destructRoadModel_;

	private MapChip expandLotChip_;

	private int[] expandLotArea_;

	private int[] expandLotCam_;

	public int camX_;

	public int camY_;

	private int qCamX_;

	private int qCamY_;

	private const int CURSOR_HIDE_WAIT = 40;

	private int cursorPressCnt_;

	private int cursorHideWait_;

	public Human focus_;

	public bool trackingFocus_;

	private int focusWait_;

	public Human catchHuman_;

	public MapChip catchMapChip_;

	private int catchFrame_;

	private int catchStartCursorX_;

	private int catchStartCursorY_;

	public int offSeason_;

	public int offYear_;

	public int offMonth_;

	public int offWeek_;

	public long offMoney_;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_SCENE = 2;

	public const int SCR_FADE = 3;

	public const int SCR_CHANGE_FORM = 4;

	public const int SCR_SPECIAL = 5;

	public FastVector script_;

	public bool sceneMode_;

	private int errFunc_;

	private int errLine_;

	public SubForm menu_;

	public int frame_;

	public new int loopCounter_;

	public int seasonFrame_;

	public float cursorAccel_;

	public int[] i4_;

	public int backColor_;

	public int skyColor_;

	private bool init_;

	private TerritoryData territory_;

	private const int DLGID_TESTLIMIT = 100;

	public const int FADE_NONE = -1;

	public const int FADE_IN = 0;

	public const int FADE_OUT = 1;

	private int fadeFrame_;

	private int fadeType_;

	public int worldCursorX_;

	public int worldCursorY_;

	public int worldFocusId_;

	public int worldFocusFrame_;

	public int worldCamX_;

	public int worldCamY_;

	public int[] worldUpdateSoldiers_;

	public int[][] worldSoldier_;

	public int initState_;

	public LordData openLord_;

	public int[] worldBeginCursor_;

	public int[] worldEndCursor_;

	public const int WORLDOPENMODE_FALL = 0;

	public const int WORLDOPENMODE_CAPTURE = 1;

	public const int WORLDOPENMODE_CASKET = 2;

	public const int WORLDOPENMODE_CASKET_GET = 3;

	public const int WORLDOPENMODE_CASKET_FIN = 4;

	public int worldOpenMode_;

	public int[][] worldOpenCasket_;

	public int worldOpenCasketIndex_;

	public int worldFreeChara_;

	public int worldMarkLord_;

	public int worldMarkFrame_;

	public bool worldMarkLordSelect_;

	private TerritoryData captureTerritory_;

	private int casketMode_;

	private MapChip casket_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public int worldScale_;

	public int worldPinchScaleValue_;

	private bool resetOffscreen_;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	public MapChip touchChip_;

	public bool autoSave_;

	public int offX;

	public int offY;

	internal long lastKeyTime_;

	internal long diffKeyTime_;

	private int[] updateOffscreenTopBar_tmp;

	private int[][] updateOffscreen_tmp;

	private int[][] updateOffscreen_result1;

	private int[][] updateOffscreen_result2;

	private int[] bg_rect;

	private MapChip[] drawMapChips_;

	private int drawMapChipCount_;

	private int count;

	internal int cloudX_;

	internal int cloudY_;

	private int[] getCurCellLocation_tmp;

	private int[] getCellLocation_tmp;

	private int[][] getCellLocation_CHECK;

	private const int BUILDINFO_OK = 0;

	private const int BUILDINFO_NG = 1;

	private const int BUILDINFO_YET = 2;

	private const int BUILDINFO_EXIST = 3;

	private const int BUILDINFO_WALL = 4;

	private const int BUILDINFO_EQUAL_PLACE = 5;

	private const int BUILDINFO_NO_ROAD = 6;

	private const int BUILDINFO_BRIDGE_NO_LAND = 7;

	private const int BUILDINFO_SLOPE = 8;

	private const int BUILDINFO_UNSLOPE = 9;

	private int[] insertStockObject_stock;

	private int[][] appearNewVillager_tmp;

	private int[] getRotateBuildBridge_tmp0;

	private int[] getRotateBuildBridge_tmp1;

	private int[] getRotateBuildBridge_tmp2;

	private int[][] updateOffscreenWorld_tmp;

	public int qWorldCamX_;

	public int qWorldCamY_;

	public int qWorldCursorX_;

	public int qWorldCursorY_;

	public int offWorldFocusId_;

	public int qGameWidth;

	private long lastPinchTime_;

	internal Vector3D touchCameraSpeed_;

	internal Vector3D touchCameraDecimal_;

	internal FastVector touchCameraPoint_;

	internal bool touchDragCamera_;

	internal bool touchBuildDrag_;

	private int[] getScaleRange_tmp;

	private int[] getBuildRoadLastLocation_result;

	public override string ToString()
	{
		return null;
	}

	public GameForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void ResetOffscreen()
	{
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public void ResetOffscreenWorld()
	{
	}

	public void InitOffscreen(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SetCursor(int x, int y)
	{
	}

	private bool _update(int frameCount, bool skip)
	{
		return false;
	}

	public bool Key()
	{
		return false;
	}

	private void RotateBuildModel()
	{
	}

	public void DrawTopBar(Graphics g)
	{
	}

	public void Bg(Graphics g)
	{
	}

	public void MakeZObjects(int[] frontClips)
	{
	}

	public void MakeZMapChips_()
	{
	}

	public void MakeStaticsZMapChips()
	{
	}

	public void MakeZMapChips(int[] frontClips)
	{
	}

	public void InsertGameObjectMapChip(int x, int y, int depth, int flag, MapChip mc, int modelId, int frame, int[] frontClips)
	{
	}

	public void InsertGameObjectMapChip(int x, int y, int depth, int flag, MapChip mc, int modelId, int frame, int[] frontClips, int alpha)
	{
	}

	public void InsertGameObjectMapChip(int x, int y, int depth, int flag, MapChip mc, int modelId, int frame, int[] frontClips, int alpha, bool offscreen)
	{
	}

	public int GetZListBitsFront(int[] frontClips, int[] rect)
	{
		return 0;
	}

	public void InsertGameObjectLayer(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y, int layer)
	{
	}

	public void InsertGameObjectLayer(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer)
	{
	}

	public void InsertGameObjectLayer(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer, int alpha)
	{
	}

	public void InsertGameObject(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y, int flag)
	{
	}

	public void InsertGameObject(int zlistBits, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int alpha)
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	public void _draw2(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public void SetStateSoftLabel()
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public void ProgressTime(int add, int frameCount)
	{
	}

	public void DrawLayout(MapChip mc, ResourceManager res, int zlistBits, int x, int y, int seb, int frame)
	{
	}

	public void DrawLayout(MapChip mc, ResourceManager res, int zlistBits, int x, int y, int seb, int frame, int flag)
	{
	}

	public void DrawLayout(MapChip mc, ResourceManager res, int zlistBits, int x, int y, int seb, int frame, int flag, int depthOffset)
	{
	}

	public void DrawLayout(MapChip mc, ResourceManager res, int zlistBits, int x, int y, int seb, int frame, int flag, int depthOffset, int alpha)
	{
	}

	public void DrawLayout(MapChip mc, ResourceManager res, int zlistBits, int x, int y, int seb, int frame, int flag, int depthOffset, int alpha, int id)
	{
	}

	public bool MoveCursor()
	{
		return false;
	}

	public bool MoveCursor(bool key)
	{
		return false;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandScene(int on)
	{
	}

	public void AddCommandFade(int fadeType)
	{
	}

	public void AddCommandChangeForm(int formId)
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	public void Script()
	{
	}

	private MapChip GetCursorChip(bool mouseFlag = false)
	{
		return null;
	}

	private int[] GetCurCellLocation(bool mouseFlag = false)
	{
		return null;
	}

	private int[] GetCellLocation(int px, int py)
	{
		return null;
	}

	public bool BuildMode(int no)
	{
		return false;
	}

	public bool BuildMode(int no, bool init)
	{
		return false;
	}

	public bool BuildMode(int no, bool init, MapChip replace)
	{
		return false;
	}

	public bool BuildMode(int no, bool init, MapChip replace, int frame)
	{
		return false;
	}

	public void UpdateBuildPermissions()
	{
	}

	public void UpdateBuildPermissions(MapChip replace)
	{
	}

	public bool DestructMode()
	{
		return false;
	}

	public bool ReplaceMode(MapChip from)
	{
		return false;
	}

	public bool IsBuildPossible(int id, int xi, int yi)
	{
		return false;
	}

	public bool IsBuildPossible(int id, int xi, int yi, MapChip replace)
	{
		return false;
	}

	public int GetBuildPossible(int id, int xi, int yi)
	{
		return 0;
	}

	public int GetBuildPossible(int id, int xi, int yi, bool once)
	{
		return 0;
	}

	public int GetBuildPossible(int id, int xi, int yi, MapChip replace)
	{
		return 0;
	}

	public int GetBuildPossible(int id, int xi, int yi, MapChip replace, bool once)
	{
		return 0;
	}

	public string GetBuildImpossibleExplain(int info)
	{
		return null;
	}

	public Vector GetBuildRoadList()
	{
		return null;
	}

	public int GetBuildRoadPrice()
	{
		return 0;
	}

	public int GetDestructRoadPrice(int modelNo)
	{
		return 0;
	}

	public void BuildBefore()
	{
	}

	public void BuildAfter()
	{
	}

	public void StartCatch(Human human)
	{
	}

	public void StartCatch(MapChip mc)
	{
	}

	public void LostwayCheck()
	{
	}

	private void AppearTraveler()
	{
	}

	private void AppearTraveler(Character chara)
	{
	}

	private void AppearTraveler(Character chara, bool firstTraveler)
	{
	}

	public void OpenTerritory(int territory)
	{
	}

	private void InsertStockObject(MapChip mc, int x, int y, int stock, int[] clip, int alpha)
	{
	}

	public void AppearNewVillager(Character chara)
	{
	}

	public void AppearNewVillager(Character chara, bool skip)
	{
	}

	public void AppearNewVillager(Character chara, bool skip, bool var_event)
	{
	}

	public void MakeLordSoldierView()
	{
	}

	public bool CheckWorldMode()
	{
		return false;
	}

	private bool CheckWorldMode(int state)
	{
		return false;
	}

	public void StartCapture(TerritoryData territory)
	{
	}

	public void AutoRotateBuilde()
	{
	}

	public int[] GetRotateBuildBridge()
	{
		return null;
	}

	public int[][] UpdateOffscreenWorld(Graphics g)
	{
		return null;
	}

	public void UpdateWorldInfoImage(Graphics g)
	{
	}

	public void BgWorld(Graphics g)
	{
	}

	private void DrawHouseResidentInfo(Graphics g, int x, int y, MapChip mc)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	public void SetCameraPosition(int x, int y)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(int scale)
	{
	}

	public int GetScale()
	{
		return 0;
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	internal Human GetHuman()
	{
		return null;
	}

	internal Human GetHuman(int x, int y)
	{
		return null;
	}

	internal Human GetHuman(int x, int y, int px, int py)
	{
		return null;
	}

	public void StartCatch2(MapChip mc)
	{
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public MapChip GetBuildRoadLast()
	{
		return null;
	}

	public int[] GetBuildRoadLastLocation()
	{
		return null;
	}

	private bool CheckTouchCell(int xi, int yi, int tx, int ty)
	{
		return false;
	}

	public bool CheckTouchEnable()
	{
		return false;
	}

	public void ResetCursor()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
