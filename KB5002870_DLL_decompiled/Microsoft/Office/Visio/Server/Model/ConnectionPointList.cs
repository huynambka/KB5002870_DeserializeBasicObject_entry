namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ConnectionPointList : MetaList<ConnectionPoint>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ConnectionPointList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ConnectionPointProperty = MetaProperty.RegisterNameIndexer(0, "ConnectionPoint", ConnectionPoint.MetaTypeId, MetaTypeId);

	private ConnectionPointList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ConnectionPointProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ConnectionPointList(entry);
	}
}
