namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal enum UcsConnectionFlowControlEvent
{
	EnterRecvFlowCtrl = 2,
	EnterSendFlowCtrl = 0,
	ExitRecvFlowCtrl = 3,
	ExitSendFlowCtrl = 1
}
