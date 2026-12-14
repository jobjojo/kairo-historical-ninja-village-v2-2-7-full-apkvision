using main;

namespace data;

public class BaseData
{
	internal static AppData apdat_;

	public int id_;

	public int flag_;

	public bool read_;

	public bool Check(int bit)
	{
		return false;
	}

	public virtual int GetTiming()
	{
		return 0;
	}

	public virtual bool CheckTerm()
	{
		return false;
	}

	public virtual bool CheckNotFind()
	{
		return false;
	}
}
