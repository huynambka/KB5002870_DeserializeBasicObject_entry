namespace AngleSharp.Css.Values;

public sealed class CubicBezierTimingFunction : ITimingFunction
{
	private readonly float _x1;

	private readonly float _y1;

	private readonly float _x2;

	private readonly float _y2;

	public float X1 => _x1;

	public float Y1 => _y1;

	public float X2 => _x2;

	public float Y2 => _y2;

	public CubicBezierTimingFunction(float x1, float y1, float x2, float y2)
	{
		_x1 = x1;
		_y1 = y1;
		_x2 = x2;
		_y2 = y2;
	}
}
