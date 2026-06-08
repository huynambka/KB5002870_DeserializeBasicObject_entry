namespace Microsoft.SharePoint.Publishing.WebControls;

internal sealed class ConsoleMessage
{
	private string message;

	private string messageId;

	private bool isSuppressable;

	private bool alreadyEncoded;

	public string Message => message;

	public string MessageId => messageId;

	public bool IsSuppressable => isSuppressable;

	public bool AlreadyEncoded
	{
		get
		{
			return alreadyEncoded;
		}
		set
		{
			alreadyEncoded = value;
		}
	}

	public ConsoleMessage(string currentMessage)
	{
		ConstructConsoleMessage(currentMessage, string.Empty, suppressable: false);
	}

	public ConsoleMessage(string currentMessage, string currentMessageId, bool suppressable)
	{
		ConstructConsoleMessage(currentMessage, currentMessageId, suppressable);
	}

	private void ConstructConsoleMessage(string currentMessage, string currentMessageId, bool suppressable)
	{
		message = currentMessage;
		messageId = currentMessageId;
		isSuppressable = suppressable;
	}
}
