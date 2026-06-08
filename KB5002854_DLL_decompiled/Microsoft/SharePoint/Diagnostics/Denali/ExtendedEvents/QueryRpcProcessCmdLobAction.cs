namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcProcessCmdLobAction : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_process_cmd_lob_action";

	public override void SetData(int id, string value)
	{
	}
}
