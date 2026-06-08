namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdSetMarker : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_process_cmd_set_marker";

	public override void SetData(int id, string value)
	{
	}
}
