namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryRpcServerRuntimeWakeUp : SqlDenaliExtendedEvent
{
	public string TableName { get; set; }

	public string IndexName { get; set; }

	public string SchemaName { get; set; }

	public override string EventName => "sqlserver.query_rpc_server_runtime_wake_up";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TableName = value;
			break;
		case 1:
			IndexName = value;
			break;
		case 2:
			SchemaName = value;
			break;
		}
	}
}
