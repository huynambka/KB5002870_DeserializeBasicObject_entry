namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EllipticalArcCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(EllipticalArcCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty ControlXProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty ControlYProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty AngleProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty AxisRatioProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

	public double ControlX
	{
		get
		{
			return GetDoubleValue(ControlXProperty);
		}
		set
		{
			SetValue(ControlXProperty, value);
		}
	}

	public double ControlY
	{
		get
		{
			return GetDoubleValue(ControlYProperty);
		}
		set
		{
			SetValue(ControlYProperty, value);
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

	public double AxisRatio
	{
		get
		{
			return GetDoubleValue(AxisRatioProperty);
		}
		set
		{
			SetValue(AxisRatioProperty, value);
		}
	}

	public EllipticalArcCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal EllipticalArcCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.EllipticalArc;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new EllipticalArcCmd(entry);
	}
}
