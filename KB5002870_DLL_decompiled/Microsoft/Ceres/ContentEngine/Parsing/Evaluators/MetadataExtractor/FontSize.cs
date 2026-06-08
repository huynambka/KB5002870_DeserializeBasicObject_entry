namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class FontSize : TextMetadata
{
	private int _size;

	public int Size
	{
		get
		{
			return _size;
		}
		set
		{
			_size = value;
		}
	}

	public FontSize()
		: base(EMetadataType.EFontSize)
	{
		_size = 0;
	}

	public FontSize(int offset, int length)
		: base(offset, length, EMetadataType.EFontSize)
	{
		_size = 0;
	}

	public override object Clone()
	{
		FontSize fontSize = new FontSize(base.Offset, base.Length);
		fontSize.Index = base.Index;
		fontSize.Size = Size;
		return fontSize;
	}
}
