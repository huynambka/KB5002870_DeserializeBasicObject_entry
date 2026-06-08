using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.ServiceProcess;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.Win32;

namespace Microsoft.Search.Administration.Security;

internal class ApplicationsRegistry : RegistryRoot
{
	private static object unprovisionApplicationsLock = new object();

	protected string ApplicationsKeyPath => base.SearchRegistryRoot + "\\Applications";

	internal ApplicationsRegistry(string stringSearchRegistryRoot)
		: base(stringSearchRegistryRoot)
	{
	}

	internal override bool Provision()
	{
		using (GetRegistryKey(Microsoft.Win32.Registry.LocalMachine, ApplicationsKeyPath))
		{
		}
		return true;
	}

	internal override void Unprovision()
	{
	}

	internal void UnprovisionStaleApplications()
	{
		UnprovisionStaleApplications(null);
	}

	internal void UnprovisionStaleApplications(IDictionary legitimateGathererApplicationNames)
	{
		using RegistryKey registryKey = GetRegistryKey(Microsoft.Win32.Registry.LocalMachine, ApplicationsKeyPath);
		if (registryKey == null)
		{
			return;
		}
		string[] subKeyNames = registryKey.GetSubKeyNames();
		if (subKeyNames != null)
		{
			string[] array = subKeyNames;
			foreach (string gathererApplicationName in array)
			{
				RemoveGathererApplication(legitimateGathererApplicationNames, gathererApplicationName);
			}
		}
	}

	private void RemoveGathererApplication(IDictionary legitimateGathererApplicationNames, string gathererApplicationName)
	{
		if (legitimateGathererApplicationNames != null && legitimateGathererApplicationNames[gathererApplicationName] != null)
		{
			if (!(bool)legitimateGathererApplicationNames[gathererApplicationName])
			{
				ULS.SendTraceTag(1684878693u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "removing registry values for gatherer application {0} (called from {1})", gathererApplicationName, new StackTrace().ToString());
				new ApplicationRegistry(base.SearchRegistryRoot, gathererApplicationName).Unprovision();
			}
		}
		else
		{
			RemoveGathererApplication(gathererApplicationName);
		}
	}

	private void RemoveGathererApplication(string gathererApplicationName)
	{
		SearchApi searchApi = SearchApiFactory.CreateSearchApi(SPServer.Local);
		try
		{
			searchApi.RemoveApp(gathererApplicationName, null);
		}
		catch
		{
			try
			{
				searchApi.DismountApp(gathererApplicationName);
			}
			catch
			{
			}
		}
		new ApplicationRegistry(base.SearchRegistryRoot, gathererApplicationName).Unprovision();
	}

	internal void UnprovisionApplicationsStartingWith(string appName)
	{
		lock (unprovisionApplicationsLock)
		{
			using RegistryKey registryKey = GetRegistryKey(Microsoft.Win32.Registry.LocalMachine, ApplicationsKeyPath);
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
			for (int i = 1; i <= 5; i++)
			{
				try
				{
					((SPWindowsServiceInstance)value).Stop();
				}
				catch (System.ServiceProcess.TimeoutException)
				{
					if (i == 5)
					{
						throw;
					}
					continue;
				}
				break;
			}
			if (registryKey != null)
			{
				string[] subKeyNames = registryKey.GetSubKeyNames();
				if (subKeyNames != null)
				{
					string[] array = subKeyNames;
					foreach (string text in array)
					{
						if (text.StartsWith(appName, StringComparison.InvariantCultureIgnoreCase))
						{
							new ApplicationRegistry(base.SearchRegistryRoot, text).Unprovision();
						}
					}
				}
			}
			try
			{
				((SPWindowsServiceInstance)value).Start();
			}
			catch (InvalidOperationException ex2)
			{
				if (!(ex2.InnerException is Win32Exception { NativeErrorCode: 1053 }))
				{
					throw;
				}
				ULS.SendTraceTag(1684878696u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "UnprovisionApplicationsStartingWith: Ignoring timeout while starting the search service");
			}
		}
	}
}
