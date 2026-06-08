using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.AppManagement;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPAppPrincipalInstallationMetadata
{
	private Guid productId;

	private string assetId;

	private string contentMarket;

	private SPAppSource appSource;

	public Guid ProductId
	{
		get
		{
			return productId;
		}
		set
		{
			productId = value;
		}
	}

	public string AssetId
	{
		get
		{
			return assetId;
		}
		set
		{
			assetId = value;
		}
	}

	public string ContentMarket
	{
		get
		{
			return contentMarket;
		}
		set
		{
			contentMarket = value;
		}
	}

	public SPAppSource AppSource
	{
		get
		{
			return appSource;
		}
		set
		{
			appSource = value;
		}
	}

	public SPAppPrincipalInstallationMetadata(Guid productId, string assetId, string contentMarket, SPAppSource appSource)
	{
		this.productId = productId;
		this.assetId = assetId;
		this.contentMarket = contentMarket;
		this.appSource = appSource;
	}
}
