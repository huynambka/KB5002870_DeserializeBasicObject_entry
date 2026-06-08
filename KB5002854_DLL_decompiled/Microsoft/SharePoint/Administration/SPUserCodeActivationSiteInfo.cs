using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeActivationSiteInfo
{
	private SPUserCodeServiceInstance serviceInstance;

	private string affinityBucketName;

	private SPUserCodeServiceMapServer serviceMapServer;

	public SPUserCodeServiceInstance ServiceInstance => serviceInstance;

	public string AffinityBucketName => affinityBucketName;

	internal SPUserCodeServiceMapServer ServiceMapServer => serviceMapServer;

	public SPUserCodeActivationSiteInfo(SPUserCodeServiceInstance serviceInstance, string affinityBucketName)
	{
		this.serviceInstance = serviceInstance;
		this.affinityBucketName = affinityBucketName;
		serviceMapServer = new SPUserCodeServiceMapServer(serviceInstance);
	}
}
