using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Internal.Xml;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
public class VirtualServerInformation
{
	private string virtualServerName;

	private string virtualServerUrl;

	public string VirtualServerName
	{
		get
		{
			return virtualServerName;
		}
		set
		{
			virtualServerName = value;
		}
	}

	public string VirtualServerUrl
	{
		get
		{
			return virtualServerUrl;
		}
		set
		{
			virtualServerUrl = value;
		}
	}
}
