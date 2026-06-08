using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{3D7F9E23-8100-41F1-96A8-D272093463F8}")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDataLeakagePreventionStatusInfo
{
	[ClientCallableProperty(SetProperty = false)]
	public bool ExternalSharingTipsEnabled { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ExternalSharingTipsLearnMoreUrl { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public bool ContainsConfidentialInfo { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ContainsConfidentialInfoLearnMoreUrl { get; internal set; }
}
