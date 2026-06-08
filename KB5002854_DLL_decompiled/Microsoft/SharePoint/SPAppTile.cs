using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppTile", ServerTypeId = "{C84B5B09-0AB8-43F0-8A01-6A7A2EC4C7B9}")]
internal abstract class SPAppTile : IComparable<SPAppTile>
{
	internal static readonly int InvalidChildCount = -1;

	private string title;

	private string thumbnail;

	private string target;

	private string lastModified;

	private DateTime lastModifiedDate;

	private int childCount;

	private Guid id;

	private Guid productId;

	private string assetId;

	private string version;

	private string description;

	private SPAppSource appSource;

	private string contentMarket;

	private string customSettingsUrl;

	private SPListTemplateType baseTemplate;

	private string appPrincipalId;

	private bool isCorpSite;

	private AppStatus appStatus;

	[ClientCallable(Name = "AppType")]
	internal abstract AppType AppType { get; }

	[ClientCallableProperty(SetProperty = false)]
	internal Guid AppId
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal SPListTemplateType BaseTemplate
	{
		get
		{
			return baseTemplate;
		}
		set
		{
			baseTemplate = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string ContentMarket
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

	[ClientCallableProperty(SetProperty = false)]
	internal string CustomSettingsUrl
	{
		get
		{
			return customSettingsUrl;
		}
		set
		{
			customSettingsUrl = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal SPAppSource AppSource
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

	[ClientCallableProperty(SetProperty = false)]
	internal string AssetId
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

	[ClientCallableProperty(SetProperty = false)]
	internal string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal Guid ProductId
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

	[ClientCallableProperty(SetProperty = false)]
	internal string Title
	{
		get
		{
			return title;
		}
		set
		{
			title = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string Thumbnail
	{
		get
		{
			return thumbnail;
		}
		set
		{
			thumbnail = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string Target
	{
		get
		{
			return target;
		}
		set
		{
			target = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string LastModified
	{
		get
		{
			return lastModified;
		}
		set
		{
			lastModified = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, IsBeta = true)]
	internal DateTime LastModifiedDate
	{
		get
		{
			return lastModifiedDate;
		}
		set
		{
			lastModifiedDate = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal int ChildCount
	{
		get
		{
			return childCount;
		}
		set
		{
			childCount = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal string AppPrincipalId
	{
		get
		{
			return appPrincipalId;
		}
		set
		{
			appPrincipalId = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal bool IsCorporateCatalogSite
	{
		get
		{
			return isCorpSite;
		}
		set
		{
			isCorpSite = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	internal AppStatus AppStatus
	{
		get
		{
			return appStatus;
		}
		set
		{
			appStatus = value;
		}
	}

	private short AppTileOrder
	{
		get
		{
			short num = 0;
			switch (AppType)
			{
			case AppType.Doclib:
				return 0;
			case AppType.List:
				return 1;
			case AppType.Tenant:
			case AppType.Instance:
			case AppType.Feature:
			case AppType.CommonList:
				return 2;
			default:
				ULS.ShipAssertTag(5269146u, ULSCat.msoulscat_WSS_General, false, "Unknown app type.");
				return -1;
			}
		}
	}

	internal SPAppTile()
	{
		title = string.Empty;
		thumbnail = string.Empty;
		target = string.Empty;
		lastModified = string.Empty;
		lastModifiedDate = DateTime.MinValue;
		assetId = string.Empty;
		version = string.Empty;
		description = string.Empty;
		contentMarket = string.Empty;
		customSettingsUrl = string.Empty;
		baseTemplate = SPListTemplateType.InvalidType;
		appPrincipalId = string.Empty;
		isCorpSite = false;
		appStatus = AppStatus.Installed;
	}

	int IComparable<SPAppTile>.CompareTo(SPAppTile other)
	{
		int num = -1;
		if (other == null)
		{
			return -1;
		}
		if (AppTileOrder < other.AppTileOrder)
		{
			return -1;
		}
		if (AppTileOrder > other.AppTileOrder)
		{
			return 1;
		}
		return (string.Compare(Title, other.Title, ignoreCase: true, CultureInfo.CurrentUICulture) >= 0) ? 1 : (-1);
	}
}
