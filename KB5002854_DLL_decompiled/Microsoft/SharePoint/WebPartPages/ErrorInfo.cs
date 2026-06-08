namespace Microsoft.SharePoint.WebPartPages;

internal class ErrorInfo
{
	private SqlParserErrorType errType;

	internal SqlParserErrorType ErrorType
	{
		get
		{
			return errType;
		}
		set
		{
			errType = value;
		}
	}

	internal ErrorInfo()
	{
		errType = SqlParserErrorType.NoError;
	}
}
