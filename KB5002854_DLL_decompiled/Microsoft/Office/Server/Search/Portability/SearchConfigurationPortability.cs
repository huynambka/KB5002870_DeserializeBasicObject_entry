using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.Portability;

[ClientCallableType(Name = "SearchConfigurationPortability", ServerTypeId = "{F44B2C90-DDC4-49C8-8D4D-4FB56DCC3247}", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
public class SearchConfigurationPortability : ISearchConfigurationPortability
{
	private const string defaultSourceId = "<DefaultSourceId>00000000-0000-0000-0000-000000000000</DefaultSourceId>";

	private const string queryRules = "<QueryRules xmlns:d4p1=\"http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08\" />";

	private const string searchSources = "<Sources xmlns:d4p1=\"http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.Administration.Query\" />";

	private const string rankingModel = "<RankingModels xmlns:d3p1=\"http://schemas.microsoft.com/2003/10/Serialization/Arrays\" />";

	private const string resultTypes = "<ResultTypes xmlns:d4p1=\"http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.Administration\" />";

	private bool applySPORestrictions;

	private SearchConfigurationSettings searchConfigSettings;

	private IEnumerable<ISearchConfigurationPortabilityHandler> handlers;

	private SearchConfigurationPortabilityContext searchConfigContext;

	private SPSite currentSite;

	private static Guid searchConfigurationSettingsFieldsFeatureId = new Guid("41DFB393-9EB6-4FE4-AF77-28E4AFCE8CDC");

	private static Guid searchConfigurationSettingsContentTypeFeatureId = new Guid("48A243CB-7B16-4B5A-B1B5-07B809B43F47");

	private static Guid searchConfigurationSettingsListTemplateFeatureId = new Guid("E47705EC-268D-4C41-AA4E-0D8727985EBC");

	private static Guid searchConfigurationSettingsListFeatureId = new Guid("ACB15743-F07B-4C83-8AF3-FFCFDF354965");

	public static Guid SearchConfigurationSettingsFieldsFeatureId => searchConfigurationSettingsFieldsFeatureId;

	public static Guid SearchConfigurationSettingsContentTypeFeatureId => searchConfigurationSettingsContentTypeFeatureId;

	public static Guid SearchConfigurationSettingsListTemplateFeatureId => searchConfigurationSettingsListTemplateFeatureId;

	public static Guid SearchConfigurationSettingsListFeatureId => searchConfigurationSettingsListFeatureId;

	[ClientCallable]
	public string ImportWarnings => searchConfigContext.SearchConfigurationWarnings.ToString();

	[ClientCallable]
	public SearchConfigurationPortability()
	{
		InitializeHandlers(SPContext.Current.Site);
		currentSite = SPContext.Current.Site;
	}

	public SearchConfigurationPortability(SPSite SPSite)
	{
		InitializeHandlers(SPSite);
		currentSite = SPSite;
	}

	public SearchConfigurationPortability(SPSite SPSite, bool applySPORestrictions)
	{
		this.applySPORestrictions = applySPORestrictions;
		InitializeHandlers(SPSite);
		currentSite = SPSite;
	}

	[ClientCallable]
	public string ExportSearchConfiguration(SearchObjectOwner owningScope)
	{
		searchConfigSettings = new SearchConfigurationSettings();
		foreach (ISearchConfigurationPortabilityHandler handler in handlers)
		{
			handler.Export(owningScope, searchConfigSettings);
		}
		LogPortabilityAction(owningScope, IsExport: true, searchConfigSettings.Serialize());
		return searchConfigSettings.Serialize();
	}

	[ClientCallable]
	public void ImportSearchConfiguration(SearchObjectOwner owningScope, string searchConfiguration)
	{
		ULS.SendTraceTag(2487713u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Starting import.");
		searchConfigSettings = new SearchConfigurationSettings(searchConfiguration);
		VerifyPermissions(owningScope);
		try
		{
			foreach (ISearchConfigurationPortabilityHandler handler in handlers)
			{
				handler.Import(owningScope, searchConfigSettings);
				ULS.SendTraceTag(2487714u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completed import by handler {0}.", handler.GetType());
			}
			LogPortabilityAction(owningScope, IsExport: false, searchConfiguration);
			ULS.SendTraceTag(2487715u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Completed import.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2487744u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Exception during import. {0}-{1}", ex.GetType(), ex.StackTrace);
			throw;
		}
	}

	[ClientCallable]
	public void ImportSearchConfiguration(SearchObjectOwner owningScope, string searchConfiguration, Dictionary<string, string> tokens)
	{
		searchConfigSettings = new SearchConfigurationSettings(searchConfiguration);
		VerifyPermissions(owningScope);
		foreach (ISearchConfigurationPortabilityHandler handler in handlers)
		{
			handler.Import(owningScope, searchConfigSettings, tokens);
		}
		LogPortabilityAction(owningScope, IsExport: false, searchConfiguration);
	}

	[ClientCallable]
	public void DeleteSearchConfiguration(SearchObjectOwner owningScope, string searchConfiguration)
	{
		searchConfigSettings = new SearchConfigurationSettings(searchConfiguration);
		foreach (ISearchConfigurationPortabilityHandler handler in handlers)
		{
			handler.Delete(owningScope, searchConfigSettings);
		}
	}

	private static void LogPortabilityAction(SearchObjectOwner owningScope, bool IsExport, string searchConfiguration)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		bool flag = !searchConfiguration.Contains("<DefaultSourceId>00000000-0000-0000-0000-000000000000</DefaultSourceId>");
		bool flag2 = !searchConfiguration.Contains("<QueryRules xmlns:d4p1=\"http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08\" />");
		bool flag3 = !searchConfiguration.Contains("<Sources xmlns:d4p1=\"http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.Administration.Query\" />");
		bool flag4 = !searchConfiguration.Contains("<RankingModels xmlns:d3p1=\"http://schemas.microsoft.com/2003/10/Serialization/Arrays\" />");
		bool flag5 = !searchConfiguration.Contains("<ResultTypes xmlns:d4p1=\"http://schemas.datacontract.org/2004/07/Microsoft.Office.Server.Search.Administration\" />");
		dictionary.Add("IsExport", IsExport);
		dictionary.Add("ProductVersion", string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", SPFarm.Local.BuildVersion.Major, SPFarm.Local.BuildVersion.Minor, SPFarm.Local.BuildVersion.Build, SPFarm.Local.BuildVersion.Revision));
		dictionary.Add("WebId", owningScope.SPWebId);
		dictionary.Add("WebTemplate", owningScope.Context.Web.WebTemplate);
		dictionary.Add("SiteId", owningScope.SPSiteId);
		dictionary.Add("DefaultSourceIsChanged", flag);
		dictionary.Add("QueryRulesIsChanged", flag2);
		dictionary.Add("SearchSourcesIsChanged", flag3);
		dictionary.Add("RankingModelIsChanged", flag4);
		dictionary.Add("ResultTypesIsChanged", flag5);
		SPSimpleUsageEventLog.WriteLog("SearchSettingsPortabilityUsage", dictionary);
	}

	private void InitializeHandlers(SPSite SPSite)
	{
		SPServiceContext context = SPServiceContext.GetContext(SPSite);
		SearchServiceApplicationProxy searchServiceApplicationProxy = context.GetDefaultProxy(typeof(SearchServiceApplicationProxy)) as SearchServiceApplicationProxy;
		searchConfigContext = new SearchConfigurationPortabilityContext(searchServiceApplicationProxy, applySPORestrictions);
		handlers = SearchConfigurationPortabilityHelper.CreateLegacyConfigurationHandlers(searchConfigContext);
	}

	private void VerifyPermissions(SearchObjectOwner owningScope)
	{
		if (owningScope.Level == SearchObjectLevel.SPSite && !UserVerification.IsSiteAuditor(currentSite))
		{
			ULS.SendTraceTag(2888463u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_UserPermissionInsufficient));
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ImportSearchConfiguration_UserPermissionInsufficient));
		}
		foreach (SearchQueryConfigurationSettings searchQueryConfigurationSetting in searchConfigSettings.SearchQueryConfigurationSettings)
		{
			if (searchQueryConfigurationSetting.DeployToParent)
			{
				if (owningScope.Level != SearchObjectLevel.SPWeb)
				{
					ULS.SendTraceTag(2888464u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, StringResourceManager.GetString(LocStringId.ImportSearchConfiguratio_InvalidDeployToParentScope));
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ImportSearchConfiguratio_InvalidDeployToParentScope));
				}
				if (!UserVerification.IsSiteAuditor(currentSite))
				{
					ULS.SendTraceTag(2888465u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, StringResourceManager.GetString(LocStringId.ImportSearchConfiguratio_DeployToParentUserPermissionInsufficient));
					throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.ImportSearchConfiguratio_DeployToParentUserPermissionInsufficient));
				}
				break;
			}
		}
	}
}
