namespace Microsoft.Office.Visio.Server.Model;

internal sealed class DrawCmdList : MetaList<DrawCmd>
{
	public DrawCmdList()
		: base((Entry)new CompositeEntry(MetaType.FromTypeId(Geometry.MetaTypeId)))
	{
	}

	internal DrawCmdList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return Geometry.CommandProperty;
	}
}
