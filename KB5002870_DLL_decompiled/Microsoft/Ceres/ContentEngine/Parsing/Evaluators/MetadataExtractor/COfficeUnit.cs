namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class COfficeUnit : Unit
{
	private int _graphNumber;

	private int _wordCount;

	private int _characterCount;

	private int _fontSize;

	private ETextAlignment _alignmentType;

	private EFontStyles _fontStyle;

	private int _absoluteLineNum;

	public int ParagraphNumber
	{
		get
		{
			return _graphNumber;
		}
		set
		{
			_graphNumber = value;
		}
	}

	public int WordCount
	{
		get
		{
			return _wordCount;
		}
		set
		{
			_wordCount = value;
		}
	}

	public int CharacterCount
	{
		get
		{
			return _characterCount;
		}
		set
		{
			_characterCount = value;
		}
	}

	public int FontSize
	{
		get
		{
			return _fontSize;
		}
		set
		{
			_fontSize = value;
		}
	}

	public ETextAlignment TextAlignment
	{
		get
		{
			return _alignmentType;
		}
		set
		{
			_alignmentType = value;
		}
	}

	public EFontStyles FontStyle
	{
		get
		{
			return _fontStyle;
		}
		set
		{
			_fontStyle = value;
		}
	}

	public int AbsoluteLineNum
	{
		get
		{
			return _absoluteLineNum;
		}
		set
		{
			_absoluteLineNum = value;
		}
	}

	public COfficeUnit()
	{
		_graphNumber = -1;
		_wordCount = -1;
		_characterCount = -1;
		_fontSize = -1;
		_alignmentType = ETextAlignment.EAlignmentNone;
		_fontStyle = EFontStyles.None;
	}
}
