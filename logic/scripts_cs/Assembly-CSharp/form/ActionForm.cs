using battle;
using data;
using kairo.unity.graphics;
using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace form;

public class ActionForm : MyFormBase
{
	public const int STATE_WAR_READY = 0;

	public const int STATE_WAR_TURN = 1;

	public const int STATE_WAR = 2;

	public const int STATE_WAR_RESULT = 3;

	public int state_;

	private static readonly int[][] softLabels_;

	public const int BOTTOM_INFO_BAR = 114;

	public int VIEW_X;

	public int VIEW_Y;

	public int VIEW_W;

	public int VIEW_H;

	public int camX_;

	public int camY_;

	private const int CAMERA_SPACE = 90;

	public int frame_;

	public new int loopCounter_;

	public int mode_;

	private bool frameSkip_;

	private int fpsTotal_;

	private int fpsCount_;

	public const int FADE_NONE = -1;

	public const int FADE_IN = 0;

	public const int FADE_OUT = 1;

	private int fadeFrame_;

	private int fadeType_;

	internal int BASELINE;

	public Fighter[] system_managed_fighters_;

	public FastVector allFighters_;

	public FastVector[] fighters_;

	public FastVector flights_;

	public FastVector enemies_;

	public FastVector players_;

	public Fighter[] villagers_;

	public const int FIRST_POSITION = 60;

	private int fighterId_;

	public const int SCR_EVENT = 0;

	public const int SCR_WAIT = 1;

	public const int SCR_STATE = 2;

	public const int SCR_FADE_OUT = 3;

	public const int SCR_SPECIAL = 4;

	private FastVector script_;

	public LordData lord_;

	private int currentFighter_;

	private int currentFighterFrame_;

	public const int ACTION_ATTACK = 0;

	public const int ACTION_SKILL = 1;

	public const int ACTION_GUARD = 2;

	public const int ACTION_SNEAK_ATTACK = 3;

	public const int ACTION_SNEAK_HIDDEN = 4;

	public const int ACTION_ESCAPE = 5;

	public const int EFFID_DAMAGEPOINT = 0;

	public const int EFFID_MOTION = 1;

	public const int EFFID_DAMAGE = 2;

	public const int EFFID_EXPLOSION = 3;

	public const int EFFID_DUST = 4;

	public const int EFFID_TORCH = 5;

	public const int EFFID_POWER = 6;

	public const int EFFID_HEAL = 7;

	public const int EFFID_HEALPOINT = 8;

	public const int EFFID_TACTICS = 9;

	public const int EFFID_GUARD = 10;

	public const int EFFID_POWERUP = 11;

	public const int EFFID_SKILLICON = 12;

	public const int EFFID_SKILLNAME = 13;

	public FastVector effects_;

	public FastVector pop_;

	public int timeMax_;

	public int time_;

	public int startTimezone_;

	public int startDate_;

	public int date_;

	public int showDate_;

	public int lastTime_;

	public int lastTimeCount_;

	private const int CHIP_STGOBJ = 0;

	private const int CHIP_X = 1;

	private const int CHIP_Z = 2;

	private const int CHIP_H = 3;

	private const int CHIP_CHECK = 4;

	private const int CHIP_END = 5;

	private int[][] stageChips_;

	private const int BSP_WIDTH = 60;

	private int[][][] bspList_;

	private static int drawCheckCount_;

	private const int TIMEZONE_MORNING = 390;

	private const int TIMEZONE_NIGHT = 1110;

	public LordData[] warLords_;

	public int warMode_;

	public int[] doubleCameraX_;

	public int[] doubleCameraToX_;

	public int[] doubleCameraStartX_;

	public bool doubleCameraMode_;

	private bool warStatementFlag_;

	private bool warReadySkip_;

	public const int WARMODE_CAMERA_SPACE = 40;

	public const int WARMODE_TARGETCAMERA_SPACE = 60;

	public const int WARMODE_CAVARLYCAMERA_SPACE = 40;

	private static readonly int[] WARACTION_ORDER;

	public FastVector[][] warGrid_;

	public const int WARGRID_H = 10;

	public const int WARGRID_W = 10;

	public int warFrontLine_;

	public const int WARATTACK_TIME_MAX = 120;

	public int warAttackTime_;

	public int warAttackCount_;

	public const int WARCAVALRY_SPEED = 16;

	internal int cameraBeginLimit_;

	internal int cameraLastLimit_;

	public int[] warDamage_;

	public int[] warDamageFrame_;

	private int[][] soldierHpBegin_;

	private int[][] soldierHp_;

	private int[][] soldierPower_;

	private int[][] soldierPowerMax_;

	private int[][] soldierDamage_;

	private int[][] soldierDamageFrame_;

	private int[][] soldierPowerShow_;

	public int warWinner_;

	public int warTurn_;

	public const int WARTURN_MAX = 3;

	private Fighter[][] shotAsigarus_;

	private int[] shotAsigaruCamera_;

	public int lastGameWidth_;

	private int errLine_;

	internal int[][] POSITIONS;

	internal int[][] POSITIONS2;

	public int[][][] tacticsList_;

	public int[][][] tacticsTable_;

	public int[][] tacticsCurrent_;

	public int[][] tacticsFrame_;

	public int[][][] tacticsIconPosition_;

	public int[][] tacticePowerUpEffect_;

	public Fighter[] checkFighters_;

	public const int CINFOSTATE_NONE = 0;

	public const int CINFOSTATE_OPEN = 1;

	public const int CINFOSTATE_CLOSE = 2;

	public const int CINFOSTATE_SHOW = 3;

	public int corpsInfoState_;

	public int corpsInfoX_;

	public int corpsInfoY_;

	public int corpsInfoOpenFrame_;

	public int[][] corpsInfoSkills_;

	public int[][] corpsInfoFighters_;

	public const int CINFOFRAMELENGTH = 3;

	public int damageExplainFrame_;

	private StageData stage_;

	private int morningRatio_;

	private int sunsetRatio_;

	private int nightRatio_;

	private bool isMorning_;

	public int scale_;

	public int pinchScaleValue_;

	public const int PINCH_SACLE_PADDING = 40;

	public bool isBuildTrack_;

	public int buildDownX_;

	public int buildDownY_;

	public bool buildLock_;

	public int touchBuildDragFrame_;

	public bool touchSkip_;

	public bool touchCursorRevision_;

	internal FastVector touchCameraPoint_;

	private Balloon[] nameBalloon_;

	private Balloon[] forceBalloon_;

	private int y1_;

	private bool clipFlag;

	private bool clipFlag2;

	private static long proTime_;

	private static long drawTime_;

	private static long showDrawTime_;

	internal int[] getGrid_result;

	private static int[] updateTactics_list;

	private static FastVector updateTactics_result;

	private static int[] getFormationPosition_tmp;

	private int[] getScaleRange_tmp;

	public override string ToString()
	{
		return null;
	}

	public ActionForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void InitBalloon()
	{
	}

	private void DrawBalloonName(Graphics g, int index, string name, int x, int y, int width)
	{
	}

	private void DrawBalloonForce(Graphics g, int index, string name, int x, int y, int width)
	{
	}

	private void InitOffscreen(Graphics g)
	{
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool RenderGameScreenB(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private void DrawWorld_(Graphics g)
	{
	}

	private void UpdateOffscreen(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	private bool WarUpdate()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public void _draw(Graphics g)
	{
	}

	private void DrawInfo(Graphics g)
	{
	}

	private void DrawStatus(Graphics g, int x, int y, int w, int h, LordData lord, int current, int soldierType, bool offscreen)
	{
	}

	private void DrawWorld(Graphics g, int camX, int camY, int viewX, int viewY, int viewWidth, int viewHeight)
	{
	}

	private void MakeZObjects(int camX, int camY, int viewX, int viewY, int viewWidth, int viewHeight, Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public void ChangeState(int state)
	{
	}

	public void SetStateSoftLabel()
	{
	}

	public void SetStateSoftLabel(int state)
	{
	}

	public void AddFighter(Fighter human)
	{
	}

	public void RemoveFighter(Fighter human)
	{
	}

	public Fighter GetHead()
	{
		return null;
	}

	public Fighter GetHead(bool scriptEmptyOnly)
	{
		return null;
	}

	public Fighter GetEnd()
	{
		return null;
	}

	public Fighter GetEnd(bool scriptEmptyOnly)
	{
		return null;
	}

	public Fighter GetHeadEnemy()
	{
		return null;
	}

	public Fighter GetHeadEnemy(bool scriptEmptyOnly)
	{
		return null;
	}

	public Fighter GetEndEnemy()
	{
		return null;
	}

	public Fighter GetEndEnemy(bool scriptEmptyOnly)
	{
		return null;
	}

	public Fighter GetFighter(int id)
	{
		return null;
	}

	internal bool CheckPlayerCommand()
	{
		return false;
	}

	public void AddEffectDamagePoint(int x, int y, int depth, int damage, bool critical)
	{
	}

	public void AddEffectDamagePoint(int x, int y, int depth, int damage, bool critical, int frame)
	{
	}

	public void AddEffectMotion(int x, int y, int depth, int seb, int[] frames, int speed)
	{
	}

	public void AddEffectDamage(int x, int y, int depth, int seb)
	{
	}

	public void AddEffectExplosion(int x, int y, int depth, int seb)
	{
	}

	public void AddEffectDust(int x, int y, int depth, int seb)
	{
	}

	public void AddEffecTorcht(int x, int y, int depth, int seb, int h)
	{
	}

	public void AddEffectPower(int x, int y, int w, int frame)
	{
	}

	public void AddEffectHeal(int fighterId)
	{
	}

	public void AddEffectHealPoint(int x, int y, int depth, int heal)
	{
	}

	public void AddEffectTactics(int x, int y, int icon, int frame, int vx, int vy)
	{
	}

	public void AddEffectGuard(int fighterId)
	{
	}

	public void AddEffectPowerUp(int fighterId, int seb, int frame)
	{
	}

	public void AddEffectSkillIcon(int fighterId, int frame, int skillIcon)
	{
	}

	public void AddEffectSkillName(int fighterId, int frame, int name)
	{
	}

	public Flight ShotFlight(Fighter shooter, int model, float x, float y, float h, int toDir, Fighter target, int offense, bool critical)
	{
		return null;
	}

	private void SetTime(int time)
	{
	}

	private bool CheckMorning()
	{
		return false;
	}

	private bool CheckMorning(int date)
	{
		return false;
	}

	public bool CheckFlight()
	{
		return false;
	}

	private bool CheckWarMode()
	{
		return false;
	}

	private void SetWarActionGroup(int order)
	{
	}

	internal int[] GetGrid(int x, int z)
	{
		return null;
	}

	internal int GetGridX(int x)
	{
		return 0;
	}

	internal int GetGridZ(int z)
	{
		return 0;
	}

	public void Damage(Fighter fighter, int value)
	{
	}

	public void Heal(Fighter fighter, int value)
	{
	}

	public Fighter Death(Fighter fighter)
	{
		return null;
	}

	public Fighter GetFighter(int side, int xi, int yi)
	{
		return null;
	}

	internal void SetWarTime(int turn)
	{
	}

	internal void UpdateTactics()
	{
	}

	internal int[] UpdateTactics(int lord, int soldierType)
	{
		return null;
	}

	private void ErasePet()
	{
	}

	private void ResetFormation()
	{
	}

	private FastVector GetFormationRanks(FastVector fighters)
	{
		return null;
	}

	private Fighter GetFrontFighter(Fighter fighter, int range, int beginGridY, int lastGridY)
	{
		return null;
	}

	private Fighter GetFrontFighter(Fighter fighter, int range, int beginGridY, int lastGridY, int type)
	{
		return null;
	}

	public void Retire()
	{
	}

	public void AddCommandAttack(Fighter fighter, bool counterAttack)
	{
	}

	public void AddCommandAttack(Fighter fighter, bool counterAttack, bool longReachStrike)
	{
	}

	internal void DrawCorpsInfo(Graphics g)
	{
	}

	public void ClearScript()
	{
	}

	public void AddCommandWait(int wait)
	{
	}

	public void AddCommandEvent(int evtId)
	{
	}

	public void AddCommandState(int state)
	{
	}

	public void AddCommandFadeOut()
	{
	}

	public void AddCommandSpecial(int[] arg)
	{
	}

	public void Script()
	{
	}

	public int GetRoadIndex(int pos)
	{
		return 0;
	}

	public int[] GetRoad(int pos)
	{
		return null;
	}

	public int[] GetFormationPosition(int xi, int yi, int dir)
	{
		return null;
	}

	public int[] GetFormationPosition(int xi, int yi, int dir, int lines)
	{
		return null;
	}

	public int[] GetFormationPosition(int xi, int yi, int dir, int lines, int percent)
	{
		return null;
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}

	public void OnTouchCamera(int type, int v, TouchEvent e)
	{
	}

	private int[] GetScaleRange()
	{
		return null;
	}

	private int GetScaleMin()
	{
		return 0;
	}

	private int GetScaleMax()
	{
		return 0;
	}

	private void SetScale(int scale)
	{
	}

	public int GetGameWidth()
	{
		return 0;
	}

	public int GetGameHeight()
	{
		return 0;
	}

	public int GetViewOffsetX()
	{
		return 0;
	}

	public int GetViewOffsetY()
	{
		return 0;
	}

	public bool CheckFrameSkip()
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
