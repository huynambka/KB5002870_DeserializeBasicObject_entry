namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RelativeCubicBezierCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(RelativeCubicBezierCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty RelativeXProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public static readonly MetaProperty RelativeYProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControl1XProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControl1YProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControl2XProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControl2YProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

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

	public double RelativeControl1X
	{
		get
		{
			return GetDoubleValue(RelativeControl1XProperty);
		}
		set
		{
			SetValue(RelativeControl1XProperty, value);
		}
	}

	public double RelativeControl1Y
	{
		get
		{
			return GetDoubleValue(RelativeControl1YProperty);
		}
		set
		{
			SetValue(RelativeControl1YProperty, value);
		}
	}

	public double RelativeControl2X
	{
		get
		{
			return GetDoubleValue(RelativeControl2XProperty);
		}
		set
		{
			SetValue(RelativeControl2XProperty, value);
		}
	}

	public double RelativeControl2Y
	{
		get
		{
			return GetDoubleValue(RelativeControl2YProperty);
		}
		set
		{
			SetValue(RelativeControl2YProperty, value);
		}
	}

	public RelativeCubicBezierCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal RelativeCubicBezierCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.RelativeCubicBezier;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RelativeCubicBezierCmd(entry);
	}
}
