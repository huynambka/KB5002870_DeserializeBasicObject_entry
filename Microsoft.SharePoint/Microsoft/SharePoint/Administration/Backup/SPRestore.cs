using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CC4 RID: 3268
	internal class SPRestore : SPBackupRestore
	{
		// Token: 0x06008C77 RID: 35959 RVA: 0x003DAB7C File Offset: 0x003D8D7C
		internal SPRestore(SPBackupRestoreSettings settings, SPBackupRestoreHistory mainHistory, SPBackupRestoreHistoryObject selfHistory, SPRestore parent)
			: base(settings, mainHistory)
		{
			this.m_History = selfHistory;
			this.m_CurrentProcess = SPBackupRestorePhaseType.NotStarted;
			this.m_Id = Guid.NewGuid();
			this.m_CombinedRestoreList = new Hashtable();
			if (SPFarm.Local == null)
			{
				throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
			}
			int num = this.m_History.Directory.LastIndexOf("spbr");
			if (num < 0)
			{
				num = this.m_History.Directory.Length;
			}
			this.m_PreviousBackupDirectory = this.m_History.Directory.Substring(0, num);
			if (string.IsNullOrEmpty(settings.BackupDevice))
			{
				throw new ArgumentNullException("settings.BackupDevice");
			}
			this.m_CurrentRestoreDirectory = settings.BackupDevice;
			if (this.m_CurrentRestoreDirectory[this.m_CurrentRestoreDirectory.Length - 1] != Path.DirectorySeparatorChar)
			{
				this.m_CurrentRestoreDirectory += Path.DirectorySeparatorChar;
			}
			base.SetBackupDevice(new SPRestoreDirectoryDevice(this.m_CurrentRestoreDirectory + this.m_History.DirectoryName));
			this.m_ParentRestore = parent;
			if (this.m_ParentRestore != null)
			{
				this.m_ParentRestore.m_HasRestoreChild = true;
				base.SetParentId(this.m_ParentRestore.Id);
			}
			base.LoadXml();
			if (null == settings.BuildVersion)
			{
				throw new SPException(SPResource.GetString("BuildVersionError", new object[0]));
			}
		}

		// Token: 0x17002A1D RID: 10781
		// (get) Token: 0x06008C78 RID: 35960 RVA: 0x003DACF1 File Offset: 0x003D8EF1
		internal bool BackupWasConfigurationOnly
		{
			get
			{
				return this.m_History.ConfigurationOnly;
			}
		}

		// Token: 0x17002A1E RID: 10782
		// (get) Token: 0x06008C79 RID: 35961 RVA: 0x003DACFE File Offset: 0x003D8EFE
		internal Hashtable CombinedRestoreList
		{
			get
			{
				return this.m_CombinedRestoreList;
			}
		}

		// Token: 0x17002A1F RID: 10783
		// (get) Token: 0x06008C7A RID: 35962 RVA: 0x003DAD06 File Offset: 0x003D8F06
		internal override int NumberOfItemsCompleted
		{
			get
			{
				return this.m_CurrentRestoreItem;
			}
		}

		// Token: 0x17002A20 RID: 10784
		// (get) Token: 0x06008C7B RID: 35963 RVA: 0x003DAD10 File Offset: 0x003D8F10
		internal override int TotalBackupRestoreItems
		{
			get
			{
				int num = base.TotalBackupRestoreItems;
				if (num < 0)
				{
					num = 0;
				}
				if (this.m_CombinedRestoreList != null)
				{
					num += this.m_CombinedRestoreList.Count;
				}
				return num;
			}
		}

		// Token: 0x17002A21 RID: 10785
		// (get) Token: 0x06008C7C RID: 35964 RVA: 0x003DAD41 File Offset: 0x003D8F41
		internal override SPBackupRestorePhaseType CurrentProcess
		{
			get
			{
				return this.m_CurrentProcess;
			}
		}

		// Token: 0x17002A22 RID: 10786
		// (get) Token: 0x06008C7D RID: 35965 RVA: 0x003DAD49 File Offset: 0x003D8F49
		internal string PreviousBackupDirectory
		{
			get
			{
				return this.m_PreviousBackupDirectory;
			}
		}

		// Token: 0x17002A23 RID: 10787
		// (get) Token: 0x06008C7E RID: 35966 RVA: 0x003DAD51 File Offset: 0x003D8F51
		internal string CurrentRestoreDirectory
		{
			get
			{
				return this.m_CurrentRestoreDirectory;
			}
		}

		// Token: 0x17002A24 RID: 10788
		// (get) Token: 0x06008C7F RID: 35967 RVA: 0x003DAD59 File Offset: 0x003D8F59
		internal bool IsSameRestoreDirectory
		{
			get
			{
				return this.m_CurrentRestoreDirectory.Equals(this.m_PreviousBackupDirectory);
			}
		}

		// Token: 0x17002A25 RID: 10789
		// (get) Token: 0x06008C80 RID: 35968 RVA: 0x003DAD6C File Offset: 0x003D8F6C
		internal SPRestoreSettings RestoreSettings
		{
			get
			{
				return (SPRestoreSettings)base.Settings;
			}
		}

		// Token: 0x17002A26 RID: 10790
		// (get) Token: 0x06008C81 RID: 35969 RVA: 0x003DAD79 File Offset: 0x003D8F79
		// (set) Token: 0x06008C82 RID: 35970 RVA: 0x003DAD81 File Offset: 0x003D8F81
		internal Guid RestoreId
		{
			get
			{
				return this.m_Id;
			}
			set
			{
				this.m_Id = value;
			}
		}

		// Token: 0x06008C83 RID: 35971 RVA: 0x003DAD8C File Offset: 0x003D8F8C
		internal bool Initialize()
		{
			bool flag = true;
			SPRestore.RefreshConfigCache(SPConfigurationDatabase.Local);
			if (this.m_ParentRestore != null && !this.m_ParentRestore.OnPreRestoreInitialize())
			{
				flag = false;
			}
			if (!this.OnPreRestoreInitialize())
			{
				flag = false;
			}
			if (this.m_ParentRestore != null)
			{
				SPBackupRestoreObject spbackupRestoreObject = this.m_ParentRestore.FindTopComponent(this.m_History.TopComponent);
				if (spbackupRestoreObject == null && this.m_History.TopComponent.IndexOf(SPBackupRestore.TreeSeparator) == -1)
				{
					spbackupRestoreObject = this.m_ParentRestore.TopComponentObject;
				}
				if (spbackupRestoreObject != null)
				{
					this.m_ParentRestore.SetOnlyItem(spbackupRestoreObject);
				}
				else
				{
					flag = false;
					base.FailureMessage = SPResource.GetString("BackupComponentNotFound", new object[] { this.m_History.TopComponent });
				}
			}
			SPBackupRestoreObject spbackupRestoreObject2 = base.FindTopComponent(this.m_History.TopComponent);
			if (spbackupRestoreObject2 == null && this.m_History.TopComponent.IndexOf(SPBackupRestore.TreeSeparator) == -1)
			{
				spbackupRestoreObject2 = base.TopComponentObject;
			}
			if (spbackupRestoreObject2 != null)
			{
				base.SetOnlyItem(spbackupRestoreObject2);
			}
			if (!flag)
			{
				base.Log(SPBackupRestoreLogSeverity.Error, base.FailureMessage);
			}
			return flag;
		}

		// Token: 0x06008C84 RID: 35972 RVA: 0x003DAE98 File Offset: 0x003D9098
		internal override bool Run(SPBackupRestoreObject restoreItem)
		{
			bool flag = true;
			if (!(this.m_History.StartTime < this.m_History.EndTime))
			{
				throw new SPException(SPResource.GetString("IncompleteBackupOnRestore", new object[0]));
			}
			this.CheckAbort();
			if (base.RestoreMethod == SPRestoreMethodType.None)
			{
				throw new SPException(SPResource.GetString("RestoreMethodNeeded", new object[0]));
			}
			SqlConnection.ClearAllPools();
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree", new object[0]));
			base.Log(SPBackupRestoreLogSeverity.None, base.FormatTree(new SPBackupRestoreTreeTextFormatter(true)).ToString());
			if (restoreItem != null && restoreItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id && this.RestoreSettings.RestoreEntireFarm)
			{
				throw new SPException(SPResource.GetString("RestoreConfigurationRequiresFarm", new object[0]));
			}
			if (restoreItem != null && restoreItem.IBackupRestore.Id != base.BackupRoot.IBackupRestore.Id)
			{
				base.SetOnlyItem(restoreItem);
				if (this.m_ParentRestore != null)
				{
					string text = restoreItem.ToString();
					SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = this.m_ParentRestore.FindItems(text);
					if (spbackupRestoreObjectCollection.Count != 1)
					{
						throw new SPException(SPResource.GetString("RestoreCannotFindParent", new object[] { text }));
					}
					this.m_ParentRestore.SetOnlyItem(spbackupRestoreObjectCollection[0]);
				}
			}
			ULSEvent.eventWSSFarmBackupRestoreInformation.Send(SPResource.GetString("RestoreLowercase", new object[0]), base.RequestedBy, base.BackupDevice.Location);
			SPRestore.RefreshConfigCache(SPConfigurationDatabase.Local);
			base.Start();
			try
			{
				SPRestoreDirectoryDevice sprestoreDirectoryDevice = base.BackupDevice as SPRestoreDirectoryDevice;
				if (!this.RestoreSettings.RestoreEntireFarm)
				{
					for (int i = 0; i < 2; i++)
					{
						try
						{
							SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
							spbackupRestoreConfigurationSettings.CurrentBackupLocation = sprestoreDirectoryDevice.Location;
							spbackupRestoreConfigurationSettings.CurrentIsBackup = false;
							spbackupRestoreConfigurationSettings.CurrentBackupXml = null;
							spbackupRestoreConfigurationSettings.Update();
							break;
						}
						catch (SPUpdatedConcurrencyException ex)
						{
							if (i != 0)
							{
								throw;
							}
							ULS.SendTraceTag(3518595U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "{0}", new object[] { "Retry update on exception message " + ex.ToString() });
							Thread.Sleep(2000);
						}
					}
				}
			}
			catch
			{
				throw;
			}
			this.m_CurrentProcess = SPBackupRestorePhaseType.Starting;
			this.CreateParentRelationships();
			if (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				if (!this.m_RanAbort)
				{
					this.CheckAbort();
				}
				flag = false;
			}
			else
			{
				base.ResetWarningErrorCount(this.m_CombinedRestoreList);
				if (this.m_CurrentProcess != SPBackupRestorePhaseType.Abort)
				{
					this.m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
				}
				this.m_CurrentRestoreItem = 0;
				if (!this.OnPreRestore())
				{
					flag = false;
				}
				if (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
				{
					if (!this.m_RanAbort)
					{
						this.CheckAbort();
					}
					flag = false;
				}
				else
				{
					this.m_CurrentRestoreItem = 0;
					if (!this.OnRestore())
					{
						flag = false;
					}
					if (this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
					{
						if (!this.m_RanAbort)
						{
							this.CheckAbort();
						}
						flag = false;
					}
					else
					{
						this.m_CurrentRestoreItem = 0;
						if (!this.OnPostRestore())
						{
							flag = false;
						}
						if (flag && this.RestoreSettings.RestoreConfigurationDatabaseOnly)
						{
							try
							{
								base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CreatingNewFarm", new object[0]));
								SPFarm spfarm = SPRestore.RestoreConfigurationDatabase(this.ConnectionConfigDatabase, this.ConnectionAdminDatabase, this.RestoreSettings.MasterPassphrase, this.RestoreSettings.RestoreMethod, this);
								this.SetNewFarm(spfarm);
							}
							catch (Exception ex2)
							{
								base.Log(ex2);
								flag = false;
								goto IL_03A7;
							}
						}
						if (this.m_CurrentProcess != SPBackupRestorePhaseType.Abort)
						{
							SPServiceApplication.UpdateApplicationsOnDependantProcessIdentityChanged(SPFarm.LocalOrThrow);
						}
						if (this.m_CurrentProcess != SPBackupRestorePhaseType.Abort && !this.RestoreSettings.RestoreConfigurationDatabaseOnly)
						{
							this.StartRestoreCompleteEvent();
						}
						if (this.m_CurrentProcess != SPBackupRestorePhaseType.Abort)
						{
							this.m_CurrentProcess = SPBackupRestorePhaseType.Done;
						}
					}
				}
			}
			IL_03A7:
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("PendingRestartInExtendWebFarm", new object[0]));
			base.Stop();
			base.GenerateXml(true);
			if (!this.RestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				base.GenerateXml(false);
			}
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupRestoreTree", new object[0]));
			base.Log(SPBackupRestoreLogSeverity.None, base.FormatTree(new SPBackupRestoreTreeTextFormatter(true)).ToString());
			base.LogWarningErrorCount();
			SPRestore.RefreshConfigCache(SPConfigurationDatabase.Local);
			if (base.IsFailure)
			{
				base.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreFailedFor", new object[] { base.FailureMessage }));
			}
			else if (this.RestoreSettings.RestoreMethod == SPRestoreMethodType.New || this.RestoreSettings.RestoreEntireFarm)
			{
				base.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreSuccessLookatAdminLog", new object[0]));
			}
			else
			{
				base.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("RestoreSuccess", new object[0]));
			}
			base.Log(SPBackupRestoreLogSeverity.None, string.Format(CultureInfo.InvariantCulture, "-------------------------------------------------", new object[0]));
			return flag;
		}

		// Token: 0x06008C85 RID: 35973 RVA: 0x003DB38C File Offset: 0x003D958C
		private void StartRestoreCompleteEvent()
		{
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingRestoreComplete", new object[0]));
			SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.Catastrophic, this.RestoreSettings);
			e.AddItems(base.BackupList);
			SPFarm.Local.FireRestoreCompleteEvent(this, e);
		}

		// Token: 0x06008C86 RID: 35974 RVA: 0x003DB3D5 File Offset: 0x003D95D5
		internal SPBackupRestoreObjectCollection GetUserNameList(SPBackupRestoreObject parentNode)
		{
			if (this.m_UserNameList == null)
			{
				this.m_UserNameList = new SPBackupRestoreObjectCollection();
			}
			else
			{
				this.m_UserNameList.Clear();
			}
			if (parentNode == null)
			{
				parentNode = base.BackupRoot;
			}
			this.GetUserNameList(this.m_UserNameList, parentNode);
			return this.m_UserNameList;
		}

		// Token: 0x06008C87 RID: 35975 RVA: 0x003DB418 File Offset: 0x003D9618
		private void GetUserNameList(SPBackupRestoreObjectCollection list, SPBackupRestoreObject node)
		{
			if (node == null)
			{
				return;
			}
			if (node.IBackupRestore != null && node.CanRestore && !node.Information.IsFailure && node.Information.Parameters.Contains("SPUserName"))
			{
				list.Add(node);
			}
			for (int i = 0; i < node.Children.Count; i++)
			{
				this.GetUserNameList(list, node.Children[i]);
			}
		}

		// Token: 0x06008C88 RID: 35976 RVA: 0x003DB48D File Offset: 0x003D968D
		internal SPBackupRestoreObjectCollection GetRenameList(SPBackupRestoreObject parentNode)
		{
			if (this.m_RenamingList == null)
			{
				this.m_RenamingList = new SPBackupRestoreObjectCollection();
			}
			else
			{
				this.m_RenamingList.Clear();
			}
			if (parentNode == null)
			{
				parentNode = base.BackupRoot;
			}
			this.GetRenameList(this.m_RenamingList, parentNode);
			return this.m_RenamingList;
		}

		// Token: 0x06008C89 RID: 35977 RVA: 0x003DB4D0 File Offset: 0x003D96D0
		internal override bool Abort()
		{
			bool flag = true;
			if (this.m_CurrentProcess == SPBackupRestorePhaseType.NotStarted || this.m_CurrentProcess == SPBackupRestorePhaseType.Done)
			{
				return flag;
			}
			this.m_CurrentProcess = SPBackupRestorePhaseType.Abort;
			return flag;
		}

		// Token: 0x06008C8A RID: 35978 RVA: 0x003DB4FC File Offset: 0x003D96FC
		private void RunAbort()
		{
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingAbort", new object[0]));
			this.m_CurrentRestoreItem = 0;
			this.RunFunction("OnAbort", this.m_CombinedRestoreList);
			if (this.m_ParentRestore != null)
			{
				this.RunFunction("OnAbort", this.m_ParentRestore.BackupList);
			}
			this.RunFunction("OnAbort", base.BackupList);
			base.FailureMessage = SPResource.GetString("AbortingRestore", new object[0]);
			this.m_RanAbort = true;
			base.Stop();
		}

		// Token: 0x06008C8B RID: 35979 RVA: 0x003DB590 File Offset: 0x003D9790
		private void CreateParentRelationships()
		{
			IDictionary backupList = base.BackupList;
			if (!base.HasParent)
			{
				this.m_CombinedRestoreList.Clear();
				return;
			}
			IDictionary backupList2 = this.m_ParentRestore.BackupList;
			this.m_CombinedRestoreList.Clear();
			IDictionaryEnumerator enumerator = backupList.GetEnumerator();
			ArrayList arrayList = new ArrayList();
			while (enumerator.MoveNext())
			{
				Guid guid = (Guid)enumerator.Key;
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				if (backupList2.Contains(guid))
				{
					SPBackupRestoreObject spbackupRestoreObject2 = (SPBackupRestoreObject)backupList2[guid];
					SPRestoreInformation sprestoreInformation = spbackupRestoreObject.Information as SPRestoreInformation;
					SPRestoreInformation sprestoreInformation2 = spbackupRestoreObject2.Information as SPRestoreInformation;
					if (sprestoreInformation == null)
					{
						base.SetRestoreInformation(spbackupRestoreObject);
					}
					if (sprestoreInformation2 == null)
					{
						base.SetRestoreInformation(spbackupRestoreObject2);
					}
					sprestoreInformation.SetParentRestore(spbackupRestoreObject2.IBackupRestore, (SPRestoreInformation)spbackupRestoreObject2.Information);
					if (spbackupRestoreObject.IBackupRestore as SPDatabase != null)
					{
						foreach (SPBackupRestoreParameter spbackupRestoreParameter in sprestoreInformation.Parameters)
						{
							if (spbackupRestoreParameter.HasInputValue)
							{
								spbackupRestoreObject2.Rename(spbackupRestoreParameter.Key, spbackupRestoreParameter.InputValue);
							}
						}
					}
					arrayList.Add(guid);
				}
			}
			IEnumerator enumerator3 = arrayList.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				object obj = enumerator3.Current;
				Guid guid2 = (Guid)obj;
				backupList2.Remove(guid2);
			}
			IDictionaryEnumerator enumerator4 = backupList2.GetEnumerator();
			while (enumerator3.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject3 = (SPBackupRestoreObject)enumerator4.Value;
				base.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("ItemNotBeingDifferentialRestored", new object[] { spbackupRestoreObject3.Name }));
			}
		}

		// Token: 0x06008C8C RID: 35980 RVA: 0x003DB770 File Offset: 0x003D9970
		private void GetRenameList(SPBackupRestoreObjectCollection list, SPBackupRestoreObject node)
		{
			if (node == null || string.IsNullOrEmpty(node.Name))
			{
				return;
			}
			if (node.IBackupRestore != null && node.IBackupRestore.CanRenameOnRestore && node.CanRestore && !node.Information.IsFailure && (this.RestoreSettings.RestoreEntireFarm || (!(node.IBackupRestore is SPConfigurationDatabase) && !(node.IBackupRestore is SPAdministrationWebApplication) && !node.Information.GetParameterAsBool("IsAdministrationContentDatabase", false))))
			{
				list.Add(node);
			}
			for (int i = 0; i < node.Children.Count; i++)
			{
				this.GetRenameList(list, node.Children[i]);
			}
		}

		// Token: 0x06008C8D RID: 35981 RVA: 0x003DB824 File Offset: 0x003D9A24
		private bool OnPreRestoreInitialize()
		{
			bool flag = true;
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingPreRestore", new object[0]));
			this.RecursivePreRestoreInitialize(base.BackupRoot, ref flag);
			base.ConvertBackupTreeToBackupList();
			return flag;
		}

		// Token: 0x06008C8E RID: 35982 RVA: 0x003DB868 File Offset: 0x003D9A68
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
				SPSqlConnectionString spsqlConnectionString = new SPSqlConnectionString(SPConfigurationDatabase.Local.DatabaseConnectionString);
				if (string.Equals(connectionConfigDb.Server, spsqlConnectionString.Server, StringComparison.InvariantCultureIgnoreCase) && string.Equals(connectionConfigDb.Database, spsqlConnectionString.Database, StringComparison.InvariantCultureIgnoreCase))
				{
					flag4 = false;
					flag3 = false;
				}
			}
			SPFarm spfarm = SPFarm.Open(connectionConfigDb.ToBuilder(), passphrase);
			if (restoreType == SPRestoreMethodType.New)
			{
				if (flag)
				{
					br.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingServers", new object[0]));
				}
				else
				{
					ULS.SendTraceTag(926246261U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", new object[] { "Deleting all servers in the configuration database." });
				}
				SPSolution.RemoveAllServerReferences(spfarm);
				using (IEnumerator<SPServer> enumerator = spfarm.Servers.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPServer spserver = enumerator.Current;
						try
						{
							spserver.Delete();
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(943157296U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "{0}", new object[] { "An exception occurred while cleaning up the servers while creating a new farm.  SharePoint will attempt to continue joining the new farm and these servers can be deleted by going through the administration web site.  Exception message: " + ex.ToString() });
						}
					}
					goto IL_017A;
				}
			}
			SPSolution.RemoveServerReference(spfarm, SPServer.Local.Id);
			IL_017A:
			ULS.SendTraceTag(946109043U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Unprovisioning all web applications in the configuration database.");
			SPWebService spwebService = spfarm.Services.GetValue<SPWebService>();
			foreach (SPWebApplication spwebApplication in spwebService.WebApplications)
			{
				spwebApplication.Unprovision();
				if (restoreType == SPRestoreMethodType.New)
				{
					spwebApplication.Delete();
				}
			}
			SPRestore.RefreshConfigCache(spfarm.ConfigurationDatabase);
			ULS.SendTraceTag(926246263U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", new object[] { "Fixing configuration database." });
			Guid guid = SPRestore.EnsureDatabaseServerAndInstance(spfarm, connectionConfigDb.Server, connectionConfigDb.Instance);
			spfarm.ConfigurationDatabase.FlushTimerJobInfo();
			if (spfarm.ConfigurationDatabase.ParentId != guid)
			{
				spfarm.ConfigurationDatabase.ParentId = guid;
				SPRestore.UpdatePersistedObjectParentId(spfarm, spfarm.ConfigurationDatabase);
				spfarm.ConfigurationDatabase.FlushTimerJobInfo();
			}
			ULS.SendTraceTag(926246264U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", new object[] { "Fixing administration content database." });
			guid = SPRestore.EnsureDatabaseServerAndInstance(spfarm, connectionAdminDb.Server, connectionAdminDb.Instance);
			Guid guid2 = Guid.Empty;
			using (SqlDataReader sqlDataReader = spfarm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.GetAdminParentId(connectionAdminDb.Database), CommandBehavior.CloseConnection))
			{
				if (sqlDataReader.Read())
				{
					guid2 = sqlDataReader.GetGuid(0);
				}
			}
			SPContentDatabase spcontentDatabase = (SPContentDatabase)spfarm.GetObject(connectionAdminDb.Database, guid2, typeof(SPContentDatabase));
			if (spcontentDatabase.ParentId != guid)
			{
				spcontentDatabase.ParentId = guid;
				SPRestore.UpdatePersistedObjectParentId(spfarm, spcontentDatabase);
			}
			SPRestore sprestore = br as SPRestore;
			if (restoreType == SPRestoreMethodType.New && br != null && sprestore != null)
			{
				SPAdministrationWebApplication spadministrationWebApplication = (SPAdministrationWebApplication)spcontentDatabase.WebApplication;
				SPBackupRestoreObject spbackupRestoreObject = sprestore.BackupRoot.FindObject(spadministrationWebApplication.Id);
				string parameter = spbackupRestoreObject.Information.GetParameter("SPNewServer");
				if (!string.IsNullOrEmpty(parameter))
				{
					foreach (object obj in Enum.GetValues(typeof(SPUrlZone)))
					{
						spadministrationWebApplication.AlternateUrls.UnsetResponseUrl((SPUrlZone)obj);
					}
					spadministrationWebApplication.AlternateUrls.SetResponseUrl(new SPAlternateUrl(new Uri(parameter), SPUrlZone.Default));
					spadministrationWebApplication.AlternateUrls.Update();
					spadministrationWebApplication.Update();
				}
			}
			ULS.SendTraceTag(946109044U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", new object[] { "Joining new farm." });
			if (br != null)
			{
				spfarm.HandleMasterKeyOnRestore(br.BackupRoot.Information as SPRestoreInformation);
			}
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905495U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				SPServer.SetLocalServerRole(SPServerRole.WebFrontEnd);
			}
			if (SPFarm.Local != null && flag3)
			{
				SPFarm.Local.Unjoin();
			}
			if (flag4)
			{
				spfarm.Join();
			}
			else
			{
				spwebService = SPFarm.Local.Services.GetValue<SPWebService>();
				foreach (SPWebApplication spwebApplication2 in spwebService.WebApplications)
				{
					spwebApplication2.Provision();
				}
				if (SPAdministrationWebApplication.Local != null)
				{
					SPAdministrationWebApplication.Local.Provision();
				}
			}
			if (SPWebServiceInstance.LocalAdministration != null && SPWebServiceInstance.LocalAdministration.Status != SPObjectStatus.Online)
			{
				ULS.SendTraceTag(946758457U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "{0}", new object[] { "Re-starting Microsoft SharePoint Foundation Local Admin Web Service." });
				try
				{
					SPWebServiceInstance.LocalAdministration.Provision();
					if (flag)
					{
						br.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("GetAdminPort", new object[] { SPAdministrationWebApplication.Local.GetResponseUri(SPUrlZone.Default).Port }));
					}
				}
				catch (Exception ex2)
				{
					if (flag)
					{
						br.Log(SPBackupRestoreLogSeverity.Error, string.Format(CultureInfo.InvariantCulture, "Provisioning the admin web service instance failed, exception = {0}", new object[] { ex2 }));
					}
					ULS.SendTraceTag(959983973U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Provisioning the admin web service instance failed, exception - {0}.", new object[] { ex2.ToString() });
				}
			}
			return spfarm;
		}

		// Token: 0x06008C8F RID: 35983 RVA: 0x003DBF04 File Offset: 0x003DA104
		internal static void UpdatePersistedObjectParentId(SPFarm farm, SPPersistedObject persistedObject)
		{
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			using (farm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.UpdateParentId(persistedObject.Id, persistedObject.ParentId), CommandBehavior.CloseConnection))
			{
			}
			using (SqlDataReader sqlDataReader2 = farm.ConfigurationDatabase.SqlSession.ExecuteReader(SPSqlHelper.RetrieveNewObjectVersion(persistedObject.Id), CommandBehavior.CloseConnection))
			{
				if (sqlDataReader2.Read())
				{
					byte[] array = new byte[8];
					sqlDataReader2.GetBytes(0, 0L, array, 0, 8);
					long num = 0L;
					foreach (byte b in array)
					{
						num = (num << 8) | (long)((ulong)b);
					}
					persistedObject.SetVersion(num);
					if (!SPKillSwitch.IsActivated(SPRestore.s_SPEED_ConfigDB_updateSPPersistedObjectAfterParentChangeKillSwitch, "2016/06/06", "updateSPPersistedObjectAfterParentChange"))
					{
						try
						{
							persistedObject.RunWithConcurrencyRetries(delegate
							{
								ULS.SendTraceTag(19198088U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPRestore.UpdatePersistedObjectParentId: Updating {0} [{1}] after updating ParentId to [{2}].", new object[] { persistedObject, persistedObject.Id, persistedObject.ParentId });
								persistedObject.Update();
							});
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(19198089U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPRestore.UpdatePersistedObjectParentId: Encountered exception when updating object {0} [{1}] after ParentId update: {2}", new object[] { persistedObject, persistedObject.Id, ex });
						}
					}
				}
			}
		}

		// Token: 0x06008C90 RID: 35984 RVA: 0x003DC094 File Offset: 0x003DA294
		internal static Guid EnsureDatabaseServerAndInstance(SPFarm farm, string serverName, string instanceName)
		{
			string text = serverName;
			string text2 = instanceName;
			if (!string.IsNullOrEmpty(serverName) && !string.IsNullOrEmpty(instanceName) && serverName.EndsWith(instanceName))
			{
				SPSqlConnectionString.SplitServerAndInstance(serverName, out text, out text2);
				serverName = text;
			}
			SPServer spserver = farm.Servers[serverName];
			if (spserver == null)
			{
				spserver = farm.Servers.Ensure(new SPServer(serverName, farm));
			}
			SPDatabaseServiceInstance spdatabaseServiceInstance = spserver.ServiceInstances.GetValue<SPDatabaseServiceInstance>(instanceName);
			if (spdatabaseServiceInstance == null)
			{
				spdatabaseServiceInstance = new SPDatabaseServiceInstance(instanceName, spserver, farm.Services.GetValue<SPDatabaseService>());
				spserver.ServiceInstances.Ensure(spdatabaseServiceInstance);
			}
			return spdatabaseServiceInstance.Id;
		}

		// Token: 0x06008C91 RID: 35985 RVA: 0x003DC130 File Offset: 0x003DA330
		internal static bool RefreshConfigCache(SPConfigurationDatabase configDb)
		{
			bool flag = true;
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
			return flag;
		}

		// Token: 0x06008C92 RID: 35986 RVA: 0x003DC164 File Offset: 0x003DA364
		private void SetNewFarm(SPFarm farm)
		{
			this.SetConfigurationDatabase(farm.ConfigurationDatabase, this.m_CombinedRestoreList);
			this.SetConfigurationDatabase(farm.ConfigurationDatabase, base.BackupList);
			SPRestore.RefreshConfigCache(SPConfigurationDatabase.Local);
			SPRestore.RefreshConfigCache(farm.ConfigurationDatabase);
		}

		// Token: 0x06008C93 RID: 35987 RVA: 0x003DC1A4 File Offset: 0x003DA3A4
		private void SetConfigurationDatabase(SPConfigurationDatabase configDb, IDictionary list)
		{
			IDictionaryEnumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				SPPersistedObject sppersistedObject = spbackupRestoreObject.IBackupRestore as SPPersistedObject;
				if (sppersistedObject != null)
				{
					sppersistedObject.PersistedStoreProvider = configDb;
					string parameter = spbackupRestoreObject.Information.GetParameter("IsAdministrationContentDatabase");
					bool flag = !string.IsNullOrEmpty(parameter) && parameter != "true";
					if (!(spbackupRestoreObject.IBackupRestore is SPFarm) && !(spbackupRestoreObject.IBackupRestore is SPConfigurationDatabase) && !flag)
					{
						spbackupRestoreObject.Information.IsReadOnly = false;
						spbackupRestoreObject.Information.LoadSPPersistedObjectState();
						spbackupRestoreObject.Information.IsReadOnly = true;
					}
				}
			}
		}

		// Token: 0x06008C94 RID: 35988 RVA: 0x003DC25C File Offset: 0x003DA45C
		private bool OnRestore()
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnRestore;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingRestore", new object[0]));
			this.CleanRestoreItem(base.BackupRoot);
			bool flag = this.RunFunction("OnRestore", this.m_CombinedRestoreList);
			if (!this.RunFunction("OnRestore", base.BackupList))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06008C95 RID: 35989 RVA: 0x003DC2C0 File Offset: 0x003DA4C0
		private bool OnPreRestore()
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnPreRestore;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPreRestore", new object[0]));
			this.CleanRestoreItem(base.BackupRoot);
			bool flag = this.RunFunction("OnPreRestore", this.m_CombinedRestoreList);
			if (!this.RunFunction("OnPreRestore", base.BackupList))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06008C96 RID: 35990 RVA: 0x003DC324 File Offset: 0x003DA524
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
					this.CleanRestoreItem(children[i]);
				}
			}
		}

		// Token: 0x06008C97 RID: 35991 RVA: 0x003DC380 File Offset: 0x003DA580
		private bool OnPostRestore()
		{
			this.m_CurrentProcess = SPBackupRestorePhaseType.OnPostRestore;
			base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("StartingPostRestore", new object[0]));
			bool flag = this.RunFunction("OnPostRestore", this.m_CombinedRestoreList);
			if (!this.RunFunction("OnPostRestore", base.BackupList))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06008C98 RID: 35992 RVA: 0x003DC3D8 File Offset: 0x003DA5D8
		private void CheckAbort()
		{
			if (!this.m_RanAbort && this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				this.RunAbort();
				this.m_RanAbort = true;
				return;
			}
			if (this.m_RanAbort && this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
			{
				throw new SPException(SPResource.GetString("BackupAlreadyAborted", new object[0]));
			}
		}

		// Token: 0x06008C99 RID: 35993 RVA: 0x003DC42C File Offset: 0x003DA62C
		private bool RunFunction(string functionName, IDictionary list)
		{
			bool flag = true;
			bool flag2 = functionName.Equals("OnPostRestore");
			bool flag3 = !flag2;
			if (list == null)
			{
				return flag;
			}
			IDictionaryEnumerator enumerator = list.GetEnumerator();
			SPRestoreSettings sprestoreSettings = base.Settings as SPRestoreSettings;
			BackupThreadPool backupThreadPool = new BackupThreadPool(sprestoreSettings.RestoreThreads);
			while (enumerator.MoveNext())
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)enumerator.Value;
				base.CurrentItem = spbackupRestoreObject.FullPath;
				this.m_CurrentRestoreItem++;
				if (spbackupRestoreObject.CurrentPhase != SPBackupRestorePhaseType.Error)
				{
					if (!spbackupRestoreObject.CanRestore || spbackupRestoreObject.IBackupRestore == null)
					{
						spbackupRestoreObject.CurrentPhase = SPBackupRestorePhaseType.NotSelected;
					}
					else
					{
						bool flag4 = functionName.Equals("OnAbort");
						if (!flag4)
						{
							this.CheckAbort();
						}
						if (!flag4 && this.m_CurrentProcess == SPBackupRestorePhaseType.Abort)
						{
							return false;
						}
						if (this.RestoreSettings.RestoreConfigurationDatabaseOnly)
						{
							IBackupRestore ibackupRestore = spbackupRestoreObject.IBackupRestore;
							if (!(ibackupRestore is SPConfigurationDatabase))
							{
								if (!(ibackupRestore is SPContentDatabase))
								{
									continue;
								}
								string parameter = spbackupRestoreObject.Information.GetParameter("IsAdministrationContentDatabase");
								if (string.IsNullOrEmpty(parameter) || !parameter.Equals("true"))
								{
									continue;
								}
							}
						}
						if (flag3)
						{
							backupThreadPool.Add(new BackupThread(this, spbackupRestoreObject, functionName));
						}
						else if (!base.RunFunction(spbackupRestoreObject, functionName))
						{
							flag = false;
						}
					}
				}
			}
			if (flag3)
			{
				backupThreadPool.WaitForAll();
				flag = !backupThreadPool.HasFailure;
			}
			return flag;
		}

		// Token: 0x06008C9A RID: 35994 RVA: 0x003DC58C File Offset: 0x003DA78C
		internal override void LogNodeName(SPBackupRestoreObject node)
		{
			string parameter = node.Information.GetParameter("SPNewName");
			string parameter2 = node.Information.GetParameter("SPName");
			string text = (string.IsNullOrEmpty(parameter2) ? node.Name : parameter2);
			if (!string.IsNullOrEmpty(parameter) && !text.Equals(parameter))
			{
				base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CurrentObjectNewNameRestore", new object[] { parameter, text }));
				return;
			}
			base.LogNodeName(node);
		}

		// Token: 0x06008C9B RID: 35995 RVA: 0x003DC608 File Offset: 0x003DA808
		private void RecursivePreRestoreInitialize(SPBackupRestoreObject node, ref bool returnValue)
		{
			if (node == null)
			{
				return;
			}
			base.CurrentItem = node.FullPath;
			if (!this.RunPreRestoreInitialize(node))
			{
				returnValue = false;
			}
			SPBackupRestoreObjectCollection children = node.Children;
			if (children != null && children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					this.RecursivePreRestoreInitialize(children[i], ref returnValue);
				}
			}
		}

		// Token: 0x06008C9C RID: 35996 RVA: 0x003DC664 File Offset: 0x003DA864
		private bool RunPreRestoreInitialize(SPBackupRestoreObject node)
		{
			bool flag = true;
			SPRestoreInformation sprestoreInformation = (SPRestoreInformation)node.Information;
			if (node.IBackupRestore == null)
			{
				return true;
			}
			try
			{
				base.SetRestoreInformation(node);
				base.CurrentItem = node.FullPath;
				sprestoreInformation = (SPRestoreInformation)node.Information;
				sprestoreInformation.SetHasMoreRestore(this.m_HasRestoreChild);
				sprestoreInformation.Initializing = true;
				sprestoreInformation.IsReadOnly = false;
				SPPersistedObject sppersistedObject = node.IBackupRestore as SPPersistedObject;
				if (!this.RestoreSettings.RestoreConfigurationDatabaseOnly && sppersistedObject != null && !(sppersistedObject is SPFarm))
				{
					base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingSPPersistedObjectState", new object[0]));
					node.Information.LoadSPPersistedObjectState();
				}
				else if (this.RestoreSettings.RestoreConfigurationDatabaseOnly && sppersistedObject != null && sppersistedObject is SPConfigurationDatabase)
				{
					base.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("InitializingSPPersistedObjectState", new object[0]));
					node.Information.LoadSPPersistedObjectState();
				}
				if (this.RestoreSettings.RestoreConfigurationDatabaseOnly)
				{
					if (node.IBackupRestore is SPFarm || node.IBackupRestore is SPConfigurationDatabase)
					{
						flag = node.IBackupRestore.OnPreRestore(this, sprestoreInformation);
					}
				}
				else
				{
					flag = node.IBackupRestore.OnPreRestore(this, sprestoreInformation);
				}
				if (!flag)
				{
					base.HandleFailureMessage(node, null, "OnPreRestore");
				}
			}
			catch (Exception ex)
			{
				flag = false;
				base.HandleFailureMessage(node, ex, "OnPreRestore");
			}
			finally
			{
				sprestoreInformation.IsReadOnly = true;
			}
			return flag;
		}

		// Token: 0x04004E8E RID: 20110
		private SPRestore m_ParentRestore;

		// Token: 0x04004E8F RID: 20111
		private bool m_HasRestoreChild;

		// Token: 0x04004E90 RID: 20112
		private SPBackupRestorePhaseType m_CurrentProcess;

		// Token: 0x04004E91 RID: 20113
		private int m_CurrentRestoreItem;

		// Token: 0x04004E92 RID: 20114
		private Guid m_Id;

		// Token: 0x04004E93 RID: 20115
		private SPBackupRestoreHistoryObject m_History;

		// Token: 0x04004E94 RID: 20116
		private Hashtable m_CombinedRestoreList;

		// Token: 0x04004E95 RID: 20117
		private SPBackupRestoreObjectCollection m_RenamingList;

		// Token: 0x04004E96 RID: 20118
		private SPBackupRestoreObjectCollection m_UserNameList;

		// Token: 0x04004E97 RID: 20119
		private bool m_RanAbort;

		// Token: 0x04004E98 RID: 20120
		private string m_PreviousBackupDirectory;

		// Token: 0x04004E99 RID: 20121
		private string m_CurrentRestoreDirectory;

		// Token: 0x04004E9A RID: 20122
		internal SPSqlConnectionString ConnectionConfigDatabase;

		// Token: 0x04004E9B RID: 20123
		internal SPSqlConnectionString ConnectionAdminDatabase;

		// Token: 0x04004E9C RID: 20124
		private static readonly Guid s_SPEED_ConfigDB_updateSPPersistedObjectAfterParentChangeKillSwitch = new Guid("c8b5cc52-be66-47f3-9e7f-c82455621060");
	}
}
