using java.io;
using java.util;

namespace data;

public class TerritoryData : BaseData
{
	public string name_;

	public int ruler_;

	public int lord_;

	public int cost_;

	public int timing_;

	public int[][] termsScript_;

	public int[][] findsScript_;

	public int[][] execsScript_;

	public string explain_;

	public Vector mapchips_;

	public Vector neighborMapchips_;

	public int area_;

	public int[][] outlines_;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_INIT_SELF = 2;

	public const int FLAG_PUBLIC = 4;

	public const int FLAG_CAPTURE = 8;

	public const int FLAG_VILLAGE = 16;

	public const int FLAG_BATTLE = 32;

	public const int PURCHASE_NUM = 0;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_OCCUPY = 2;

	public const int STATE_PUBLIC = 3;

	public int state_;

	public bool new_;

	public bool capture_;

	public int[] center_;

	public int[] rect_;

	public const int CATEGORY_ITEM = 0;

	public const int CATEGORY_WEAPON = 1;

	public const int CATEGORY_ARMOR = 2;

	public const int CATEGORY_BUILD = 3;

	public const int CATEGORY_MATERIAL = 4;

	public const int CATEGORY_GOODS = 5;

	public const int CATEGORY_ETC = 6;

	public TerritoryData()
	{
	}

	public TerritoryData(string src)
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

	public bool CheckVisible()
	{
		return false;
	}

	public void UpdateCenter()
	{
	}

	public void UpdateNeighborMapChips()
	{
	}

	public void UpdateOutline()
	{
	}
}
