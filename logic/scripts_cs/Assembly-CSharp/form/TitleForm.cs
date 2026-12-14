using java.util;
using kairo.unity.surface;
using kairo.unity.ui;

namespace form;

public class TitleForm : MyFormBase
{
	private const int STATE_MENU = 0;

	private const int STATE_SAVESLOT = 1;

	private int state_;

	private static readonly int[][] softLabels_;

	private const int MENU_START = 0;

	private const int MENU_RANKING = 1;

	private const int MENU_END = 2;

	private int selMenu_;

	private int POUND_PRESS_CNT;

	private bool STAR;

	private int selectSaveType_;

	private int selectSave_;

	private int currentSave_;

	internal static readonly int OBJP_TYPE;

	internal static readonly int OBJP_X;

	internal static readonly int OBJP_Y;

	internal static readonly int OBJP_SEB;

	internal static readonly int OBJP_FRAME;

	internal static readonly int OBJP_INDEX;

	internal static readonly int OBJP_WAIT;

	internal static readonly int OBJP_COUNT;

	internal static readonly int OBJP_END;

	internal static readonly int OBJTYPE_TITLE;

	private Vector objects_;

	private int logoFrame_;

	private int camX_;

	private SubForm newGameDialog_;

	private string[] title;

	private string ver_;

	internal int frame_;

	internal int x_;

	internal int y_;

	internal long[] time_;

	public override string ToString()
	{
		return null;
	}

	public TitleForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	private void ContinueGame()
	{
	}

	private void NewGame()
	{
	}

	public override void Draw(Graphics g)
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

	private void ChangeState(int state)
	{
	}

	private int[] AddTitleObj(int type, int x, int y, int seb, int frame, int index, int wait, int count)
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

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool OnTouchEvent(TouchEvent e)
	{
		return false;
	}
}
