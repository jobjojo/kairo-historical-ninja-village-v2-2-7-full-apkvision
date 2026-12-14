using java.io;

namespace data;

public class SkillData : BaseData
{
	public string name_;

	public int type_;

	public int icon_;

	public int[] data_;

	public int motion_;

	public string explain_;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_FORCE = 2;

	public const int FLAG_POWERUP = 4;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int TYPE_OFFENSE_UP = 0;

	public const int TYPE_DEFENSE_UP = 1;

	public const int TYPE_ATTACK = 2;

	public const int TYPE_SHOOT = 3;

	public const int TYPE_VOID_ARROW = 4;

	public const int TYPE_VOID_BULLET = 5;

	public const int TYPE_VOID_FLIGHT = 6;

	public const int TYPE_OFFENSE_TACTICS = 7;

	public const int TYPE_GUARD_SWORD = 8;

	public const int TYPE_GUARD_BOW = 9;

	public const int TYPE_GUARD_GUN = 10;

	public const int TYPE_GUARD_CAVALRY = 11;

	public const int TYPE_CARRY = 12;

	public const int TYPE_DOG_RUN = 14;

	public SkillData()
	{
	}

	public SkillData(int no, string src)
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
}
