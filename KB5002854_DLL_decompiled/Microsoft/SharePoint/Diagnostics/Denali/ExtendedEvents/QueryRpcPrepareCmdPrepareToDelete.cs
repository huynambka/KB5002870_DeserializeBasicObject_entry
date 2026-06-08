namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdPrepareToDelete : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_prepare_cmd_prepare_to_delete";

	public override void SetData(int id, string value)
	{
	}
}
