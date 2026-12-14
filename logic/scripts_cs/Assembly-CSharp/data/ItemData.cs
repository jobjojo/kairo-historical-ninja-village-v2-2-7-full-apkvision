using java.io;

namespace data;

public class ItemData : BaseData
{
	public string name_;

	public int category_;

	public int icon_;

	public int image_;

	public int firstStock_;

	public int firstPrice_;

	public int labTimeMax_;

	public int labCost_;

	public int[][] labScript_;

	public int[] purchaseData_;

	public int purchaseRaise_;

	public int[][] purchaseScript_;

	public int productTime_;

	public int[] productFacility_;

	public int[][] productMaterial_;

	public int[] saleFacility_;

	public int armsType_;

	public int shot_;

	public int attackCount_;

	public int throwOffense_;

	public int length_;

	public int[] strikeMotionRatio_;

	public int targetSide_;

	public int targetRange_;

	public int targetReach_;

	public int[] equipImages_;

	public int[] equipStatus_;

	public int[] equipSpecial_;

	public int equipTerm_;

	public int[][] data_;

	public int timing_;

	public int[][] termsScript_;

	public int[][] findsScript_;

	public int[][] execsScript_;

	public string explain_;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_NINJA = 2;

	public const int FLAG_SHEATH_EMPTY = 4;

	public const int FLAG_SHOP = 8;

	public const int FLAG_DEFAULT_GOODS = 16;

	public const int FLAG_BAT = 32;

	public const int FLAG_BACK = 64;

	public const int FLAG_TAKE = 128;

	public const int FLAG_KAIRO_ARMOR = 256;

	public const int FLAG_KAIRO_NINJA = 512;

	public const int PURCHASE_NUM = 0;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public const int STATE_RESEARCH = 2;

	public const int STATE_COMPLETE = 3;

	public int state_;

	public int saleNum_;

	public int buyNum_;

	public int price_;

	public int stock_;

	public int goodsMakes_;

	public int goodsSales_;

	public bool new_;

	public bool infinitySale_;

	public const int CATEGORY_ITEM = 0;

	public const int CATEGORY_ARMS = 1;

	public const int CATEGORY_HELM = 2;

	public const int CATEGORY_ARMOR = 3;

	public const int CATEGORY_SPECIAL = 4;

	public const int CATEGORY_MATERIAL = 6;

	public const int CATEGORY_GOODS = 7;

	public const int CATEGORY_BUILD = 8;

	public const int CATEGORY_ETC = 9;

	public static readonly string[] CATEGORYNAMES;

	public const int EQUIP_HP = 0;

	public const int EQUIP_STR = 1;

	public const int EQUIP_SHT = 2;

	public const int EQUIP_WRK = 3;

	public const int EQUIP_OFFENSE = 4;

	public const int EQUIP_DEFENSE = 5;

	public const int EQUIP_SEARCH = 6;

	public static readonly int[] EQUIPORDER_ARMS;

	public static readonly int[] EQUIPORDER_ARMORS;

	public const int ARMSTYPE_HAND = 0;

	public const int ARMSTYPE_SWORD = 1;

	public const int ARMSTYPE_SPEAR = 2;

	public const int ARMSTYPE_BOW = 3;

	public const int ARMSTYPE_GUN = 4;

	public static readonly string[] ARMSTYPENAME;

	public const int EQUIPSPECIAL_THROW = 0;

	public const int EQUIPSPECIAL_PET = 1;

	public const int EQUIPSPECIAL_HEAL = 2;

	public const int EQUIPTERM_HUMAN = 1;

	public const int EQUIPTERM_ANIMAL = 2;

	public const int EQUIPTERM_MALE = 4;

	public const int EQUIPTERM_FEMALE = 8;

	public static readonly int[] EQUIPARMS_STATUS;

	public static readonly int[] EQUIPAROMOR_STATUS;

	public ItemData()
	{
	}

	public ItemData(int no, string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void ChangeState(int state, bool delay)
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

	public int GetIcon()
	{
		return 0;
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

	public void Find(bool delay)
	{
	}

	public int GetProductMaterialTotal()
	{
		return 0;
	}

	public int GetEquipPosition()
	{
		return 0;
	}

	public int GetSymbolSeb()
	{
		return 0;
	}

	public bool CheckEquip()
	{
		return false;
	}

	public bool CheckEquipTerm(int bits)
	{
		return false;
	}

	public void RaisePrice()
	{
	}

	public bool CheckStock()
	{
		return false;
	}
}
