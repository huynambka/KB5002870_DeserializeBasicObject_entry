using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002739 RID: 10041
	internal enum SqlserverBrokerConversationAction
	{
		// Token: 0x0400F685 RID: 63109
		SendMessage = 1,
		// Token: 0x0400F686 RID: 63110
		EndConversation,
		// Token: 0x0400F687 RID: 63111
		EndConversationWithError,
		// Token: 0x0400F688 RID: 63112
		BrokerInitiatedError,
		// Token: 0x0400F689 RID: 63113
		TerminateDialog,
		// Token: 0x0400F68A RID: 63114
		ReceivedSequencedMessage,
		// Token: 0x0400F68B RID: 63115
		ReceivedENDCONVERSATION,
		// Token: 0x0400F68C RID: 63116
		ReceivedENDCONVERSATIONWITHERROR,
		// Token: 0x0400F68D RID: 63117
		ReceivedBrokerErrorMessage,
		// Token: 0x0400F68E RID: 63118
		ReceivedENDCONVERSATIONAcknowledgement,
		// Token: 0x0400F68F RID: 63119
		BEGINDIALOG,
		// Token: 0x0400F690 RID: 63120
		DialogCreated,
		// Token: 0x0400F691 RID: 63121
		ENDCONVERSATIONWITHCLEANUP
	}
}
