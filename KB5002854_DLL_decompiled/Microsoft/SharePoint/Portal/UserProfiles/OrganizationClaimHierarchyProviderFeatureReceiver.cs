using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.ClaimProviders;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[Obsolete("This class is no longer supported.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class OrganizationClaimHierarchyProviderFeatureReceiver : SPClaimHierarchyProviderFeatureReceiver
{
	public override string ClaimHierarchyProviderAssembly => typeof(OrganizationClaimHierarchyProvider).Assembly.FullName;

	public override string ClaimHierarchyProviderType => typeof(OrganizationClaimHierarchyProvider).FullName;

	public override string ClaimHierarchyProviderDisplayName => StringResourceManager.GetString((LocStringId)7943);

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		((SPClaimHierarchyProviderFeatureReceiver)this).FeatureActivated(properties);
	}
}
