using System;

namespace Microsoft.SharePoint.SoapServer;

public struct _sSiteMetadata
{
	public DateTime LastModified;

	public DateTime LastModifiedForceRecrawl;

	public bool SmallSite;

	public string PortalUrl;

	public string UserProfileGUID;

	public bool ValidSecurityInfo;
}
