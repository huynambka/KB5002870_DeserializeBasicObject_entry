using System;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class UnexpectedErrorCompatRecord : CompatRecord
{
	private Exception _exception;

	private int _startPos;

	internal override int StartPos => _startPos;

	internal override int Length => 0;

	internal override string OriginalMarkup => string.Empty;

	internal UnexpectedErrorCompatRecord(Exception exception, int startPos)
	{
		_exception = exception;
		_startPos = startPos;
	}

	internal override string GetText(CompatibilityParser compatParser)
	{
		return string.Empty;
	}

	internal override bool WriteRecord(CompatibilityParser compatParser)
	{
		return true;
	}
}
