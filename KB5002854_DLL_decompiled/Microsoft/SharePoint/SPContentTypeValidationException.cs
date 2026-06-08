namespace Microsoft.SharePoint;

internal class SPContentTypeValidationException : SPException
{
	public SPContentTypeValidationException()
	{
	}

	public SPContentTypeValidationException(string strMessage)
		: base(strMessage)
	{
	}
}
