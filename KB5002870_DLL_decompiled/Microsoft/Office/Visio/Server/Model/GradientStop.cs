namespace Microsoft.Office.Visio.Server.Model;

internal sealed class GradientStop : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(GradientStop), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ColorProperty = MetaProperty.Register(0, "Color", typeof(Color), MetaTypeId, new PropertyMetadata(new TColor(Color.FromRgb(255, 255, 255))));

	public static readonly MetaProperty ColorTransparencyProperty = MetaProperty.Register(1, "ColorTrans", typeof(double), MetaTypeId);

	public static readonly MetaProperty PositionProperty = MetaProperty.Register(2, "Position", typeof(double), MetaTypeId);

	public Color Color
	{
		get
		{
			return GetColorValue(ColorProperty);
		}
		set
		{
			SetValue(ColorProperty, value);
		}
	}

	public double ColorTransparency
	{
		get
		{
			return GetDoubleValue(ColorTransparencyProperty);
		}
		set
		{
			SetValue(ColorTransparencyProperty, value);
		}
	}

	public double Position
	{
		get
		{
			return GetDoubleValue(PositionProperty);
		}
		set
		{
			SetValue(PositionProperty, value);
		}
	}

	private GradientStop(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new GradientStop(entry);
	}
}
