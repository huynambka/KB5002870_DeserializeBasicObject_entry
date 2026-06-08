using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal class DataAccessRegistry : ApplicationRegistry
{
	private string[] SearchCrawlStoreLegacyConnectionStrings;

	private string[] SearchCrawlStoreConnectionStrings;

	private string[] SearchLinksStoreLegacyConnectionStrings;

	private string[] SearchLinksStoreConnectionStrings;

	private string[] SearchAnalyticsReportingStoreLegacyConnectionStrings;

	private string[] SearchAnalyticsReportingStoreConnectionStrings;

	private string[] SearchCrawlStoreIds;

	private string[] SearchLinksStoreIds;

	private string[] SearchAnalyticsReportingStoreIds;

	private string SearchDatabaseLegacyConnectionString = string.Empty;

	private string SearchDatabaseConnectionString = string.Empty;

	private string SearchAdminDatabaseConnectionString = string.Empty;

	private string SearchAdminDatabaseLegacyConnectionString = string.Empty;

	protected string DataAccessKeyPath => base.ApplicationKeyPath + "\\ResourceManager";

	internal DataAccessRegistry(string searchRegistryRoot, string application, string[] searchCrawlStoreLegacyConnectionStrings, string[] searchCrawlStoreConnectionStrings, string[] searchCrawlStoreIds, string[] searchLinksStoreLegacyConnectionStrings, string[] searchLinksStoreConnectionStrings, string[] searchLinksStoreIds, string[] searchAnalyticsReportingStoreLegacyConnectionStrings, string[] searchAnalyticsReportingStoreConnectionStrings, string[] searchAnalyticsReportingStoreIds, string searchAdminDatabaseLegacyConnectionString, string searchAdminDatabaseConnectionString)
		: base(searchRegistryRoot, application)
	{
		if (searchCrawlStoreLegacyConnectionStrings != null && searchCrawlStoreConnectionStrings != null && searchCrawlStoreIds != null)
		{
			SearchCrawlStoreLegacyConnectionStrings = searchCrawlStoreLegacyConnectionStrings;
			SearchCrawlStoreConnectionStrings = searchCrawlStoreConnectionStrings;
			SearchCrawlStoreIds = searchCrawlStoreIds;
		}
		if (searchLinksStoreLegacyConnectionStrings != null && searchLinksStoreConnectionStrings != null && searchLinksStoreIds != null)
		{
			SearchLinksStoreLegacyConnectionStrings = searchLinksStoreLegacyConnectionStrings;
			SearchLinksStoreConnectionStrings = searchLinksStoreConnectionStrings;
			SearchLinksStoreIds = searchLinksStoreIds;
		}
		if (searchAnalyticsReportingStoreLegacyConnectionStrings != null && searchAnalyticsReportingStoreConnectionStrings != null && searchAnalyticsReportingStoreIds != null)
		{
			SearchAnalyticsReportingStoreLegacyConnectionStrings = searchAnalyticsReportingStoreLegacyConnectionStrings;
			SearchAnalyticsReportingStoreConnectionStrings = searchAnalyticsReportingStoreConnectionStrings;
			SearchAnalyticsReportingStoreIds = searchAnalyticsReportingStoreIds;
		}
		if (searchAdminDatabaseLegacyConnectionString != null && searchAdminDatabaseConnectionString != null)
		{
			SearchAdminDatabaseLegacyConnectionString = searchAdminDatabaseLegacyConnectionString.Trim();
			SearchAdminDatabaseConnectionString = searchAdminDatabaseConnectionString.Trim();
			SearchDatabaseLegacyConnectionString = SearchAdminDatabaseLegacyConnectionString;
			SearchDatabaseConnectionString = SearchAdminDatabaseConnectionString;
		}
	}

	internal DataAccessRegistry(string searchRegistryRoot, string application)
		: base(searchRegistryRoot, application)
	{
	}

	internal override bool Provision()
	{
		base.Provision();
		using (RegistryKey registryKey = GetRegistryKey(Microsoft.Win32.Registry.LocalMachine, DataAccessKeyPath))
		{
			Registry.EnsureValue(registryKey, "LegacySearch", SearchDatabaseLegacyConnectionString);
			Registry.EnsureValue(registryKey, "LegacyAdmin", SearchAdminDatabaseLegacyConnectionString);
			Registry.EnsureValue(registryKey, "Search", SearchDatabaseConnectionString);
			Registry.EnsureValue(registryKey, "Admin", SearchAdminDatabaseConnectionString);
			registryKey.GetValueNames();
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			string[] valueNames = registryKey.GetValueNames();
			foreach (string text in valueNames)
			{
				if ((text.StartsWith("LegacyPropertyStore") && text != "LegacyPropertyStore") || (text.StartsWith("LegacyGatherer") && text != "LegacyGatherer") || (text.StartsWith("Gatherer") && text != "Gatherer"))
				{
					dictionary.Add(text, value: true);
				}
			}
			if (SearchCrawlStoreLegacyConnectionStrings != null && SearchCrawlStoreConnectionStrings != null && SearchCrawlStoreIds != null)
			{
				if (SearchCrawlStoreConnectionStrings.Length > 0)
				{
					Registry.EnsureValue(registryKey, "Gatherer", SearchCrawlStoreConnectionStrings[0]);
					Registry.EnsureValue(registryKey, "LegacyGatherer", SearchCrawlStoreLegacyConnectionStrings[0]);
				}
				for (int j = 0; j < SearchCrawlStoreConnectionStrings.Length; j++)
				{
					string text2 = "Gatherer" + SearchCrawlStoreIds[j];
					Registry.EnsureValue(registryKey, text2, SearchCrawlStoreConnectionStrings[j]);
					dictionary.Remove(text2);
					string text3 = "LegacyGatherer" + SearchCrawlStoreIds[j];
					Registry.EnsureValue(registryKey, text3, SearchCrawlStoreLegacyConnectionStrings[j]);
					dictionary.Remove(text3);
				}
			}
			if (SearchLinksStoreLegacyConnectionStrings != null && SearchLinksStoreConnectionStrings != null && SearchLinksStoreIds != null)
			{
				if (SearchLinksStoreConnectionStrings.Length > 0)
				{
					Registry.EnsureValue(registryKey, "Links", SearchLinksStoreConnectionStrings[0]);
					Registry.EnsureValue(registryKey, "LegacyLinks", SearchLinksStoreLegacyConnectionStrings[0]);
				}
				for (int k = 0; k < SearchLinksStoreConnectionStrings.Length; k++)
				{
					string text4 = "Links" + SearchLinksStoreIds[k];
					Registry.EnsureValue(registryKey, text4, SearchLinksStoreConnectionStrings[k]);
					dictionary.Remove(text4);
					string text5 = "LegacyLinks" + SearchLinksStoreIds[k];
					Registry.EnsureValue(registryKey, text5, SearchLinksStoreLegacyConnectionStrings[k]);
					dictionary.Remove(text5);
				}
			}
			if (SearchAnalyticsReportingStoreLegacyConnectionStrings != null && SearchAnalyticsReportingStoreConnectionStrings != null && SearchAnalyticsReportingStoreIds != null)
			{
				if (SearchAnalyticsReportingStoreConnectionStrings.Length > 0)
				{
					Registry.EnsureValue(registryKey, "AnalyticsReporting", SearchAnalyticsReportingStoreConnectionStrings[0]);
					Registry.EnsureValue(registryKey, "LegacyAnalyticsReporting", SearchAnalyticsReportingStoreLegacyConnectionStrings[0]);
				}
				for (int l = 0; l < SearchAnalyticsReportingStoreConnectionStrings.Length; l++)
				{
					string text6 = "AnalyticsReporting" + SearchAnalyticsReportingStoreIds[l];
					Registry.EnsureValue(registryKey, text6, SearchAnalyticsReportingStoreConnectionStrings[l]);
					dictionary.Remove(text6);
					string text7 = "LegacyAnalyticsReporting" + SearchAnalyticsReportingStoreIds[l];
					Registry.EnsureValue(registryKey, text7, SearchAnalyticsReportingStoreLegacyConnectionStrings[l]);
					dictionary.Remove(text7);
				}
			}
			foreach (string key in dictionary.Keys)
			{
				registryKey.DeleteValue(key);
			}
		}
		return true;
	}

	internal override void Unprovision()
	{
		try
		{
			ULS.SendTraceTag(1684878708u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Remove application SQL connection strings from '{0}'.", DataAccessKeyPath);
			Microsoft.Win32.Registry.LocalMachine.DeleteSubKeyTree(DataAccessKeyPath);
		}
		catch (ArgumentException)
		{
		}
	}
}
