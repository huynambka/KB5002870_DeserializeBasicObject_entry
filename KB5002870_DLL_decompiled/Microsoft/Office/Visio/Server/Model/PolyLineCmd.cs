namespace Microsoft.Office.Visio.Server.Model;

internal sealed class PolyLineCmd : DrawCmd
{
	public new static readonly int MetaTypeId = MetaType.Register(typeof(PolyLineCmd), DrawCmd.MetaTypeId, new TypeMetadata(CreateObject)).TypeId;

	public new static readonly MetaProperty XProperty = MetaProperty.Register(DrawCmd.XProperty, MetaTypeId);

	public new static readonly MetaProperty YProperty = MetaProperty.Register(DrawCmd.YProperty, MetaTypeId);

	public static readonly MetaProperty PolyLineDataProperty = MetaProperty.Register(2, "A", typeof(Polyline), MetaTypeId);

	public Polyline PolyLineData
	{
		get
		{
			return (Polyline)GetValue(PolyLineDataProperty);
		}
		set
		{
			SetValue(PolyLineDataProperty, value);
		}
	}

	public PolyLineCmd()
		: base(new CompositeEntry(MetaType.FromTypeId(MetaTypeId)))
	{
	}

	internal PolyLineCmd(Entry entry)
		: base(entry)
	{
	}

	public override TypeCode GetTypeCode()
	{
		return TypeCode.PolyLine;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new PolyLineCmd(entry);
	}
}
