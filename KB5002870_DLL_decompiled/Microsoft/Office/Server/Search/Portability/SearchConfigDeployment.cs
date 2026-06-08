using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.Office.Server.Search.Portability;

public class SearchConfigDeployment : ISearchConfigDeployment
{
	private enum AppMaxPermissionLevel
	{
		None,
		WriteToParent,
		RunJS
	}

	public void ImportSearchConfiguration(Stream searchSettingsStream, SPWeb web, SPAppPrincipal appPrincipal, Dictionary<string, string> tokens)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SearchObjectOwner val = new SearchObjectOwner((SearchObjectLevel)0, web);
		string searchConfigXml = GetSearchConfigXml(searchSettingsStream);
		PerformSecurityValidation(searchConfigXml, appPrincipal, web);
		SearchConfigurationPortability val2 = new SearchConfigurationPortability(web.Site);
		val2.ImportSearchConfiguration(val, searchConfigXml, tokens);
	}

	public bool RevertSearchConfiguration(Stream searchSettingsStream, SPWeb web)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		SearchObjectOwner val = new SearchObjectOwner((SearchObjectLevel)0, web);
		string searchConfigXml = GetSearchConfigXml(searchSettingsStream);
		SearchConfigurationPortability val2 = new SearchConfigurationPortability(web.Site);
		val2.DeleteSearchConfiguration(val, searchConfigXml);
		return true;
	}

	private string GetSearchConfigXml(Stream settings)
	{
		UTF8Encoding encoding = new UTF8Encoding();
		StreamReader streamReader = new StreamReader(settings, encoding);
		return streamReader.ReadToEnd();
	}

	private void PerformSecurityValidation(string searchSettings, SPAppPrincipal appPrincipal, SPWeb web)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		SearchConfigurationSettings val = new SearchConfigurationSettings(searchSettings);
		List<SearchQueryConfigurationSettings> searchQueryConfigurationSettings = val.SearchQueryConfigurationSettings;
		SPAppPrincipalPermissionsManager val2 = new SPAppPrincipalPermissionsManager(web);
		SPAppPrincipalPermissionKind appPrincipalSiteSubscriptionContentPermission = val2.GetAppPrincipalSiteSubscriptionContentPermission(appPrincipal);
		SPAppPrincipalPermissionKind appPrincipalSitePermission = val2.GetAppPrincipalSitePermission(appPrincipal);
		AppMaxPermissionLevel appPermLevel = GetAppPermLevel(appPrincipalSiteSubscriptionContentPermission, appPrincipalSitePermission);
		if (appPermLevel == AppMaxPermissionLevel.RunJS)
		{
			return;
		}
		foreach (SearchQueryConfigurationSettings item in searchQueryConfigurationSettings)
		{
			if (item.DeployToParent)
			{
				if (appPermLevel != AppMaxPermissionLevel.WriteToParent)
				{
					string message = StringResourceManager.GetString((LocStringId)3886);
					throw new UnauthorizedAccessException(message);
				}
				if (ContainsCustomJavaScriptAtParent(item))
				{
					string message2 = StringResourceManager.GetString((LocStringId)3887);
					throw new UnauthorizedAccessException(message2);
				}
			}
		}
	}

	private bool ContainsCustomJavaScriptAtParent(SearchQueryConfigurationSettings queryConfigurationSettings)
	{
		List<QueryRule> queryRules = queryConfigurationSettings.QueryRules;
		List<ResultItemType> resultTypes = queryConfigurationSettings.ResultTypes;
		foreach (QueryRule item in queryRules)
		{
			foreach (CreateResultBlockAction item2 in (OrderedCollectionBase<CreateResultBlockAction>)(object)item.CreateResultBlockActions)
			{
				if (IsNotOOBTemplate(item2.GroupTemplateId))
				{
					return true;
				}
				if (IsNotOOBTemplate(item2.ItemTemplateId))
				{
					return true;
				}
			}
		}
		foreach (ResultItemType item3 in resultTypes)
		{
			if (IsNotOOBTemplate(item3.DisplayTemplateUrl))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsNotOOBTemplate(string template)
	{
		if (!template.StartsWith("~sitecollection/_catalogs/masterpage", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	private AppMaxPermissionLevel GetAppPermLevel(SPAppPrincipalPermissionKind tenantPermKind, SPAppPrincipalPermissionKind sitePermKind)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		if ((int)tenantPermKind == 5 || (int)sitePermKind == 5)
		{
			return AppMaxPermissionLevel.RunJS;
		}
		if ((int)tenantPermKind == 3 || (int)sitePermKind == 3 || (int)tenantPermKind == 4 || (int)sitePermKind == 4)
		{
			return AppMaxPermissionLevel.WriteToParent;
		}
		return AppMaxPermissionLevel.None;
	}
}
