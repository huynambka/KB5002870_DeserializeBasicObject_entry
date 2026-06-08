namespace Microsoft.SharePoint.Activities;

internal class SPIncorrectActivityPropertiesException : SPException
{
	private const string DefaultErrorMessage = "Attempted to insert activity with incorrect properties.";

	internal SPIncorrectActivityPropertiesException()
		: this("Attempted to insert activity with incorrect properties.")
	{
	}

	internal SPIncorrectActivityPropertiesException(string message)
		: base(message)
	{
	}
}
