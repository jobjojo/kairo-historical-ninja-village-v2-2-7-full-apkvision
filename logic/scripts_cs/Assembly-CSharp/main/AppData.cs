using battle;
using data;
using form;
using game;
using java.io;
using java.util;
using kairo.unity.form;
using kairo.unity.graphics;
using kairo.unity.ui;
using kairo.unity.util;

namespace main;

public class AppData
{
	private static AppData apdat_;

	private static Canvas canvas_;

	public const int APPLI_VERSION = 227;

	public static readonly int[] APPLI_VERSION_RESOURCE;

	public const int REGIST_WAIT = 1;

	public BootForm frmBoot_;

	public TitleForm frmTitle_;

	public GameForm frmGame_;

	public ActionForm frmAction_;

	public const int FORMID_BOOT = 0;

	public const int FORMID_TITLE = 1;

	public const int FORMID_GAME = 2;

	public const int FORMID_ACTION = 3;

	public const int FORMID_RANK = 4;

	public const int FORMID_SUB = 5;

	public const int FORMID_DEBUG = 6;

	public const int FORMID_PRINT = 7;

	public const int RES_XLS = 0;

	public const int RES_COM = 1;

	public const int RES_TITLE = 2;

	public const int RES_EVENT = 3;

	public const int RES_SOUND = 4;

	public const int RES_RESIDENT = 5;

	public const int RES_GAME = 6;

	public const int RES_SEASON_CHIP = 7;

	public const int RES_CHIP = 8;

	public const int RES_MAP = 9;

	public const int RES_HEAD = 10;

	public const int RES_BODY = 11;

	public const int RES_BATTLE = 12;

	public const int RES_GADGET = 13;

	public const int RES_EQUIP_ACTION = 14;

	public const int RES_EQUIP_NORMAL = 15;

	public const int RES_STGOBJ = 16;

	public const int RES_WORLD = 17;

	public const int RES_FLAG = 18;

	public const int RES_END = 19;

	public int[] addrSC_;

	public static string[] strDatFileName_;

	public static int[] dateFileHead_;

	public const int RS_SYSTEM = 0;

	public const int RS_RESOURCE = 1;

	public const int RSSYS_SYSSAVE = 0;

	public const int RSSYS_SAVE1 = 1;

	public const int RSSYS_SAVE2 = 2;

	public const int RSSYS_AUTO1 = 3;

	public const int RSSYS_AUTO2 = 4;

	public const int RSRES_XLS = 0;

	public const int RSRES_COM = 1;

	public const int RSRES_TITLE = 2;

	public const int RSRES_EVENT = 3;

	public const int RSRES_SOUND = 4;

	public const int RSRES_RESIDENT = 5;

	public const int RSRES_SEASON_CHIP = 6;

	public const int RSRES_CHIP = 7;

	public const int RSRES_MAP = 8;

	public const int RSRES_HEAD = 9;

	public const int RSRES_GAME = 10;

	public const int RSRES_BODY = 11;

	public const int RSRES_BATTLE = 12;

	public const int RSRES_GADGET = 13;

	public const int RSRES_EQUIP_ACTION = 14;

	public const int RSRES_EQUIP_NORMAL = 15;

	public const int RSRES_STGOBJ = 16;

	public const int RSRES_WORLD = 17;

	public const int RSRES_FLAG = 18;

	public static readonly string[][] RSFILENAMESS;

	public const int RESCOM_SEB_ABILITY_GUAGE = 0;

	public const int RESCOM_SEB_BARW = 1;

	public const int RESCOM_SEB_BEST = 2;

	public const int RESCOM_SEB_BUILD_UI = 3;

	public const int RESCOM_SEB_CURSOR = 4;

	public const int RESCOM_SEB_DORON = 5;

	public const int RESCOM_SEB_DORON2 = 6;

	public const int RESCOM_SEB_FIELD_BG = 7;

	public const int RESCOM_SEB_FIELD_ICON = 8;

	public const int RESCOM_SEB_FINGER_D = 9;

	public const int RESCOM_SEB_FINGER_L = 10;

	public const int RESCOM_SEB_FINGER_R = 11;

	public const int RESCOM_SEB_FOCUS = 12;

	public const int RESCOM_SEB_FUKIDASHI_BASE = 13;

	public const int RESCOM_SEB_FUKIDASHI = 14;

	public const int RESCOM_SEB_FUKITAIL = 15;

	public const int RESCOM_SEB_FULL = 16;

	public const int RESCOM_SEB_GET = 17;

	public const int RESCOM_SEB_GRADE = 18;

	public const int RESCOM_SEB_HP_MP = 19;

	public const int RESCOM_SEB_ICON = 20;

	public const int RESCOM_SEB_JOIN = 21;

	public const int RESCOM_SEB_KAMON = 22;

	public const int RESCOM_SEB_LEVEL = 23;

	public const int RESCOM_SEB_LEVELUP = 24;

	public const int RESCOM_SEB_MAX = 25;

	public const int RESCOM_SEB_MENU = 26;

	public const int RESCOM_SEB_MINI_ARW = 27;

	public const int RESCOM_SEB_NEW = 28;

	public const int RESCOM_SEB_NEWS = 29;

	public const int RESCOM_SEB_NOTICE = 30;

	public const int RESCOM_SEB_NUM1 = 31;

	public const int RESCOM_SEB_NUM2 = 32;

	public const int RESCOM_SEB_NUM3 = 33;

	public const int RESCOM_SEB_NUM4 = 34;

	public const int RESCOM_SEB_NUM5 = 35;

	public const int RESCOM_SEB_NUM5_OPT = 36;

	public const int RESCOM_SEB_NUM6 = 37;

	public const int RESCOM_SEB_NUM7 = 38;

	public const int RESCOM_SEB_NUM8 = 39;

	public const int RESCOM_SEB_NUM9 = 40;

	public const int RESCOM_SEB_NUM11 = 41;

	public const int RESCOM_SEB_NUM12 = 42;

	public const int RESCOM_SEB_NUM13 = 43;

	public const int RESCOM_SEB_NUM15 = 44;

	public const int RESCOM_SEB_NUM19 = 45;

	public const int RESCOM_SEB_NUM20 = 46;

	public const int RESCOM_SEB_NUM22 = 47;

	public const int RESCOM_SEB_PUSH = 48;

	public const int RESCOM_SEB_RANKING_GAUGE = 49;

	public const int RESCOM_SEB_RANK_ARW = 50;

	public const int RESCOM_SEB_SCROLL_ARROW = 51;

	public const int RESCOM_SEB_SCROLL_UI = 52;

	public const int RESCOM_SEB_SIDE_FUKIDASHI = 53;

	public const int RESCOM_SEB_SOLDIER_BAR = 54;

	public const int RESCOM_SEB_STAR = 55;

	public const int RESCOM_SEB_SURPRISE = 56;

	public const int RESCOM_SEB_TITLEBAR = 57;

	public const int RESCOM_SEB_UP_DOWN = 58;

	public const int RESCOM_SEB_WNDCORNER = 59;

	public const int RESCOM_SEB_SMOKE = 60;

	public const int RESCOM_SEB_LIFE_GAUGE = 61;

	public const int RESCOM_SEB_NUM14 = 62;

	public const int RESCOM_SEB_WATCH = 63;

	public const int RESCOM_SEB_WOODBAR = 64;

	public const int RESCOM_SEB_NUM10 = 65;

	public const int RESCOM_SEB_EXP_GAUGE = 66;

	public const int RESCOM_SEB_NEXT = 67;

	public const int RESCOM_SEB_NUM16 = 68;

	public const int RESCOM_SEB_FIREWORKS = 69;

	public const int RESCOM_SEB_POINT = 70;

	public const int RESCOM_SEB_ICON_EMPTY = 71;

	public const int RESCOM_SEB_NUM23 = 72;

	public const int RESCOM_SEB_NUM24 = 73;

	public const int RESCOM_SEB_NUM25 = 74;

	public const int RESCOM_SEB_NUM26 = 75;

	public const int RESCOM_SEB_TECHNOLOGY_EMPTY = 76;

	public const int RESCOM_SEB_NUM5_MONEY = 77;

	public const int RESCOM_SEB_SAVELOAD = 78;

	public ResourceManager resCom_;

	public const int CURSOR_NORMAL = 0;

	public const int CURSOR_NO = 1;

	public const int ICON_BUILD = 0;

	public const int ICON_INFO = 1;

	public const int ICON_STAFF = 2;

	public const int ICON_LAB = 3;

	public const int ICON_SHOP = 4;

	public const int ICON_SYSTEM = 5;

	public const int ICON_GENERAL = 6;

	public const int ICON_MONEY = 300;

	public const int RESTITLE_SEB_MENU = 0;

	public const int RESTITLE_SEB_LOGO = 1;

	public ResourceManager resTitle_;

	public const int RESBODY_HEAD = 0;

	public const int RESBODY_BUSTUP = 1;

	public const int RESBODY_BUSTUP2 = 2;

	public const int RESBODY_WALK_U = 3;

	public const int RESBODY_WALK_R = 4;

	public const int RESBODY_WALK_D = 5;

	public const int RESBODY_WALK_L = 6;

	public const int RESBODY_STAND_U = 7;

	public const int RESBODY_STAND_R = 8;

	public const int RESBODY_STAND_D = 9;

	public const int RESBODY_STAND_L = 10;

	public const int RESBODY_FARM1 = 11;

	public const int RESBODY_FARM2 = 12;

	public const int RESBODY_CARRY_U = 13;

	public const int RESBODY_CARRY_R = 14;

	public const int RESBODY_CARRY_D = 15;

	public const int RESBODY_CARRY_L = 16;

	public const int RESBODY_FUROSHIKI_WALK_U = 17;

	public const int RESBODY_FUROSHIKI_WALK_R = 18;

	public const int RESBODY_FUROSHIKI_WALK_D = 19;

	public const int RESBODY_FUROSHIKI_WALK_L = 20;

	public const int RESBODY_LOGGING = 21;

	public const int RESBODY_B_HAND_R = 22;

	public const int RESBODY_B_HAND_L = 23;

	public const int RESBODY_B_HAND_EFF_R = 24;

	public const int RESBODY_B_HAND_EFF_L = 25;

	public const int RESBODY_B_SWORD_R = 26;

	public const int RESBODY_B_SWORD_L = 27;

	public const int RESBODY_B_SWORD_EFF_R = 28;

	public const int RESBODY_B_SWORD_EFF_L = 29;

	public const int RESBODY_B_SPEAR_R = 30;

	public const int RESBODY_B_SPEAR_L = 31;

	public const int RESBODY_B_SPEAR_EFF_R = 32;

	public const int RESBODY_B_SPEAR_EFF_L = 33;

	public const int RESBODY_B_BOW_R = 34;

	public const int RESBODY_B_BOW_L = 35;

	public const int RESBODY_B_BOW_EFF_R = 36;

	public const int RESBODY_B_BOW_EFF_L = 37;

	public const int RESBODY_B_GUN_R = 38;

	public const int RESBODY_B_GUN_L = 39;

	public const int RESBODY_B_GUN_EFF_R = 40;

	public const int RESBODY_B_GUN_EFF_L = 41;

	public const int RESBODY_B_ANIMAL_R = 42;

	public const int RESBODY_B_ANIMAL_L = 43;

	public const int RESBODY_B_DOG_R = 44;

	public const int RESBODY_B_DOG_L = 45;

	public const int RESBODY_B_FROG_R = 46;

	public const int RESBODY_B_FROG_L = 47;

	public const int RESBODY_B_HORSE_R = 48;

	public const int RESBODY_B_HORSE_L = 49;

	public const int RESBODY_B_BIRD_R = 50;

	public const int RESBODY_B_BIRD_L = 51;

	public ResourceManager resBody_;

	public const int BODYSET_WALK = 0;

	public const int BODYSET_STAND = 1;

	public const int BODYSET_CARRY = 2;

	public const int BODYSET_FUROSHIKI_WALK = 3;

	public const int BODYSET_B_HAND = 4;

	public const int BODYSET_B_HAND_EFF = 5;

	public const int BODYSET_B_SWORD = 6;

	public const int BODYSET_B_SWORD_EFF = 7;

	public const int BODYSET_B_SPEAR = 8;

	public const int BODYSET_B_SPEAR_EFF = 9;

	public const int BODYSET_B_BOW = 10;

	public const int BODYSET_B_BOW_EFF = 11;

	public const int BODYSET_B_GUN = 12;

	public const int BODYSET_B_GUN_EFF = 13;

	public const int BODYSET_B_ANIMAL = 14;

	public const int BODYSET_B_DOG = 15;

	public const int BODYSET_B_FROG = 16;

	public const int BODYSET_B_HORSE = 17;

	public const int BODYSET_B_BIRD = 18;

	public static readonly int[][] BODY_SETS;

	public const int BODYPARAM_FIX = 0;

	public const int BODYPARAM_SPEED = 1;

	public const int BODYPARAM_SET = 2;

	public const int BODYPARAM_HEIGHT = 3;

	public const int BODYPARAM_LOOP = 4;

	public const int BODYPARAM_ACTION = 5;

	public static readonly int[][] BODY_PARAMS;

	public int[] bodyHeadHeight_;

	public Image[][] imgBody_;

	public ResourceManager resHead_;

	public Image[][] imgHead_;

	public const int FACE_NORMAL = 0;

	public const int FACE_SURPRISE = 1;

	public const int RESRESIDENT_SEB_TALK = 0;

	public const int RESRESIDENT_SEB_BUSTUP = 1;

	public const int RESRESIDENT_SEB_TALK_R = 2;

	public ResourceManager resResident_;

	public const int RESGAME_SEB_BTMBAR = 0;

	public const int RESGAME_SEB_CALENDER = 1;

	public const int RESGAME_SEB_CHANGE = 2;

	public const int RESGAME_SEB_CLIFF = 3;

	public const int RESGAME_SEB_CLOUD = 4;

	public const int RESGAME_SEB_COLLECT_HATCHET = 5;

	public const int RESGAME_SEB_COLLECT_PICKAXE = 6;

	public const int RESGAME_SEB_DESTRUCT_RUN = 7;

	public const int RESGAME_SEB_EXP = 8;

	public const int RESGAME_SEB_FOREIGN = 9;

	public const int RESGAME_SEB_FRM_BUILD = 10;

	public const int RESGAME_SEB_FRM_DESTRUCT = 11;

	public const int RESGAME_SEB_FRM_RANGE = 12;

	public const int RESGAME_SEB_FRM_SELECT = 13;

	public const int RESGAME_SEB_GROUND = 14;

	public const int RESGAME_SEB_MATERIAL_FOOD = 15;

	public const int RESGAME_SEB_MATERIAL_GOLD = 16;

	public const int RESGAME_SEB_MATERIAL_LOG = 17;

	public const int RESGAME_SEB_MATERIAL_ORE = 18;

	public const int RESGAME_SEB_MENUPRGBAR = 19;

	public const int RESGAME_SEB_MINE_EFFECT = 20;

	public const int RESGAME_SEB_MINE_EFFECT_R = 21;

	public const int RESGAME_SEB_NULL_CHIP = 22;

	public const int RESGAME_SEB_RIVER_SURFACE = 23;

	public const int RESGAME_SEB_ROOM = 24;

	public const int RESGAME_SEB_SEASON = 25;

	public const int RESGAME_SEB_SEA_CHIP = 26;

	public const int RESGAME_SEB_SELECT = 27;

	public const int RESGAME_SEB_SHADOW = 28;

	public const int RESGAME_SEB_STEAM = 29;

	public const int RESGAME_SEB_TOP_BAR = 30;

	public const int RESGAME_SEB_WAVE = 31;

	public const int RESGAME_SEB_DEVELOP_GAUGE = 32;

	public const int RESGAME_SEB_WATERFALL = 33;

	public const int RESGAME_SEB_WARTIME_BAR = 34;

	public const int RESGAME_SEB_CAPTURE_FLAG = 35;

	public const int RESGAME_SEB_KIRAKIRA = 36;

	public const int RESGAME_SEB_DIVE = 37;

	public const int RESGAME_SEB_TAIKOMAN = 38;

	public const int RESGAME_SEB_QUESTION = 39;

	public const int RESGAME_SEB_FIREWORKS_SMOKE = 40;

	public const int RESGAME_SEB_FIREWORKS_BALL = 41;

	public const int RESGAME_SEB_FIREWOKS_MAN = 42;

	public const int RESGAME_SEB_FIREWORKS = 43;

	public const int RESGAME_SEB_FIREWORKS_RISING = 44;

	public const int RESGAME_SEB_FIELD_BLACK = 45;

	public const int RESGAME_SEB_FIELD_MESH = 46;

	public const int RESGAME_SEB_WATCH = 47;

	public const int RESGAME_SEB_RANGE = 48;

	public const int RESGAME_SEB_MOVERANGE = 49;

	public const int RESGAME_SEB_PRIEST = 50;

	public const int RESGAME_SEB_HOUSESMOKE = 51;

	public const int RESGAME_SEB_TOUCH_SCR_BAR = 52;

	public const int RESGAME_SEB_TOUCH_SCR_ARW = 53;

	public const int RESGAME_SEB_TOUCH_ARROW = 54;

	public const int RESGAME_SEB_BUILD_ROAD = 55;

	public const int RESGAME_SEB_WARTIME_BAR_BG = 56;

	public const int RESGAME_SEB_CAPTURE_FLAG_EX = 57;

	public ResourceManager resGame_;

	public const int RESBATTLE_SEB_INFO = 0;

	public const int RESBATTLE_SEB_MARK = 1;

	public const int RESBATTLE_SEB_EFF_DAMAGE = 2;

	public const int RESBATTLE_SEB_MOON = 3;

	public const int RESBATTLE_SEB_EXPLOSION = 4;

	public const int RESBATTLE_SEB_DUST = 5;

	public const int RESBATTLE_SEB_TORCH_R = 6;

	public const int RESBATTLE_SEB_TORCH_L = 7;

	public const int RESBATTLE_SEB_FIRE_R = 8;

	public const int RESBATTLE_SEB_FIRE_L = 9;

	public const int RESBATTLE_SEB_WAR_RESULT = 10;

	public const int RESBATTLE_SEB_FORMATION = 11;

	public const int RESBATTLE_SEB_ICON = 12;

	public const int RESBATTLE_SEB_FORMATION_SELECT = 13;

	public const int RESBATTLE_SEB_WAR_CHARA_LOSE = 14;

	public const int RESBATTLE_SEB_WAR_CHARA = 15;

	public const int RESBATTLE_SEB_VS = 16;

	public const int RESBATTLE_SEB_WAR_WINDOW = 17;

	public const int RESBATTLE_SEB_VS_GAUGE = 18;

	public const int RESBATTLE_SEB_ROPE = 19;

	public const int RESBATTLE_SEB_BACK = 20;

	public const int RESBATTLE_SEB_BACK2 = 21;

	public const int RESBATTLE_SEB_CARGO = 22;

	public const int RESBATTLE_SEB_SWEAT = 23;

	public const int RESBATTLE_SEB_HEAL = 24;

	public const int RESBATTLE_SEB_TIME = 25;

	public const int RESBATTLE_SEB_AURA = 26;

	public const int RESBATTLE_SEB_BATSU = 27;

	public const int RESBATTLE_SEB_HONME = 28;

	public const int RESBATTLE_SEB_DAMAGEBALLOON = 29;

	public const int RESBATTLE_SEB_GUARD_EFFECT00 = 30;

	public const int RESBATTLE_SEB_SKILL_EFFECT00 = 31;

	public const int RESBATTLE_SEB_SKILL_NAME = 32;

	public const int RESBATTLE_SEB_SKILL_EFFECT01 = 33;

	public const int RESBATTLE_SEB_WAR_LIFEGAUGE = 34;

	public ResourceManager resBattle_;

	public const int RESSTGOBJ_SEB_IMG = 0;

	public ResourceManager resStgObj_;

	public const int RESGADGET_SEB_GADGET = 0;

	public ResourceManager resGadget_;

	public const int RESWORLD_SEB_BATTLE_ICON = 0;

	public const int RESWORLD_SEB_MINISOLDIER = 1;

	public const int RESWORLD_SEB_STR_KOUSENCHU = 2;

	public const int RESWORLD_SEB_WORLDMAP_CLOUD = 3;

	public const int RESWORLD_SEB_WORLDMAP_CURSOR = 4;

	public const int RESWORLD_SEB_WORLDMAP_ICON = 5;

	public const int RESWORLD_SEB_WORLDMAP_WINDOW = 6;

	public const int RESWORLD_SEB_WORLDMAP_CHIP = 7;

	public const int RESWORLD_SEB_CASKET = 8;

	public const int RESWORLD_SEB_MSGBOX = 9;

	public const int RESWORLD_SEB_MINIFIGHTER = 10;

	public ResourceManager resWorld_;

	public const int WORLDCHIP_CASTLE = 0;

	public const int WORLDCHIP_TAMPLE = 1;

	public const int WORLDCHIP_KAIRO = 2;

	public const int WORLDCHIP_FRIEND = 3;

	public const int WORLDCHIP_ENEMY = 4;

	public const int WORLDCHIP_GRASS = 5;

	public const int WORLDCHIP_MOUNT = 6;

	public const int WORLDCHIP_FUJI = 7;

	public const int WORLDCHIP_SEA1 = 8;

	public const int WORLDCHIP_SEA2 = 9;

	public const int WORLDCHIP_SEA3 = 10;

	public const int WORLDCHIP_SEA4 = 11;

	public const int WORLDCHIP_ROAD1 = 12;

	public const int WORLDCHIP_ROAD2 = 13;

	public const int WORLDCHIP_ROAD3 = 14;

	public const int WORLDCHIP_ROAD4 = 15;

	public const int WORLDCHIP_ROAD5 = 16;

	public const int WORLDCHIP_ROAD6 = 17;

	public const int WORLDCHIP_ROAD7 = 18;

	public const int WORLDCHIP_ROAD8 = 19;

	public const int WORLDCHIP_ROAD9 = 20;

	public const int WORLDCHIP_ROAD10 = 21;

	public const int WORLDCHIP_ROAD11 = 22;

	public const int WORLDCHIP_BASE = 23;

	public const int WORLDCHIP_TOWN = 24;

	public const int WORLDCHIP_FOREST = 25;

	public const int WORLDCHIP_IMPERIAL1 = 26;

	public const int WORLDCHIP_IMPERIAL2 = 27;

	public const int WORLDCHIP_CASTLE2 = 28;

	public const int WORLDCHIP_AZITO = 29;

	public const int WORLDCHIPFLAG_BASE = 1;

	public const int WORLDCHIPFLAG_SEA = 2;

	public const int WORLDCHIPFLAG_ROAD = 4;

	public static readonly int[][] WORLDCHIPINFO;

	public int[][] worldMapSource_;

	public int[][][] worldMap_;

	public int[][] worldMapLord_;

	public bool[][] worldMapMove_;

	public int[] worldMapView_;

	public int[][] worldMapRoad_;

	public const int WORLDMAP_STEP_X = 10;

	public const int WORLDMAP_STEP_Y = 5;

	public const int WORLDVIEW_INFO = 94;

	public static int WORLDVIEW_X;

	public static int WORLDVIEW_Y;

	public static int WORLDVIEW_W;

	public static int WORLDVIEW_H;

	public int[][][] worldMapMarchRoute_;

	public const int RESFLAG_SEB_FLAG = 0;

	public const int RESFLAG_SEB_FLAG2 = 1;

	public ResourceManager resFlag_;

	public const int RESEQUIP_ARMS = 0;

	public const int RESEQUIP_HELM = 1;

	public const int RESEQUIP_ARMOR = 2;

	public const int RESEQUIP_LEG = 3;

	public const int RESEQUIP_END = 4;

	public ResourceManager[] resEquipAction_;

	public ResourceManager[] resEquipNormal_;

	public ResourceManager resFlight_;

	public const int RESSOUND_SND_TITLE = 0;

	public const int RESSOUND_SND_MAIN1 = 1;

	public const int RESSOUND_SND_MAIN2 = 2;

	public const int RESSOUND_SND_HAPPY = 3;

	public const int RESSOUND_SND_SAD = 4;

	public const int RESSOUND_SND_SETUP = 5;

	public const int RESSOUND_SND_DESTRUCT = 6;

	public const int RESSOUND_SND_SE01 = 7;

	public const int RESSOUND_SND_BATTLE2 = 8;

	public const int RESSOUND_SND_BATTLE3 = 9;

	public const int RESSOUND_SND_DAMAGE = 10;

	public const int RESSOUND_SND_DEATH = 11;

	public const int RESSOUND_SND_HORAGAI = 12;

	public const int RESSOUND_SND_ARROW = 13;

	public const int RESSOUND_SND_HINAWA = 14;

	public const int RESSOUND_SND_WIN = 15;

	public const int RESSOUND_SND_LOSE = 16;

	public const int RESSOUND_SND_SMOKE = 17;

	public const int RESSOUND_SND_KIN = 18;

	public const int RESSOUND_SND_END = 19;

	public ResourceManager resSound_;

	public static readonly int[] BGM;

	public int[] playSeTable_;

	public long[] playSeTime_;

	public int playSeCount_;

	public const int SOFT_NONE = 0;

	public const int SOFT_SYURYOU = 1;

	public const int SOFT_MODORU = 2;

	public const int SOFT_SAVE = 3;

	public const int SOFT_MENU = 4;

	public const int SOFT_SITE = 5;

	public const int SOFT_HOSOKU = 6;

	public const int SOFT_SYOUSAI = 7;

	public const int SOFT_HAZUSU = 8;

	public const int SOFT_KAIMEI = 9;

	public const int SOFT_ROTATE = 10;

	public const int SOFT_KIRIKAE = 11;

	public const int SOFT_SKIP = 12;

	public const int SOFT_MAP = 13;

	public const int SOFT_STATUS = 14;

	public const int SOFT_HELP = 15;

	public const int SOFT_SORT = 16;

	public const int SOFT_FORCE = 17;

	public const int SOFT_CANCEL = 18;

	public static readonly string[] softLabels_;

	public const int SYSSAVEP_END = 0;

	public static readonly Property[] defSysSaveP_;

	public const int SYSSAVEI_VER = 0;

	public const int SYSSAVEI_FLAG = 1;

	public const int SYSSAVEI_DLCNT = 2;

	public const int SYSSAVEI_BGM_LEVEL = 3;

	public const int SYSSAVEI_SE_LEVEL = 4;

	public const int SYSSAVEI_REGIST_WAIT = 5;

	public const int SYSSAVEI_SAVE1_DATE = 6;

	public const int SYSSAVEI_SAVE2_DATE = 7;

	public const int SYSSAVEI_AUTO1_DATE = 8;

	public const int SYSSAVEI_AUTO2_DATE = 9;

	public const int SYSSAVEI_CURRENT_SAVE = 10;

	public const int SYSSAVEI_OPEN_HIGHSPEED = 11;

	public const int SYSSAVEI_SCREEN_ORIENTATION = 12;

	public const int SYSSAVEI_CURRENCY = 13;

	public const int SYSSAVEI_PADMODE = 14;

	public const int SYSSAVEI_END = 15;

	public static readonly int[] defSysSaveI_;

	public const int SYSSAVEL_HIGHSCORE = 0;

	public const int SYSSAVEL_NET_HIGHSCORE = 1;

	public const int SYSSAVEL_MONEY_HIGHSCORE = 2;

	public const int SYSSAVEL_MONEY_NET_HIGHSCORE = 3;

	public const int SYSSAVEL_IMPERIAL_HIGHSCORE = 4;

	public const int SYSSAVEL_IMPERIAL_NET_HIGHSCORE = 5;

	public const int SYSSAVEL_END = 6;

	public static readonly long[] defSysSaveL_;

	public const int SYSSAVE_FLAG_RES_DOWNLOADED = 1;

	public const int SYSSAVES_HIGHSCORE_NAME = 0;

	public const int SYSSAVES_MONEY_HIGHSCORE_NAME = 1;

	public const int SYSSAVES_IMPERIAL_HIGHSCORE_NAME = 2;

	public const int SYSSAVES_SAVE1_NAME = 3;

	public const int SYSSAVES_SAVE2_NAME = 4;

	public const int SYSSAVES_SAVE1_MONEY = 5;

	public const int SYSSAVES_SAVE2_MONEY = 6;

	public const int SYSSAVES_AUTO1_NAME = 7;

	public const int SYSSAVES_AUTO2_NAME = 8;

	public const int SYSSAVES_AUTO1_MONEY = 9;

	public const int SYSSAVES_AUTO2_MONEY = 10;

	public const int SYSSAVES_ERROR = 11;

	public const int SYSSAVES_END = 12;

	public static readonly string[] defSysSaveS_;

	public const int SYSSAVEB_CHARAS = 0;

	public const int SYSSAVEB_TAKE = 1;

	public const int SYSSAVEB_END = 2;

	public static readonly byte[][] defSysSaveB_;

	public Property sysSave_;

	public const int DATA_CHIP = 0;

	public const int DATA_EVENT = 1;

	public const int DATA_TERRITORY = 2;

	public const int DATA_MOTIONSET = 3;

	public const int DATA_STGOBJ = 4;

	public const int SAVEP_EVENT_NUM = 0;

	public const int SAVEP_END = 1;

	public static readonly Property[] defSaveP_;

	public const int SAVEI_INIT = 0;

	public const int SAVEI_SAVEDATA_VERSION = 1;

	public const int SAVEI_QUALITY = 2;

	public const int SAVEI_GAME_SPEED = 3;

	public const int SAVEI_FRAME_SKIP = 4;

	public const int SAVEI_YEAR = 5;

	public const int SAVEI_MONTH = 6;

	public const int SAVEI_WEEK = 7;

	public const int SAVEI_TIME = 8;

	public const int SAVEI_CURSOR_X = 9;

	public const int SAVEI_CURSOR_Y = 10;

	public const int SAVEI_FLAG = 11;

	public const int SAVEI_UPDATEITEM_WAIT = 12;

	public const int SAVEI_TALK_CHARA = 13;

	public const int SAVEI_ENDING = 14;

	public const int SAVEI_HUMAN_COUNT = 15;

	public const int SAVEI_PROGRESS_MONTH = 16;

	public const int SAVEI_TIMEZONE_EFFECT = 17;

	public const int SAVEI_SCRIPT_DAY_WAIT = 18;

	public const int SAVEI_SCRIPT_WEEK_WAIT = 19;

	public const int SAVEI_SCRIPT_MONTH_WAIT = 20;

	public const int SAVEI_SCRIPT_3MONTH_WAIT = 21;

	public const int SAVEI_BUILD_HINT = 22;

	public const int SAVEI_WAVE = 23;

	public const int SAVEI_TORCH_FIRE_FRAME = 24;

	public const int SAVEI_RESEARCH_ITEM = 25;

	public const int SAVEI_RESEARCH_TIME = 26;

	public const int SAVEI_TIMECOUNT = 27;

	public const int SAVEI_CORPS_SWORD = 28;

	public const int SAVEI_CORPS_BOW = 29;

	public const int SAVEI_CORPS_GUN = 30;

	public const int SAVEI_CORPS_CAVALRY = 31;

	public const int SAVEI_LEAD_EMPLOY_COUNT = 32;

	public const int SAVEI_TERRITORY_TICKET = 33;

	public const int SAVEI_WARENTRANT_ADD = 34;

	public const int SAVEI_POLICY_FOODS = 35;

	public const int SAVEI_POLICY_WOODS = 36;

	public const int SAVEI_POLICY_ORE = 37;

	public const int SAVEI_POLICY_GOLD = 38;

	public const int SAVEI_EMPLOY_COUNT = 39;

	public const int SAVEI_IMPERIAL_LEVEL = 40;

	public const int SAVEI_TAKE_CHARA = 41;

	public const int SAVEI_CORPS_SWORD_NEW = 42;

	public const int SAVEI_CORPS_BOW_NEW = 43;

	public const int SAVEI_CORPS_GUN_NEW = 44;

	public const int SAVEI_CORPS_CAVALRY_NEW = 45;

	public const int SAVEI_SINAGIRE_COUNT = 46;

	public const int SAVEI_LAST_BATTLELOSE_DATE = 47;

	public const int SAVEI_BOW_TARGET = 48;

	public const int SAVEI_FINDED_CASKET_COUNT = 49;

	public const int SAVEI_FINDED_CASKET_FUKIDASHI = 50;

	public const int SAVEI_ALONE_IMPERIAL = 51;

	public const int SAVEI_ALONE_INDEPENDENT = 52;

	public const int SAVEI_IMPERIAL_CLOSE = 53;

	public const int SAVEI_SOLDIER_LOSE_UP = 54;

	public const int SAVEI_VISITOR = 55;

	public const int SAVEI_COUNTRY_UNION = 56;

	public const int SAVEI_QUALITY2 = 57;

	public const int SAVEI_END = 58;

	public static readonly int[] defSaveI_;

	public const int FLAG_SHOP = 1;

	public const int FLAG_NEWS = 2;

	public const int FLAG_GENERAL = 4;

	public const int FLAG_TRAVELLER = 8;

	public const int FLAG_MAP = 16;

	public const int FLAG_BANISH_GENERAL = 32;

	public const int FLAG_LAB = 64;

	public const int FLAG_TERRITORY_TICKET = 128;

	public const int FLAG_REPLACE = 256;

	public const int FLAG_EXPL_BUILD = 512;

	public const int FLAG_EXPL_BUILD_ROAD = 1024;

	public const int FLAG_EXPL_CUSTOMER_FOLLOW = 2048;

	public const int SAVEL_MONEY = 0;

	public const int SAVEL_SEED = 1;

	public const int SAVEL_END = 2;

	public static readonly long[] defSaveL_;

	public const int SAVES_NAME = 0;

	public const int SAVES_FAMILY_NAME = 1;

	public const int SAVES_CHARA_NAME = 2;

	public const int SAVES_DISPATCH = 3;

	public const int SAVES_BATTLEFORCE = 4;

	public const int SAVES_SPECIALFORCE = 5;

	public const int SAVES_END = 6;

	public static readonly string[] defSaveS_;

	public const int SAVEB_DELAY_EVENTS = 0;

	public const int SAVEB_HUMANS = 1;

	public const int SAVEB_CHARAS = 2;

	public const int SAVEB_WAITING = 3;

	public const int SAVEB_CHIP_MODELS = 4;

	public const int SAVEB_POPUP_BUFFER = 5;

	public const int SAVEB_ITEMS = 6;

	public const int SAVEB_TERRITORIES = 7;

	public const int SAVEB_SKILLS = 8;

	public const int SAVEB_MAP = 9;

	public const int SAVEB_RECORD = 10;

	public const int SAVEB_LORD = 11;

	public const int SAVEB_WAR = 12;

	public const int SAVEB_WORLD = 13;

	public const int SAVEB_STRTBLE = 14;

	public const int SAVEB_CHECKSCRIPT = 15;

	public const int SAVEB_FIREWORKS = 16;

	public const int SAVEB_TECHNOLOGY = 17;

	public const int SAVEB_LORD_EVENTS = 18;

	public const int SAVEB_END = 19;

	public static readonly byte[][] defSaveB_;

	public Property save_;

	public const int ONE_DAY_WEEK = 4;

	public const int DAY_SECOND = 72;

	public const int FRAME_TIME = 240;

	public const int ENDING_YEAR = 15;

	public const int TIME_MINUTE = 60;

	public const int TIME_HOUR = 3600;

	public const int TIME_WEEK = 86400;

	public const int TIME_MONTH = 345600;

	public const int TIME_YEAR = 4147200;

	public const int TIMEZONE_MORNING = 0;

	public const int TIMEZONE_EVENING = 1;

	public const int TIMEZONE_NIGHT = 2;

	public const int POPUP_ASSIST = 0;

	public const int POPUP_SHOP = 2;

	public const int POPSPEED = 8;

	public const int POPLENGTH = 44;

	public const int PMSG_LAYOUT = 0;

	public const int PMSG_INTARY = 1;

	public const int PMSG_ARG = 2;

	public const int PMSG_END = 3;

	public const int PMSGINT_START = 0;

	public const int PMSGINT_ID = 1;

	public const int PMSGINT_LENGTH = 2;

	public const int PMSGINT_KEY = 3;

	public const int PMSGINT_WAIT = 4;

	public const int PMSGINT_IS_ANIMATION = 5;

	public const int PMSGINT_CHARACTER = 6;

	public const int PMSGINT_END = 7;

	public FastVector popupMessages_;

	public FastVector popupScriptBuffer_;

	public static string[] talks_;

	public int[] newsTypes_;

	public string[] newsTitles_;

	public string[] newsTexts_;

	public ChipModel[] chipModels_;

	public Map map_;

	public FastVector allHumans_;

	public FastVector[] humans_;

	public int[] salableChipModels_;

	public const int BUILDCHANGE_COST = 20;

	public const int CHIP_EMPTY = 0;

	public const int CHIP_KOUZI = 1;

	public const int CHIP_GROUND = 2;

	public const int CHIP_WOOD = 4;

	public const int CHIP_MINE00 = 10;

	public const int CHIP_MINE01 = 11;

	public const int CHIP_FENCE = 51;

	public const int CHIP_HOUSE1 = 100;

	public const int CHIP_HOUSE2 = 101;

	public const int CHIP_HOUSE3 = 102;

	public const int CHIP_FARM00 = 103;

	public const int CHIP_FARM01 = 104;

	public const int CHIP_FIRE = 105;

	public const int CHIP_LOGGING = 111;

	public const int CHIP_MINING = 112;

	public const int CHIP_TEA_HOUSE = 108;

	public const int CHIP_BREWERY = 109;

	public const int CHIP_CHOPHOUSE = 116;

	public const int CHIP_SOUVENIR = 117;

	public const int CHIP_ANTIQUITY = 118;

	public const int CHIP_DRAPER = 119;

	public const int CHIP_BLACKSMITH = 121;

	public const int CHIP_ADORNMENT = 120;

	public const int CHIP_BOOKS = 122;

	public const int CHIP_IN00 = 115;

	public const int CHIP_FACTORY = 110;

	public const int CHIP_TRANSPORT = 113;

	public const int CHIP_BRIDGE = 31;

	public const int CHIP_TAIKO = 127;

	public const int CHIP_FIREWORKS = 128;

	public const int CHIP_GATE = 150;

	public const int CHIPTYPE_CHIP = 0;

	public const int CHIPTYPE_SEASON = 1;

	public ResourceManager[] resChip_;

	public int loadedChipResourceSeason_;

	public const int EFF_SURPLUS = 0;

	public FastVector effect_;

	public const int EFFP_TYPE = 0;

	public const int EFFP_MC_X = 1;

	public const int EFFP_MC_Y = 2;

	public const int EFFP_X = 3;

	public const int EFFP_Y = 4;

	public const int EFFP_FRAME = 5;

	public const int EFFP_ARG = 6;

	public const int EFF3D_STEAM = 0;

	public const int EFF3D_DESTRUCT_RUN = 1;

	public const int EFF3D_GOODS = 2;

	public const int EFF3D_MINE = 3;

	public const int EFF3D_WORLD_SMOKE = 4;

	public const int EFF3D_WORLD_EXPLOSION = 5;

	public const int EFF3D_TERRITORY = 6;

	public const int EFF3D_CONSTRUCT_SMOKE = 7;

	public static readonly bool[] EFF3DFLAG;

	public const int EFF3DP_ID = 0;

	public const int EFF3DP_X = 1;

	public const int EFF3DP_Y = 2;

	public const int EFF3DP_H = 3;

	public const int EFF3DP_FRAME = 4;

	public const int EFF3DP_ARG = 5;

	public FastVector objects_;

	public string[] manualTexts_;

	public Offscreen offGameScreen_;

	public Offscreen offScreenBottomBar_;

	public bool resetOffscreen_;

	public EventData[] eventData_;

	public int[] eventNum_;

	public FastVector delayEvents_;

	public EventData[] updateEventData_;

	public const int EVENT_NEWGAME = 100;

	public const int EVENT_ED_START = 101;

	public const int EVENT_ED_HIGHSCORE = 102;

	public const int EVENT_ED_LOWSCORE = 103;

	public const int EVENT_ED_FIN = 104;

	public const int EVENT_SECRET_MONEY1 = 105;

	public const int EVENT_EXPL_BUILD = 109;

	public const int EVENT_GET_TERRITORY = 110;

	public const int EVENT_SHOP_IN = 114;

	public const int EVENT_SHOP_OUT = 115;

	public const int EVENT_SHOP_BUY = 116;

	public const int EVENT_WAR_START = 119;

	public const int EVENT_BATTLEFORCE_DEPARTURE = 122;

	public const int EVENT_BATTLEFORCE_EMPTY = 123;

	public const int EVENT_WARRESULT_WIN = 126;

	public const int EVENT_WARRESULT_LOSE = 127;

	public const int EVENT_PURCHASE_HAWKER = 130;

	public const int EVENT_FIRST_HOUSE = 131;

	public const int EVENT_SPYING = 132;

	public const int EVENT_CAPTURE = 133;

	public const int EVENT_VILLAGE_BATTLE = 134;

	public const int EVENT_LEAD_TRAINING = 135;

	public const int EVENT_EXPL_TEAHOUSE = 136;

	public const int EVENT_EXPL_FACTORY = 137;

	public const int EVENT_COME_GENERAL = 139;

	public const int EVENT_EXPL_MAP = 140;

	public const int EVENT_EXPL_CORPS_SWORD = 141;

	public const int EVENT_EXPL_CORPS_BOW = 142;

	public const int EVENT_EXPL_CORPS_GUN = 143;

	public const int EVENT_EXPL_CORPS_CAVALRY = 144;

	public const int EVENT_LEAD_EMPLOY = 145;

	public const int EVENT_WARENTRANT_UP = 147;

	public const int EVENT_FIND_WOODS_PRODUCT = 148;

	public const int EVENT_FIND_ORE_PRODUCT = 149;

	public const int EVENT_SOLDOUT = 150;

	public const int EVENT_NEW_HOUSE = 151;

	public const int EVENT_LEAD_CASKET = 152;

	public const int EVENT_DAIMYO_BONUS = 153;

	public const int EVENT_RESEARCH_NOW = 154;

	public const int EVENT_EXTERMINATION_START = 155;

	public const int EVENT_SHAMBATTLE_START = 156;

	public const int EVENT_IMPERIAL_APPEAR = 157;

	public const int EVENT_IMPERIAL_WIN = 158;

	public const int EVENT_IMPERIAL_LOSE = 159;

	public const int EVENT_IMPERIAL_WIN_SPECIAL = 160;

	public const int EVENT_GET_SPECIAL_EQUIP = 161;

	public const int EVENT_EXPL_SOLDIERUP = 162;

	public const int EVENT_SINAGIRE = 163;

	public const int EVENT_NEWGOODS = 164;

	public const int EVENT_IMPERIAL_FIN = 165;

	public const int EVENT_SOLDIERUP = 166;

	public const int EVENT_FIRST_TERRTORY_TICKET1 = 167;

	public const int EVENT_FIRST_TERRTORY_TICKET2 = 168;

	public const int EVENT_ARRIVE_AND_GIFT = 169;

	public const int EVENT_FIRST_NEW_CORPS = 170;

	public const int EVENT_LOSE_SOLDIERUP = 171;

	public const int EVENT_LOSE_LEVELUP = 172;

	public const int EVENT_EXPLAIN_ATTACK_SKILL = 173;

	public const int EVENT_COUNTRY_UNION = 176;

	public const int EVENT_DEFEAT_TOKUGAWA = 177;

	public const int EVENT_DEFEAT_TOKUGAWA2 = 178;

	public const int EVENT_IMPERIAL_RE = 179;

	public const int EVENT_INDEPENDENT_RE = 180;

	public const int EVENT_FIRST_RESEARCH_FORCE = 182;

	public const int EVENT_FIRST_TECHNOLOGY = 183;

	public const int EVENT_EXPLAIN_DAMAGE = 184;

	public const int EVENT_READY_IMPERIAL = 185;

	public const int EVENT_FIRST_ANIMAL = 186;

	public const int EVENT_EXPLAIN_FORMATION = 187;

	public const int EVENT_GET_RIDE = 188;

	public const int EVENT_LONGER_EMPTY_GOODS = 189;

	public const int EVENT_SKILL_SELECT = 190;

	public const int EVENT_IMPERIAL_WIN_SPECIAL_MONEY = 191;

	public const int EVENT_DEPATURE_FINAL = 192;

	public const int EVENT_KAIRO_NINJA = 193;

	public const int EVENT_EMPLOY_TALK1 = 300;

	public const int EVENT_LAYOFF_TALK1 = 320;

	public string[] eventMsgs_;

	public Character[] characters_;

	public static int currentSaveSlot_;

	public string[] characterSource_;

	public const int CHARA_MINAKO = 0;

	public const int CHARA_GENERAL = 3;

	public const int CHARA_SHOP = 4;

	public const int CHARA_TOKUGAWA = 5;

	public ItemData[] itemData_;

	public TerritoryData[] territoryData_;

	public SkillData[] skillData_;

	public EquipImageData[] equipImageData_;

	public FlightData[] flightData_;

	public StageObjectData[] stageObjectData_;

	public StageData[] stageData_;

	public LordData[] lordData_;

	public LordData lordGeneral_;

	public LordData lordVillage_;

	public LordData lordImperial_;

	public LordData lordTokugawa_;

	public FastVector lordEvents_;

	public int lordEventWait_;

	public ImperialData[] imperialData_;

	public const int MOTION_IDLE = 0;

	public const int MOTION_WALK = 1;

	public const int MOTION_RUN = 2;

	public const int MOTION_READY = 3;

	public const int MOTION_PINCH = 4;

	public const int MOTION_JUMP_UP = 5;

	public const int MOTION_JUMP_DOWN = 6;

	public const int MOTION_DAMAGE = 7;

	public const int MOTION_DEATH = 8;

	public const int MOTION_PULL_SIDE = 9;

	public const int MOTION_PULL_BACK = 10;

	public const int MOTION_PUT_SIDE = 11;

	public const int MOTION_PUT_BACK = 12;

	public const int MOTION_THROW_SIDE = 13;

	public const int MOTION_THROW_OVER = 14;

	public const int MOTION_USE = 15;

	public const int MOTION_ORDER = 16;

	public const int MOTION_CHANT = 17;

	public const int MOTION_BUSTUP = 18;

	public const int MOTION_OFFENSE_READY = 19;

	public const int MOTION_DEFENSE_READY = 20;

	public const int MOTION_SLASH_HEAD = 21;

	public const int MOTION_SLASH_SIDE = 22;

	public const int MOTION_SLASH_STAB = 23;

	public const int MOTION_SHOT = 24;

	public const int MOTION_RELOAD = 25;

	public const int MOTION_SWORD_SKILL5 = 26;

	public const int MOTION_SPEAR_SKILL1 = 27;

	public const int MOTION_BOW_SKILL1 = 28;

	public const int MOTION_GUN_SKILL1 = 29;

	public const int MOTION_WAR_SHOT = 30;

	public const int MOTION_CHRGE = 31;

	public const int MOTION_TORCH_IDLE = 32;

	public const int MOTION_TORCH_WALK = 33;

	public const int MOTION_WAR_PLUNGING_SHOT = 34;

	public const int MOTION_SPEAR_SKILL2 = 35;

	public const int MOTION_SWORD_SKILL1 = 36;

	public const int MOTION_CHANT_EXEC = 37;

	public MotionSetData[] motionSetData_;

	public const int WINDOW1_WIDTH = 194;

	public const int WINDOW1_HEIGHT = 164;

	public const int WINDOW2_WIDTH = 228;

	public const int WINDOW2_HEIGHT = 170;

	public const int WINDOW3_WIDTH = 218;

	public const int WINDOW3_HEIGHT = 202;

	public const int WINDOW8_WIDTH = 222;

	public const int WINDOW8_HEIGHT = 186;

	public const int WINDOW9_WIDTH = 218;

	public const int WINDOW9_HEIGHT = 166;

	public const int WINDOW10_WIDTH = 218;

	public const int WINDOW10_HEIGHT = 186;

	public const int WINDOW11_WIDTH = 218;

	public const int WINDOW11_HEIGHT = 186;

	public const int WINDOW12_WIDTH = 218;

	public const int WINDOW12_HEIGHT = 202;

	public const int WINDOW13_WIDTH = 218;

	public const int WINDOW13_HEIGHT = 186;

	public const int WINDOW14_WIDTH = 218;

	public const int WINDOW14_HEIGHT = 156;

	public const int WINDOW15_WIDTH = 218;

	public const int WINDOW15_HEIGHT = 202;

	public const int WINDOW16_WIDTH = 222;

	public const int WINDOW16_HEIGHT = 186;

	public const int WINDOW17_WIDTH = 218;

	public const int WINDOW17_HEIGHT = 186;

	public const int WINDOW18_WIDTH = 218;

	public const int WINDOW18_HEIGHT = 186;

	public const int WINDOW19_WIDTH = 218;

	public const int WINDOW19_HEIGHT = 186;

	public const int WINDOW20_WIDTH = 218;

	public const int WINDOW20_HEIGHT = 186;

	public const int WINDOW21_WIDTH = 234;

	public const int WINDOW21_HEIGHT = 199;

	public const int WINDOW22_WIDTH = 218;

	public const int WINDOW22_HEIGHT = 186;

	public const int WINDOW23_WIDTH = 218;

	public const int WINDOW23_HEIGHT = 131;

	public const int WINDOW24_WIDTH = 218;

	public const int WINDOW24_HEIGHT = 186;

	public const int WINDOW25_WIDTH = 218;

	public const int WINDOW25_HEIGHT = 150;

	public const int WINDOW26_WIDTH = 198;

	public const int WINDOW26_HEIGHT = 116;

	public const int WINDOW27_WIDTH = 208;

	public const int WINDOW27_HEIGHT = 147;

	public const int WINDOW28_WIDTH = 218;

	public const int WINDOW28_HEIGHT = 210;

	public const int WINDOW29_WIDTH = 218;

	public const int WINDOW29_HEIGHT = 190;

	public const int WINDOW30_WIDTH = 218;

	public const int WINDOW30_HEIGHT = 186;

	public const int WINDOW31_WIDTH = 218;

	public const int WINDOW31_HEIGHT = 186;

	public const int WINDOW32_WIDTH = 218;

	public const int WINDOW32_HEIGHT = 186;

	public const int WINDOW33_WIDTH = 218;

	public const int WINDOW33_HEIGHT = 154;

	public const int WINDOW34_WIDTH = 208;

	public const int WINDOW34_HEIGHT = 122;

	public string platform_;

	public int scriptArgCharacter_;

	public MapChip scriptArgMapChip_;

	public int scriptArgEstimation_;

	public int scriptArgVisitMoney_;

	public int scriptArgVisitSatisfaction_;

	public int scriptArgCountry_;

	public static readonly int[][] DIRECT1;

	public static readonly int[][] DIRECT2;

	public static readonly int[][] DIRECT3;

	public static readonly int[][] DIRECT4;

	public static readonly int[] DIRECT3_DIR;

	public static readonly int[][][] QUEUE_OFFSET;

	public const int QUEUE_DISTANCE = 2;

	public const int MONEY_MINIMUM_FIG = 1;

	public const int ERASE_NEW_WAIT = 40;

	public const int REPORTTERM_MONTH = 0;

	public const int REPORTTERM_YEAR = 1;

	public const int REPORTTERM_END = 2;

	public const int REPORTTYPE_IN = 0;

	public const int REPORTTYPE_OUT = 1;

	public const int REPORTTYPE_END = 2;

	public const int REPORT_GOODS = 0;

	public const int REPORT_BATTLE = 1;

	public const int REPORT_BUILD = 2;

	public const int REPORT_SHOP = 3;

	public const int REPORT_MAINTENANCE = 4;

	public const int REPORT_STAFF = 5;

	public const int REPORT_DEVELOP = 6;

	public const int REPORT_ETC = 7;

	public const int REPORT_END = 8;

	public long[][][] recordReports_;

	public static readonly string[] REPORTTEXT;

	public const int REPORTFLAG_IN = 1;

	public const int REPORTFLAG_OUT = 2;

	public static readonly int[] REPORTFLAGS;

	public const int GOBJTYPE_FUKIDASHI = 0;

	public const int GOBJTYPE_HUMAN = 1;

	public const int GOBJTYPE_MAPCHIP = 2;

	public const int GOBJTYPE_GAME = 3;

	public const int GOBJTYPE_COM = 4;

	public const int GOBJTYPE_RESCHIP = 5;

	public const int GOBJTYPE_PRODUCT_BAR = 6;

	public const int GOBJTYPE_WAVE = 7;

	public const int GOBJTYPE_GADGET = 8;

	public const int GOBJTYPE_WIREFRAME = 9;

	public const int GOBJTYPE_WEAPON = 10;

	public const int GOBJTYPE_FIGHTER = 11;

	public const int GOBJTYPE_FIGHTER_EFF = 12;

	public const int GOBJTYPE_BATTLE = 13;

	public const int GOBJTYPE_DAMAGE = 14;

	public const int GOBJTYPE_FLIGHT = 15;

	public const int GOBJTYPE_SYMBOL = 16;

	public const int GOBJTYPE_STGOBJ = 17;

	public const int GOBJTYPE_SHAPE = 18;

	public const int GOBJTYPE_LIGHT = 19;

	public const int GOBJTYPE_WORLDMAP = 20;

	public const int GOBJTYPE_RESIDENT = 21;

	public const int GOBJTYPE_CHARACTER = 22;

	public const int GOBJTYPE_HEAL = 23;

	public const int GOBJTYPE_HOME_BAR = 24;

	public const int GOBJTYPE_WORDMARK = 25;

	public const int GOBJTYPEBITS_ALL = -1;

	public const int GOBJTYPEBITS_2D = 1;

	public const int GOBJP_TYPE = 0;

	public const int GOBJP_ID = 1;

	public const int GOBJP_DEPTH = 2;

	public const int GOBJP_SEB = 3;

	public const int GOBJP_FRAME = 4;

	public const int GOBJP_X = 5;

	public const int GOBJP_Y = 6;

	public const int GOBJP_FLAG = 7;

	public const int GOBJP_LAYER = 8;

	public const int GOBJP_ALPHA = 9;

	public const int GOBJP_END = 10;

	private int[] gameObjectSize_;

	private int[][][] gameObjects_;

	public const int ZSCALE = 100;

	public const int ZLIST_NORMAL = 0;

	public const int ZLIST_OFFSCREEN1 = 1;

	public const int ZLIST_OFFSCREEN2 = 2;

	public const int ZLIST_TMP = 3;

	public const int ZLIST_END = 4;

	public FastVector strTable_;

	public const int RECT_LEFT = 0;

	public const int RECT_TOP = 1;

	public const int RECT_RIGHT = 2;

	public const int RECT_BOTTOM = 3;

	public const int RECT_END = 4;

	public const string NEWS_NAME = "いろは日報";

	public int COLOR_COMMAND_BG;

	public int COLOR_COMMAND_TEXT;

	public int COLOR_SELECT_BG;

	public int COLOR_SELECT_TEXT;

	public int COLOR_FONT_BLACK;

	public int COLOR_FONT_LIGHTBLUE;

	public int COLOR_FONT_GRAY;

	public int COLOR_RULED_LINE;

	public const int SEASON_SPRING = 0;

	public const int SEASON_SUMMER = 1;

	public const int SEASON_AUTUMN = 2;

	public const int SEASON_WINTER = 3;

	public const int SEASON_END = 4;

	public static readonly string[] SEASONNAME;

	public const int TIMING_NONE = 0;

	public const int TIMING_FRAME = 1;

	public const int TIMING_DAY = 2;

	public const int TIMING_WEEK = 3;

	public const int TIMING_MONTH = 4;

	public const int TIMING_3MONTH = 5;

	public const int TIMING_END = 6;

	public int checkScriptWait_;

	public int[] checkScriptIndex_;

	public BaseData[][] checkScriptData_;

	public bool[] takeChips_;

	public bool[] takeItems_;

	public bool[] takeCharas_;

	public const int FUKIDASHI_KANRYOU = 0;

	public const int FUKIDASHI_KANSEI = 1;

	public const int FUKIDASHI_FOO = 2;

	public const int FUKIDASHI_IEGANAI = 3;

	public const int FUKIDASHI_MICHIGANAI = 4;

	public const int FUKIDASHI_SINAGIRE = 5;

	public const int FUKIDASHI_YOROSIKU = 6;

	public const int FUKIDASHI_TOU = 7;

	public const int FUKIDASHI_HAKKEN = 8;

	public const int FUKIDASHI_EFFHEAL_UP = 9;

	public const int FUKIDASHI_EFFHEAL_DOWN = 10;

	public const int FUKIDASHI_EFFMAKE_UP = 11;

	public const int FUKIDASHI_EFFMAKE_DOWN = 12;

	public const int FUKIDASHI_EFFSALE_UP = 13;

	public const int FUKIDASHI_EFFSALE_DOWN = 14;

	public const int FUKIDASHI_END = 15;

	public const int FUKIDASHIPARAM_TYPE = 0;

	public const int FUKIDASHIPARAM_WARN = 1;

	public const int FUKIDASHIPARAM_END = 2;

	public static readonly int[][] FUKIDASHIPARAM;

	public static readonly string[] FUKIDASHITEXT;

	public static bool p904_;

	public const int ITEM_FOOD = 0;

	public const int ITEM_WOOD = 1;

	public const int ITEM_IRON = 2;

	public const int ITEM_GOLD = 3;

	public const int ITEM_MATERIAL_END = 3;

	public int warLord_;

	public int warMarchTimeMax_;

	public int warMarchTime_;

	public int[] warBattleForce_;

	public int warResultLord_;

	public int warResult_;

	public FastVector viewFighters_;

	public FastVector viewFighters2_;

	public FastVector fireworks_;

	public const int FIREWORKS_TYPE = 0;

	public const int FIREWORKS_FRAME = 1;

	public const int FIREWORKS_LENGTH = 2;

	public const int FIREWORKS_TARGET = 3;

	public const int FIREWORKS_SX = 4;

	public const int FIREWORKS_SY = 5;

	public const int FIREWORKS_SH = 6;

	public const int FIREWORKS_GX = 7;

	public const int FIREWORKS_GY = 8;

	public const int FIREWORKS_GH = 9;

	public const int FIREWORKS_END = 10;

	public const int TECK_SWORD = 0;

	public const int TECK_SPEAR = 1;

	public const int TECK_BOW = 2;

	public const int TECK_GUN = 3;

	public const int TECK_NINGU = 4;

	public const int TECK_ARMOR = 5;

	public const int TECK_END = 6;

	public int[] technology_;

	public static readonly string[] TECKNAME;

	public int[] technologyMax_;

	public int[] technologyIcon_;

	public static readonly int[] TECKORDER;

	public const int COUNTRY_UNION_BONUS = 50000;

	public const int TOKUGAWA_BONUS = 50000;

	public const int IMPERIAL_BONUS = 100000;

	public const int AREA_NAME_WIDTH = 84;

	public const int FAMILY_NAME_WIDTH = 84;

	public const int CHARA_NAME_WIDTH = 72;

	public static string STEAM_DEV_URL;

	public int saveLine_;

	private int[][] drawHumanCargo;

	public const int HUMANFLAG_OUTLINE = 1;

	public const int HUMANFLAG_LOGGING = 2;

	public const int HUMANFLAG_MINING = 4;

	public string scriptArgStrings_;

	public int[] scriptArgInts_;

	internal int[] drawMoney_tmp1;

	internal int[] drawMoney_tmp2;

	private int[] playSeFinal_table;

	private int[] crossPointTmp_;

	private int[][] crossPoint2Tmp_;

	private int[] rotatePoint_tmp;

	private float[] rotatePointF_tmp;

	private int[] rotateCellPoint_tmp;

	private Image imgOutline1_;

	private Graphics graOutline1_;

	private Image imgOutline2_;

	private Graphics graOutline2_;

	private int[] drawCommand_tmp;

	private int[] drawSelect_tmp;

	private int[] getEvenlyDivisionArea_tmp_;

	private int[] getContainRect_tmp;

	public const int QUALITY_LOW = 0;

	public const int QUALITY_HIGH = 1;

	private int[] compositeRect_;

	private short[] compositeRectShort_;

	private static float[] getInscribedCircle_result;

	private static float[] getCircumscribedCircle_result;

	private static float[] getEscribedCircle_result;

	private int[] getOrderPosition_tmp;

	private int[] getOrderNodePosition;

	private int[] getNearNeighborNode_list;

	private int[][] drawChipModelCharas_;

	private int[] drawSeb_tmp;

	private int[] getBRectSeb_tmp;

	private static JRandom random;

	private int[] getIsometricView_tmp;

	private int[] getCellCenter_tmp;

	private int[] transormTopView_tmp;

	private int[] transormIsometricView_tmp;

	private static int[] getImageRect_tmp;

	internal int[] getDrawChipModelPosition_tmp;

	private static readonly int[][] WORLDROAD_TABLE;

	private int[][] worldMapRoadUpdateBegin_tmp;

	private int[] getWorldMapLocation_tmp;

	internal int[][] updateWorldMarchRoute_tmp;

	private bool[] getAnimalList_tmp;

	public const int FILL_MARGIN_W = 4;

	public const int FILL_MARGIN_H = 1;

	public static AppData GetInstance()
	{
		return null;
	}

	private void Init()
	{
	}

	public byte[][] PhpDlFile(string dir, string file)
	{
		return null;
	}

	public byte[] CgiRegist(string cm, string r)
	{
		return null;
	}

	public string CgiRegistURL(string cm, string r)
	{
		return null;
	}

	public byte[] CgiRegistScore(string m, string s, string r)
	{
		return null;
	}

	public string CgiRegistScoreURL(string m, string s, string r)
	{
		return null;
	}

	public byte[] CgiGetScore(string m)
	{
		return null;
	}

	public string CgiGetScoreURL(string m)
	{
		return null;
	}

	public byte[] CgiRanking(string m, string r, string p)
	{
		return null;
	}

	public string CgiRankingURL(string m, string r, string p)
	{
		return null;
	}

	public void InitSystemSaveData()
	{
	}

	public bool LoadSystem()
	{
		return false;
	}

	public void SaveSystem()
	{
	}

	public void NewGame(int slot, string name, string fname, int takeChara, string takeName)
	{
	}

	public void InitCheckScriptData()
	{
	}

	public void NewData()
	{
	}

	public void SaveGame()
	{
	}

	public void SaveGame(bool auto)
	{
	}

	public void LoadGame(int slot)
	{
	}

	public void LoadGame(int slot, bool auto)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, Human human)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, Fighter human)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag, int headDir)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag, int headDir, int face)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag, int headDir, int face, int[] pet)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag, int headDir, int face, int startLayer, int lastLayer)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int chara, int flag, int headDir, int face, int startLayer, int lastLayer, int[] pet)
	{
	}

	private void DrawRenderInfo(Graphics g, int x, int y, int u, int v, int w, int h, Image img, Character chara, int renderType)
	{
	}

	private void DrawRenderInfo(Graphics g, int x, int y, int u, int v, int w, int h, Image img, Character chara, int renderType, bool action)
	{
	}

	private void DrawRenderInfo(Graphics g, int x, int y, Character chara, int renderType, int[][] spary, int sebId, int frame, int headDir)
	{
	}

	public void DrawResident(Graphics g, int x, int y, int seb, int frame, int id)
	{
	}

	public void ClearPopupMessages()
	{
	}

	public void AddPopupMessage(int id, string msg)
	{
	}

	public void AddPopupMessage(int id, string msg, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int start, int length)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation, int character)
	{
	}

	public void AddPopupMessage(int id, string msg, int key, int start, int length, int wait, bool isAnimation, int character, int[] arg)
	{
	}

	public void RemovePopupMessages(int key)
	{
	}

	public void DrawPopupMessage(Graphics g, int bottom)
	{
	}

	public void DrawPopupMessage(Graphics g, int bottom, bool fukidashi)
	{
	}

	public void DrawPopupMessage(Graphics g, int bottom, int key)
	{
	}

	public void DrawPopupMessage(Graphics g, int bottom, bool fukidashi, int key)
	{
	}

	public int GetPopupMessageHeight()
	{
		return 0;
	}

	public void DrawPopupMessage(Graphics g, int id, string text, int bottom)
	{
	}

	public void UpdatePopupMessage()
	{
	}

	public void UpdatePopupMessage(int key)
	{
	}

	public object[] GetPopupMessage(int key)
	{
		return null;
	}

	public SubForm ExecEvent(int id)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args)
	{
		return null;
	}

	public SubForm ExecEvent(int id, string args, int[] argi)
	{
		return null;
	}

	public bool CheckAlreadyEvent(int id)
	{
		return false;
	}

	public void AddDelayScript(int[][] script, string args, int[] argi, int wait)
	{
	}

	public SubForm ExecuteScript(int[][] script, bool popup, string args, int[] argi, int line)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi)
	{
		return null;
	}

	public SubForm ExecuteScript(int[] scr, bool popup, string args, int[] argi, int[][] script)
	{
		return null;
	}

	public bool CheckTermScript(int[][] terms)
	{
		return false;
	}

	public bool CheckTermScript(int[] terms)
	{
		return false;
	}

	public int GetDelayId(int[][] script)
	{
		return 0;
	}

	public int[][] GetDelayScript(int delayId)
	{
		return null;
	}

	public bool Push(FormBase form)
	{
		return false;
	}

	public void AddEffectSurplus(int xi, int yi, int x, int y, int value)
	{
	}

	public void DrawMoney(Graphics g, int x, int y, int value)
	{
	}

	public int DrawMoney(Graphics g, int x, int y, int value, int anchor)
	{
		return 0;
	}

	public int DrawMoney(Graphics g, int x, int y, int value, int anchor, int seb)
	{
		return 0;
	}

	public int DrawMoney(Graphics g, int x, int y, int value, int anchor, int seb, bool yenMark)
	{
		return 0;
	}

	public void DrawEffect(Graphics g, int camX, int camY)
	{
	}

	public void UpdateEffect()
	{
	}

	public void SerializeHumans(OutputStream os, FastVector humans)
	{
	}

	public FastVector DeserializeHumans(InputStream var_is)
	{
		return null;
	}

	public void SerializeScripts(OutputStream os, FastVector scripts)
	{
	}

	public FastVector DeserializeScripts(InputStream var_is)
	{
		return null;
	}

	public int GetSeason(int month)
	{
		return 0;
	}

	public void PlayBgm(int bgm)
	{
	}

	public void PlaySe(int se)
	{
	}

	public void PlaySeFinal()
	{
	}

	public void PlayJingle(int jingle)
	{
	}

	public int[] GetCrossPoint(int x1, int y1, int x2, int y2, bool side)
	{
		return null;
	}

	public int[][] GetCrossPoint(int x1, int y1, int x2, int y2)
	{
		return null;
	}

	public int DateToTime(int year, int month, int day, int time)
	{
		return 0;
	}

	public int DateToDays(int year, int month, int week)
	{
		return 0;
	}

	public long AddMoney(int add)
	{
		return 0L;
	}

	public long AddMoney(int add, int report)
	{
		return 0L;
	}

	public long SubMoney(int sub)
	{
		return 0L;
	}

	public long SubMoney(int sub, int report)
	{
		return 0L;
	}

	public int[] RotatePoint(int x, int y, int dir)
	{
		return null;
	}

	public float[] RotatePoint(float x, float y, int dir)
	{
		return null;
	}

	public int[] RotateCellPoint(int x, int y, int dir)
	{
		return null;
	}

	public bool RemoveAllMenuForms()
	{
		return false;
	}

	public void DrawOutline(Graphics g, int x, int y, Seb[] seb, Image[][] images, int[] frame, int[][] offset, int lineWidth, int color)
	{
	}

	public void DrawOutline(Graphics g, int x, int y, Seb seb, Image[] images, int frame, int lineWidth, int color)
	{
	}

	public void DrawOutline(Graphics g, int x, int y, Image img, int u, int v, int w, int h, int lineWidth, int color)
	{
	}

	public BaseData[] AdjustDataList(BaseData[] list, int id)
	{
		return null;
	}

	public static bool CheckTimeZone(int time, int start, int end)
	{
		return false;
	}

	public static int Search(int[] array, int key)
	{
		return 0;
	}

	public static int Search(int[] array, int key, int none)
	{
		return 0;
	}

	public static int Search(string[] array, string key)
	{
		return 0;
	}

	public static int Search(string[] array, string key, int none)
	{
		return 0;
	}

	public Human SearchHuman(int chara)
	{
		return null;
	}

	public Human SearchHuman(int chara, FastVector humans)
	{
		return null;
	}

	public int SearchHumanIndex(int chara)
	{
		return 0;
	}

	public int SearchHumanIndex(int chara, FastVector humans)
	{
		return 0;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(TextFormat lf, Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(TextFormat lf, Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawCommand(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, bool shadow)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int anchor, bool active, int margin, bool cursor, FormBase form, int frame, int selectTextColor, bool shadow)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame)
	{
		return null;
	}

	public int[] DrawSelect(Graphics g, string str, int x, int y, int w, int anchor, bool active, bool cursor, FormBase form, int frame, bool shadow)
	{
		return null;
	}

	public int GetMainBGM()
	{
		return 0;
	}

	public void AddReport(int type, int index, int add)
	{
	}

	public static void Gc()
	{
	}

	public static void Sort(int[] list)
	{
	}

	public static void Sort(int[] list, bool order)
	{
	}

	public int GetTime()
	{
		return 0;
	}

	public int GetHour()
	{
		return 0;
	}

	public int GetTime(int week, int time)
	{
		return 0;
	}

	public int GetTimezone()
	{
		return 0;
	}

	public int GetTimezone(int time)
	{
		return 0;
	}

	public bool CheckNight()
	{
		return false;
	}

	public bool CheckNight(int time)
	{
		return false;
	}

	public bool CheckLamp()
	{
		return false;
	}

	internal bool CheckPointInPolygon(int x, int y, int[][] aPoint)
	{
		return false;
	}

	public void DrawFukidashiWindow(Graphics g, int x, int y, int width)
	{
	}

	public void DrawFukidashiWindow(Graphics g, int x, int y, int width, bool fukiTail)
	{
	}

	public int GetFukidashiY(int y, int fukidashiId, int time)
	{
		return 0;
	}

	public void DrawFukidashi(Graphics g, int x, int y, int fukidashiId, int time)
	{
	}

	public void DrawFukidashiOrigin(Graphics g, int x, int y, int fukidashiId, int time)
	{
	}

	public bool CheckFukidashiPriority(int src, int dest)
	{
		return false;
	}

	public int GetFukidashiPriority(int fukidashi)
	{
		return 0;
	}

	public int[] GetEvenlyDivisionArea(int left, int right, int padding, int index, int max)
	{
		return null;
	}

	public Human SearchHumanId(int id)
	{
		return null;
	}

	public void BubbleSort(int[] list)
	{
	}

	public void ClearZSortObjects()
	{
	}

	public void ClearZSortObjects(int listId)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer)
	{
	}

	public void InsertGameObject(int zlist, int type, int id, int depth, int seb, int frame, int x, int y, int flag, int layer, int alpha)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist)
	{
	}

	public void DrawZSortObjects(Graphics g, int zlist, int typeBits)
	{
	}

	public void DrawLight(Graphics g, int x, int y, int seb, int frame, int lightType)
	{
	}

	public void DrawSebImage(Graphics g, int x, int y, int[] sp, Image img)
	{
	}

	public void Zsort(int zlist)
	{
	}

	public void Zsort(int zlist, bool quick)
	{
	}

	private void QuickSort(int[][] a, int i, int j)
	{
	}

	private int Pivot(int[][] a, int i, int j)
	{
		return 0;
	}

	private int Partition(int[][] a, int i, int j, int x)
	{
		return 0;
	}

	public void AddPopupScriptBuffer(int[] script, int popId, string popMsg)
	{
	}

	public ChipModel ConvertRotateModel(ChipModel model)
	{
		return null;
	}

	public int[] GetContainRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return null;
	}

	public int GetQualityLevel()
	{
		return 0;
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, long value, int x, int y, int padding, int anchor)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding)
	{
	}

	public void DrawNumImage(Graphics g, int seb, string header, long value, string footer, int x, int y, int padding, int anchor)
	{
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding)
	{
		return 0;
	}

	public int DrawNumImage(Graphics g, int seb, string value, int x, int y, int padding, int anchor)
	{
		return 0;
	}

	public Human CreateHuman(int type, int charaIndex)
	{
		return null;
	}

	public void RemoveHuman(Human human)
	{
	}

	public void RemoveAllHumans()
	{
	}

	public int[] CompositeRect(int[] rc1, int[] rc2)
	{
		return null;
	}

	public int[] CompositeRect(int x1, int y1, int w1, int h1, int x2, int y2, int w2, int h2)
	{
		return null;
	}

	public short[] CompositeRect(short[] rc1, short[] rc2)
	{
		return null;
	}

	public short[] CompositeRect(short x1, short y1, short w1, short h1, short x2, short y2, short w2, short h2)
	{
		return null;
	}

	public int RotaryMotion(int angle, int scale)
	{
		return 0;
	}

	public static int RoundFloat(float value)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio)
	{
		return 0;
	}

	public static int RandomChoice(int[] ratio, int ratioTotal)
	{
		return 0;
	}

	public bool IsTimeEffectEnable()
	{
		return false;
	}

	public static string MakeQuery(string query, string param)
	{
		return null;
	}

	public string Replace(string text, string args)
	{
		return null;
	}

	public static float[] GetInscribedCircle(float ax, float ay, float bx, float by, float cx, float cy)
	{
		return null;
	}

	public static float[] GetCircumscribedCircle(float ax, float ay, float bx, float by, float cx, float cy)
	{
		return null;
	}

	public static float[] GetEscribedCircle(float ax, float ay, float bx, float by, float cx, float cy, int side)
	{
		return null;
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor)
	{
	}

	public void DrawMeter(Graphics g, int x, int y, int value, int max, int scaleNum, bool reverse, int anchor, int height)
	{
	}

	public static string Format(int v, int len, char pad)
	{
		return null;
	}

	public int GetBodyFrame(int seb, int frame)
	{
		return 0;
	}

	public int GetBodyFrame(Character chara, int motionId, int frame, bool drow, int posture)
	{
		return 0;
	}

	public int GetBodyFrame(Character chara, int motionId, int frame, bool drow, int posture, int speed)
	{
		return 0;
	}

	public MotionData GetMotion(Character chara, int motionId, bool drow)
	{
		return null;
	}

	public int GetUpkeep()
	{
		return 0;
	}

	public void AddEffectSteam(int x, int y, int h)
	{
	}

	public void AddEffectDestructRun(int x, int y, int h)
	{
	}

	public void AddEffectMine(int x, int y, int h, int seb, int speed)
	{
	}

	public void AddEffectWorldSmoke(int x, int y, int h)
	{
	}

	public void AddEffectWorldExplosion(int x, int y, int h)
	{
	}

	public void AddEffectTerritory(int x, int y, int h)
	{
	}

	public void AddEffectConstructSmoke(int x, int y, int h)
	{
	}

	public void UpdateEffect3D()
	{
	}

	public void DrawEffect3D(int ofsX, int ofsY, int[] clip)
	{
	}

	public void DrawEffect3D(int ofsX, int ofsY, int[] clip, bool worldMode)
	{
	}

	public void AddErrorLog(string log)
	{
	}

	public void LoadTakeData()
	{
	}

	public void SaveTakeData()
	{
	}

	public int GetQueueNum(int xi, int yi, int type)
	{
		return 0;
	}

	public int GetQueueNum(int xi, int yi, int type, int queueType)
	{
		return 0;
	}

	public int GetQueueNum(int xi, int yi, int type, Human exclude, int queueType)
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, int queueType)
	{
		return 0;
	}

	public int GetLastQueueIndex(int xi, int yi, int type, Human exclude, int queueType)
	{
		return 0;
	}

	public int GetLastQueueIndexNode(Building building, int node, Human exclude)
	{
		return 0;
	}

	public int GetLastQueueIndexNode(Building building, int node, Human exclude, int queueType)
	{
		return 0;
	}

	public Human GetQueueHuman(int xi, int yi, int type, int index)
	{
		return null;
	}

	public Human GetQueueHuman(int xi, int yi, int type, int index, int queueType)
	{
		return null;
	}

	public int[] GetOrderPosition(int xi, int yi, int dir, int index, Human human, int queueType)
	{
		return null;
	}

	public int[] GetOrderNodePosition(Building building, int node, int index, Human human)
	{
		return null;
	}

	public RouteNode GetNearNeighborNode(RouteNode[][] nodeMap, int x, int y, int routeType)
	{
		return null;
	}

	public MapChip GetLowestMapChip(RouteNode[][] nodeMap, int xi, int yi)
	{
		return null;
	}

	public MapChip[] MapChipVectorToArray(Vector vector)
	{
		return null;
	}

	public Building[] BuildingVectorToArray(Vector vector)
	{
		return null;
	}

	public MapChip[] AdjustMapChip(MapChip[] mcs, int[] costs)
	{
		return null;
	}

	public MapChip[] AdjustLinkedMapChip(MapChip[] mcs, RouteNode[][] nodeMap, bool includeConstruction)
	{
		return null;
	}

	public MapChip[] AdjustLinkedBuildings(Building[] buildings, RouteNode[][] nodeMap, bool includeConstruction)
	{
		return null;
	}

	public void DrawChipModel(Graphics g, ChipModel model, int[] pos, bool nightEnable, bool centering)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, bool centering)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int[] pos, bool nightEnable, int frame, bool centering)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, int frame, bool centering)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int[] pos, bool nightEnable, bool centering, Character chara, Human human, int loop)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, bool centering, Character chara, Human human, int loop)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int[] pos, bool nightEnable, int frame, bool centering, Character chara, Human human, int loop)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int[] pos, bool nightEnable, int frame, bool centering, Character chara, Human human, MapChip mc, int loop)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, int frame, bool centering, Character chara, Human human, int loop)
	{
	}

	public void DrawChipModel(Graphics g, ChipModel model, int x, int y, bool nightEnable, int frame, bool centering, Character chara, Human human, MapChip mc, int loop)
	{
	}

	public static void PrintNodeMap(RouteNode[][] nodeMap, int fromXi, int fromYi, int toXi, int toYi)
	{
	}

	public int GetRotateBody(int baseSeb, int dir)
	{
		return 0;
	}

	public bool CheckMoney(int price)
	{
		return false;
	}

	public static int GetMinIndex(int[] list)
	{
		return 0;
	}

	public static int GetMaxIndex(int[] list)
	{
		return 0;
	}

	public static int GetMinAbsIndex(int[] list)
	{
		return 0;
	}

	public static int GetMaxAbsIndex(int[] list)
	{
		return 0;
	}

	public static int GetMinValue(int[] list)
	{
		return 0;
	}

	public static int GetMaxValue(int[] list)
	{
		return 0;
	}

	public static int GetMinAbsValue(int[] list)
	{
		return 0;
	}

	public static int GetMaxAbsValue(int[] list)
	{
		return 0;
	}

	public static int[] ExpandArray(int[] list, int newLength)
	{
		return null;
	}

	public static int[] GetIntArray(string src)
	{
		return null;
	}

	public static int[][] GetInt2Array(string src)
	{
		return null;
	}

	public static int[][][] GetInt3Array(string src)
	{
		return null;
	}

	public byte[] BooleanToByteArray(bool[] bools)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src)
	{
		return null;
	}

	public bool[] SbyteArrayToBoolean(byte[] src, int size)
	{
		return null;
	}

	public byte[] IntToByteArray(int[] ints)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src)
	{
		return null;
	}

	public int[] SbyteArrayToInt(byte[] src, int size)
	{
		return null;
	}

	public int[] IntegerVectorToIntAry(Vector ary)
	{
		return null;
	}

	public int[] IntegerVectorToIntAry(FastVector ary)
	{
		return null;
	}

	public int FrameToMilliSecond(int frame)
	{
		return 0;
	}

	public void DrawWindow(Graphics g, int width, int height, int top, string title)
	{
	}

	public void DrawWindow(Graphics g, int width, int height, int top, string title, int center)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2)
	{
	}

	public void DrawBox(Graphics g, int BoxX1, int BoxY1, int BoxX2, int BoxY2, int head)
	{
	}

	public void DrawArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void FillArcRect(Graphics g, int x, int y, int w, int h, int r)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int r0, int g0, int b0, int r1, int g1, int b1)
	{
	}

	public void DrawFillArcRect(Graphics g, int x, int y, int w, int h, int r, int color1, int color2)
	{
	}

	public void Draw3DBox(Graphics g, int offset_x, int offset_y, int width, int height, int[][] colors)
	{
	}

	public bool IsTopForm(FormBase formBase)
	{
		return false;
	}

	public int[] DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000)
	{
		return null;
	}

	public int[] DrawSeb(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int w1000, int h1000, int maxWidth, int maxHeight)
	{
		return null;
	}

	public void DrawSebU(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int ucnt)
	{
	}

	public void DrawSebU(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int layer, int ucnt)
	{
	}

	public void DrawSebV(Graphics g, int x, int y, Seb seb, Image[] imgs, int frame, int vcnt)
	{
	}

	public void DrawSeb(Graphics g, int x, int y, Seb seb, Image img, int frame)
	{
	}

	public void DrawSebReverse(Graphics g, int x, int y, Seb seb, int frame, Image[] imgs)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, int width, int height, Seb seb, int frame, int sx, int sy, int swidth, int sheight)
	{
	}

	public bool IsPushSoftLabel(int softlabel)
	{
		return false;
	}

	public bool IsPushSoftLabel(int softlabel, int key)
	{
		return false;
	}

	public static int Clamp(int val, int min, int max)
	{
		return 0;
	}

	public static float Clamp(float val, float min, float max)
	{
		return 0f;
	}

	public static long Clamp(long val, long min, long max)
	{
		return 0L;
	}

	public static int ClampMin(int val, int min)
	{
		return 0;
	}

	public static int ClampMax(int val, int max)
	{
		return 0;
	}

	public static long ClampMin(long val, long min)
	{
		return 0L;
	}

	public static long ClampMax(long val, long max)
	{
		return 0L;
	}

	public static float ClampMin(float val, float min)
	{
		return 0f;
	}

	public static float ClampMax(float val, float max)
	{
		return 0f;
	}

	public static int Max(int v1, int v2)
	{
		return 0;
	}

	public static int Min(int v1, int v2)
	{
		return 0;
	}

	public static string CommaSeparate(long value)
	{
		return null;
	}

	public int[] GetBRectSeb(Seb seb, int x, int y, int frame)
	{
		return null;
	}

	public void DrawVerticalScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public void DrawHorizontallScroll(Graphics g, int x, int y, int w, int h, int value, int maximum, int largeChange)
	{
	}

	public static void Randomize(long seed)
	{
	}

	public static int Random(int n)
	{
		return 0;
	}

	public int GetIsometricX(int xi, int yi)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi, int stepY)
	{
		return 0;
	}

	public int GetIsometricX(int xi, int yi, int stepX)
	{
		return 0;
	}

	public int GetIsometricY(int xi, int yi)
	{
		return 0;
	}

	public int[] GetIsometric(int xi, int yi)
	{
		return null;
	}

	public int[] GetIsometric(int xi, int yi, int stepX, int stepY)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi, int ofsx, int ofsy)
	{
		return null;
	}

	public int[] GetCellCenter(int xi, int yi)
	{
		return null;
	}

	public int TransormTopViewX(int isoX, int isoY)
	{
		return 0;
	}

	public int TransormTopViewY(int isoX, int isoY)
	{
		return 0;
	}

	public int[] TransormTopView(int isoX, int isoY)
	{
		return null;
	}

	public int TransormIsometricViewX(int topX, int topY)
	{
		return 0;
	}

	public int TransormIsometricViewY(int topX, int topY)
	{
		return 0;
	}

	public int[] TransormIsometricView(int topX, int topY)
	{
		return null;
	}

	public long IntsToLong(int hi, int lo)
	{
		return 0L;
	}

	public static long Sum(long[] list)
	{
		return 0L;
	}

	public static int Sum(int[] list)
	{
		return 0;
	}

	public static int Avg(int[] list)
	{
		return 0;
	}

	public static void ArrayInit(int[] list, int value)
	{
	}

	public static void ArrayChange(int[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(bool[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(object[] list, int index1, int index2)
	{
	}

	public static void ArrayChange(Vector list, int index1, int index2)
	{
	}

	public static void ArrayChange(FastVector list, int index1, int index2)
	{
	}

	public static void ArrayInit(int[][] list, int value)
	{
	}

	public static void ArrayInit(bool[][] list, bool value)
	{
	}

	public static int[] ArrayCopy(int[] list)
	{
		return null;
	}

	public static int[][] ArrayCopy(int[][] list)
	{
		return null;
	}

	public static int[][][] ArrayCopy(int[][][] list)
	{
		return null;
	}

	public static int[] GetImageRect(Image img)
	{
		return null;
	}

	public bool Check(int bit)
	{
		return false;
	}

	public void On(int bit)
	{
	}

	public void Off(int bit)
	{
	}

	public int[] GetDrawChipModelPosition(int x, int y, int w, int h, Building b)
	{
		return null;
	}

	public int[] GetDrawChipModelPosition(int x, int y, int w, int h, ChipModel model, int frame)
	{
		return null;
	}

	public int[] SearchScript(int[][] script, int scrId)
	{
		return null;
	}

	public int GetSeasonTime()
	{
		return 0;
	}

	public int GetSeasonTime(int month, int time)
	{
		return 0;
	}

	public int GetSeasonHour()
	{
		return 0;
	}

	public int GetSeasonHour(int month, int time)
	{
		return 0;
	}

	public void DrawRankingGauge(Graphics g, int x, int y, int w, int value, int max, int color)
	{
	}

	public void DrawSoldierGauge(Graphics g, int x, int y, int w, int value, int max)
	{
	}

	public void DrawSoldierGauge(Graphics g, int x, int y, int w, int value, int max, bool bg)
	{
	}

	public void DrawLifegGauge(Graphics g, int x, int y, int w, int value, int max)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb, int fillFrame)
	{
	}

	public void DrawGauge(Graphics g, int x, int y, int w, int value, int max, Seb seb, int bgLeftFrame, int bgRightFrame, int bgMiddleFrame, int fillFrame)
	{
	}

	public static int Easing2(int v0, int v1, int length, int frame, int edging)
	{
		return 0;
	}

	public int GetEquipSeb(Character chara, int seb)
	{
		return 0;
	}

	public void DrawIcon(Graphics g, int x, int y, int icon)
	{
	}

	public int GetNegotiationMax()
	{
		return 0;
	}

	public void StartWar(LordData lord)
	{
	}

	public int GetBattleForceMax(LordData enemy)
	{
		return 0;
	}

	public void WorldMapExpand()
	{
	}

	public void WorldMapSeaUpdate()
	{
	}

	public void WorldMapRoadUpdate()
	{
	}

	internal void WorldMapRoadUpdateBegin(int xi, int yi)
	{
	}

	internal void WorldMapRoadUpdate(int xi, int yi, int[][] checkTable, Vector lordList)
	{
	}

	public bool CheckWorldInside(int xi, int yi)
	{
		return false;
	}

	public int GetBattleForceTalker()
	{
		return 0;
	}

	public int GetTalker(int[] list)
	{
		return 0;
	}

	public void WorldMapViewUpdate()
	{
	}

	public int[] GetWorldMapLocation(int x, int y)
	{
		return null;
	}

	public string GetWarName()
	{
		return null;
	}

	public void UpdateWorldMarchRoute()
	{
	}

	internal void UpdateWorldMarchRoute(LordData lord)
	{
	}

	public int GetConquestTotal()
	{
		return 0;
	}

	public void UpdateLordSoldierRatio()
	{
	}

	public ImperialData SearchImperial()
	{
		return null;
	}

	public ImperialData SearchImperial(int level)
	{
		return null;
	}

	public static bool CheckHitPointTriangle2D(float px, float py, float v1x, float v1y, float v2x, float v2y, float v3x, float v3y)
	{
		return false;
	}

	public int GetImperialBonus()
	{
		return 0;
	}

	public void DrawForceNum(Graphics g, long value, int x, int y)
	{
	}

	public void DrawForceNum(Graphics g, long value, int x, int y, int anchor)
	{
	}

	public int[] GetAnimalList()
	{
		return null;
	}

	public string GetHttpErrorText()
	{
		return null;
	}

	public void DrawSebRepeat(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public static bool IsSystemLanguage()
	{
		return false;
	}

	public void JumpFullVersion()
	{
	}

	public static float RateConvert(float x, float c1_min, float c1_max, float c2_min, float c2_max, bool ch_limit)
	{
		return 0f;
	}
}
