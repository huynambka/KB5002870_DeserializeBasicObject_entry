namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RelativeEllipticalArcCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(RelativeEllipticalArcCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty RelativeXProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public static readonly MetaProperty RelativeYProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControlXProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControlYProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty AngleProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty AxisRatioProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

	public double RelativeX
	{
		get
		{
			return (double)GetValue(RelativeXProperty);
		}
		set
		{
			SetValue(RelativeXProperty, value);
		}
	}

	public double RelativeY
	{
		get
		{
			return (double)GetValue(RelativeYProperty);
		}
		set
		{
			SetValue(RelativeYProperty, value);
		}
	}

	public double RelativeControlX
	{
		get
		{
			return GetDoubleValue(RelativeControlXProperty);
		}
		set
		{
			SetValue(RelativeControlXProperty, value);
		}
	}

	public double RelativeControlY
	{
		get
		{
			return GetDoubleValue(RelativeControlYProperty);
		}
		set
		{
			SetValue(RelativeControlYProperty, value);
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

	public RelativeEllipticalArcCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal RelativeEllipticalArcCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.RelativeEllipticalArc;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RelativeEllipticalArcCmd(entry);
	}
}
