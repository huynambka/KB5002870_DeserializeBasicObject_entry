namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ScratchItemList : MetaList<ScratchItem>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ScratchItemList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ScratchItemProperty = MetaProperty.RegisterIndexer(0, "ScratchItem", ScratchItem.MetaTypeId, MetaTypeId);

	internal ScratchItemList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ScratchItemProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ScratchItemList(entry);
	}
}
