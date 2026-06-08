namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class MetaLine : TextMetadata
{
	public MetaLine()
		: base(EMetadataType.ELine)
	{
	}

	public MetaLine(int offset, int length)
		: base(offset, length, EMetadataType.ELine)
	{
	}

	public override object Clone()
	{
		MetaLine metaLine = new MetaLine();
		metaLine.Offset = base.Offset;
		metaLine.Length = base.Length;
		metaLine.Index = base.Index;
		return metaLine;
	}
}
