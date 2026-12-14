using System;
using java.lang;
using java.util;
using kairo.unity.ui;
using main;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private new AppData apdat_;

	private new Canvas canvas_;

	private new FormManager formMan_;

	private const int WAIT = 4;

	private int frame_;

	private int loop_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private int finishAnimFrame_;

	private int preFinishState_;

	private byte[] regist_;

	private new SubForm dialog_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private const int RESLOAD_SEB_LOAD = 0;

	private const int RESLOAD_SEB_BG = 1;

	private const int RESLOAD_SEB_SCROLL = 2;

	private const int RESLOAD_SEB_MINAKO = 3;

	private const int RESLOAD_SEB_SHURIKEN = 4;

	private const int RESLOAD_SEB_EFFECT = 5;

	private ResourceManager resLoad_;

	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private int state_;

	public static bool verStringFlag;

	private static readonly int[][] softLabels_;

	private static object[] classes_;

	private static Vector classLoad_;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void Init2()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public void SmartBeginPaint(Graphics g)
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

	public void LoadBox(Graphics g, string str, int cnt, int num)
	{
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	public void Run()
	{
	}

	public void Load()
	{
	}

	private void ClassLoad()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
