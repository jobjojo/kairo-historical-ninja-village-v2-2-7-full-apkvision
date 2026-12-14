namespace data;

public class MotionData : BaseData
{
	public int motionType_;

	public string sebFile_;

	public int seb_;

	public int wait_;

	public const int FLAG_EFFECT = 1;

	public const int FLAG_DROW = 2;

	public int[] motionSpeed_;

	public int[][] motionFrames_;

	public int[] motionMaxFrame_;

	public int[] attackFrame_;

	public string effectSebFile_;

	public int effectSeb_;

	public int[] effectSpeed_;

	public int[][][] effectFrames_;

	public const int POSTURE_STAND = 0;

	public const int POSTURE_SIT = 1;

	public const int POSTURE_RIDE = 2;

	public const int POSTURE_END = 3;

	public void NewGame()
	{
	}
}
