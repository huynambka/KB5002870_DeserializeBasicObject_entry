using System;

namespace Microsoft.SharePoint.RemoteApp;

internal class SPAppLifecycleRemoteEventProperties
{
	private Version version;

	private Version previousVersion;

	private Guid productId;

	private string assetId;

	private string contentMarket;

	public Version Version => version;

	public Version PreviousVersion => previousVersion;

	public Guid ProductId => productId;

	public string AssetId => assetId;

	public string ContentMarket => contentMarket;

	public SPAppLifecycleRemoteEventProperties(Version version, Version previousVersion, Guid productId, string assetId, string contentMarket)
	{
		this.version = version;
		this.previousVersion = previousVersion;
		this.productId = productId;
		this.assetId = assetId;
		this.contentMarket = contentMarket;
	}
}
