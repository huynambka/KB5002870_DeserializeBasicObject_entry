namespace AngleSharp.Css.Values;

internal sealed class TranslateTransform : ITransform
{
	private readonly Length _x;

	private readonly Length _y;

	private readonly Length _z;

	public Length Dx => _x;

	public Length Dy => _y;

	public Length Dz => _z;

	internal TranslateTransform(Length x, Length y, Length z)
	{
		_x = x;
		_y = y;
		_z = z;
	}

	public TransformMatrix ComputeMatrix()
	{
		float tx = _x.ToPixel();
		float ty = _y.ToPixel();
		float tz = _z.ToPixel();
		return new TransformMatrix(1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f, tx, ty, tz, 0f, 0f, 0f);
	}
}
