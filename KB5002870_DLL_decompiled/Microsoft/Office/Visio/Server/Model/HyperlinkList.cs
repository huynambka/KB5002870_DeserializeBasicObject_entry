namespace Microsoft.Office.Visio.Server.Model;

internal sealed class HyperlinkList : MetaMap<Hyperlink>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(HyperlinkList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty HyperlinkProperty = MetaProperty.RegisterNameIndexer(0, "Item", Hyperlink.MetaTypeId, MetaTypeId);

	private HyperlinkList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return HyperlinkProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new HyperlinkList(entry);
	}
}
