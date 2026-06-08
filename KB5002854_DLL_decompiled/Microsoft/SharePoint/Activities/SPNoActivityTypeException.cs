namespace Microsoft.SharePoint.Activities;

internal class SPNoActivityTypeException : SPException
{
	private const string DefaultErrorMessage = "Attempted to insert activity without activity type.";

	internal SPNoActivityTypeException()
		: this("Attempted to insert activity without activity type.")
	{
	}

	internal SPNoActivityTypeException(string message)
		: base(message)
	{
	}
}
