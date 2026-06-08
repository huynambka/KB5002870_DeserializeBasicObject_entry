namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdGotoMarker : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_process_cmd_goto_marker";

	public override void SetData(int id, string value)
	{
	}
}
