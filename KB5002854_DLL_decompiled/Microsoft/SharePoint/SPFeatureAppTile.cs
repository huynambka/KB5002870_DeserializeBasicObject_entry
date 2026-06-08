using System;
using System.Globalization;
using Microsoft.SharePoint.Marketplace.OfficeProxy;

namespace Microsoft.SharePoint;

internal class SPFeatureAppTile : SPAppTile
{
	internal override AppType AppType => AppType.Feature;

	internal SPFeatureAppTile(SPFeature featureApp, SPAppTileCollection collection)
	{
		CultureInfo ci = (featureApp.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
		base.Title = featureApp.Definition.GetTitleWithDefault(ci);
		string value = SPAppUtils.GetFeatureThumbnail(featureApp, collection.Web);
		if (string.IsNullOrWhiteSpace(value))
		{
			value = SPAppUtils.GetGenericAppThumbnail(collection.Web);
		}
		base.Thumbnail = value;
		base.Target = SPAppUtils.GetTarget(featureApp, collection.Web);
		base.LastModified = SPAppUtils.GetFriendlyDateTime(featureApp.TimeActivated, collection.Web);
		base.LastModifiedDate = featureApp.TimeActivated;
		base.ChildCount = SPAppTile.InvalidChildCount;
		base.AppId = featureApp.DefinitionId;
		base.Description = featureApp.Definition.GetDescription(SPContext.Current.Web.Locale);
		base.Version = Convert.ToString(featureApp.Definition.Version);
		base.AssetId = SPOutOfBoxAppId.GetOOBAppId(featureApp.Definition);
	}
}
