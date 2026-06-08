using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Search.Administration.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

[Guid("94812773-2823-42B5-86F1-050A0F2050BC")]
internal sealed class SearchDataAccessServiceInstance : SPServiceInstance, ISharedServiceInstance
{
	private const string SearchRegistryRoot = "Software\\Microsoft\\Office Server\\16.0\\Search";

	private const double AvailableFreeSpaceTopMargin = 1.1;

	private const double AvailableFreeSpaceBottomMargin = 0.9;

	[Persisted]
	private string ipAddress;

	[Persisted]
	private string defaultInstallationIndexLocation;

	[Persisted]
	private string systemDrive;

	[Persisted]
	private Dictionary<string, long> availableFreeSpacePerDrive;

	internal string IPAddress => ipAddress;

	internal string DefaultInstallationIndexLocation => defaultInstallationIndexLocation;

	internal string SystemDrive => systemDrive;

	internal Dictionary<string, long> AvailableFreeSpacePerDrive
	{
		get
		{
			if (availableFreeSpacePerDrive == null)
			{
				availableFreeSpacePerDrive = new Dictionary<string, long>();
			}
			return availableFreeSpacePerDrive;
		}
	}

	public override bool Hidden => true;

	public bool RequiresAdministrationService => false;

	public override string DisplayName => StringResourceManager.GetString(LocStringId.SearchDataAccessServiceInstance_FriendlyName_Text);

	public SearchDataAccessServiceInstance()
	{
	}

	public SearchDataAccessServiceInstance(SPServer server, SPService service)
		: this(string.Empty, server, service)
	{
	}

	public SearchDataAccessServiceInstance(string name, SPServer server, SPService service)
		: base(name, server, service)
	{
		if (typeof(SearchService) != ((object)service).GetType())
		{
			throw new ArgumentException("service");
		}
		((SPPersistedObject)this).Status = (SPObjectStatus)0;
	}

	public override void Provision()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Invalid comparison between Unknown and I4
		bool persistedPropertyChanged = false;
		if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
		}
		if ((SPPersistedObject)(object)SPServer.Local != (SPPersistedObject)(object)((SPServiceInstance)this).Server)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
		}
		if ((int)((SPPersistedObject)this).Status != 4)
		{
			ULS.SendTraceTag(1684747061u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SearchDataAccessServiceInstance: Updating Status to Provisioning...");
			((SPPersistedObject)this).Status = (SPObjectStatus)4;
			persistedPropertyChanged = true;
			ULS.SendTraceTag(1684747062u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Update done.");
		}
		CheckForPropertyUpdates(ref persistedPropertyChanged);
		if (persistedPropertyChanged)
		{
			try
			{
				((SPPersistedObject)this).Update();
			}
			catch (SPUpdatedConcurrencyException)
			{
				UpdateWithRetrying();
			}
		}
		((SPServiceInstance)this).Provision();
	}

	private void UpdateWithRetrying()
	{
		//IL_006b: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		int num = 3;
		Exception ex = null;
		bool persistedPropertyChanged = false;
		while (num > 0)
		{
			num--;
			SearchDataAccessServiceInstance searchDataAccessServiceInstance = ((SPPersistedObject)this).Clone() as SearchDataAccessServiceInstance;
			if ((SPPersistedObject)(object)searchDataAccessServiceInstance != (SPPersistedObject)null)
			{
				if (((SPPersistedObject)searchDataAccessServiceInstance).Status != ((SPPersistedObject)this).Status)
				{
					((SPPersistedObject)searchDataAccessServiceInstance).Status = ((SPPersistedObject)this).Status;
					persistedPropertyChanged = true;
				}
				searchDataAccessServiceInstance.CheckForPropertyUpdates(ref persistedPropertyChanged);
				if (!persistedPropertyChanged)
				{
					return;
				}
				try
				{
					((SPPersistedObject)searchDataAccessServiceInstance).Update();
					ULS.SendTraceTag(1881945u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updated SearchDataAccessServiceInstance with new persisted values.");
					return;
				}
				catch (SPUpdatedConcurrencyException ex2)
				{
					SPUpdatedConcurrencyException ex3 = ex2;
					ex = (Exception)(object)ex3;
					ULS.SendTraceTag(1881946u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating SearchDataAccessServiceInstance failed and retrying.");
				}
			}
			else
			{
				ULS.SendTraceTag(1881947u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "Updating SearchDataAccessServiceInstance failed and retrying.");
				ex = new InvalidOperationException("Cloning of SearchDataAccessServiceInstance returned null value.");
			}
		}
		ULS.SendTraceTag(1881948u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Updating SearchDataAccessServiceInstance failed.");
		if (ex != null)
		{
			throw ex;
		}
	}

	public void Synchronize()
	{
		Synchronize(calledFromSearchServiceInstance: false);
	}

	internal void Synchronize(bool calledFromSearchServiceInstance)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		bool persistedPropertyChanged = false;
		ULS.SendTraceTag(1684747063u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "synchronizing search data access service instance if needed");
		if ((SPPersistedObject)(object)SPServer.Local == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.NoFarm));
		}
		if (((SPPersistedObject)SPServer.Local).Id != ((SPPersistedObject)((SPServiceInstance)this).Server).Id)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString(LocStringId.IncorrectServer), ((SPPersistedObject)((SPServiceInstance)this).Server).Name));
		}
		if (!calledFromSearchServiceInstance)
		{
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPServiceInstance)this).Server.ServiceInstances).GetValue<SearchServiceInstance>();
			if ((SPPersistedObject)(object)value != (SPPersistedObject)null && (int)((SPPersistedObject)value).Status == 0)
			{
				ULS.SendTraceTag(1684747064u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "not synchronizing search data access service instance from this job because the search service instance is Online");
				return;
			}
		}
		ULS.SendTraceTag(1701209648u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "synchronizing search data access service instance");
		PrepareQuerySuggestionsJobDefinition.EnsureInstantiated(((SPServiceInstance)this).Service as SearchService);
		QueryLogJobDefinition.EnsureInstantiated(((SPServiceInstance)this).Service as SearchService);
		CheckForPropertyUpdates(ref persistedPropertyChanged);
		if (persistedPropertyChanged)
		{
			try
			{
				((SPPersistedObject)this).Update();
			}
			catch (SPUpdatedConcurrencyException)
			{
				UpdateWithRetrying();
			}
		}
		IDictionary legitimateGathererApplicationNames = new HybridDictionary(caseInsensitive: true);
		SynchronizeSearchServiceApplications(legitimateGathererApplicationNames, out var unprovisionApps);
		if (unprovisionApps)
		{
			new ApplicationsRegistry("Software\\Microsoft\\Office Server\\16.0\\Search").UnprovisionStaleApplications(legitimateGathererApplicationNames);
		}
		ULS.SendTraceTag(1684747106u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchDataAccessServiceInstance.Synchronize(): End.");
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between I4 and Unknown
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between I4 and Unknown
		if (4 != (int)serverRole && 6 != (int)serverRole)
		{
			return 1 == (int)serverRole;
		}
		return true;
	}

	private void SynchronizeSearchServiceApplications(IDictionary legitimateGathererApplicationNames, out bool unprovisionApps)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Invalid comparison between Unknown and I4
		unprovisionApps = true;
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SearchService)(object)((SPServiceInstance)this).Service).SearchApplications)
		{
			if ((SPPersistedObject)(object)item == (SPPersistedObject)null)
			{
				continue;
			}
			if (item.ActiveRestoreIsRunning)
			{
				unprovisionApps = false;
				continue;
			}
			bool flag = true;
			if ((int)((SPPersistedObject)item).Status == 5 || (int)((SPPersistedObject)item).Status == 4 || (int)((SPPersistedObject)item).Status == 2 || (int)((SPPersistedObject)item).Status == 0)
			{
				ULS.SendTraceTag(1684747065u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchDataAccessServiceInstance.Synchronize(): SearchApplication '{0}' is '{1}'; Keep search gatherer application.", ((SPPersistedObject)item).Name, ((object)((SPPersistedObject)item).Status).ToString());
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(1684747105u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchDataAccessServiceInstance.Synchronize(): Search application '{0}' is '{1}'; Remove the search gatherer application.", ((SPPersistedObject)item).Name, ((object)((SPPersistedObject)item).Status).ToString());
			}
			List<string> list = new List<string>();
			try
			{
				string applicationName = item.ApplicationName;
				legitimateGathererApplicationNames.Add(applicationName, flag);
				list.Add(applicationName);
				foreach (CrawlComponent item2 in (IEnumerable<CrawlComponent>)item.CrawlComponents)
				{
					if ((SPPersistedObject)(object)item2.Server == (SPPersistedObject)(object)SearchServiceInstance.GetInstance(((SPPersistedObject)((SPServiceInstance)this).Server).Name))
					{
						legitimateGathererApplicationNames.Add(item2.Name, flag);
						list.Add(item2.Name);
					}
				}
				if (!flag || (int)((SPPersistedObject)item).Status == 2)
				{
					continue;
				}
				foreach (string item3 in list)
				{
					ApplicationRegistry.InstallConnectionStrings(item, item3);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1714910320u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SearchDataAccessServiceInstance.SynchronizeSearchServiceApplications(): Exception has been caught when synchronizing Search Application '{0}', exception: '{1}'", item.ApplicationName, ex.ToString());
				unprovisionApps = false;
			}
		}
	}

	private void CheckForPropertyUpdates(ref bool persistedPropertyChanged)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		string iPAddress = SearchAdminUtils.IPAddress;
		if (!string.IsNullOrEmpty(iPAddress) && (string.IsNullOrEmpty(ipAddress) || !ipAddress.Equals(iPAddress, StringComparison.OrdinalIgnoreCase)))
		{
			ipAddress = iPAddress;
			persistedPropertyChanged = true;
		}
		if ((int)SPServer.LocalServerRole != 1)
		{
			string value = SearchAdminUtils.DefaultInstallationIndexLocation;
			if (!string.IsNullOrEmpty(value) && (string.IsNullOrEmpty(defaultInstallationIndexLocation) || !defaultInstallationIndexLocation.Equals(value, StringComparison.OrdinalIgnoreCase)))
			{
				defaultInstallationIndexLocation = value;
				persistedPropertyChanged = true;
			}
		}
		string value2 = SearchAdminUtils.SystemDrive;
		if (!string.IsNullOrEmpty(value2) && (string.IsNullOrEmpty(systemDrive) || !systemDrive.Equals(value2, StringComparison.OrdinalIgnoreCase)))
		{
			systemDrive = value2;
			persistedPropertyChanged = true;
		}
		DriveInfo[] drives = DriveInfo.GetDrives();
		if (drives == null)
		{
			return;
		}
		bool flag = AvailableFreeSpacePerDrive.Count == 0;
		DriveInfo[] array = drives;
		foreach (DriveInfo driveInfo in array)
		{
			bool flag2 = false;
			long num = 0L;
			string key = string.Empty;
			if (!flag)
			{
				foreach (string key2 in AvailableFreeSpacePerDrive.Keys)
				{
					if (string.Equals(key2, driveInfo.Name, StringComparison.OrdinalIgnoreCase))
					{
						key = key2;
						num = AvailableFreeSpacePerDrive[key2];
						flag2 = true;
						break;
					}
				}
			}
			if (!driveInfo.IsReady || driveInfo.DriveType != DriveType.Fixed || !driveInfo.DriveFormat.Equals("NTFS", StringComparison.OrdinalIgnoreCase) || !driveInfo.RootDirectory.Exists)
			{
				if (flag2)
				{
					AvailableFreeSpacePerDrive.Remove(key);
					persistedPropertyChanged = true;
				}
			}
			else if (flag2)
			{
				if ((double)driveInfo.AvailableFreeSpace > (double)num * 1.1 || (double)driveInfo.AvailableFreeSpace < (double)num * 0.9)
				{
					AvailableFreeSpacePerDrive[key] = driveInfo.AvailableFreeSpace;
					persistedPropertyChanged = true;
				}
			}
			else
			{
				AvailableFreeSpacePerDrive.Add(driveInfo.Name, driveInfo.AvailableFreeSpace);
				persistedPropertyChanged = true;
			}
		}
	}
}
