namespace Microsoft.SharePoint.Activities;

internal class SPDuplicateActivityException : SPException
{
	private const string DefaultErrorMessage = "Attempted to insert duplicate activity.";

	internal SPDuplicateActivityException()
		: this("Attempted to insert duplicate activity.")
	{
	}

	internal SPDuplicateActivityException(string message)
		: base(message, 183)
	{
	}
}
