using System;
using System.Globalization;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint
{
	// Token: 0x0200128B RID: 4747
	internal class SPFeatureAppTile : SPAppTile
	{
		// Token: 0x0600BC29 RID: 48169 RVA: 0x004C3FC4 File Offset: 0x004C21C4
		internal SPFeatureAppTile(SPFeature featureApp, SPAppTileCollection collection)
		{
			CultureInfo cultureInfo = (featureApp.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
			base.Title = featureApp.Definition.GetTitleWithDefault(cultureInfo);
			string text = SPAppUtils.GetFeatureThumbnail(featureApp, collection.Web);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = SPAppUtils.GetGenericAppThumbnail(collection.Web);
			}
			base.Thumbnail = text;
			base.Target = SPAppUtils.GetTarget(featureApp, collection.Web);
			base.LastModified = SPAppUtils.GetFriendlyDateTime(featureApp.TimeActivated, collection.Web);
			base.LastModifiedDate = featureApp.TimeActivated;
			base.ChildCount = SPAppTile.InvalidChildCount;
			base.AppId = featureApp.DefinitionId;
			base.Description = featureApp.Definition.GetDescription(SPContext.Current.Web.Locale);
			base.Version = Convert.ToString(featureApp.Definition.Version);
			base.AssetId = SPOutOfBoxAppId.GetOOBAppId(featureApp.Definition);
		}

		// Token: 0x1700383A RID: 14394
		// (get) Token: 0x0600BC2A RID: 48170 RVA: 0x004C40CD File Offset: 0x004C22CD
		internal override AppType AppType
		{
			get
			{
				return AppType.Feature;
			}
		}
	}
}
