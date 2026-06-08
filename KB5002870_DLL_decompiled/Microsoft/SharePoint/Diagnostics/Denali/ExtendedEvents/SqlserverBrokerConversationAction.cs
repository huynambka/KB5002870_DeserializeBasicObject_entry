namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum SqlserverBrokerConversationAction
{
	SendMessage = 1,
	EndConversation,
	EndConversationWithError,
	BrokerInitiatedError,
	TerminateDialog,
	ReceivedSequencedMessage,
	ReceivedENDCONVERSATION,
	ReceivedENDCONVERSATIONWITHERROR,
	ReceivedBrokerErrorMessage,
	ReceivedENDCONVERSATIONAcknowledgement,
	BEGINDIALOG,
	DialogCreated,
	ENDCONVERSATIONWITHCLEANUP
}
