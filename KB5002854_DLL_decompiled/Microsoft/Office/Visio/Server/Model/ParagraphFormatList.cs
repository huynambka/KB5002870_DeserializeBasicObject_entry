namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ParagraphFormatList : MetaList<ParagraphFormat>
{
	public static readonly int MetaTypeId = MetaType.Register(typeof(ParagraphFormatList), -1, new TypeMetadata(CreateObject)).TypeId;

	public static readonly MetaProperty ParagraphFormatProperty = MetaProperty.RegisterIndexer(0, "ParagraphFormat", ParagraphFormat.MetaTypeId, MetaTypeId);

	internal ParagraphFormatList(Entry entry)
		: base(entry)
	{
	}

	public override MetaProperty GetIndexer()
	{
		return ParagraphFormatProperty;
	}

	private static MetaObject CreateObject(Entry entry)
	{
		return new ParagraphFormatList(entry);
	}
}
