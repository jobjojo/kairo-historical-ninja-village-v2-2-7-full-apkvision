using data;
using game;
using java.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class SubForm : MyFormBase
{
	public const int TYPE_TALK = 0;

	public const int TYPE_DIALOG = 1;

	public const int TYPE_MAIN_MENU = 2;

	public const int TYPE_INFO_MENU = 3;

	public const int TYPE_SYSTEM_MENU = 4;

	public const int TYPE_PERSON_MENU = 5;

	public const int TYPE_WAR_MENU = 6;

	public const int TYPE_EVENT = 7;

	public const int TYPE_CONFIG = 8;

	public const int TYPE_MANUAL = 9;

	public const int TYPE_SAVE = 10;

	public const int TYPE_NEWS = 11;

	public const int TYPE_WAIT = 12;

	public const int TYPE_CLEARPOINT = 13;

	public const int TYPE_ENDING = 14;

	public const int TYPE_NO_MYMENU = 15;

	public const int TYPE_SAVE_MENU = 16;

	public const int TYPE_BUILD = 17;

	public const int TYPE_BUILD_INFO = 18;

	public const int TYPE_SALELIST = 19;

	public const int TYPE_TERRITORY = 20;

	public const int TYPE_CHARAINFO = 21;

	public const int TYPE_CHARALIST = 22;

	public const int TYPE_NEW_BUILD = 23;

	public const int TYPE_NEW_VILLAGE = 24;

	public const int TYPE_NEW_GOODS = 25;

	public const int TYPE_NEW_EQUIP = 26;

	public const int TYPE_LORD = 27;

	public const int TYPE_EMPLOY = 28;

	public const int TYPE_SHOP = 29;

	public const int TYPE_FORCE_EDIT = 30;

	public const int TYPE_FORCE_MEMBERS = 31;

	public const int TYPE_LABORATORY = 32;

	public const int TYPE_SOLDIER_POWERUP = 33;

	public const int TYPE_LEVELUP = 34;

	public const int TYPE_NEWGAME = 35;

	public const int TYPE_MATERIAL = 36;

	public const int TYPE_FORMATION = 37;

	public const int TYPE_EQUIP = 38;

	public const int TYPE_VILLAGE = 39;

	public const int TYPE_UPKEEP = 40;

	public const int TYPE_FACILITY_GROUP_LIST = 41;

	public const int TYPE_FACILITY_LIST = 42;

	public const int TYPE_TAKECHARA = 43;

	public const int TYPE_DIALOG2 = 44;

	public const int TYPE_REPORT = 45;

	public const int TYPE_SORT_MENU = 46;

	public const int TYPE_ANIMAL = 47;

	public const int TYPE_TRAVELER = 48;

	public int type_;

	private static readonly int[][] configData_;

	private const int MENU_SYSTEM = 0;

	private const int MENU_SAVE = 1;

	private const int MENU_CONFIG = 2;

	private const int MENU_TUTORIAL = 3;

	private const int MENU_RANKING = 4;

	private const int MENU_EXIT = 5;

	private const int MENU_CONTINUE = 6;

	private const int MENU_NEWGAME = 7;

	private const int MENU_DELETE = 8;

	private const int MENU_TITLE = 9;

	private const int MENU_INFO = 10;

	private const int MENU_BUILD = 11;

	private const int MENU_PERSON = 12;

	private const int MENU_TRAINING = 13;

	private const int MENU_EQUIP = 14;

	private const int MENU_STATUS = 15;

	private const int MENU_LORD = 16;

	private const int MENU_EMPLOY = 17;

	private const int MENU_SHOP = 18;

	private const int MENU_LAB = 19;

	private const int MENU_MATERIAL = 20;

	private const int MENU_VILLAGE = 21;

	private const int MENU_RETIRE = 22;

	private const int MENU_FACILITY_LIST = 23;

	private const int MENU_REPORT = 24;

	private const int MENU_GENERAL = 25;

	private const int MENU_SORT_LEVEL = 26;

	private const int MENU_SORT_OFFENSE = 27;

	private const int MENU_SORT_DEFENSE = 28;

	private const int MENU_SORT_HP = 29;

	private const int MENU_SORT_STR = 30;

	private const int MENU_SORT_SHT = 31;

	private const int MENU_SORT_WRK = 32;

	private const int MENU_SORT_CORPS = 33;

	private const int MENU_SORT_SKILL = 34;

	private const int MENU_ANIMAL = 35;

	private static readonly string[] MENU_STR;

	public const string BUTTONSTR_HAI_IIE = "はい\tいいえ";

	private int scrollMaximum_;

	private int scrollValue_;

	public bool untilActiveHide_;

	private int select_;

	private int[] qselect_;

	private int x_;

	private int y_;

	private new int loopCounter_;

	private int frame_;

	private int frame2_;

	private TextLayout textLay_;

	private int[][] menus_;

	private string[] selectButtons_;

	public int value1_;

	public int value2_;

	public int value3_;

	public int mode_;

	public int errLine_;

	public float menuFrameDecimal_;

	public string text_;

	public string[] textAry_;

	private int textIdx_;

	private int pagesNum_;

	public int page_;

	public int humanCharaIndex_;

	public int select2_;

	private const int TALKTYPE_NORMAL = 0;

	private const int TALKTYPE_DORON_SHOW = 1;

	private const int TALKTYPE_NINJA = 2;

	private const int TALKTYPE_NINJA_RUN = 3;

	private const int TALKTYPE_DORON_HIDE = 4;

	private string talkArg_;

	private int talkType_;

	private int nextIndex_;

	public int humanIndex_;

	public Human human_;

	public MapChip mapchip_;

	public Building building_;

	public Character chara_;

	public ChipModel chipModel_;

	public ItemData itemData_;

	public TerritoryData territoryData_;

	public LordData lordData_;

	public SkillData skillData_;

	public int buildFrame_;

	public int workerFrame_;

	public int[] list1_;

	public int[] list2_;

	public int[] list3_;

	public int[] list4_;

	public int[] list5_;

	public int[][] qlist1_;

	public int[][] qlist2_;

	public int[][] qlist3_;

	public int[][][] clist1_;

	public int[] tabs_;

	public int tab_;

	public Vector ary1_;

	public Vector ary2_;

	public Vector ary3_;

	public Vector backup_;

	public Vector[] qary1_;

	public bool[] selectList_;

	public DelayEvent delayEvent_;

	private const int SHOW_SALELIST_H = 6;

	private const int SHOW_EQUIP_H = 6;

	private const int SHOW_CHARALIST_H = 7;

	private const int SHOW_DISPATCH_H = 6;

	private const int SHOW_SHOP_H = 6;

	private const int SHOW_RESEARCH_H = 6;

	private const int SHOW_FORMATION_H = 7;

	private const int SHOW_FACILITY_H = 7;

	private const int SHOW_UPKEEP_H = 7;

	private const int SHOW_EFFECT_H = 7;

	public const int EVENT_HAPPY = 0;

	public const int EVENT_UNHAPPY = 1;

	public const int EVENT_SPECIAL = 2;

	public const int EVENT_JUDGE = 3;

	public const int EVENT_CUSTOMER = 4;

	public const int EVENT_END = 5;

	private int[] eventIds_;

	private int[] eventAnim_;

	private string[] eventTexts_;

	private int jingle_;

	private const int RESHAPPY_SEB_BG = 0;

	private const int RESHAPPY_SEB_CHARA = 1;

	private const int RESHAPPY_SEB_MINI = 2;

	private const int RESSPECIAL_SEB_BG = 0;

	private const int RESSPECIAL_SEB_HAPPY_MALE = 1;

	private const int RESSPECIAL_SEB_HAPPY_FEMALE = 2;

	private const int RESSPECIAL_SEB_SCROLL = 3;

	private ResourceManager[] resEvents_;

	public const int GETITEM_ITEM = 0;

	private int saveState_;

	private const int NEWS_LINES = 6;

	private const int POINT_MONEY = 0;

	private const int POINT_SOLDIER = 1;

	private const int POINT_LORD = 2;

	private const int POINT_VILLAGE_LEVEL = 3;

	private const int POINT_IMPERIAL_LEVEL = 4;

	private const int POINT_TOTAL1 = 5;

	private const int POINT_VILLAGE = 6;

	private const int POINT_LAB = 7;

	private const int POINT_CUSTOMER = 8;

	private const int POINT_COUNTRY_UNION = 9;

	private const int POINT_TOTAL2 = 10;

	private const int POINT_END = 11;

	private string[] edItems_;

	private long[] edPoints_;

	private long[] edEffectPoints_;

	private static readonly int[] POINT_ADD;

	private static readonly int[] POINT_MUL;

	private static readonly string[] POINT_STR;

	private static readonly int[] POINT_PAGE;

	private static readonly int[] POINT_LINES;

	private const int BCATEGORY_ENVIRONMENT = 0;

	private const int BCATEGORY_WORKSHOP = 1;

	private const int BCATEGORY_SIGHTSEEING = 2;

	private const int BCATEGORY_END = 3;

	private int buildCategory_;

	private int[][][] buildList_;

	public int dialogId_;

	public int arg1_;

	public int arg2_;

	public int arg3_;

	public int wait_;

	public int waitArg_;

	private bool inputMode_;

	private int inputFig_;

	private const int CHARAPAGE_MAIN = 0;

	private const int CHARAPAGE_EMPLOY = 1;

	private const int CHARAPAGE_TRAINING = 2;

	private const int CHARALISTPAGE_MAIN = 0;

	private const int CHARALISTPAGE_STATUS = 1;

	private const int CHARALISTPAGE_EQUIP = 2;

	private const int CHARALISTPAGE_SKILL = 3;

	private const int CHARALISTPAGE_MISSION = 4;

	private const int CHARALISTPAGE_BATTLE = 5;

	private const int CHARALISTPAGE_BATTLE2 = 6;

	private const int CHARALISTPAGE_TRAINING = 7;

	private const int CHARALISTPAGE_EQUIPCHANGE = 8;

	public const int BUILDINFOPAGE_DEFAULT = 0;

	public const int BUILDINFOPAGE_EFFECT = 1;

	private bool link_;

	internal static readonly int CONFIG_QUALITY;

	internal static readonly int CONFIG_FRAMESKIP;

	internal static readonly int CONFIG_SPEED;

	internal static readonly int CONFIG_BGM;

	internal static readonly int CONFIG_SE;

	internal static readonly int CONFIG_ORIENTATION;

	internal static readonly string[] CONFIG_NAMES;

	internal static readonly string[][] CONFIG_VALUE_NAMES;

	internal static readonly int[] CONFIG_VALUES;

	internal static readonly bool[] CONFIG_VALUE_REVERSE;

	internal static readonly int[] CONFIG_VALUE_MAX;

	public long touchInvalidTime_;

	public static int bkSize;

	private static readonly int[] MENU_WIDTH;

	private SubForm submenuParent_;

	private int submenuIndex_;

	private int menuHeight_;

	private const int MENUHEIGHT_L = 26;

	private const int MENUHEIGHT_M = 24;

	private static object[] getNotes_result;

	public override string ToString()
	{
		return null;
	}

	public SubForm()
		: base(0)
	{
	}

	public SubForm(int type)
		: base(0)
	{
	}

	public SubForm(int type, int x, int y)
		: base(0)
	{
	}

	public void InitDialog(string text, string buttons)
	{
	}

	public static SubForm MakeDialog(string text, string buttons)
	{
		return null;
	}

	public static SubForm MakeDialog(int type, string text, string buttons)
	{
		return null;
	}

	public static SubForm MakeDialog(string text)
	{
		return null;
	}

	public static SubForm MakeDialog(string text, string buttons, int defaultSelect)
	{
		return null;
	}

	public static SubForm MakeNoMymenu(string text)
	{
		return null;
	}

	public static SubForm MakeWait(int wait)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int msgId, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(string text, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int characterIndex, string text, string arg)
	{
		return null;
	}

	public static SubForm MakeTalkForm(int charaIndex, int talkType, string[] textList, string arg)
	{
		return null;
	}

	public static SubForm MakeEvent(string var_event, string arg)
	{
		return null;
	}

	public static SubForm MakeNews(int id, string arg)
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public static void PushFontSize(Graphics g, int size, int Lan)
	{
	}

	public static void BackFontSize(Graphics g)
	{
	}

	private void _draw(Graphics g)
	{
	}

	private void _draw2(Graphics g)
	{
	}

	private void _draw3(Graphics g)
	{
	}

	private void _draw4(Graphics g)
	{
	}

	private void DrawCharaList(Graphics g, int[] wnd, int pageId, int[] list, int showMax)
	{
	}

	private void DrawCharaList(Graphics g, int[] wnd, int pageId, int[] list, int showMax, bool[] check)
	{
	}

	public override bool Finish()
	{
		return false;
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool ProcessBackKey()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private bool _update2()
	{
		return false;
	}

	private void ScrollControl(int num, int showMax)
	{
	}

	private int ScrollControl(int num, int showMax, int value)
	{
		return 0;
	}

	public void ScrollUpdate(int num, int showMax)
	{
	}

	public void ScrollUpdate(int num, int showMax, int value)
	{
	}

	private void ScrollControlTable(int num, int showMax)
	{
	}

	public void ScrollUpdateTable(int num, int showMax)
	{
	}

	private void DrawScroll(Graphics g, int[] wnd, int num, int showMax, int expand, int selectValueType)
	{
	}

	private void DrawScroll(Graphics g, int[] wnd, int num, int showMax, int expand, int value, int selectValueType)
	{
	}

	private void AddMenu(int menuId, int state)
	{
	}

	private void DrawMenu(Graphics g, int type)
	{
	}

	private void DrawMenu(Graphics g, int type, bool cursor)
	{
	}

	private int[] FrameMenu()
	{
		return null;
	}

	private int[] FrameMenu(int backResult)
	{
		return null;
	}

	private void SetEvent(int index)
	{
	}

	public void DrawInputValue(Graphics g, int right, int top, int value, bool inputMode, bool active, int fig)
	{
	}

	public bool IsMenu()
	{
		return false;
	}

	public bool IsMenuWatchDisp()
	{
		return false;
	}

	public new static int GetBoxHeaderY(int boxTop)
	{
		return 0;
	}

	public new static int GetBoxFooterY(int boxBottom)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(TextFormat lf, Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(TextFormat lf, Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int color)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public override bool CheckMainWindow()
	{
		return false;
	}

	public void SetSoftlabel()
	{
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, bool cursor)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, int color)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor)
	{
		return null;
	}

	internal void SetColor(Graphics g, bool b, int r1, int g1, int b1, int r2, int g2, int b2)
	{
	}

	internal static TextLayout CreateTextLayout(int width, int height, int speed, int color, int lineSpace)
	{
		return null;
	}

	internal static TextLayout CreateTextLayout(int width, int height, int speed, int color, int lineSpace, string text)
	{
		return null;
	}

	internal static TextLayout CreateTextLayout(int width, int height, int speed, int color, int lineSpace, string text, bool autoScale)
	{
		return null;
	}

	internal void SortCharaList(Vector indexList, int status, bool ascendingOrder)
	{
	}

	private void WarReady(LordData lord, int[] member)
	{
	}

	public void MakeZStageObject(StageData stage, int dx, int dy, int dw, int dh, int offset, int timezone)
	{
	}

	private void DrawEquipItemSpeck(Graphics g, int[] wnd, int y, ItemData item)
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

	public SubForm MakeSubMenu(int type, int x, int y, int menuIndex)
	{
		return null;
	}

	public void UpdateMenuLayout()
	{
	}

	public object[] GetNotes()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
