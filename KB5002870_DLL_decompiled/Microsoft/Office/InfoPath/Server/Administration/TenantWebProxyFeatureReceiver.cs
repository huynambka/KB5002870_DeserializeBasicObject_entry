namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class TenantWebProxyFeatureReceiver : TenantAdminFeatureReceiver
{
	protected override string LoggingName => "InfoPath Form Services Web Proxy Delegated Settings Feature";

	protected override string PropertyName => "IPFSWebProxyTenantAdminEnabled";
}
