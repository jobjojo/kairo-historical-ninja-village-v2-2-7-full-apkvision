namespace data;

public class EquipImageData : BaseData
{
	public string tag_;

	public int resource_;

	public int image_;

	public int chimpanOffset_;

	public bool replace_;

	public int depthBase_;

	public int depthOffset_;

	public const int FLAG_HEADGEAR = 1;

	public EquipImageData()
	{
	}

	public EquipImageData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}
}
