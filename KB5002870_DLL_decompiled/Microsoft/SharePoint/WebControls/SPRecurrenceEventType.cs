namespace Microsoft.SharePoint.WebControls;

internal enum SPRecurrenceEventType
{
	Event_None = -1,
	Event_Single,
	Event_Recurring,
	Event_Excp_Modify,
	Event_Excp_Delete,
	Event_STSExcp_Modify,
	Event_STS_Occurrence
}
