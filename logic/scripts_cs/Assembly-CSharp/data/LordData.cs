using java.io;

namespace data;

public class LordData : BaseData
{
	public string name_;

	public string fname_;

	public string gname_;

	public int type_;

	public int[] firstPosition_;

	public int[] appear_;

	public int kamon_;

	public int flagNo_;

	public int icon_;

	public int[] neighbors_;

	public int[] powerDefine_;

	public int[][] winItems_;

	public int[] lordlessChara_;

	public int customer_;

	public int bonusMoney_;

	public int field_;

	public int[] baseSoldiersRatio_;

	public int[] soldiersChara_;

	public int soldierMax_;

	public int[][] joinCharacters_;

	public int timing_;

	public int[][] termsScript_;

	public int[][] findsScript_;

	public int[][] execsScript_;

	public int[][] winScript_;

	public int[][] loseScript_;

	public int[] specialTalkChara_;

	public int[] specialTalkType_;

	public string[][] specialTalkText_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_COMPLETE = 2;

	public int state_;

	public bool new_;

	public int[] position_;

	public int power_;

	public int[] soldiersRatio_;

	public bool[] neighborTable_;

	public int[] soldierAddition_;

	public int talker_;

	public int findedConquest_;

	public const int SOLDIERTYPE_SWORD = 0;

	public const int SOLDIERTYPE_BOW = 1;

	public const int SOLDIERTYPE_GUN = 2;

	public const int SOLDIERTYPE_CAVALRY = 3;

	public const int SOLDIERTYPE_END = 4;

	public static readonly string[] SOLDIERTYPENAMES;

	public static readonly string[] SOLDIERTYPENAMES_OMIT;

	public static readonly string[] SOLDIERTYPENAMES_LONG;

	public const int SOLDIER_ADD = 20;

	public int[] soldierUpCount_;

	public bool autoConnect_;

	public const int TYPE_VILLAGE = 0;

	public const int TYPE_DAIMYO = 1;

	public const int TYPE_ANIMAL = 2;

	public const int TYPE_IMPERIAL = 3;

	public const int TYPE_INDEPENDENT = 4;

	public const int TYPE_TOKUGAWA = 5;

	public const int FLAG_MOB = 1;

	private static int[] getAppearPosition_tmp;

	private static readonly int[][] IMPERIAL_CORPD_RND;

	public LordData()
	{
	}

	public LordData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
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

	public int GetSoldierPowerMax(int soldierType)
	{
		return 0;
	}

	public int GetSoldierPowerMaxLimit()
	{
		return 0;
	}

	public int GetWorldChip()
	{
		return 0;
	}

	public int GetSoldierUpCost(int soldierType)
	{
		return 0;
	}

	public bool CheckGetWinItem(int index)
	{
		return false;
	}

	public int GetMarchCost()
	{
		return 0;
	}

	public int GetMarchCost(int[] charas)
	{
		return 0;
	}

	public int GetMarchTime()
	{
		return 0;
	}

	public void UpdateSoldierRatio()
	{
	}

	public int GetRewardMoney()
	{
		return 0;
	}

	public int[] GetAppearPosition()
	{
		return null;
	}

	public bool CheckCorpsBattle()
	{
		return false;
	}

	public void ResetImperialCorps()
	{
	}

	public int[][] GetJoinCharacters()
	{
		return null;
	}

	public int[][] GetExecScript()
	{
		return null;
	}

	public int[][] GetWinScript()
	{
		return null;
	}

	public void UpdatePower()
	{
	}
}
