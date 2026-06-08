namespace Microsoft.Office.Visio.Server.Model;

internal sealed class TabFormatList : MetaList<TabFormat>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(TabFormatList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty TabFormatProperty = MetaProperty.RegisterIndexer(0, "TabFormat", TabFormat.MetaTypeId, MetaTypeId);

	internal TabFormatList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return TabFormatProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new TabFormatList(entry);
	}
}
