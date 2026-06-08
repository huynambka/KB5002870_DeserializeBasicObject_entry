using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Analytics.Internal;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class AnalyticsAdministration
{
	internal const int PageViewEventId = 1;

	internal const int AppInstallEventId = 2;

	internal const int PageViewTailTrimming = 2;

	private const char ShareNameGuidSep = '_';

	private const string defaultShareName = "Analytics";

	private const string EventStoreFolderName = "EventStore";

	private const string APEFolderName = "AE";

	internal static void InstallUsageDefinitions()
	{
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		if (!SearchAdminUtils.IsMOSSEnterpriseSKU())
		{
			ULS.SendTraceTag(1913955u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "InstallUsageDefinitions: Not a MOSSEnterpriseSKU.");
			return;
		}
		ULS.SendTraceTag(1394574u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Start installing usage definitions.");
		SPFarm local = SPFarm.Local;
		SPUsageManager local2 = SPUsageManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1394575u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The farm couldn't be obtained.");
			throw new InvalidOperationException();
		}
		if ((SPPersistedObject)(object)local2 == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1394576u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The local usage manager couldn't be obtained.");
			throw new InvalidOperationException();
		}
		SPRequestUsageDefinition local3 = SPRequestUsageDefinition.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local3)
		{
			ULS.SendTraceTag(1394577u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The SPRequestUsageDefinition couldn't be installed.");
			throw new InvalidOperationException();
		}
		try
		{
			((SPUsageDefinition)local3).EnableReceivers = true;
			((SPUsageDefinition)local3).Receivers.Remove(typeof(ViewRequestUsageReceiver));
			((SPUsageDefinition)local3).Receivers.Add(typeof(ViewRequestUsageReceiver));
			((SPPersistedObject)local3).Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(16781784u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Found duplicate of ViewRequestUsageReceiver, continuing.");
		}
		catch (SPUpdatedConcurrencyException)
		{
			ULS.SendTraceTag(16781785u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Concurrency issue found while updating requestUsageDefinition, ignoring.");
		}
		SPAnalyticsUsageDefinition local4 = SPAnalyticsUsageDefinition.Local;
		if ((SPPersistedObject)(object)local4 == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1394578u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The SPAnalyticsUsageDefinition couldn't be installed.");
			throw new InvalidOperationException();
		}
		try
		{
			((SPUsageDefinition)local4).EnableReceivers = true;
			((SPUsageDefinition)local4).Receivers.Remove(((object)new AnalyticsCustomRequestUsageReceiver()).GetType());
			((SPUsageDefinition)local4).Receivers.Add(((object)new AnalyticsCustomRequestUsageReceiver()).GetType());
			((SPPersistedObject)local4).Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(16781786u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Found duplicate of AnalyticsCustomRequestUsageReceiver, continuing.");
		}
		catch (SPUpdatedConcurrencyException)
		{
			ULS.SendTraceTag(16781787u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Concurrency issue found while updating analyticsUsageDefinition, ignoring.");
		}
		SPFileUsageDefinition local5 = SPFileUsageDefinition.Local;
		if ((SPPersistedObject)(object)local5 == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(4994580u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The SPFileUsageDefinition couldn't be installed.");
			throw new InvalidOperationException();
		}
		try
		{
			((SPUsageDefinition)local5).EnableReceivers = true;
			((SPUsageDefinition)local5).Receivers.Remove(typeof(FileUsageReceiver));
			((SPUsageDefinition)local5).Receivers.Add(typeof(FileUsageReceiver));
			((SPPersistedObject)local5).Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(16781788u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Found duplicate of FileUsageReceiver, continuing.");
		}
		catch (SPUpdatedConcurrencyException)
		{
			ULS.SendTraceTag(16781789u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Concurrency issue found while updating fileUsageDefinition, ignoring.");
		}
		SPUsageDefinition val = (SPUsageDefinition)SPFarm.Local.GetObject(typeof(SPUnifiedAuditEntry).Name, ((SPPersistedObject)SPFarm.Local).Id, typeof(SPSimpleUsageEventLog));
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(20722327u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The SPUsageDefinition for Unified Audit Log couldn't be installed.");
			throw new InvalidOperationException();
		}
		try
		{
			val.EnableReceivers = true;
			val.Receivers.Remove(typeof(AuditLogReceiver));
			val.Receivers.Add(typeof(AuditLogReceiver));
			((SPPersistedObject)val).Update();
		}
		catch (SPDuplicateObjectException)
		{
			ULS.SendTraceTag(20722328u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Found duplicate of AuditLogReceiver, continuing.");
		}
		catch (SPUpdatedConcurrencyException)
		{
			ULS.SendTraceTag(20722329u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "RawEventStore: Concurrency issue found while updating auditLogUsageDefinition, ignoring.");
		}
		ULS.SendTraceTag(1394579u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Finished installing usage definitions.");
	}

	private static string GetSearchDataDirectory()
	{
		string empty = string.Empty;
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\16.0\\Search\\Setup", RegistryKeyPermissionCheck.ReadSubTree);
		return registryKey.GetValue("DataDirectory") as string;
	}

	internal static void CreateDefaultStoreLocation(SearchServiceApplication serviceApplication)
	{
		try
		{
			ProvisionAnalyticsShare(serviceApplication);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394580u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: The default store location couldn't be created. Error: {0}", ex.ToString());
			throw;
		}
	}

	internal static string ProvisionAnalyticsShare(SearchServiceApplication serviceApplication)
	{
		string searchDataDirectory = GetSearchDataDirectory();
		DirectoryInfo directoryInfo = new DirectoryInfo(searchDataDirectory);
		if (!directoryInfo.Exists)
		{
			ULS.SendTraceTag(1394581u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "ProvisionAnalyticsShare: SearchDataDirectory does not exists. {0}", searchDataDirectory);
			throw new InvalidOperationException();
		}
		string text = "Analytics" + '_' + serviceApplication.ApplicationName;
		string text2 = Path.Combine(searchDataDirectory, text);
		DirectoryInfo directoryInfo2 = new DirectoryInfo(text2);
		if (directoryInfo2.Exists)
		{
			string machineName = Environment.MachineName;
			string text3 = "\\\\" + machineName + "\\" + text;
			if (ShareExists(text3))
			{
				ULS.SendTraceTag(1394582u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "ProvisionAnalyticsShare: Analytics folder and share already exists. {0}, {1}", text2, text3);
				return text3;
			}
		}
		string result = CreateAnalyticsUNCShare(searchDataDirectory, text);
		string text4 = Path.Combine(text2, "EventStore");
		Directory.CreateDirectory(text4);
		ULS.SendTraceTag(1394583u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "ProvisionAnalyticsShare: Event Store folder created. {0}", text4);
		string text5 = Path.Combine(text2, "AE");
		Directory.CreateDirectory(text5);
		ULS.SendTraceTag(1394584u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "ProvisionAnalyticsShare: APE folder created. {0}", text5);
		return result;
	}

	internal static string CreateAnalyticsUNCShare(string dirParentLocation, string shareName)
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (string.IsNullOrEmpty(dirParentLocation))
			{
				throw new ArgumentNullException("dirParentLocation");
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(dirParentLocation);
			if (!directoryInfo.Exists)
			{
				throw new ArgumentOutOfRangeException("dirParentLocation");
			}
			string text = Path.Combine(dirParentLocation, shareName);
			string machineName = Environment.MachineName;
			SPServer.CreateFileShare(shareName, string.Empty, text);
			string text2 = "\\\\" + machineName + "\\" + shareName;
			ULS.SendTraceTag(1394585u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "CreateAnalyticsUNCShare: Network Share created. {0} for {1}", text2, text);
			DirectoryInfo directoryInfo2 = new DirectoryInfo(text);
			SearchService service = SearchService.Service;
			if ((SPPersistedObject)(object)service != (SPPersistedObject)null)
			{
				new FileSystem("WSS_WPG", "WSS_ADMIN_WPG").EnsureACL(directoryInfo2, ((SPWindowsService)service).ProcessIdentity.Username);
			}
			else
			{
				ULS.SendTraceTag(1394586u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "CreateAnalyticsUNCShare: no SearchService");
			}
			return text2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394587u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "CreateEventStoreUNCShare: shared event store location couldn't be created. Error: {0}", ex.ToString());
			throw;
		}
	}

	internal static void AddSSAAppPoolAccountToWorkerProcessGroup(SearchServiceApplication serviceApplication)
	{
		ULS.SendTraceTag(2155415u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Ensure the SSA pool account is a member of WPG ...");
		SPServer.EnsureWebServiceApplicationPoolAcountIsMemberOfLocalWorkerProcessGroup(((SPIisWebServiceApplication)serviceApplication).ApplicationPool);
	}

	internal static void UnProvisionStaleFileShares(SPServiceApplicationCollection apps)
	{
		string searchDataDirectory = GetSearchDataDirectory();
		if (!Directory.Exists(searchDataDirectory))
		{
			ULS.SendTraceTag(2174986u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "Search data directory does not exist: {0}", searchDataDirectory);
			return;
		}
		string[] array = new string[0];
		try
		{
			array = Directory.GetDirectories(searchDataDirectory, "Analytics" + '_' + "*");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2174987u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Could not retrieve list of analytics directories from search data directory {0}: {1}", searchDataDirectory, ex);
			return;
		}
		List<string> list = (from ssa in ((IEnumerable)apps).OfType<SearchServiceApplication>()
			select ssa.ApplicationName).ToList();
		string[] array2 = array;
		foreach (string path in array2)
		{
			string name = new DirectoryInfo(path).Name;
			string path2 = "\\\\" + Environment.MachineName + "\\" + name;
			string item = name.Split(new char[1] { '_' }, 2)[1];
			if (!list.Contains(item) && ShareExists(path2))
			{
				ULS.SendTraceTag(2174988u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Deleting file share {0}", name);
				try
				{
					SPServer.DeleteFileShare(name);
					ULS.SendTraceTag(2174989u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "Deleted file share {0}", name);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2174990u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "Failed to delete file share {0}: {1}", name, ex2);
				}
			}
		}
	}

	private static bool ShareExists(string path)
	{
		try
		{
			Directory.GetDirectories(path);
			return true;
		}
		catch (UnauthorizedAccessException)
		{
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static void ProvisionRawEventStore(SearchServiceApplication serviceApplication)
	{
		ULS.SendTraceTag(1394588u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Starting raw event store provisioning.");
		try
		{
			CreateDefaultStoreLocation(serviceApplication);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1394589u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Unexpected, "RawEventStore: There was a problem provisioning the raw event store. Error: {0}", ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1394590u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "RawEventStore: Finished raw event store provisioning.");
	}
}
