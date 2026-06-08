namespace Microsoft.Office.Visio.Server.Model;

internal sealed class EllipseCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(EllipseCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty MajorXProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty MajorYProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty MinorXProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty MinorYProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

	public double MajorX
	{
		get
		{
			return GetDoubleValue(MajorXProperty);
		}
		set
		{
			SetValue(MajorXProperty, value);
		}
	}

	public double MajorY
	{
		get
		{
			return GetDoubleValue(MajorYProperty);
		}
		set
		{
			SetValue(MajorYProperty, value);
		}
	}

	public double MinorX
	{
		get
		{
			return GetDoubleValue(MinorXProperty);
		}
		set
		{
			SetValue(MinorXProperty, value);
		}
	}

	public double MinorY
	{
		get
		{
			return GetDoubleValue(MinorYProperty);
		}
		set
		{
			SetValue(MinorYProperty, value);
		}
	}

	public EllipseCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal EllipseCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Ellipse;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new EllipseCmd(entry);
	}
}
