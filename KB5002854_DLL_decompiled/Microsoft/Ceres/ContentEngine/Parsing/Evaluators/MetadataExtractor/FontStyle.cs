namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class FontStyle : TextMetadata
{
	private EFontStyles _style;

	public EFontStyles Style
	{
		get
		{
			return _style;
		}
		set
		{
			_style = value;
		}
	}

	public FontStyle()
		: base(EMetadataType.EFontStyle)
	{
		_style = EFontStyles.None;
	}

	public FontStyle(int offset, int length)
		: base(offset, length, EMetadataType.EFontStyle)
	{
		_style = EFontStyles.None;
	}

	public override object Clone()
	{
		FontStyle fontStyle = new FontStyle(base.Offset, base.Length);
		fontStyle.Index = base.Index;
		fontStyle._style = _style;
		return fontStyle;
	}
}
