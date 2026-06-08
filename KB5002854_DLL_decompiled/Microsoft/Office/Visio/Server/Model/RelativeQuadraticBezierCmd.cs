namespace Microsoft.Office.Visio.Server.Model;

internal sealed class RelativeQuadraticBezierCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(RelativeQuadraticBezierCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty RelativeXProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public static readonly MetaProperty RelativeYProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControlXProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty RelativeControlYProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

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

	public RelativeQuadraticBezierCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal RelativeQuadraticBezierCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.RelativeQuadraticBezier;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new RelativeQuadraticBezierCmd(entry);
	}
}
