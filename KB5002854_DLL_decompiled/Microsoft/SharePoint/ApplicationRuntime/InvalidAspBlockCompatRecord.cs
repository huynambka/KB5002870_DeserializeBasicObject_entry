namespace Microsoft.SharePoint.ApplicationRuntime;

internal class InvalidAspBlockCompatRecord : CompatRecord
{
	private const string _ltEntity = "&lt;";

	private int _startPos;

	internal override int StartPos => _startPos;

	internal override int Length => 1;

	internal override string OriginalMarkup => "<";

	internal InvalidAspBlockCompatRecord(int startPos)
	{
		_startPos = startPos;
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return "&lt;";
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return !compatParser._ghostedPage;
	}
}
