namespace data;

public class EventData : BaseData
{
	public const int TYPE_SYSTEM = 0;

	public const int TERM_NG = 0;

	public const int TERM_MONEY = 1;

	public const int TERM_EVENT = 2;

	public const int TERM_YEAR = 3;

	public const int TERM_MONTH = 4;

	public const int TERM_WEEK = 5;

	public const int TERM_FIND_CHARACTER = 6;

	public const int TERM_BUILD = 7;

	public const int TERM_LORD = 8;

	public const int TERM_MISSION = 9;

	public const int TERM_POINT = 10;

	public const int TERM_CONQUEST = 11;

	public const int TERM_GOODS_MAKES = 12;

	public const int TERM_GOODS_SALES = 13;

	public const int TERM_TECK = 14;

	public const int TERM_ITEM = 15;

	public const int TERM_CORPS = 16;

	public const int TERM_FREELORD = 17;

	public const int TERM_SPECIAL = 18;

	public const int SCR_MONEY = 0;

	public const int SCR_EVENT = 1;

	public const int SCR_TALK = 2;

	public const int SCR_NEWS = 3;

	public const int SCR_EVTMSG = 4;

	public const int SCR_DELAY = 5;

	public const int SCR_WAIT = 6;

	public const int SCR_FLAG_ON = 7;

	public const int SCR_FLAG_OFF = 8;

	public const int SCR_ITEM = 9;

	public const int SCR_CHARACTER = 10;

	public const int SCR_BUILD = 11;

	public const int SCR_RUN = 12;

	public const int SCR_POINT = 13;

	public const int SCR_CAPTURE = 14;

	public const int SCR_VILLAGER = 15;

	public const int SCR_RESEARCH = 16;

	public const int SCR_CORPS = 17;

	public const int SCR_TERRITORY_TICKET = 18;

	public const int SCR_LEADERSHIP = 19;

	public const int SCR_TECK = 20;

	public const int SCR_LORD = 21;

	public const int SCR_SALE = 22;

	public const int SCR_SOLDIERUP = 23;

	public const int SCR_LORD_EVENT = 24;

	public const int SCR_SPECIAL_TALK = 25;

	public const int SCR_SPECIAL = 26;

	public int type_;

	public int timing_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public static string[] stringTable_;

	public EventData()
	{
	}

	public EventData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public static int[][] ReadScript(string source)
	{
		return null;
	}

	public static bool CheckScript(int[][] script, int scrId)
	{
		return false;
	}

	public static int Search(EventData[] events, int id)
	{
		return 0;
	}

	public static void LoadStringTable(string src)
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
}
