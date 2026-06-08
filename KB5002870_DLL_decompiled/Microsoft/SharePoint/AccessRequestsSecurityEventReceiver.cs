namespace Microsoft.SharePoint;

internal sealed class AccessRequestsSecurityEventReceiver : SPSecurityEventReceiver
{
	public override void InheritanceReset(SPSecurityEventProperties properties)
	{
		base.InheritanceReset(properties);
		if (properties.ObjectType != SPObjectType.Web)
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(properties.Web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(properties.Web.ServerRelativeUrl);
			bool allowUnsafeUpdates = sPWeb.AllowUnsafeUpdates;
			sPWeb.AllowUnsafeUpdates = true;
			SPAccessRequestsUtility.DeleteAccessRequestsList(sPWeb);
			sPWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		});
	}
}
