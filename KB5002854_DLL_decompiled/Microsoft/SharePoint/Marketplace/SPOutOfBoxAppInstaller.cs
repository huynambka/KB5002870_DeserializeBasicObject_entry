using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPOutOfBoxAppInstaller
{
	private const string ListCreationPageName = "new.aspx";

	private SPWeb web;

	internal SPOutOfBoxAppInstaller(SPWeb web)
	{
		this.web = web;
	}

	internal void InstallFeatureApp(Guid featureId, SPFeatureDefinitionScope featureDefinitionScope)
	{
		if (web.Features[featureId] == null)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				web.Features.Add(featureId, web.Site.CompatibilityLevel, force: false, featureDefinitionScope);
			}
		}
	}

	internal static string GetListCreationPageUrl(SPWeb web, string queryString)
	{
		string pageUrl = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(web), "new.aspx");
		return AppendQueryString(pageUrl, queryString);
	}

	internal static string AppendQueryString(string pageUrl, string queryString)
	{
		bool flag = pageUrl.IndexOf('?') != -1;
		return string.Format(CultureInfo.CurrentUICulture, flag ? "{0}&{1}" : "{0}?{1}", new object[2] { pageUrl, queryString });
	}
}
