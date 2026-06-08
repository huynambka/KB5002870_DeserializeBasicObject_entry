namespace AngleSharp.Css.Values;

public struct GradientStop
{
	private readonly Color _color;

	private readonly Length _location;

	public Color Color => _color;

	public Length Location => _location;

	public GradientStop(Color color, Length location)
	{
		_color = color;
		_location = location;
	}
}
