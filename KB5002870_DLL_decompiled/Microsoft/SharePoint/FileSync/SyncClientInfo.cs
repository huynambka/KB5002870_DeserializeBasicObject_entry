using System;

namespace Microsoft.SharePoint.FileSync;

internal class SyncClientInfo
{
	public SyncRestrictedFeatures ReadCapabilities { get; set; }

	public SyncRestrictedFeatures WriteCapabilities { get; set; }

	public SyncUserAgentType UserAgentType { get; set; }

	public Version Version { get; set; }
}
