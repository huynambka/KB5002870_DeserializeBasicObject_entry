namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class Word : TextMetadata
{
	public Word()
		: base(EMetadataType.EWord)
	{
	}

	public Word(int offset, int length)
		: base(offset, length, EMetadataType.EWord)
	{
	}

	public override object Clone()
	{
		Word word = new Word();
		word.Offset = base.Offset;
		word.Length = base.Length;
		word.Index = base.Index;
		return word;
	}
}
