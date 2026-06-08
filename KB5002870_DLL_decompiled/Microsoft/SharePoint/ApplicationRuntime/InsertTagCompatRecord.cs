namespace Microsoft.SharePoint.ApplicationRuntime;

internal abstract class InsertTagCompatRecord : CompatRecord
{
	private int _startPos;

	private bool _isDirective;

	internal override int StartPos => _startPos;

	internal override int Length => 0;

	internal override string OriginalMarkup => string.Empty;

	internal InsertTagCompatRecord(int startPos, bool isDirective)
	{
		_startPos = startPos;
		_isDirective = isDirective;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return !compatParser._ghostedPage;
	}
}
