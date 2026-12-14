namespace data;

public class MotionSetData : BaseData
{
	public string name_;

	public MotionData[][] motions_;

	public const int MOTIONTYPE_HAND = 0;

	public const int MOTIONTYPE_SWORD = 1;

	public const int MOTIONTYPE_SPEAR = 2;

	public const int MOTIONTYPE_BOW = 3;

	public const int MOTIONTYPE_GUN = 4;

	public const int MOTIONTYPE_ANIMAL = 5;

	public const int MOTIONTYPE_DOG = 6;

	public const int MOTIONTYPE_FROG = 7;

	public const int MOTIONTYPE_HORSE = 8;

	public const int MOTIONTYPE_BIRD = 9;

	public const int MOTIONTYPE_END = 10;

	public const int FLAG_LOOP = 1;

	public const int FLAG_ATTACK = 2;

	public const int FLAG_SHOT = 4;

	public MotionSetData()
	{
	}

	public MotionSetData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}
}
