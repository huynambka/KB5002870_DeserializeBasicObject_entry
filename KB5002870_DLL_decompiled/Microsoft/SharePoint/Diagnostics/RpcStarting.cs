namespace Microsoft.SharePoint.Diagnostics;

internal sealed class RpcStarting : SqlExtendedEvent
{
	public override string EventName => "sqlserver.rpc_starting";

	public override void SetData(int id, string value)
	{
	}
}
