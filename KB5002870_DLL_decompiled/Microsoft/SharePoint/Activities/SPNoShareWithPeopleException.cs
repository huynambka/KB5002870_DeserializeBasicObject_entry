namespace Microsoft.SharePoint.Activities;

internal class SPNoShareWithPeopleException : SPException
{
	private const string DefaultErrorMessage = "Attempted to insert Share activity without ShareWithPeople.";

	internal SPNoShareWithPeopleException()
		: this("Attempted to insert Share activity without ShareWithPeople.")
	{
	}

	internal SPNoShareWithPeopleException(string message)
		: base(message)
	{
	}
}
