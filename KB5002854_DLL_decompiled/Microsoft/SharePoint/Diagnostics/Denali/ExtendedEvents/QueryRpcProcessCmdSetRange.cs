namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdSetRange : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_process_cmd_set_range";

	public override void SetData(int id, string value)
	{
	}
}
