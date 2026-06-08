namespace Microsoft.SharePoint.Activities;

internal class SPNoMentioneeException : SPException
{
	private const string DefaultErrorMessage = "Attempted to insert AtMention activity without mentionee.";

	internal SPNoMentioneeException()
		: this("Attempted to insert AtMention activity without mentionee.")
	{
	}

	internal SPNoMentioneeException(string message)
		: base(message)
	{
	}
}
