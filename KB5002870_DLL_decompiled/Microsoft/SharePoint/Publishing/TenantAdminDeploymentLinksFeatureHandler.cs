using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TenantAdminDeploymentLinksFeatureHandler : SPFeatureReceiver
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between I4 and Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		CmsSecurityUtilities.EnsureFarmAdministrator();
		if (properties == null || properties.Feature == null || !(properties.Feature.Parent is SPWeb))
		{
			throw new SPException(Resources.GetString("TATenantAdminContentDeploymentLinksFeatureRequiresTASite"));
		}
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (1 != (int)val.Site.AdministrationSiteType)
		{
			throw new SPException(Resources.GetFormattedString("NonTenantAdministrationSite"));
		}
		SPFeature val2 = null;
		val2 = val.Features[TenantAdminContentDeploymentUtils.TenantAdminLinksFeatureGuid];
		if (val2 == null)
		{
			throw new SPException(Resources.GetFormattedString("TATenantAdminFeatureNotActivated", Resources.GetString("TATenantAdminLinksFeatureTitle")));
		}
	}
}
