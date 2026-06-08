namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcServerCacheFlush : SqlDenaliExtendedEvent
{
	public override string EventName => "sqlserver.query_rpc_server_cache_flush";

	public override void SetData(int id, string value)
	{
	}
}
