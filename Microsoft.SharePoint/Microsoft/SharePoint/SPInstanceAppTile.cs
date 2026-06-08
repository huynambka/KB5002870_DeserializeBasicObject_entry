using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x0200128A RID: 4746
	internal class SPInstanceAppTile : SPAppTile
	{
		// Token: 0x0600BC26 RID: 48166 RVA: 0x004C3DD4 File Offset: 0x004C1FD4
		internal SPInstanceAppTile(SPAppInstance instanceApp, SPAppTileCollection collection)
		{
			base.Title = instanceApp.Title;
			string text = SPAppUtils.GetIconUrlForUI(instanceApp, collection.GetCorporateCatalogAccessor(instanceApp), collection.Web);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = SPAppUtils.GetGenericAppThumbnail(collection.Web);
			}
			base.Thumbnail = text;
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
			base.AppStatus = this.ConvertStatusFrom(instanceApp.Status);
		}

		// Token: 0x17003839 RID: 14393
		// (get) Token: 0x0600BC27 RID: 48167 RVA: 0x004C3F13 File Offset: 0x004C2113
		internal override AppType AppType
		{
			get
			{
				return AppType.Instance;
			}
		}

		// Token: 0x0600BC28 RID: 48168 RVA: 0x004C3F18 File Offset: 0x004C2118
		private AppStatus ConvertStatusFrom(SPAppInstanceStatus appInstanceStatus)
		{
			switch (appInstanceStatus)
			{
			case SPAppInstanceStatus.InvalidStatus:
				return AppStatus.InvalidStatus;
			case SPAppInstanceStatus.Installing:
				return AppStatus.Installing;
			case SPAppInstanceStatus.Uninstalling:
				return AppStatus.Uninstalling;
			case SPAppInstanceStatus.Installed:
				return AppStatus.Installed;
			case SPAppInstanceStatus.Canceling:
				return AppStatus.Canceling;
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
			}
			ULS.SendTraceTag(19800791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format("Unknown value '{0}' for appInstanceStatus.", appInstanceStatus.ToString()));
			return AppStatus.InvalidStatus;
		}
	}
}
