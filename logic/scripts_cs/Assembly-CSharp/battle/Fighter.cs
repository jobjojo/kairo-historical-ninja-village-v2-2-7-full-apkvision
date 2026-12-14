using data;
using kairo.unity.util;
using main;

namespace battle;

public class Fighter
{
	private static AppData apdat_;

	public const int TYPE_PLAYER = 0;

	public const int TYPE_NPC = 1;

	public const int TYPE_PET = 2;

	public const int TYPE_END = 3;

	public int id_;

	public int chara_;

	public int type_;

	public float x_;

	public float z_;

	public int xi_;

	public int yi_;

	public float oldH_;

	public float h_;

	public float vx_;

	public float vz_;

	public float vh_;

	public int[] equip_;

	public int hp_;

	public int dir_;

	public int frame_;

	public float speed_;

	public float maxSpeed_;

	public int flag_;

	public Fighter partner_;

	public bool warMode_;

	public float battleX_;

	public float battleZ_;

	public int searchChara_;

	public int searchTime_;

	public int posture_;

	public bool draw_;

	public int tmp_;

	public const int FLAG_DROW = 1;

	public const int FLAG_CAUTION = 2;

	public const int FLAG_TORCH = 4;

	public const int FLAG_DUMMY = 8;

	public int soldierType_;

	public int warOffense_;

	public int warOffenseMax_;

	public int dustFrame_;

	public bool counterAttack_;

	public int flagNo_;

	public int back_;

	public int gridXi_;

	public int gridYi_;

	public int specialEquipNum_;

	public bool check_;

	public int[][] paintInfo_;

	public int paintNum_;

	public int paintCalcOffsetX_;

	public int paintCalcOffsetY_;

	public int paintX_;

	public int paintY_;

	public int[] pet_;

	public const int SCR_MOVE = 0;

	public const int SCR_ROTATE = 1;

	public const int SCR_STATE = 2;

	public const int SCR_REMOVE = 3;

	public const int SCR_WAIT = 4;

	public const int SCR_APPEAR = 5;

	public const int SCR_FLAG = 6;

	public const int SCR_FLAG_ON = 7;

	public const int SCR_FLAG_OFF = 8;

	public const int SCR_DROW = 9;

	public const int SCR_PUT = 10;

	public const int SCR_ATTACK = 11;

	public const int SCR_SKILL = 12;

	public const int SCR_DAMAGE = 13;

	public const int SCR_INTERRUPT = 14;

	public const int SCR_HEAD = 15;

	public const int SCR_SEARCH = 16;

	public const int SCR_FUKIDASHI = 17;

	public const int SCR_POSTURE = 18;

	public const int SCR_RELOAD = 19;

	public const int SCR_CHARGE = 20;

	public const int SCR_ACTCLEAR = 21;

	public const int SCR_GUARD = 22;

	public const int SCR_HEAL = 23;

	public const int SCR_CHANT = 24;

	public FastVector script_;

	private int insertScriptIndex_;

	public const int STATE_NORMAL = 0;

	public const int STATE_REMOVED = 1;

	public const int STATE_HIDE = 2;

	public const int STATE_DOWN = 3;

	public const int STATE_SNEAK = 4;

	public const int STATE_SNEAK_HIDE = 5;

	public const int STATE_ARREST = 6;

	public int state_;

	public int actType_;

	public int actSkill_;

	public int actTarget_;

	private int effectFrame_;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public int fukidashiDelay_;

	public const int FUKIDASHI_HEIGHT = 25;

	public bool skillPossible_;

	public bool skillUsing_;

	public int skillCount_;

	public int skillFrame_;

	private static int[] PAINT_INITIALIZE;

	public Fighter()
	{
	}

	public Fighter(int type, int chara)
	{
	}

	public void Init(int type, int chara)
	{
	}

	public void Control()
	{
	}

	public bool Update()
	{
		return false;
	}

	public bool Move()
	{
		return false;
	}

	public int GetAltitudeHeight()
	{
		return 0;
	}

	public int GetRideAltitude()
	{
		return 0;
	}

	public void UpdatePaintInfo(int offsetX, int offsetY)
	{
	}

	private int[] AddPaintInfo()
	{
		return null;
	}

	public Character GetCharacter()
	{
		return null;
	}

	public void ChangeState(int state)
	{
	}

	public bool Script()
	{
		return false;
	}

	public int[] GetFirstScript()
	{
		return null;
	}

	public int SearchScript(int id)
	{
		return 0;
	}

	public void ClearScript()
	{
	}

	public void AddCommandMove(int x, int y)
	{
	}

	public void AddCommandMove(int x, int y, int rapid)
	{
	}

	public void AddCommandMove(int x, int y, int rapid, int moveType, int moveTypeArg)
	{
	}

	public void AddCommandCharge(int x, int y, int rapid, int moveType, int moveTypeArg, bool enable)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandState(int state, bool init)
	{
	}

	public void AddCommandRemove()
	{
	}

	public void AddCommandWait(int wait, bool stopAnimation)
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandInterrupt(int wait, bool stopAnimation, int value)
	{
	}

	public void AddCommandRotate(int dir)
	{
	}

	public void AddCommandAppear()
	{
	}

	public void AddCommandFlag(int flag)
	{
	}

	public void AddCommandFlagOn(int bits)
	{
	}

	public void AddCommandFlagOff(int bits)
	{
	}

	public void AddCommandDrow()
	{
	}

	public void AddCommandPut()
	{
	}

	public void AddCommandAttack(int action)
	{
	}

	public void AddCommandAttack(int action, int wait)
	{
	}

	public void AddCommandAttack(int action, bool critical)
	{
	}

	public void AddCommandAttack(int action, int wait, bool critical)
	{
	}

	public void AddCommandSkill(int action, int skill)
	{
	}

	public void AddCommandSkill(int action, int skill, int wait)
	{
	}

	public void AddCommandDamage()
	{
	}

	public void AddCommandDamage(int length)
	{
	}

	public void AddCommandHead(int to, int wait)
	{
	}

	public void AddCommandSearch(int id)
	{
	}

	public void AddCommandPosture(int posture)
	{
	}

	public void AddCommandReload()
	{
	}

	public void AddCommandActionClear()
	{
	}

	public void AddCommandGuard(int length)
	{
	}

	public void AddCommandHeal(int heal)
	{
	}

	public void AddCommandChant(int length)
	{
	}

	public void AddCommand(int[] script)
	{
	}

	public bool Move(float x, float z, float rapid)
	{
		return false;
	}

	public int GetDirect(int x1, int z1, int x2, int z2)
	{
		return 0;
	}

	public bool Check(int bit)
	{
		return false;
	}

	public int GetStatus(int status)
	{
		return 0;
	}

	public int GetGuardRatio()
	{
		return 0;
	}

	public int GetArmsType()
	{
		return 0;
	}

	public int Damage(int offense, bool critical, bool se, Fighter formFighter, Flight fromFlight)
	{
		return 0;
	}

	public int Damage(int offense, bool critical, bool se, bool motion, Fighter fromFighter, Flight fromFlight)
	{
		return 0;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public void SetFukidashi(int id, int time, int delay)
	{
	}

	public void SetFukidashi(int id, int time, bool draw)
	{
	}

	public int GetBodyFrame(int motionId, int frame)
	{
		return 0;
	}

	public int GetBodyFrame(int motionId, int frame, int speed)
	{
		return 0;
	}

	public int GetBodyFrame(int motionId, int frame, int speed, int posture)
	{
		return 0;
	}

	public int GetMotionLength(int motionId)
	{
		return 0;
	}

	public int GetMotionLength(int motionId, int speed)
	{
		return 0;
	}

	public int ConvertMotion(int motionId)
	{
		return 0;
	}

	public int ConvertPosture(int motionId)
	{
		return 0;
	}

	public int ConvertPosture(int motionId, int posture)
	{
		return 0;
	}

	public bool CheckRideOn()
	{
		return false;
	}

	public ItemData GetEquip(int equipNo)
	{
		return null;
	}

	public int GetReach()
	{
		return 0;
	}

	public void ThrowTorch()
	{
	}

	public bool CheckCompatibleReach()
	{
		return false;
	}

	public bool CheckShortRange()
	{
		return false;
	}

	public int GetDurability()
	{
		return 0;
	}

	public int CalcTargetOffense(Fighter target, int offense)
	{
		return 0;
	}

	public bool UseActiveSkill()
	{
		return false;
	}

	public SkillData GetSkill()
	{
		return null;
	}

	public int GetSkillType()
	{
		return 0;
	}

	public int[] GetTacticsSkills()
	{
		return null;
	}

	private void MotionEffect(int motion, int frame)
	{
	}

	public void Heal(int v)
	{
	}

	public void Dispose()
	{
	}
}
