namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class TextAlignment : TextMetadata
{
	private ETextAlignment _alignment;

	public ETextAlignment Alignment
	{
		get
		{
			return _alignment;
		}
		set
		{
			_alignment = value;
		}
	}

	public TextAlignment()
		: base(EMetadataType.EFontStyle)
	{
		_alignment = ETextAlignment.EAlignmentNone;
	}

	public TextAlignment(int offset, int length)
		: base(offset, length, EMetadataType.ETextAlignment)
	{
		_alignment = ETextAlignment.EAlignmentNone;
	}

	public override object Clone()
	{
		TextAlignment textAlignment = new TextAlignment(base.Offset, base.Length);
		textAlignment.Index = base.Index;
		textAlignment._alignment = _alignment;
		return textAlignment;
	}
}
