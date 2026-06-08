namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdGotoMarker : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_prepare_cmd_goto_marker";

	public override void SetData(int id, string value)
	{
	}
}
