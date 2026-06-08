namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ControlPointList : MetaMap<ControlPoint>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ControlPointList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ControlPointProperty = MetaProperty.RegisterNameIndexer(0, "Item", ControlPoint.MetaTypeId, MetaTypeId);

	private ControlPointList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ControlPointProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ControlPointList(entry);
	}
}
