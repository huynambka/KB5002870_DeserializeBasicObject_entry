using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPRestore : SPBackupRestore
{
	private SPRestore m_ParentRestore;

	private bool m_HasRestoreChild;

	private SPBackupRestorePhaseType m_CurrentProcess;

	private int m_CurrentRestoreItem;

	private Guid m_Id;

	private SPBackupRestoreHistoryObject m_History;

	private Hashtable m_CombinedRestoreList;

	private SPBackupRestoreObjectCollection m_RenamingList;

	private SPBackupRestoreObjectCollection m_UserNameList;

	private bool m_RanAbort;

	private string m_PreviousBackupDirectory;

	private string m_CurrentRestoreDirectory;

	internal SPSqlConnectionString ConnectionConfigDatabase;

	internal SPSqlConnectionString ConnectionAdminDatabase;

	private static readonly Guid s_SPEED_ConfigDB_updateSPPersistedObjectAfterParentChangeKillSwitch = new Guid("c8b5cc52-be66-47f3-9e7f-c82455621060");

	internal bool BackupWasConfigurationOnly => m_History.ConfigurationOnly;

	internal Hashtable CombinedRestoreList => m_CombinedRestoreList;

	internal override int NumberOfItemsCompleted => m_CurrentRestoreItem;

	internal override int TotalBackupRestoreItems
	{
		get
		{
			int num = base.TotalBackupRestoreItems;
			if (num < 0)
			{
				num = 0;
			}
			if (m_CombinedRestoreList != null)
			{
				num += m_CombinedRestoreList.Count;
			}
			return num;
		}
	}

	internal override SPBackupRestorePhaseType CurrentProcess => m_CurrentProcess;

	internal string PreviousBackupDirectory => m_PreviousBackupDirectory;

	internal string CurrentRestoreDirectory => m_CurrentRestoreDirectory;

	internal bool IsSameRestoreDirectory => m_CurrentRestoreDirectory.Equals(m_PreviousBackupDirectory);

	internal SPRestoreSettings RestoreSettings => (SPRestoreSettings)base.Settings;

	internal Guid RestoreId
	{
		get
		{
			return m_Id;
		}
		set
		{
			m_Id = value;
		}
	}

	internal SPRestore(SPBackupRestoreSettings settings, SPBackupRestoreHistory mainHistory, SPBackupRestoreHistoryObject selfHistory, SPRestore parent)
		: base(settings, mainHistory)
	{
		m_History = selfHistory;
		m_CurrentProcess = SPBackupRestorePhaseType.NotStarted;
		m_Id = Guid.NewGuid();
		m_CombinedRestoreList = new Hashtable();
		if (SPFarm.Local == null)
		{
			throw new SPException(SPResource.GetString("NoFarmObject"));
		}
		int num = m_History.Directory.LastIndexOf("spbr");
		if (num < 0)
		{
			num = m_History.Directory.Length;
		}
		m_PreviousBackupDirectory = m_History.Directory.Substring(0, num);
		if (string.IsNullOrEmpty(settings.BackupDevice))
		{
			throw new ArgumentNullException("settings.BackupDevice");
		}
		m_CurrentRestoreDirectory = settings.BackupDevice;
		if (m_CurrentRestoreDirectory[m_CurrentRestoreDirectory.Length - 1] != Path.DirectorySeparatorChar)
		{
			m_CurrentRestoreDirectory += Path.DirectorySeparatorChar;
		}
		SetBackupDevice(new SPRestoreDirectoryDevice(m_CurrentRestoreDirectory + m_History.DirectoryName));
		m_ParentRestore = parent;
		if (m_ParentRestore != null)
		{
			m_ParentRestore.m_HasRestoreChild = true;
			SetParentId(m_ParentRestore.Id);
		}
		LoadXml();
		if (null == settings.BuildVersion)
		{
			throw new SPException(SPResource.GetString("BuildVersionError"));
		}
	}

	internal bool Initialize()
	{
		bool flag = true;
		RefreshConfigCache(SPConfigurationDatabase.Local);
		if (m_ParentRestore != null && !m_ParentRestore.OnPreRestoreInitialize())
		{
			flag = false;
		}
		if (!OnPreRestoreInitialize())
		{
			flag = false;
		}
		if (m_ParentRestore != null)
		{
			SPBackupRestoreObject sPBackupRestoreObject = m_ParentRestore.FindTopComponent(m_History.TopComponent);
			if (sPBackupRestoreObject == null && m_History.TopComponent.IndexOf(SPBackupRestore.TreeSeparator) == -1)
			{
				sPBackupRestoreObject = m_ParentRestore.TopComponentObject;
			}
			if (sPBackupRestoreObject != null)
			{
				m_ParentRestore.SetOnlyItem(sPBackupRestoreObject);
			}
			else
			{
				flag = false;
				base.FailureMessage = SPResource.GetString("BackupComponentNotFound", m_History.TopComponent);
			}
		}
		SPBackupRestoreObject sPBackupRestoreObject2 = FindTopComponent(m_History.TopComponent);
		if (sPBackupRestoreObject2 == null && m_History.TopComponent.IndexOf(SPBackupRestore.TreeSeparator) == -1)
		{
			sPBackupRestoreObject2 = base.TopComponentObject;
		}
		if (sPBackupRestoreObject2 != null)
		{
			SetOnlyItem(sPBackupRestoreObject2);
		}
		if (!flag)
		{
			Log(SPBackupRestoreLogSeverity.Error, base.FailureMessage);
		}
		return flag;
	}

	internal override bool Run(SPBackupRestoreObject restoreItem)
	{
		bool flag = true;
		if (!(m_History.StartTime < m_History.EndTime))
		{
			throw new SPException(SPResource.GetString("IncompleteBackupOnRestore"));
		}
		CheckAbort();
		if (base.RestoreMethod == SPRestoreMethodType.None)
		{
			throw new SPException(SPResource.GetString("RestoreMethodNeeded"));
		}
		SqlConnection.ClearAllPools();
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree"));
		Log(SPBackupRestoreLogSeverity.None, FormatTree(new SPBackupRestoreTreeTextFormatter(expandObjectGroups: true)).ToString());
		if (restoreItem != null && restoreItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id && RestoreSettings.RestoreEntireFarm)
		{
			throw new SPException(SPResource.GetString("RestoreConfigurationRequiresFarm"));
		}
		if (restoreItem != null && restoreItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id)
		{
			SetOnlyItem(restoreItem);
			if (m_ParentRestore != null)
			{
				string text = restoreItem.ToString();
				SPBackupRestoreObjectCollection sPBackupRestoreObjectCollection = m_ParentRestore.FindItems(text);
				if (sPBackupRestoreObjectCollection.Count != 1)
				{
					throw new SPException(SPResource.GetString("RestoreCannotFindParent", text));
				}
				m_ParentRestore.SetOnlyItem(sPBackupRestoreObjectCollection[0]);
			}
		}
		ULSEvent.eventWSSFarmBackupRestoreInformation.Send(SPResource.GetString("RestoreLowercase"), base.RequestedBy, base.BackupDevice.Location);
		RefreshConfigCache(SPConfigurationDatabase.Local);
		Start();
		try
		{
			SPRestoreDirectoryDevice sPRestoreDirectoryDevice = base.BackupDevice as SPRestoreDirectoryDevice;
			if (!RestoreSettings.RestoreEntireFarm)
			{
				for (int i = 0; i < 2; i++)
				{
					try
					{
						SPBackupRestoreConfigurationSettings sPBackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
						sPBackupRestoreConfigurationSettings.CurrentBackupLocation = sPRestoreDirectoryDevice.Location;
						sPBackupRestoreConfigurationSettings.CurrentIsBackup = false;
						sPBackupRestoreConfigurationSettings.CurrentBackupXml = null;
						sPBackupRestoreConfigurationSettings.Update();
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						if (i == 0)
						{
							ULS.SendTraceTag(3518595u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "{0}", "Retry update on exception message " + ex.ToString());
							Thread.Sleep(2000);
							continue;
						}
						throw;
					}
					break;
				}
			}
		}
		catch
		{
			throw;
		}
		m_CurrentProcess = SPBackupRestorePhaseType.Starting;
		CreateParentRelationships();
		if (m_CurrentProcess == SPBackupRestorePhaseType.Abort)
		{
			if (!m_RanAbort)
			{
				CheckAbort();
			}
			flag = false;
		}
		else
		{
			ResetWarningErrorCount(m_CombinedRestoreList);
			if (m_CurrentProcess != SPBackupRestorePhaseType.Abort)
			{
				m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
			}
			m_CurrentRestoreItem = 0;
			if (!OnPreRestore())
			{
				flag = false;
			}
			if (m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				if (!m_RanAbort)
				{
					CheckAbort();
				}
				flag = false;
			}
			else
			{
				m_CurrentRestoreItem = 0;
				if (!OnRestore())
				{
					flag = false;
				}
				if (m_CurrentProcess == SPBackupRestorePhaseType.Abort)
				{
					if (!m_RanAbort)
					{
						CheckAbort();
					}
					flag = false;
				}
				else
				{
					m_CurrentRestoreItem = 0;
					if (!OnPostRestore())
					{
						flag = false;
					}
					if (flag && RestoreSettings.RestoreConfigurationDatabaseOnly)
					{
						try
						{
							Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewFarm"));
							SPFarm newFarm = RestoreConfigurationDatabase(ConnectionConfigDatabase, ConnectionAdminDatabase, RestoreSettings.MasterPassphrase, RestoreSettings.RestoreMethod, this);
							SetNewFarm(newFarm);
						}
						catch (Exception e)
						{
							Log(e);
							flag = false;
							goto IL_03a7;
						}
					}
					if (m_CurrentProcess != SPBackupRestorePhaseType.Abort)
					{
						SPServiceApplication.UpdateApplicationsOnDependantProcessIdentityChanged(SPFarm.LocalOrThrow);
					}
					if (m_CurrentProcess != SPBackupRestorePhaseType.Abort && !RestoreSettings.RestoreConfigurationDatabaseOnly)
					{
						StartRestoreCompleteEvent();
					}
					if (m_CurrentProcess != SPBackupRestorePhaseType.Abort)
					{
						m_CurrentProcess = SPBackupRestorePhaseType.Done;
					}
				}
			}
		}
		goto IL_03a7;
		IL_03a7:
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("PendingRestartInExtendWebFarm"));
		Stop();
		GenerateXml(forDisk: true);
		if (!RestoreSettings.RestoreConfigurationDatabaseOnly)
		{
			GenerateXml(forDisk: false);
		}
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree"));
		Log(SPBackupRestoreLogSeverity.None, FormatTree(new SPBackupRestoreTreeTextFormatter(expandObjectGroups: true)).ToString());
		LogWarningErrorCount();
		RefreshConfigCache(SPConfigurationDatabase.Local);
		if (base.IsFailure)
		{
			Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreFailedFor", base.FailureMessage));
		}
		else if (RestoreSettings.RestoreMethod == SPRestoreMethodType.New || RestoreSettings.RestoreEntireFarm)
		{
			Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreSuccessLookatAdminLog"));
		}
		else
		{
			Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreSuccess"));
		}
		Log(SPBackupRestoreLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "-------------------------------------------------"));
		return flag;
	}

	private void StartRestoreCompleteEvent()
	{
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingRestoreComplete"));
		SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.Catastrophic, RestoreSettings);
		e.AddItems(base.BackupList);
		SPFarm.Local.FireRestoreCompleteEvent(this, e);
	}

	internal SPBackupRestoreObjectCollection GetUserNameList(SPBackupRestoreObject parentNode)
	{
		if (m_UserNameList == null)
		{
			m_UserNameList = new SPBackupRestoreObjectCollection();
		}
		else
		{
			m_UserNameList.Clear();
		}
		if (parentNode == null)
		{
			parentNode = base.BackupRoot;
		}
		GetUserNameList(m_UserNameList, parentNode);
		return m_UserNameList;
	}

	private void GetUserNameList(SPBackupRestoreObjectCollection list, SPBackupRestoreObject node)
	{
		if (node != null)
		{
			if (node.IBackupRestore != null && node.CanRestore && !node.Information.IsFailure && node.Information.Parameters.Contains("SPUserName"))
			{
				list.Add(node);
			}
			for (int i = 0; i < node.Children.Count; i++)
			{
				GetUserNameList(list, node.Children[i]);
			}
		}
	}

	internal SPBackupRestoreObjectCollection GetRenameList(SPBackupRestoreObject parentNode)
	{
		if (m_RenamingList == null)
		{
			m_RenamingList = new SPBackupRestoreObjectCollection();
		}
		else
		{
			m_RenamingList.Clear();
		}
		if (parentNode == null)
		{
			parentNode = base.BackupRoot;
		}
		GetRenameList(m_RenamingList, parentNode);
		return m_RenamingList;
	}

	internal override bool Abort()
	{
		bool result = true;
		if (m_CurrentProcess == SPBackupRestorePhaseType.NotStarted || m_CurrentProcess == SPBackupRestorePhaseType.Done)
		{
			return result;
		}
		m_CurrentProcess = SPBackupRestorePhaseType.Abort;
		return result;
	}

	private void RunAbort()
	{
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingAbort"));
		m_CurrentRestoreItem = 0;
		RunFunction("OnAbort", m_CombinedRestoreList);
		if (m_ParentRestore != null)
		{
			RunFunction("OnAbort", m_ParentRestore.BackupList);
		}
		RunFunction("OnAbort", base.BackupList);
		base.FailureMessage = SPResource.GetString("AbortingRestore");
		m_RanAbort = true;
		Stop();
	}

	private void CreateParentRelationships()
	{
		IDictionary backupList = base.BackupList;
		if (!base.HasParent)
		{
			m_CombinedRestoreList.Clear();
			return;
		}
		IDictionary backupList2 = m_ParentRestore.BackupList;
		m_CombinedRestoreList.Clear();
		IDictionaryEnumerator enumerator = backupList.GetEnumerator();
		ArrayList arrayList = new ArrayList();
		while (enumerator.MoveNext())
		{
			Guid guid = (Guid)enumerator.Key;
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			if (!backupList2.Contains(guid))
			{
				continue;
			}
			SPBackupRestoreObject sPBackupRestoreObject2 = (SPBackupRestoreObject)backupList2[guid];
			SPRestoreInformation sPRestoreInformation = sPBackupRestoreObject.Information as SPRestoreInformation;
			SPRestoreInformation sPRestoreInformation2 = sPBackupRestoreObject2.Information as SPRestoreInformation;
			if (sPRestoreInformation == null)
			{
				SetRestoreInformation(sPBackupRestoreObject);
			}
			if (sPRestoreInformation2 == null)
			{
				SetRestoreInformation(sPBackupRestoreObject2);
			}
			sPRestoreInformation.SetParentRestore(sPBackupRestoreObject2.IBackupRestore, (SPRestoreInformation)sPBackupRestoreObject2.Information);
			if (sPBackupRestoreObject.IBackupRestore as SPDatabase != null)
			{
				foreach (SPBackupRestoreParameter parameter in sPRestoreInformation.Parameters)
				{
					if (parameter.HasInputValue)
					{
						sPBackupRestoreObject2.Rename(parameter.Key, parameter.InputValue);
					}
				}
			}
			arrayList.Add(guid);
		}
		IEnumerator enumerator3 = arrayList.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			Guid guid2 = (Guid)enumerator3.Current;
			backupList2.Remove(guid2);
		}
		IDictionaryEnumerator enumerator4 = backupList2.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject3 = (SPBackupRestoreObject)enumerator4.Value;
			Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("ItemNotBeingDifferentialRestored", sPBackupRestoreObject3.Name));
		}
	}

	private void GetRenameList(SPBackupRestoreObjectCollection list, SPBackupRestoreObject node)
	{
		if (node != null && !string.IsNullOrEmpty(node.Name))
		{
			if (node.IBackupRestore != null && node.IBackupRestore.CanRenameOnRestore && node.CanRestore && !node.Information.IsFailure && (RestoreSettings.RestoreEntireFarm || (!(node.IBackupRestore is SPConfigurationDatabase) && !(node.IBackupRestore is SPAdministrationWebApplication) && !node.Information.GetParameterAsBool("IsAdministrationContentDatabase", defaultValue: false))))
			{
				list.Add(node);
			}
			for (int i = 0; i < node.Children.Count; i++)
			{
				GetRenameList(list, node.Children[i]);
			}
		}
	}

	private bool OnPreRestoreInitialize()
	{
		bool returnValue = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingPreRestore"));
		RecursivePreRestoreInitialize(base.BackupRoot, ref returnValue);
		ConvertBackupTreeToBackupList();
		return returnValue;
	}

	internal static SPFarm RestoreConfigurationDatabase(SPSqlConnectionString connectionConfigDb, SPSqlConnectionString connectionAdminDb, SecureString passphrase, SPRestoreMethodType restoreType, SPBackupRestore br)
	{
		bool flag = br != null;
		if (connectionConfigDb == null)
		{
			throw new ArgumentNullException("connectionConfigDb");
		}
		if (connectionAdminDb == null)
		{
			throw new ArgumentNullException("connectionAdminDb");
		}
		if (restoreType == SPRestoreMethodType.None)
		{
			throw new ArgumentNullException("restoreType");
		}
		if (br != null && br.UsingNetworkServices)
		{
			passphrase = null;
		}
		bool flag2 = SPFarm.Local != null;
		bool flag3 = flag2;
		bool flag4 = true;
		if (flag2)
		{
			SPSqlConnectionString sPSqlConnectionString = new SPSqlConnectionString(SPConfigurationDatabase.Local.DatabaseConnectionString);
			if (string.Equals(connectionConfigDb.Server, sPSqlConnectionString.Server, StringComparison.InvariantCultureIgnoreCase) && string.Equals(connectionConfigDb.Database, sPSqlConnectionString.Database, StringComparison.InvariantCultureIgnoreCase))
			{
				flag4 = false;
				flag3 = false;
			}
		}
		SPFarm sPFarm = SPFarm.Open(connectionConfigDb.ToBuilder(), passphrase);
		if (restoreType == SPRestoreMethodType.New)
		{
			if (flag)
			{
				br.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingServers"));
			}
			else
			{
				ULS.SendTraceTag(926246261u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", "Deleting all servers in the configuration database.");
			}
			SPSolution.RemoveAllServerReferences(sPFarm);
			foreach (SPServer server in sPFarm.Servers)
			{
				try
				{
					server.Delete();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943157296u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "{0}", "An exception occurred while cleaning up the servers while creating a new farm.  SharePoint will attempt to continue joining the new farm and these servers can be deleted by going through the administration web site.  Exception message: " + ex.ToString());
				}
			}
		}
		else
		{
			SPSolution.RemoveServerReference(sPFarm, SPServer.Local.Id);
		}
		ULS.SendTraceTag(946109043u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Unprovisioning all web applications in the configuration database.");
		SPWebService value = sPFarm.Services.GetValue<SPWebService>();
		foreach (SPWebApplication webApplication in value.WebApplications)
		{
			webApplication.Unprovision();
			if (restoreType == SPRestoreMethodType.New)
			{
				webApplication.Delete();
			}
		}
		RefreshConfigCache(sPFarm.ConfigurationDatabase);
		ULS.SendTraceTag(926246263u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", "Fixing configuration database.");
		Guid guid = EnsureDatabaseServerAndInstance(sPFarm, connectionConfigDb.Server, connectionConfigDb.Instance);
		sPFarm.ConfigurationDatabase.FlushTimerJobInfo();
		if (sPFarm.ConfigurationDatabase.ParentId != guid)
		{
			sPFarm.ConfigurationDatabase.ParentId = guid;
			UpdatePersistedObjectParentId(sPFarm, sPFarm.ConfigurationDatabase);
			sPFarm.ConfigurationDatabase.FlushTimerJobInfo();
		}
		ULS.SendTraceTag(926246264u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", "Fixing administration content database.");
		guid = EnsureDatabaseServerAndInstance(sPFarm, connectionAdminDb.Server, connectionAdminDb.Instance);
		Guid parentId = Guid.Empty;
		using (SqlDataReader sqlDataReader = sPFarm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.GetAdminParentId(connectionAdminDb.Database), CommandBehavior.CloseConnection))
		{
			if (sqlDataReader.Read())
			{
				parentId = sqlDataReader.GetGuid(0);
			}
		}
		SPContentDatabase sPContentDatabase = (SPContentDatabase)sPFarm.GetObject(connectionAdminDb.Database, parentId, typeof(SPContentDatabase));
		if (sPContentDatabase.ParentId != guid)
		{
			sPContentDatabase.ParentId = guid;
			UpdatePersistedObjectParentId(sPFarm, sPContentDatabase);
		}
		SPRestore sPRestore = br as SPRestore;
		if (restoreType == SPRestoreMethodType.New && br != null && sPRestore != null)
		{
			SPAdministrationWebApplication sPAdministrationWebApplication = (SPAdministrationWebApplication)sPContentDatabase.WebApplication;
			SPBackupRestoreObject sPBackupRestoreObject = sPRestore.BackupRoot.FindObject(sPAdministrationWebApplication.Id);
			string parameter = sPBackupRestoreObject.Information.GetParameter("SPNewServer");
			if (!string.IsNullOrEmpty(parameter))
			{
				IEnumerator enumerator3 = Enum.GetValues(typeof(SPUrlZone)).GetEnumerator();
				while (enumerator3.MoveNext())
				{
					sPAdministrationWebApplication.AlternateUrls.UnsetResponseUrl((SPUrlZone)enumerator3.Current);
				}
				sPAdministrationWebApplication.AlternateUrls.SetResponseUrl(new SPAlternateUrl(new Uri(parameter), SPUrlZone.Default));
				sPAdministrationWebApplication.AlternateUrls.Update();
				sPAdministrationWebApplication.Update();
			}
		}
		ULS.SendTraceTag(946109044u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", "Joining new farm.");
		if (br != null)
		{
			sPFarm.HandleMasterKeyOnRestore(br.BackupRoot.Information as SPRestoreInformation);
		}
		if (SPServer.LocalServerRole == SPServerRole.SingleServer)
		{
			ULS.SendTraceTag(7905495u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			SPServer.SetLocalServerRole(SPServerRole.WebFrontEnd);
		}
		if (SPFarm.Local != null && flag3)
		{
			SPFarm.Local.Unjoin();
		}
		if (flag4)
		{
			sPFarm.Join();
		}
		else
		{
			value = SPFarm.Local.Services.GetValue<SPWebService>();
			foreach (SPWebApplication webApplication2 in value.WebApplications)
			{
				webApplication2.Provision();
			}
			if (SPAdministrationWebApplication.Local != null)
			{
				SPAdministrationWebApplication.Local.Provision();
			}
		}
		if (SPWebServiceInstance.LocalAdministration != null && SPWebServiceInstance.LocalAdministration.Status != SPObjectStatus.Online)
		{
			ULS.SendTraceTag(946758457u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", "Re-starting Microsoft SharePoint Foundation Local Admin Web Service.");
			try
			{
				SPWebServiceInstance.LocalAdministration.Provision();
				if (flag)
				{
					br.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default).Port));
				}
			}
			catch (Exception ex2)
			{
				if (flag)
				{
					br.Log(SPBackupRestoreLogSeverity.Error, string.Format(CultureInfo.InvariantCulture, "Provisioning the admin web service instance failed, exception = {0}", new object[1] { ex2 }));
				}
				ULS.SendTraceTag(959983973u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Provisioning the admin web service instance failed, exception - {0}.", ex2.ToString());
			}
		}
		return sPFarm;
	}

	internal static void UpdatePersistedObjectParentId(SPFarm farm, SPPersistedObject persistedObject)
	{
		SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
		using (farm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.UpdateParentId(persistedObject.Id, persistedObject.ParentId), CommandBehavior.CloseConnection))
		{
		}
		using SqlDataReader sqlDataReader = farm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.RetrieveNewObjectVersion(persistedObject.Id), CommandBehavior.CloseConnection);
		if (!sqlDataReader.Read())
		{
			return;
		}
		byte[] array = new byte[8];
		sqlDataReader.GetBytes(0, 0L, array, 0, 8);
		long num = 0L;
		byte[] array2 = array;
		foreach (byte b in array2)
		{
			num = (num << 8) | b;
		}
		persistedObject.SetVersion(num);
		if (SPKillSwitch.IsActivated(s_SPEED_ConfigDB_updateSPPersistedObjectAfterParentChangeKillSwitch, "2016/06/06", "updateSPPersistedObjectAfterParentChange"))
		{
			return;
		}
		try
		{
			persistedObject.RunWithConcurrencyRetries(delegate
			{
				ULS.SendTraceTag(19198088u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPRestore.UpdatePersistedObjectParentId: Updating {0} [{1}] after updating ParentId to [{2}].", persistedObject, persistedObject.Id, persistedObject.ParentId);
				persistedObject.Update();
			});
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19198089u, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPRestore.UpdatePersistedObjectParentId: Encountered exception when updating object {0} [{1}] after ParentId update: {2}", persistedObject, persistedObject.Id, ex);
		}
	}

	internal static Guid EnsureDatabaseServerAndInstance(SPFarm farm, string serverName, string instanceName)
	{
		string server = serverName;
		string instance = instanceName;
		if (!string.IsNullOrEmpty(serverName) && !string.IsNullOrEmpty(instanceName) && serverName.EndsWith(instanceName))
		{
			SPSqlConnectionString.SplitServerAndInstance(serverName, out server, out instance);
			serverName = server;
		}
		SPServer sPServer = farm.Servers[serverName];
		if (sPServer == null)
		{
			sPServer = farm.Servers.Ensure(new SPServer(serverName, farm));
		}
		SPDatabaseServiceInstance sPDatabaseServiceInstance = sPServer.ServiceInstances.GetValue<SPDatabaseServiceInstance>(instanceName);
		if (sPDatabaseServiceInstance == null)
		{
			sPDatabaseServiceInstance = new SPDatabaseServiceInstance(instanceName, sPServer, farm.Services.GetValue<SPDatabaseService>());
			sPServer.ServiceInstances.Ensure(sPDatabaseServiceInstance);
		}
		return sPDatabaseServiceInstance.Id;
	}

	internal static bool RefreshConfigCache(SPConfigurationDatabase configDb)
	{
		bool result = true;
		if (configDb != null)
		{
			try
			{
				configDb.FlushCache();
			}
			catch
			{
			}
		}
		return result;
	}

	private void SetNewFarm(SPFarm farm)
	{
		SetConfigurationDatabase(farm.ConfigurationDatabase, m_CombinedRestoreList);
		SetConfigurationDatabase(farm.ConfigurationDatabase, base.BackupList);
		RefreshConfigCache(SPConfigurationDatabase.Local);
		RefreshConfigCache(farm.ConfigurationDatabase);
	}

	private void SetConfigurationDatabase(SPConfigurationDatabase configDb, IDictionary list)
	{
		IDictionaryEnumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			SPPersistedObject sPPersistedObject = sPBackupRestoreObject.IBackupRestore as SPPersistedObject;
			if (sPPersistedObject != null)
			{
				sPPersistedObject.PersistedStoreProvider = configDb;
				string parameter = sPBackupRestoreObject.Information.GetParameter("IsAdministrationContentDatabase");
				bool flag = !string.IsNullOrEmpty(parameter) && parameter != "true";
				if (!(sPBackupRestoreObject.IBackupRestore is SPFarm) && !(sPBackupRestoreObject.IBackupRestore is SPConfigurationDatabase) && !flag)
				{
					sPBackupRestoreObject.Information.IsReadOnly = false;
					sPBackupRestoreObject.Information.LoadSPPersistedObjectState();
					sPBackupRestoreObject.Information.IsReadOnly = true;
				}
			}
		}
	}

	private bool OnRestore()
	{
		bool flag = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnRestore;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingRestore"));
		CleanRestoreItem(base.BackupRoot);
		flag = RunFunction("OnRestore", m_CombinedRestoreList);
		if (!RunFunction("OnRestore", base.BackupList))
		{
			flag = false;
		}
		return flag;
	}

	private bool OnPreRestore()
	{
		bool flag = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPreRestore"));
		CleanRestoreItem(base.BackupRoot);
		flag = RunFunction("OnPreRestore", m_CombinedRestoreList);
		if (!RunFunction("OnPreRestore", base.BackupList))
		{
			flag = false;
		}
		return flag;
	}

	private void CleanRestoreItem(SPBackupRestoreObject node)
	{
		if (node == null)
		{
			return;
		}
		if (!node.CanRestore || node.IBackupRestore == null)
		{
			node.CurrentPhase = SPBackupRestorePhaseType.NotSelected;
		}
		SPBackupRestoreObjectCollection children = node.Children;
		if (children != null && children.Count > 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				CleanRestoreItem(children[i]);
			}
		}
	}

	private bool OnPostRestore()
	{
		bool flag = true;
		m_CurrentProcess = SPBackupRestorePhaseType.OnPostRestore;
		Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPostRestore"));
		flag = RunFunction("OnPostRestore", m_CombinedRestoreList);
		if (!RunFunction("OnPostRestore", base.BackupList))
		{
			flag = false;
		}
		return flag;
	}

	private void CheckAbort()
	{
		if (!m_RanAbort && m_CurrentProcess == SPBackupRestorePhaseType.Abort)
		{
			RunAbort();
			m_RanAbort = true;
		}
		else if (m_RanAbort && m_CurrentProcess == SPBackupRestorePhaseType.Abort)
		{
			throw new SPException(SPResource.GetString("BackupAlreadyAborted"));
		}
	}

	private bool RunFunction(string functionName, IDictionary list)
	{
		bool result = true;
		bool flag = functionName.Equals("OnPostRestore");
		bool flag2 = !flag;
		if (list == null)
		{
			return result;
		}
		IDictionaryEnumerator enumerator = list.GetEnumerator();
		SPRestoreSettings sPRestoreSettings = base.Settings as SPRestoreSettings;
		BackupThreadPool backupThreadPool = new BackupThreadPool(sPRestoreSettings.RestoreThreads);
		while (enumerator.MoveNext())
		{
			SPBackupRestoreObject sPBackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
			base.CurrentItem = sPBackupRestoreObject.FullPath;
			m_CurrentRestoreItem++;
			if (sPBackupRestoreObject.CurrentPhase == SPBackupRestorePhaseType.Error)
			{
				continue;
			}
			if (!sPBackupRestoreObject.CanRestore || sPBackupRestoreObject.IBackupRestore == null)
			{
				sPBackupRestoreObject.CurrentPhase = SPBackupRestorePhaseType.NotSelected;
				continue;
			}
			bool flag3 = functionName.Equals("OnAbort");
			if (!flag3)
			{
				CheckAbort();
			}
			if (!flag3 && m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				return false;
			}
			if (RestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				IBackupRestore iBackupRestore = sPBackupRestoreObject.IBackupRestore;
				if (!(iBackupRestore is SPConfigurationDatabase))
				{
					if (!(iBackupRestore is SPContentDatabase))
					{
						continue;
					}
					string parameter = sPBackupRestoreObject.Information.GetParameter("IsAdministrationContentDatabase");
					if (string.IsNullOrEmpty(parameter) || !parameter.Equals("true"))
					{
						continue;
					}
				}
			}
			if (flag2)
			{
				backupThreadPool.Add(new BackupThread(this, sPBackupRestoreObject, functionName));
			}
			else if (!RunFunction(sPBackupRestoreObject, functionName))
			{
				result = false;
			}
		}
		if (flag2)
		{
			backupThreadPool.WaitForAll();
			result = !backupThreadPool.HasFailure;
		}
		return result;
	}

	internal override void LogNodeName(SPBackupRestoreObject node)
	{
		string parameter = node.Information.GetParameter("SPNewName");
		string parameter2 = node.Information.GetParameter("SPName");
		string text = (string.IsNullOrEmpty(parameter2) ? node.Name : parameter2);
		if (!string.IsNullOrEmpty(parameter) && !text.Equals(parameter))
		{
			Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CurrentObjectNewNameRestore", parameter, text));
		}
		else
		{
			base.LogNodeName(node);
		}
	}

	private void RecursivePreRestoreInitialize(SPBackupRestoreObject node, ref bool returnValue)
	{
		if (node == null)
		{
			return;
		}
		base.CurrentItem = node.FullPath;
		if (!RunPreRestoreInitialize(node))
		{
			returnValue = false;
		}
		SPBackupRestoreObjectCollection children = node.Children;
		if (children != null && children.Count > 0)
		{
			for (int i = 0; i < children.Count; i++)
			{
				RecursivePreRestoreInitialize(children[i], ref returnValue);
			}
		}
	}

	private bool RunPreRestoreInitialize(SPBackupRestoreObject node)
	{
		bool flag = true;
		SPRestoreInformation sPRestoreInformation = (SPRestoreInformation)node.Information;
		if (node.IBackupRestore == null)
		{
			return true;
		}
		try
		{
			SetRestoreInformation(node);
			base.CurrentItem = node.FullPath;
			sPRestoreInformation = (SPRestoreInformation)node.Information;
			sPRestoreInformation.SetHasMoreRestore(m_HasRestoreChild);
			sPRestoreInformation.Initializing = true;
			sPRestoreInformation.IsReadOnly = false;
			SPPersistedObject sPPersistedObject = node.IBackupRestore as SPPersistedObject;
			if (!RestoreSettings.RestoreConfigurationDatabaseOnly && sPPersistedObject != null && !(sPPersistedObject is SPFarm))
			{
				Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingSPPersistedObjectState"));
				node.Information.LoadSPPersistedObjectState();
			}
			else if (RestoreSettings.RestoreConfigurationDatabaseOnly && sPPersistedObject != null && sPPersistedObject is SPConfigurationDatabase)
			{
				Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingSPPersistedObjectState"));
				node.Information.LoadSPPersistedObjectState();
			}
			if (RestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				if (node.IBackupRestore is SPFarm || node.IBackupRestore is SPConfigurationDatabase)
				{
					flag = node.IBackupRestore.OnPreRestore(this, sPRestoreInformation);
				}
			}
			else
			{
				flag = node.IBackupRestore.OnPreRestore(this, sPRestoreInformation);
			}
			if (!flag)
			{
				HandleFailureMessage(node, null, "OnPreRestore");
			}
		}
		catch (Exception exception)
		{
			flag = false;
			HandleFailureMessage(node, exception, "OnPreRestore");
		}
		finally
		{
			sPRestoreInformation.IsReadOnly = true;
		}
		return flag;
	}
}
