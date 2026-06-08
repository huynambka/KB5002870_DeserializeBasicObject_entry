namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcPrepareCmdSetMarker : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_prepare_cmd_set_marker";

	public override void SetData(int id, string value)
	{
	}
}
