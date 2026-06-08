namespace Microsoft.Office.Visio.Server.Model;

internal sealed class SplineKnotCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(SplineKnotCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty SplineKnotProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public double SplineKnot
	{
		get
		{
			return GetDoubleValue(SplineKnotProperty);
		}
		set
		{
			SetValue(SplineKnotProperty, value);
		}
	}

	public SplineKnotCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal SplineKnotCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.SplineKnot;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new SplineKnotCmd(entry);
	}
}
