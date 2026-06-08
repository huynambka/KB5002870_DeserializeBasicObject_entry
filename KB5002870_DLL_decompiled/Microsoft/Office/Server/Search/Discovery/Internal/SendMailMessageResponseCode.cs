namespace Microsoft.Office.Server.Search.Discovery.Internal;

public enum SendMailMessageResponseCode
{
	NoError,
	ErrorUnknown,
	ErrorHttpNotFound,
	ErrorMessageNull,
	ErrorNonExistentMailbox,
	ErrorNoRecipients,
	ErrorNoSender
}
