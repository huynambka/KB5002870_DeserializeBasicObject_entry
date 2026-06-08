using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPInstanceAppTile : SPAppTile
{
	internal override AppType AppType => AppType.Instance;

	internal SPInstanceAppTile(SPAppInstance instanceApp, SPAppTileCollection collection)
	{
		base.Title = instanceApp.Title;
		string value = SPAppUtils.GetIconUrlForUI(instanceApp, collection.GetCorporateCatalogAccessor(instanceApp), collection.Web);
		if (string.IsNullOrWhiteSpace(value))
		{
			value = SPAppUtils.GetGenericAppThumbnail(collection.Web);
		}
		base.Thumbnail = value;
		base.Target = ((instanceApp.LaunchUrl != null) ? SPAppUtils.GetTarget(instanceApp, collection.Web) : string.Empty);
		base.LastModified = SPAppUtils.GetFriendlyDateTime(instanceApp.UtcCreationTime, collection.Web);
		base.LastModifiedDate = instanceApp.UtcCreationTime;
		base.ChildCount = SPAppTile.InvalidChildCount;
		base.AppId = instanceApp.Id;
		base.ProductId = instanceApp.App.ProductId;
		base.AssetId = instanceApp.App.AssetId;
		base.AppSource = instanceApp.App.Source;
		base.ContentMarket = instanceApp.App.ContentMarket;
		base.CustomSettingsUrl = ((instanceApp.SettingsPageUrl == null) ? null : instanceApp.SettingsPageUrl.ToString());
		base.AppPrincipalId = instanceApp.AppPrincipalId;
		base.IsCorporateCatalogSite = collection.IsCorpSite;
		base.AppStatus = ConvertStatusFrom(instanceApp.Status);
	}

	private AppStatus ConvertStatusFrom(SPAppInstanceStatus appInstanceStatus)
	{
		switch (appInstanceStatus)
		{
		case SPAppInstanceStatus.InvalidStatus:
			return AppStatus.InvalidStatus;
		case SPAppInstanceStatus.Installing:
			return AppStatus.Installing;
		case SPAppInstanceStatus.Canceling:
			return AppStatus.Canceling;
		case SPAppInstanceStatus.Uninstalling:
			return AppStatus.Uninstalling;
		case SPAppInstanceStatus.Installed:
			return AppStatus.Installed;
		case SPAppInstanceStatus.Upgrading:
			return AppStatus.Upgrading;
		case SPAppInstanceStatus.Initialized:
			return AppStatus.Initialized;
		case SPAppInstanceStatus.UpgradeCanceling:
			return AppStatus.UpgradeCanceling;
		case SPAppInstanceStatus.Disabling:
			return AppStatus.Disabling;
		case SPAppInstanceStatus.Disabled:
			return AppStatus.Disabled;
		case SPAppInstanceStatus.SecretRolling:
			return AppStatus.SecretRolling;
		case SPAppInstanceStatus.Recycling:
			return AppStatus.Recycling;
		case SPAppInstanceStatus.Recycled:
			return AppStatus.Recycled;
		case SPAppInstanceStatus.Restoring:
			return AppStatus.Restoring;
		case SPAppInstanceStatus.RestoreCanceling:
			return AppStatus.RestoreCanceling;
		default:
			ULS.SendTraceTag(19800791u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, $"Unknown value '{appInstanceStatus.ToString()}' for appInstanceStatus.");
			return AppStatus.InvalidStatus;
		}
	}
}
