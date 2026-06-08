namespace Microsoft.Office.Visio.Server.Model;

internal sealed class NurbsCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(NurbsCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty NurbsKnotProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public static readonly MetaProperty NurbsWeightProperty = MetaProperty.Register(DrawCmd.BProperty, MetaTypeId);

	public static readonly MetaProperty NurbsKnotPreviousProperty = MetaProperty.Register(DrawCmd.CProperty, MetaTypeId);

	public static readonly MetaProperty NurbsWeightPreviousProperty = MetaProperty.Register(DrawCmd.DProperty, MetaTypeId);

	public static readonly MetaProperty NurbsDataProperty = MetaProperty.Register(6, "E", typeof(Nurbs), MetaTypeId);

	public double NurbsKnot
	{
		get
		{
			return GetDoubleValue(NurbsKnotProperty);
		}
		set
		{
			SetValue(NurbsKnotProperty, value);
		}
	}

	public double NurbsWeight
	{
		get
		{
			return GetDoubleValue(NurbsWeightProperty);
		}
		set
		{
			SetValue(NurbsWeightProperty, value);
		}
	}

	public double NurbsKnotPrevious
	{
		get
		{
			return GetDoubleValue(NurbsKnotPreviousProperty);
		}
		set
		{
			SetValue(NurbsKnotPreviousProperty, value);
		}
	}

	public double NurbsWeightPrevious
	{
		get
		{
			return GetDoubleValue(NurbsWeightPreviousProperty);
		}
		set
		{
			SetValue(NurbsWeightPreviousProperty, value);
		}
	}

	public Nurbs NurbsData
	{
		get
		{
			return (Nurbs)GetValue(NurbsDataProperty);
		}
		set
		{
			SetValue(NurbsDataProperty, value);
		}
	}

	public NurbsCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal NurbsCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Nurbs;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new NurbsCmd(entry);
	}
}
