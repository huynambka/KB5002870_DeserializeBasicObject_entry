namespace Microsoft.Office.InfoPath.Server.Administration;

internal sealed class TenantFormsFeatureReceiver : TenantAdminFeatureReceiver
{
	protected override string LoggingName => "InfoPath Form Services Delegated Settings Feature";

	protected override string PropertyName => "IPFSFormsTenantAdminEnabled";
}
