using System;
using System.Globalization;
using System.Text;
using System.Web.UI;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

internal class SmtWebEcbMenu : SmtEcbMenu
{
	private const string WebMenuTemplate = "WebMenuTemplate";

	private const string WebNewSiteUrl = "WebNewSiteUrl";

	private const string WebNewSiteVariationUrl = "WebNewSiteVariationUrl";

	private const string WebNewListUrl = "WebNewListUrl";

	private const string WebPropertiesUrl = "WebPropertiesUrl";

	private const string OpenRecycleBin = "OpenRecycleBin";

	private const string WebPeopleSettingsUrl = "WebPeopleSettingsUrl";

	private const string WebPermissionsUrl = "WebPermissionsUrl";

	private const string WebTitleUrl = "WebTitleUrl";

	private const string WebNewPageUrl = "WebNewPageUrl";

	private const string WebExportUrl = "WebExportUrl";

	private const string WebImportUrl = "WebImportUrl";

	internal SmtWebEcbMenu(Control ownerControl, ISmtPageControl smtPageControl, ObjectSerializer treeViewObject, ObjectSerializer treeViewObjectParent, string menuPrefix)
		: base(ownerControl, smtPageControl, treeViewObject, treeViewObjectParent)
	{
		((Menu)this).TemplateId = menuPrefix + "WebMenuTemplate";
	}

	protected override void setupTypeSpecificMenu()
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		base.setupTypeSpecificMenu();
		StringBuilder stringBuilder = new StringBuilder(1024);
		SPWeb web = treeViewObject.Web;
		ICachedArea cachedArea = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.CreateObject(PublishingWeb.GetPublishingWeb(web));
		bool isArea = cachedArea.IsArea;
		bool flag = cachedArea.UserHasRights(SPContext.Current.Web, (SPBasePermissions)2);
		bool flag2 = cachedArea.UserHasRights(SPContext.Current.Web, (SPBasePermissions)8388608);
		bool flag3 = cachedArea.UserHasRights(SPContext.Current.Web, (SPBasePermissions)1073741824);
		if (!flag || !isArea)
		{
			stringBuilder.Append("OLWebNewPage,");
		}
		if (!flag2)
		{
			stringBuilder.Append("OLWebNewSite,");
		}
		bool hideNewVariationSite = true;
		bool flag4 = true;
		if (isArea)
		{
			PublishingWeb pubWeb = PublishingWeb.GetPublishingWeb(web);
			if (pubWeb.IsMarkedAsInVariationSourceHierarchy)
			{
				string siteUrl = SPContext.Current.Site.Url;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val = new SPSite(siteUrl);
					try
					{
						CachedVariationSettings variationSettings = CachedVariationSettings.CreateVariationSettings(val);
						hideNewVariationSite = pubWeb.IsVariationTopWeb(variationSettings, checkStandalone: false);
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
			}
			flag4 = !pubWeb.IsInVariationHierarchy || pubWeb.IsMarkedAsInVariationSourceHierarchy;
		}
		if (flag4 || !isArea || !flag3)
		{
			stringBuilder.Append("OLWebExport,OLWebImport,");
		}
		else if (!flag)
		{
			stringBuilder.Append("OLWebImport,");
		}
		if (hideNewVariationSite || !flag2)
		{
			stringBuilder.Append("OLWebNewSiteVariation,");
		}
		if (!cachedArea.UserHasRights(SPContext.Current.Web, (SPBasePermissions)2048))
		{
			stringBuilder.Append("OLWebNewList,");
		}
		if (!cachedArea.UserHasRights(SPContext.Current.Web, (SPBasePermissions)33554432))
		{
			stringBuilder.Append("OLWebPermissions,");
		}
		if (!flag3 || string.IsNullOrEmpty(cachedArea.ParentID))
		{
			stringBuilder.Append("OLWebDelete,OLWebMove,");
			if (!flag3)
			{
				stringBuilder.Append("OLWebSettings,OLWebPeople,OLWebTitle,");
			}
		}
		if (web.IsRootWeb || !web.UserIsSiteAdmin)
		{
			stringBuilder.Append("OLWebCopy");
		}
		((Menu)this).TokenNamesAndValues.Add("WebNewSiteUrl", SmtUrlGenerator.GetCreateSiteLink(web));
		((Menu)this).TokenNamesAndValues.Add("WebNewSiteVariationUrl", SmtUrlGenerator.GetCreateSiteVariationLink(web));
		((Menu)this).TokenNamesAndValues.Add("WebNewListUrl", SmtUrlGenerator.GetCreateListLink(web));
		((Menu)this).TokenNamesAndValues.Add("WebNewPageUrl", SmtUrlGenerator.GetCreatePublishingWebNewPageLink(web.ServerRelativeUrl));
		((Menu)this).TokenNamesAndValues.Add("WebPropertiesUrl", SmtUrlGenerator.GetWebPropertiesLink(web));
		((Menu)this).TokenNamesAndValues.Add("OpenRecycleBin", string.Format(CultureInfo.InvariantCulture, "javascript:window.open('{0}');", new object[1] { SmtUrlGenerator.GetRecycleBinLink(web) }));
		((Menu)this).TokenNamesAndValues.Add("WebPeopleSettingsUrl", SmtUrlGenerator.GetWebPeopleSettingsLink(web));
		((Menu)this).TokenNamesAndValues.Add("WebPermissionsUrl", SmtUrlGenerator.GetWebPermissionsLink(web));
		((Menu)this).TokenNamesAndValues.Add("WebTitleUrl", SmtUrlGenerator.GetWebEditTitleLink(web));
		if (stringBuilder.Length > 0)
		{
			string text = stringBuilder.ToString().Trim();
			int length = (text.EndsWith(",", StringComparison.OrdinalIgnoreCase) ? text.LastIndexOf(",", StringComparison.OrdinalIgnoreCase) : text.Length);
			string hiddenMenuItemIds = text.Substring(0, length);
			((Menu)this).HiddenMenuItemIds = hiddenMenuItemIds;
		}
	}
}
