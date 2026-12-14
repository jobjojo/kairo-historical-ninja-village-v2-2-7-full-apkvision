using data;
using java.io;
using java.util;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace game;

public class Human
{
	private static AppData apdat_;

	private static Canvas canvas_;

	public const int TYPE_VILLAGER = 0;

	public const int TYPE_TRAVELER = 1;

	public const int TYPE_ANIMAL = 2;

	public const int TYPE_END = 3;

	public int id_;

	public int characterIndex_;

	public int type_;

	public float x_;

	public float y_;

	public int h_;

	public float vx_;

	public float vy_;

	public int dir_;

	public int frame_;

	public int flag_;

	public int headDir_;

	public int power_;

	public int powerDecimal_;

	public int searchHomeCount_;

	public int factoryIdleCount_;

	public int drawX_;

	public int drawY_;

	public int[] lastOnMapChip_;

	public const int FLAG_EXIT = 2;

	public const int FLAG_TRACE = 4;

	public const int FLAG_ENTER = 8;

	public const int FLAG_HATCHET = 16;

	public const int FLAG_PICKAXE = 32;

	public Building workshop_;

	public Building visit_;

	public Building house_;

	public int pickItemNum_;

	public int[][] pickItem_;

	public bool draw_;

	public int[] visitedChipCount_;

	public int towardFacilityCount_;

	public const int STATE_NORMAL = 0;

	public const int STATE_HIDE = 1;

	public const int STATE_WORKSHOP = 2;

	public const int STATE_IDLE = 3;

	public const int STATE_REMOVED = 4;

	public const int STATE_HOME = 5;

	public const int STATE_VISIT = 6;

	public const int STATE_LOGGING = 7;

	public const int STATE_MINING = 8;

	public int state_;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public const int FUKIDASHI_HEIGHT = 2;

	public const int DIR_UP = 0;

	public const int DIR_RIGHT = 1;

	public const int DIR_DOWN = 2;

	public const int DIR_LEFT = 3;

	public const int SCR_MOVE = 0;

	public const int SCR_MOVE_STEP = 1;

	public const int SCR_MOVE_ROUTE = 2;

	public const int SCR_MOVE_ACL = 3;

	public const int SCR_ROTATE = 4;

	public const int SCR_STATE = 5;

	public const int SCR_REMOVE = 6;

	public const int SCR_WAIT = 7;

	public const int SCR_ANIMATION = 8;

	public const int SCR_FUKIDASHI = 9;

	public const int SCR_PICK = 10;

	public const int SCR_PUT = 11;

	public const int SCR_QUEUE = 12;

	public const int SCR_RETURN = 13;

	public const int SCR_CHARA_STATE = 14;

	public const int SCR_EVENT = 15;

	public const int SCR_FLAG = 16;

	public const int SCR_FLAG_ON = 17;

	public const int SCR_FLAG_OFF = 18;

	public const int SCR_CLEAR_QUEUE = 19;

	public const int SCR_IDLE = 20;

	public const int SCR_HEAD = 21;

	public const int SCR_CHOICE_PRODUCT = 22;

	public const int SCR_APPEAR = 23;

	public const int SCR_COME_EVENT = 24;

	public const int SCR_RETURN_HOME = 25;

	public const int SCR_SCRIPT_BIND = 26;

	public FastVector script_;

	private int insertScriptIndex_;

	private int positionIndex_;

	private int positionListNum_;

	private float[][] positionList_;

	public int queueModelId_;

	public int queueType_;

	public int queueXi_;

	public int queueYi_;

	public int queueDirection_;

	public int queueIndex_;

	public const int QUEUETYPE_VISIT = 0;

	public const int QUEUETYPE_WORKSHOP = 1;

	public const int QUEUETYPE_PICK = 2;

	public const int QUEUETYPE_PUT = 3;

	public const int QUEUETYPE_HOME = 4;

	public const int QUEUETYPE_LOGGING = 5;

	public const int QUEUETYPE_MINING = 6;

	public int[][] paintInfo_;

	public int paintNum_;

	public int paintCalcOffsetX_;

	public int paintCalcOffsetY_;

	public int headCenterX_;

	public int headTopY_;

	public const float BASE_SPEED = 2.23f;

	public const float DEFAULT_SPEED = 2.23f;

	public float ONESTEP_MOVE_FRAMES;

	public int exitGate_;

	public const int SIDE_STEP = 4;

	public const int MOVE_RANGE = 21;

	public const int WORK_RANGE = 10;

	public const int STAMINA_WORK = -6;

	public const int STAMINA_IDLE = -1;

	public const int STAMINA_WALK = -2;

	public const int STAMINA_SLOPE = -10;

	private static int[] lackMaterial_;

	public int hideCount_;

	public int buyItem_;

	public int buyNum_;

	public const int PURCHASENUM_BASE = 2;

	public Vector<int[]> buyLog_;

	public int jobSearchWait_;

	private static int[] productRatio_;

	private static int[] productStockRatio_;

	private static int[] choiceProductItem_AroundMaterial_;

	private static int[] choiceProductItem_buf;

	private static int[] _travelerAction_tmp;

	private static int[] facilityStock_;

	private bool[][] getCamp_check;

	private static int[] PAINT_INITIALIZE;

	private float odx_;

	private float ody_;

	private float ovx_;

	private float ovy_;

	private int[] moveStart_tmp;

	private int deserializeVisit_;

	private int deserializeWorkshop_;

	private int deserializeHouse_;

	private static int[] getLocation_tmp;

	private static int[] choiceWorkshop_ratio;

	public Human(bool dummy)
	{
	}

	public Human()
	{
	}

	public Human(int type, int charaIndex)
	{
	}

	private void _init()
	{
	}

	private void _init(int type, int charaIndex)
	{
	}

	public void SetPosition(float x, float y, int dir)
	{
	}

	public void SetPosition(int[] pos, int dir)
	{
	}

	private void _setup()
	{
	}

	public void RecordPosition()
	{
	}

	public bool Script()
	{
		return false;
	}

	public bool Update(int index)
	{
		return false;
	}

	public void Control(int index)
	{
	}

	private int ChoiceProductItem()
	{
		return 0;
	}

	private static int ChoiceProductItem(Building factory)
	{
		return 0;
	}

	public void Action()
	{
	}

	private void TravelerAction()
	{
	}

	private bool _travelerAction()
	{
		return false;
	}

	private void VillagerAction()
	{
	}

	private MapChip GetCamp(int x, int y)
	{
		return null;
	}

	public void ReturnHome()
	{
	}

	public void ReturnHome(bool fukidashi)
	{
	}

	public int[] GetBoundingRect()
	{
		return null;
	}

	public ResourceManager GetResource()
	{
		return null;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY)
	{
	}

	private int[] AddPaintInfo()
	{
		return null;
	}

	public bool Visible()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public void ClearScript()
	{
	}

	public void AddCommandMove(int x, int y)
	{
	}

	public void AddCommandMove(int x, int y, int rapid)
	{
	}

	public void AddCommandMove(int[] pos, int rapid)
	{
	}

	public void AddCommandMove(int[] pos)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid, bool side)
	{
	}

	public void AddCommandMoveStep(int x, int y, int rapid)
	{
	}

	public void AddCommandMoveStep(int[] pos, bool side)
	{
	}

	public void AddCommandMoveStep(int[] pos)
	{
	}

	public void AddCommandMoveRoute(int x, int y, int rapid, int offset)
	{
	}

	public void AddCommandMoveRoute(int[] pos, int rapid, int offset)
	{
	}

	public void AddCommandMoveRoute(int[] pos)
	{
	}

	public void AddCommandMoveRoute(int x, int y)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandState(int state, bool init)
	{
	}

	public void AddCommandRemove()
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandRotate(int dir)
	{
	}

	public void AddCommandAnimation(int seb, int frame, int count)
	{
	}

	public void AddCommandFukidashi(int fukidashiNo, int time)
	{
	}

	public void AddCommandFukidashi(int fukidashiNo, int time, int delay)
	{
	}

	public void AddCommandPick(int item, int num)
	{
	}

	public void AddCommandPut()
	{
	}

	public void AddCommandQueue(int time)
	{
	}

	public void AddCommandReturn()
	{
	}

	public void AddCommandCharaState(int state)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandFlag(int flag)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandFlagOff(int bits)
	{
	}

	public void AddCommandClearQueue()
	{
	}

	public void AddCommandIdle()
	{
	}

	public void AddCommandHead(int to, int wait)
	{
	}

	public void AddCommandChoiseProduct()
	{
	}

	public void AddCommandAppear()
	{
	}

	public void AddCommandComeEvent()
	{
	}

	public void AddCommandReturnHome()
	{
	}

	public void AddCommandScriptBind(int[] script)
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public bool Move(float x, float y, float rapid)
	{
		return false;
	}

	public int GetDirect(int x1, int y1, int x2, int y2)
	{
		return 0;
	}

	public void AddMoveCommand(int x1, int y1, int x2, int y2, int rapid, bool side)
	{
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public int SearchScript(int id)
	{
		return 0;
	}

	public int[] MoveStart(int x, int y, int rapid, bool justStop, int offset)
	{
		return null;
	}

	public int[] MoveStart(int x, int y, int rapid, bool justStop, int offset, RouteNode[][] nodeMap)
	{
		return null;
	}

	public int[] MoveStart(int x, int y, int rapid, bool justStop, int offset, RouteNode[][] nodeMap, int[] queue)
	{
		return null;
	}

	public Character GetCharacter()
	{
		return null;
	}

	public void ReturnExit()
	{
	}

	public void ReturnExit(bool clearScript)
	{
	}

	public void Smooth(Vector lines)
	{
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

	public void SetQueue(int type, int xi, int yi, int offset)
	{
	}

	public void SetQueue(int type, int xi, int yi, int offset, int waitTime)
	{
	}

	public void SetQueue(int type, int xi, int yi, int offset, int waitTime, int startXi, int startYi)
	{
	}

	public void ClearQueue()
	{
	}

	private void ReturnQueue(bool timeout)
	{
	}

	private bool ArriveQueue()
	{
		return false;
	}

	public float GetMoveSpeed()
	{
		return 0f;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public int GetHeadTop2()
	{
		return 0;
	}

	public void AddMoney(int money)
	{
	}

	public void AddMoney(int money, int type)
	{
	}

	public int GetGender()
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, int queueType)
	{
		return 0;
	}

	public int GetQueueNum(int xi, int yi, int type, int queueType)
	{
		return 0;
	}

	public bool Check(int bit)
	{
		return false;
	}

	public int GetHeight()
	{
		return 0;
	}

	public void AddEffectSurplus(int map, int deckNo, int xi, int yi, int x, int y, int value)
	{
	}

	private void AddEffect(int type, int[] args)
	{
	}

	public void Dispose()
	{
	}

	public int GetPowerMax()
	{
		return 0;
	}

	public int GetPickNum()
	{
		return 0;
	}

	public int GetPickTotal()
	{
		return 0;
	}

	public int GetPick(int item)
	{
		return 0;
	}

	public void Pick(int item, int num)
	{
	}

	public void Pick(int item, int num, Building fromStock)
	{
	}

	public void Put(int item, int num, Building toStock)
	{
	}

	public MapChip GetMapChip()
	{
		return null;
	}

	public int[] GetLocation()
	{
		return null;
	}

	public Building GetBuilding()
	{
		return null;
	}

	public int GetCarryMax()
	{
		return 0;
	}

	public void SetWorkshop(Building workshop)
	{
	}

	public int GetProductNum(ItemData item, Building facility)
	{
		return 0;
	}

	public int GetProductNum(ItemData item, Building facility, bool have)
	{
		return 0;
	}

	public void AddStamina(int add)
	{
	}

	public bool ChoiceWorkshop()
	{
		return false;
	}
}
