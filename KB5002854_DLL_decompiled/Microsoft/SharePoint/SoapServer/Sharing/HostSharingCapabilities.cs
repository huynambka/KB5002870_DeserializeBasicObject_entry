using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer.Sharing;

[DataContract(Name = "HostSharingCapabilities", Namespace = "http://schemas.microsoft.com/clouddocuments")]
public class HostSharingCapabilities
{
	[DataMember(IsRequired = true)]
	public bool SupportsNetworkSharing { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsTokenizedViewLinks { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsResettingTokenizedViewLinks { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsTokenizedEditLinks { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsResettingTokenizedEditLinks { get; set; }

	[DataMember(IsRequired = true)]
	public List<DocumentIdentifierType> SupportedDocumentIdentifierTypes { get; internal set; }

	[DataMember(IsRequired = true)]
	public List<Role> SupportedRoles { get; internal set; }

	[DataMember(IsRequired = true)]
	public List<PermissionMode> SupportedPermissionModes { get; internal set; }

	[DataMember(IsRequired = true)]
	public bool SupportsServerNotifications { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsDisablingServerNotifications { get; set; }

	[DataMember(IsRequired = true)]
	public bool DefaultsToTokenizedLinksInServerNotifications { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsTogglingOfLinkTypesInServerNotifications { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsCustomMessages { get; set; }

	[DataMember(IsRequired = true)]
	public int CustomMessageMaxLength { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsFeedNotifications { get; set; }

	[DataMember(IsRequired = true)]
	public bool SupportsDisablingFeedNotifications { get; set; }

	public HostSharingCapabilities(bool anonymousAccessEnabled, bool guestAccessEnabled)
	{
		SupportsNetworkSharing = false;
		SupportsTokenizedViewLinks = anonymousAccessEnabled;
		SupportsResettingTokenizedViewLinks = anonymousAccessEnabled;
		SupportsTokenizedEditLinks = anonymousAccessEnabled;
		SupportsResettingTokenizedEditLinks = anonymousAccessEnabled;
		SupportedDocumentIdentifierTypes = new List<DocumentIdentifierType> { DocumentIdentifierType.WebUrl };
		SupportedRoles = new List<Role>
		{
			Role.Owner,
			Role.Edit,
			Role.View,
			Role.None
		};
		SupportedPermissionModes = new List<PermissionMode>
		{
			PermissionMode.Strict,
			PermissionMode.Additive
		};
		SupportsServerNotifications = SPUtility.IsEmailServerSet(SPContext.Current.Web);
		SupportsDisablingServerNotifications = true;
		DefaultsToTokenizedLinksInServerNotifications = ((anonymousAccessEnabled && !guestAccessEnabled) ? true : false);
		SupportsTogglingOfLinkTypesInServerNotifications = ((anonymousAccessEnabled && guestAccessEnabled) ? true : false);
		SupportsCustomMessages = true;
		CustomMessageMaxLength = 500;
		SupportsFeedNotifications = true;
		SupportsDisablingFeedNotifications = true;
	}
}
