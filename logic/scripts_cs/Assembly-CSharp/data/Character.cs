using java.io;

namespace data;

public class Character : BaseData
{
	public string name_;

	public string omit_;

	public int type_;

	public int job_;

	public int motion_;

	public int gender_;

	public int shadow_;

	public int firstFormation_;

	public int defaultSoldierType_;

	public int appearBase_;

	public int appearRange_;

	public int[][] affinities_;

	public int[] drops_;

	public int series_;

	public int ratioValue_;

	public int head_;

	public int[] body_;

	public int talk_;

	private int cost_;

	public int firstLevel_;

	public int[][] statusDefinition_;

	public int[] skills_;

	public int[] equipImages_;

	public int[] firstEquip_;

	public int timing_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public int[][] comeScript_;

	public int[][] employScript_;

	public int specialExecTalkType_;

	public string[] specialExecTalkText_;

	public int specialComeTalkType_;

	public string[] specialComeTalkText_;

	public int specialEmployTalkType_;

	public string[] specialEmployTalkText_;

	public const int TYPE_SPECIAL = -1;

	public const int TYPE_VILLAGER = 0;

	public const int TYPE_TRAVELER = 1;

	public const int TYPE_MERCHANT = 2;

	public const int TYPE_ANIMAL = 3;

	public const int STATUS_HP = 0;

	public const int STATUS_STR = 1;

	public const int STATUS_SHT = 2;

	public const int STATUS_WRK = 3;

	public const int STATUS_OFFENSE = 4;

	public const int STATUS_DEFENSE = 5;

	public const int STATUS_END = 6;

	public static readonly string[] STATUSNAME;

	public static readonly string[] STATUSNAME_OMIT;

	public static readonly string[] STATUSNAME_OMIT2;

	public static readonly string[] STATUSNAME_2CHARA;

	public static readonly int[] STATUSMAX;

	public static readonly int[] MAIN_STATUS;

	public static readonly int[] MAIN_STATUS2;

	public static readonly int[] HPMP_STATUS;

	public static readonly int[] OFFDEF_STATUS;

	public static readonly int[] OFFHP_STATUS;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_INIT_VILLAGER = 2;

	public const int FLAG_SPY = 4;

	public const int FLAG_RIDE = 8;

	public const int FLAG_FUROSIKI = 16;

	public const int FLAG_FLY = 32;

	public const int FLAG_MAKE = 64;

	public const int FLAG_MOB = 128;

	public const int FLAG_CHIMPAN = 256;

	public const int FLAG_SAMPLE = 512;

	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int GENDER_END = 2;

	public static readonly string[] GENDER;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_VILLAGE = 2;

	public const int STATE_WAR = 3;

	public int state_;

	public bool new_;

	public int[] status_;

	public int level_;

	public bool changeSkill_;

	public int skill_;

	public const int EQUIP_ARMS = 0;

	public const int EQUIP_HELM = 1;

	public const int EQUIP_ARMOR = 2;

	public const int EQUIP_SPECIAL = 3;

	public const int EQUIP_END = 4;

	public int[] equip_;

	public static readonly string[] EQUIPNAME;

	public static readonly string[] EQUIPNAME_OMIT;

	public static readonly string[] EQUIPNAME_LONG;

	public static readonly string[] EQUIPNAME_LONG2;

	public const int JOB_FARMER = 0;

	public const int JOB_MERCHANT = 1;

	public const int JOB_NINJA = 2;

	public const int JOB_SAMURAI = 3;

	public const int JOB_END = 4;

	public static readonly string[] JOBNAME;

	public const int RENDER_MOSTBACK = 0;

	public const int RENDER_BACK = 1;

	public const int RENDER_ARMS = 2;

	public const int RENDER_HEAD = 3;

	public const int RENDER_BODY = 4;

	public const int RENDER_LEG = 5;

	public const int RENDER_FRONT = 6;

	public const int RENDER_MOSTFRONT = 7;

	public const int RENDER_END = 8;

	public int[][] renderInfo_;

	public int[][] renderId_;

	public static Character[][] seriesTable_;

	public const int MAX_LEVEL = 30;

	public const int DROP_EXP = 0;

	public const int DROP_MONEY = 1;

	public int appearTime_;

	public bool comeScriptFlag_;

	public const int FORMATION_BACK = 0;

	public const int FORMATION_MIDDLE = 1;

	public const int FORMATION_FRONT = 2;

	public const int FORMATION_END = 3;

	public int formation_;

	public bool join_;

	public static readonly string[] FORMATIONNAME;

	private static int[] statusResult_;

	private static int[] getEquipTestResult_;

	public Character()
	{
	}

	public void TakeCopy(Character chara, string name)
	{
	}

	public Character(int id, string src)
	{
	}

	public void NewGame()
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream var_is)
	{
	}

	public override int GetTiming()
	{
		return 0;
	}

	public override bool CheckTerm()
	{
		return false;
	}

	public override bool CheckNotFind()
	{
		return false;
	}

	public void Find()
	{
	}

	public int GetArmsType()
	{
		return 0;
	}

	public bool CheckShortRange()
	{
		return false;
	}

	public ItemData GetEquip(int equipNo)
	{
		return null;
	}

	public int GetStatus(int status)
	{
		return 0;
	}

	public int GetStatusMax(int status)
	{
		return 0;
	}

	public int GetStatus(int status, bool war)
	{
		return 0;
	}

	public int[] GetStatus()
	{
		return null;
	}

	public int GetNextExp()
	{
		return 0;
	}

	public int[] GetEquipTest(int pos, int item)
	{
		return null;
	}

	public void SetEquip(int pos, int item)
	{
	}

	public void UpdateRenderInfo()
	{
	}

	public int GetMotionType()
	{
		return 0;
	}

	public Character GetPet()
	{
		return null;
	}

	public bool CheckEquip(ItemData item)
	{
		return false;
	}

	public bool CheckBackArms()
	{
		return false;
	}

	public static void MakeNPCSeriesTable()
	{
	}

	public int GetSoldierType()
	{
		return 0;
	}

	public int GetDurability()
	{
		return 0;
	}

	public bool CheckVillage()
	{
		return false;
	}

	public bool CheckCompatibleReach(int xi)
	{
		return false;
	}

	public int GetLevelUpCost()
	{
		return 0;
	}

	public bool CheckMaxLevel()
	{
		return false;
	}

	public int GetMarchCost(LordData lord)
	{
		return 0;
	}

	public int GetGuardRatio()
	{
		return 0;
	}

	public int GetMoveMagnifying()
	{
		return 0;
	}

	public int GetWorkMagnifying()
	{
		return 0;
	}

	public int GetSkillType()
	{
		return 0;
	}

	public SkillData GetSkill()
	{
		return null;
	}

	public int GetAcquireSkill(int level)
	{
		return 0;
	}

	public int GetCost()
	{
		return 0;
	}

	public int GetAffinity(ChipModel shop)
	{
		return 0;
	}
}
