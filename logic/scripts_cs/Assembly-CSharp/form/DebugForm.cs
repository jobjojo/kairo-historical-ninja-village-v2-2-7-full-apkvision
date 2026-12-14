using battle;
using java.util;
using kairo.unity.ui;
using main;

namespace form;

public class DebugForm : MyFormBase
{
	private class TalkObject
	{
		public bool data_;

		public int chara_;

		public string text_;

		public string arg_;

		public string key_;
	}

	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private int select_;

	private const int STATE_MAIN = 0;

	private const int STATE_CHARA = 1;

	private const int STATE_BODY = 2;

	private const int STATE_ACTION = 3;

	private const int STATE_SKILL = 4;

	private int state_;

	private int frame_;

	private int chara_;

	private int fukidashi_;

	private int[] charaList_;

	private int[][] headList_;

	private int[][] bodyList_;

	public int wait_;

	public string text_;

	private int scrollValue_;

	private int select2_;

	private bool all_;

	private string keyValue_;

	private int keyWait_;

	private int headIndex_;

	private int bodyIndex_;

	private int color_;

	private int[] actionCharas_;

	private int[][] actionEquips_;

	private int[] actionBaseMotions_;

	private int[] actionActionMotions_;

	private int actionSelect_;

	private Fighter actionFighter_;

	private int actionCharaIndex_;

	private int[] actionEquipIndex_;

	private int actionBaseIndex_;

	private int actionActionIndex_;

	private bool actionRun_;

	private int[] actionStructIndex_;

	private int[][] actionStructList_;

	private int[][] charaEquipBackup_;

	private Fighter pet_;

	public Vector effect_;

	public Vector flight_;

	internal int CHARA_X;

	internal int CHARA_Y;

	private int mode_;

	private static int[] confirm_;

	private static int[] NT_confirm_;

	private int lordEnemyEvent;

	public Vector talks_;

	public static int bkSize;

	internal string[][] GetText()
	{
		return null;
	}

	public DebugForm()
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

	private void ChangeActionEquip()
	{
	}

	private void ChangeActionCharacter()
	{
	}

	private void UpdateActionMotion()
	{
	}

	public override void Draw(Graphics g)
	{
	}

	public void DrawHuman(Graphics g, int xi, int yi, int seb, int frame, int chara)
	{
	}

	public void DrawHuman(Graphics g, int x, int y, int sebId, int frame, int body, int head)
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

	public override bool CheckMainWindow()
	{
		return false;
	}

	private void ShowText(string str)
	{
	}

	public static void PushFontSize(Graphics g, int size, int Lan)
	{
	}

	public static void BackFontSize(Graphics g)
	{
	}

	public override int GetTouchValue(int type, int index)
	{
		return 0;
	}

	public override void SetTouchValue(int type, int value)
	{
	}
}
