namespace battle;

public class Flight
{
	public Fighter shooter_;

	public int modelId_;

	public float x_;

	public float z_;

	public float h_;

	public float vx_;

	public float vh_;

	public float vz_;

	public int toDir_;

	public int mode_;

	public int frame_;

	public Fighter target_;

	public int offense_;

	public bool critical_;

	public float speed_;

	public float qx_;

	public float qz_;

	public float qh_;

	public float sx_;

	public float sh_;

	public float sz_;

	public float targetDiatance_;

	public float targetX_;

	public float targetZ_;

	public float gravity_;

	public bool collision_;

	public int bound_;

	public bool track_;

	public const float G = 0.25f;

	public Flight(Fighter shooter, int modelId, float x, float z, float h, int toDir, Fighter target, int offense, bool critical)
	{
	}

	public Flight(Fighter shooter, int modelId, float x, float z, float h, int toDir, Fighter target, int offense, bool critical, float speed)
	{
	}

	public void Update()
	{
	}
}
