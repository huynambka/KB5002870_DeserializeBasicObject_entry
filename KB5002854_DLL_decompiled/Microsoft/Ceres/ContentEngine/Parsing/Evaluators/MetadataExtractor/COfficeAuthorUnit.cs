namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class COfficeAuthorUnit : Unit
{
	private int _characterCount;

	private int _absoluteLineNum;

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

	public COfficeAuthorUnit()
	{
		_characterCount = -1;
	}
}
