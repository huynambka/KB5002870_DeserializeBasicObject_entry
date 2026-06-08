namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TextBlockXForm : MetaObject
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(TextBlockXForm), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty PinXProperty = MetaProperty.Register(0, "TxtPinX", typeof(double), MetaTypeId);

	public static readonly MetaProperty PinYProperty = MetaProperty.Register(1, "TxtPinY", typeof(double), MetaTypeId);

	public static readonly MetaProperty WidthProperty = MetaProperty.Register(2, "TxtWidth", typeof(double), MetaTypeId);

	public static readonly MetaProperty HeightProperty = MetaProperty.Register(3, "TxtHeight", typeof(double), MetaTypeId);

	public static readonly MetaProperty LocPinXProperty = MetaProperty.Register(4, "TxtLocPinX", typeof(double), MetaTypeId);

	public static readonly MetaProperty LocPinYProperty = MetaProperty.Register(5, "TxtLocPinY", typeof(double), MetaTypeId);

	public static readonly MetaProperty AngleProperty = MetaProperty.Register(6, "TxtAngle", typeof(double), MetaTypeId, new PropertyMetadata(new Numeric(0.0, UnitCode.AngDFT)));

	public double PinX
	{
		get
		{
			return GetDoubleValue(PinXProperty);
		}
		set
		{
			SetValue(PinXProperty, value);
		}
	}

	public double PinY
	{
		get
		{
			return GetDoubleValue(PinYProperty);
		}
		set
		{
			SetValue(PinYProperty, value);
		}
	}

	public double Width
	{
		get
		{
			return GetDoubleValue(WidthProperty);
		}
		set
		{
			SetValue(WidthProperty, value);
		}
	}

	public double Height
	{
		get
		{
			return GetDoubleValue(HeightProperty);
		}
		set
		{
			SetValue(HeightProperty, value);
		}
	}

	public double LocPinX
	{
		get
		{
			return GetDoubleValue(LocPinXProperty);
		}
		set
		{
			SetValue(LocPinXProperty, value);
		}
	}

	public double LocPinY
	{
		get
		{
			return GetDoubleValue(LocPinYProperty);
		}
		set
		{
			SetValue(LocPinYProperty, value);
		}
	}

	public double Angle
	{
		get
		{
			return GetDoubleValue(AngleProperty);
		}
		set
		{
			SetValue(AngleProperty, value);
		}
	}

	internal TextBlockXForm(Entry entry)
		: base(entry)
	{
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TextBlockXForm(entry);
	}
}
