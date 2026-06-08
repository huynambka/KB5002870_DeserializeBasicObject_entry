namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdInsertRow : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_process_cmd_insert_row";

	public override void SetData(int id, string value)
	{
	}
}
