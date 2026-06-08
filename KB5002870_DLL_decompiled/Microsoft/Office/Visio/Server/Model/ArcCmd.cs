namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ArcCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(ArcCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty BowProperty = MetaProperty.Register(DrawCmd.AProperty, MetaTypeId);

	public double Bow
	{
		get
		{
			return GetDoubleValue(BowProperty);
		}
		set
		{
			SetValue(BowProperty, value);
		}
	}

	public ArcCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal ArcCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.Arc;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ArcCmd(entry);
	}
}
