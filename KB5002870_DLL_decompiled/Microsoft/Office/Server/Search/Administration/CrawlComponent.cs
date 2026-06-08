using System;
using System.Globalization;
using System.Management;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.Topology;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrawlComponent : SearchComponent<CrawlComponentState>
{
	private Guid id;

	private bool master;

	private string indexLocation;

	private int number;

	private int scopeCompilationId;

	private DateTime reportTime;

	private CrawlComponentSummaryState summaryState;

	internal CrawlComponentSummaryState SummaryState
	{
		get
		{
			summaryState = CrawlComponentSummaryState.Online;
			if (base.State == CrawlComponentState.Uninitialized && base.DesiredState == CrawlComponentState.Ready)
			{
				summaryState = CrawlComponentSummaryState.Initializing;
			}
			if (base.State == CrawlComponentState.Ready && base.DesiredState == CrawlComponentState.Ready)
			{
				summaryState = CrawlComponentSummaryState.Online;
			}
			if (base.State == CrawlComponentState.DisableForRemove || base.DesiredState == CrawlComponentState.Uninitialized)
			{
				summaryState = CrawlComponentSummaryState.Deleting;
			}
			if (base.State == CrawlComponentState.Disabled)
			{
				summaryState = CrawlComponentSummaryState.NotResponding;
			}
			if (base.State == CrawlComponentState.Inactive && base.DesiredState == CrawlComponentState.Ready)
			{
				summaryState = CrawlComponentSummaryState.Recovering;
			}
			return summaryState;
		}
	}

	public Guid Id => id;

	public string IndexLocation => indexLocation;

	public string DisplayName { get; private set; }

	internal override ComponentRole ComponentRole => ComponentRole.Crawl;

	internal int Number
	{
		get
		{
			EnsureRefresh();
			return number;
		}
	}

	internal bool Master
	{
		get
		{
			EnsureRefresh();
			return master;
		}
	}

	internal int ScopeCompilationId
	{
		get
		{
			EnsureRefresh();
			return scopeCompilationId;
		}
	}

	internal DateTime ReportTime
	{
		get
		{
			EnsureRefresh();
			return reportTime;
		}
	}

	internal void SetDesiredState(CrawlComponentState value)
	{
		application.SettingsSearchApi.UpdateCrawlComponent(id, master, (SearchApi.CrawlComponentState)value);
		desiredState = value;
	}

	internal void SetState(CrawlComponentState value)
	{
		application.SettingsSearchApi.ReportCrawlComponentState(id, (SearchApi.CrawlComponentState)value);
		state = value;
	}

	internal CrawlComponent(SearchServiceApplication application, SearchApi.CrawlComponentInfo source)
		: base(application, source.serverId)
	{
		id = source.id;
		Refresh(source);
	}

	internal void Refresh(SearchApi.CrawlComponentInfo source)
	{
		number = source.number;
		RefreshServerNameInTable(source.serverName);
		RefreshName(SearchApi.MakeCrawlComponentName(application, source.number));
		DisplayName = typeof(Microsoft.Office.Server.Search.Administration.Topology.CrawlComponent).Name + source.number;
		master = source.master;
		RefreshState((CrawlComponentState)source.state, (CrawlComponentState)source.desiredState);
		indexLocation = source.localStoragePath;
		scopeCompilationId = source.scopeCompilationId;
		reportTime = source.reportTime;
		if (source.serverId == Guid.Empty)
		{
			if (!string.IsNullOrEmpty(source.serverName))
			{
				SPServer value = ((SPPersistedObjectCollection<SPServer>)(object)((SPPersistedObject)base.SearchApplication).Farm.Servers).GetValue<SPServer>(source.serverName);
				if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.NoServer), new object[1] { source.serverName }));
				}
				ULS.SendTraceTag(1717922617u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "setting server id of crawl component server {0} to {1}", source.serverName, ((SPPersistedObject)value).Id);
				base.SearchApplication.SettingsSearchApi.SetCrawlComponentServerId(id, ((SPPersistedObject)value).Id);
				RefreshServerId(((SPPersistedObject)value).Id);
			}
		}
		else
		{
			RefreshServerId(source.serverId);
		}
		Refreshed();
	}

	protected override void Refresh()
	{
		SearchApi.CrawlComponentInfo crawlComponent = application.SettingsSearchApi.GetCrawlComponent(id);
		Refresh(crawlComponent);
	}

	public void Delete()
	{
		application.SettingsSearchApi.DeleteCrawlComponent(Id);
		application.CrawlComponents.ForceRefresh();
	}

	internal void ShareTempPath()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		string text = application.ApplicationName + "-crawl-" + Number;
		string text2 = string.Empty;
		object obj = null;
		try
		{
			obj = new ComponentRegistry(text).GetValue("GathererDataPath");
		}
		catch (Exception)
		{
			return;
		}
		if (obj != null)
		{
			text2 = obj as string;
		}
		if (string.IsNullOrEmpty(text2))
		{
			return;
		}
		if ((int)SPServer.LocalServerRole == 3)
		{
			ULS.SendTraceTag(7905430u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			new ComponentRegistry(text).SetValue("GathererDataShare", text2, RegistryValueKind.String);
			return;
		}
		string empty = string.Empty;
		int num = text2.IndexOf("\\");
		int num2 = text2.IndexOf("\\", num + 1);
		while (text2.IndexOf("\\", num2 + 1) != -1)
		{
			num = num2;
			num2 = text2.IndexOf("\\", num2 + 1);
		}
		string text3;
		if (text2.EndsWith("\\"))
		{
			empty = text2.Substring(num + 1, num2 - num - 1) + "_" + text;
			text3 = text2.Substring(0, text2.Length - 1);
		}
		else
		{
			empty = text2.Substring(num2 + 1, text2.Length - num2 - 1) + "_" + text;
			text3 = text2;
		}
		new ComponentRegistry(text).SetValue("GathererDataShare", "\\\\" + ((SPPersistedObject)SPServer.Local).Name + "\\" + empty + "\\", RegistryValueKind.String);
		if (NeedToShareTemp(empty, text3))
		{
			SPServer.CreateFileShare(empty, "Crawled Files Share" + text, text3);
		}
	}

	internal void VerifyLocalStoragePath()
	{
		try
		{
			RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
			string componentName = application.ApplicationName + "-crawl-" + Number;
			RegistryKey registryKey2 = registryKey.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search");
			RegistryKey registryKey3 = registryKey2.OpenSubKey("Applications");
			RegistryKey registryKey4 = registryKey3.OpenSubKey(componentName);
			RegistryKey registryKey5 = registryKey4.OpenSubKey("CatalogNames");
			object value = registryKey5.GetValue("IsSPO");
			if (value != null && (int)value != 0)
			{
				RegistryKey registryKey6 = registryKey2.OpenSubKey("Setup");
				string value2 = (string)registryKey6.GetValue("DataDirectory");
				ComponentRegistry componentRegistry = new ComponentRegistry(componentName);
				string text = (string)componentRegistry.GetValue("LocalStoragePath");
				if (!text.StartsWith(value2, ignoreCase: true, CultureInfo.InvariantCulture))
				{
					componentRegistry.SetValue("LocalStoragePath", value2, RegistryValueKind.String);
					application.SearchApi.IncreaseRegistryVersion();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6947990u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "VerifyLocalStoragePath failed with {0}", ex.Message);
		}
	}

	internal bool NeedToShareTemp(string shareName, string tempPath)
	{
		ManagementClass managementClass = new ManagementClass("Win32_Share");
		ManagementObjectCollection instances = managementClass.GetInstances();
		foreach (ManagementObject item in instances)
		{
			if ((string)item["Name"] == shareName && (string)item["Path"] == tempPath)
			{
				return false;
			}
		}
		return true;
	}
}
