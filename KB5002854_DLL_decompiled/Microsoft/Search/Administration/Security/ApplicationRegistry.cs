using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal class ApplicationRegistry : ApplicationsRegistry
{
	private string m_Application;

	private string Application => m_Application;

	protected string ApplicationKeyPath => base.ApplicationsKeyPath + "\\" + Application;

	internal ApplicationRegistry(string stringSearchRegistryRoot, string stringApplication)
		: base(stringSearchRegistryRoot)
	{
		m_Application = stringApplication;
	}

	internal ApplicationRegistry(string stringApplication)
		: this("Software\\Microsoft\\Office Server\\16.0\\Search", stringApplication)
	{
	}

	internal override bool Provision()
	{
		using (GetRegistryKey(Microsoft.Win32.Registry.LocalMachine, ApplicationKeyPath))
		{
		}
		return true;
	}

	internal override void Unprovision()
	{
		using (RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(ApplicationKeyPath, RegistryKeyPermissionCheck.ReadSubTree))
		{
			if (registryKey == null)
			{
				return;
			}
		}
		using RegistryKey registryKey2 = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(base.ApplicationsKeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey2 == null)
		{
			return;
		}
		ULS.SendTraceTag(1684878691u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Remove the application registry sub tree '{0}'.", Application);
		try
		{
			registryKey2.DeleteSubKeyTree(Application);
		}
		catch (ArgumentException)
		{
		}
	}

	internal void DeleteAllExceptConnectionStrings()
	{
		ULS.SendTraceTag(1731294329u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "removing all registry information except for the connection strings for gatherer application {0}", Application);
		using (RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(ApplicationKeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree))
		{
			if (registryKey != null)
			{
				string[] subKeyNames = registryKey.GetSubKeyNames();
				foreach (string text in subKeyNames)
				{
					if (!string.Equals(text, "ResourceManager", StringComparison.OrdinalIgnoreCase))
					{
						try
						{
							registryKey.DeleteSubKeyTree(text);
						}
						catch (ArgumentException)
						{
						}
					}
				}
				string[] valueNames = registryKey.GetValueNames();
				foreach (string name in valueNames)
				{
					try
					{
						registryKey.DeleteValue(name);
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}
		using RegistryKey registryKey2 = Microsoft.Win32.Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Setup\\ContentIndexCommon\\LanguageResources\\Override", RegistryKeyPermissionCheck.ReadWriteSubTree);
		try
		{
			registryKey2?.DeleteSubKeyTree(Application);
		}
		catch (ArgumentException)
		{
		}
	}

	internal void DisableGathererApplicationLoad()
	{
		using RegistryKey registryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(ApplicationKeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
		if (registryKey != null)
		{
			ULS.SendTraceTag(1684878692u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Disabling the gatherer application '{0}' by setting the default value to \"\".", Application);
			registryKey.SetValue(null, string.Empty);
		}
	}

	internal static void InstallConnectionStrings(SearchServiceApplication application, string gathererApplicationName)
	{
		InstallConnectionStrings("Software\\Microsoft\\Office Server\\16.0\\Search", application, gathererApplicationName);
	}

	internal static void InstallConnectionStrings(string registryKey, SearchServiceApplication application, string gathererApplicationName)
	{
		if ((SPPersistedObject)(object)application == (SPPersistedObject)null || (SPPersistedObject)(object)application.SearchAdminDatabase == (SPPersistedObject)null)
		{
			return;
		}
		string[] array = null;
		string[] array2 = null;
		string[] array3 = null;
		string[] array4 = null;
		string[] array5 = null;
		string[] array6 = null;
		string[] array7 = null;
		string[] array8 = null;
		string[] array9 = null;
		array = new string[application.CrawlStores.Count];
		array2 = new string[application.CrawlStores.Count];
		array3 = new string[application.CrawlStores.Count];
		int num = 0;
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)application.CrawlStores)
		{
			array[num] = ((SPDatabase)item.Database).LegacyDatabaseConnectionString;
			array2[num] = ((SPDatabase)item.Database).DatabaseConnectionString;
			array3[num] = ((SPPersistedObject)item.Database).Id.ToString();
			num++;
		}
		array4 = new string[application.LinksStores.Count];
		array5 = new string[application.LinksStores.Count];
		array6 = new string[application.LinksStores.Count];
		num = 0;
		foreach (LinksStore item2 in (IEnumerable<LinksStore>)application.LinksStores)
		{
			array4[num] = ((SPDatabase)item2.Database).LegacyDatabaseConnectionString;
			array5[num] = ((SPDatabase)item2.Database).DatabaseConnectionString;
			array6[num] = ((SPPersistedObject)item2.Database).Id.ToString();
			num++;
		}
		array7 = new string[application.AnalyticsReportingStores.Count];
		array8 = new string[application.AnalyticsReportingStores.Count];
		array9 = new string[application.AnalyticsReportingStores.Count];
		num = 0;
		foreach (AnalyticsReportingStore item3 in (IEnumerable<AnalyticsReportingStore>)application.AnalyticsReportingStores)
		{
			array7[num] = ((SPDatabase)item3.Database).LegacyDatabaseConnectionString;
			array8[num] = ((SPDatabase)item3.Database).DatabaseConnectionString;
			array9[num] = ((SPPersistedObject)item3.Database).Id.ToString();
			num++;
		}
		new DataAccessRegistry(registryKey, gathererApplicationName, array, array2, array3, array4, array5, array6, array7, array8, array9, ((SPDatabase)application.SearchAdminDatabase).LegacyDatabaseConnectionString, ((SPDatabase)application.SearchAdminDatabase).DatabaseConnectionString).Provision();
	}
}
