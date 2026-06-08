namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class Paragraph : TextMetadata
{
	public Paragraph()
		: base(EMetadataType.EParagraph)
	{
	}

	public Paragraph(int offset, int length)
		: base(offset, length, EMetadataType.EParagraph)
	{
	}

	public override object Clone()
	{
		Paragraph paragraph = new Paragraph();
		paragraph.Offset = base.Offset;
		paragraph.Length = base.Length;
		paragraph.Index = base.Index;
		return paragraph;
	}
}
