using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteAppEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteAppEventProperties
{
	[DataMember]
	public Uri HostWebFullUrl { get; private set; }

	[DataMember]
	public Uri AppWebFullUrl { get; private set; }

	[DataMember]
	public Version Version { get; private set; }

	[DataMember]
	public Version PreviousVersion { get; private set; }

	[DataMember]
	public Guid ProductId { get; private set; }

	[DataMember]
	public string AssetId { get; private set; }

	[DataMember]
	public string ContentMarket { get; private set; }

	internal SPRemoteAppEventProperties(Uri hostWebFullUrl, Uri appWebFullUrl, Version appVersion, Version appPreviousVersion, Guid appProductId, string appAssetId, string appContentMarket)
	{
		HostWebFullUrl = hostWebFullUrl;
		AppWebFullUrl = appWebFullUrl;
		Version = appVersion;
		PreviousVersion = appPreviousVersion;
		ProductId = appProductId;
		AssetId = appAssetId;
		ContentMarket = appContentMarket;
	}
}
