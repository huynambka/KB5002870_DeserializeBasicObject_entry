namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdDeleteRow : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_prepare_cmd_delete_row";

	public override void SetData(int id, string value)
	{
	}
}
