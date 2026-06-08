namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DataItemList : MetaMap<DataItem>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(DataItemList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty DataItemProperty = MetaProperty.RegisterNameIndexer(0, "Item", DataItem.MetaTypeId, MetaTypeId);

	private DataItemList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return DataItemProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new DataItemList(entry);
	}
}
