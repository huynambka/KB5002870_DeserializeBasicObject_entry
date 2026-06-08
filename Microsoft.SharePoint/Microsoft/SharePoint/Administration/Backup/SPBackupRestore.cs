using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C89 RID: 3209
	internal abstract class SPBackupRestore
	{
		// Token: 0x1700291A RID: 10522
		// (get) Token: 0x060089AB RID: 35243 RVA: 0x003CF276 File Offset: 0x003CD476
		internal static char TreeSeparator
		{
			get
			{
				return SPBackupRestore.TREE_SEPARATOR[0];
			}
		}

		// Token: 0x060089AC RID: 35244 RVA: 0x003CF280 File Offset: 0x003CD480
		static SPBackupRestore()
		{
			char c = Path.DirectorySeparatorChar;
			if (c == '/')
			{
				c = Path.AltDirectorySeparatorChar;
				if (c == '/')
				{
					c = '\\';
				}
			}
			SPBackupRestore.TREE_SEPARATOR = new char[] { c };
		}

		// Token: 0x060089AD RID: 35245 RVA: 0x003CF2B8 File Offset: 0x003CD4B8
		internal SPBackupRestore(SPBackupRestoreSettings settings, SPBackupRestoreHistory history)
		{
			this.m_ParentTopComponent = string.Empty;
			this.m_Id = Guid.NewGuid();
			this.m_ParentId = Guid.Empty;
			this.m_Settings = settings;
			this.m_FileGenerator = new SPFileNameGenerator();
			this.m_History = history;
			this.m_RequestedBy = SPBackupRestore.GetRequestedBy();
		}

		// Token: 0x060089AE RID: 35246
		internal abstract bool Run(SPBackupRestoreObject backupItem);

		// Token: 0x060089AF RID: 35247
		internal abstract bool Abort();

		// Token: 0x1700291B RID: 10523
		// (get) Token: 0x060089B0 RID: 35248
		internal abstract SPBackupRestorePhaseType CurrentProcess { get; }

		// Token: 0x1700291C RID: 10524
		// (get) Token: 0x060089B1 RID: 35249
		internal abstract int NumberOfItemsCompleted { get; }

		// Token: 0x1700291D RID: 10525
		// (get) Token: 0x060089B2 RID: 35250 RVA: 0x003CF326 File Offset: 0x003CD526
		// (set) Token: 0x060089B3 RID: 35251 RVA: 0x003CF32E File Offset: 0x003CD52E
		internal string CurrentItem
		{
			get
			{
				return this.m_CurrentItem;
			}
			set
			{
				this.m_CurrentItem = value;
			}
		}

		// Token: 0x1700291E RID: 10526
		// (get) Token: 0x060089B4 RID: 35252 RVA: 0x003CF338 File Offset: 0x003CD538
		internal virtual int TotalBackupRestoreItems
		{
			get
			{
				int num = 0;
				if (this.BackupList != null)
				{
					num = this.BackupList.Count;
				}
				return num;
			}
		}

		// Token: 0x1700291F RID: 10527
		// (get) Token: 0x060089B5 RID: 35253 RVA: 0x003CF35C File Offset: 0x003CD55C
		// (set) Token: 0x060089B6 RID: 35254 RVA: 0x003CF364 File Offset: 0x003CD564
		internal string RequestedBy
		{
			get
			{
				return this.m_RequestedBy;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					this.m_RequestedBy = value;
				}
			}
		}

		// Token: 0x17002920 RID: 10528
		// (get) Token: 0x060089B7 RID: 35255 RVA: 0x003CF375 File Offset: 0x003CD575
		internal SPFileNameGenerator FileGenerator
		{
			get
			{
				return this.m_FileGenerator;
			}
		}

		// Token: 0x17002921 RID: 10529
		// (get) Token: 0x060089B8 RID: 35256 RVA: 0x003CF37D File Offset: 0x003CD57D
		internal Guid Id
		{
			get
			{
				return this.m_Id;
			}
		}

		// Token: 0x17002922 RID: 10530
		// (get) Token: 0x060089B9 RID: 35257 RVA: 0x003CF385 File Offset: 0x003CD585
		internal DateTime StartTime
		{
			get
			{
				return this.m_StartTime;
			}
		}

		// Token: 0x17002923 RID: 10531
		// (get) Token: 0x060089BA RID: 35258 RVA: 0x003CF38D File Offset: 0x003CD58D
		internal string Name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x17002924 RID: 10532
		// (get) Token: 0x060089BB RID: 35259 RVA: 0x003CF395 File Offset: 0x003CD595
		// (set) Token: 0x060089BC RID: 35260 RVA: 0x003CF3B1 File Offset: 0x003CD5B1
		internal SPBackupRestoreObject TopComponentObject
		{
			get
			{
				if (this.m_TopComponent == null)
				{
					this.SetTopComponent(this.BackupRoot);
				}
				return this.m_TopComponent;
			}
			set
			{
				this.SetTopComponent(value);
			}
		}

		// Token: 0x17002925 RID: 10533
		// (get) Token: 0x060089BD RID: 35261 RVA: 0x003CF3BA File Offset: 0x003CD5BA
		internal string TopComponent
		{
			get
			{
				return this.TopComponentObject.ToString();
			}
		}

		// Token: 0x17002926 RID: 10534
		// (get) Token: 0x060089BE RID: 35262 RVA: 0x003CF3C7 File Offset: 0x003CD5C7
		internal string ParentTopComponent
		{
			get
			{
				return this.m_ParentTopComponent;
			}
		}

		// Token: 0x17002927 RID: 10535
		// (get) Token: 0x060089BF RID: 35263 RVA: 0x003CF3CF File Offset: 0x003CD5CF
		internal Guid TopComponentId
		{
			get
			{
				return this.TopComponentObject.Id;
			}
		}

		// Token: 0x17002928 RID: 10536
		// (get) Token: 0x060089C0 RID: 35264 RVA: 0x003CF3DC File Offset: 0x003CD5DC
		internal DateTime FinishTime
		{
			get
			{
				return this.m_FinishTime;
			}
		}

		// Token: 0x17002929 RID: 10537
		// (get) Token: 0x060089C1 RID: 35265 RVA: 0x003CF3E4 File Offset: 0x003CD5E4
		internal bool IsFailure
		{
			get
			{
				bool flag = false;
				if (!string.IsNullOrEmpty(this.m_FailureMessage))
				{
					flag = true;
				}
				return flag;
			}
		}

		// Token: 0x1700292A RID: 10538
		// (get) Token: 0x060089C2 RID: 35266 RVA: 0x003CF403 File Offset: 0x003CD603
		// (set) Token: 0x060089C3 RID: 35267 RVA: 0x003CF40B File Offset: 0x003CD60B
		internal bool UsingNetworkServices
		{
			get
			{
				return this.m_UsingNetworkServices;
			}
			set
			{
				this.m_UsingNetworkServices = value;
			}
		}

		// Token: 0x1700292B RID: 10539
		// (get) Token: 0x060089C4 RID: 35268 RVA: 0x003CF414 File Offset: 0x003CD614
		// (set) Token: 0x060089C5 RID: 35269 RVA: 0x003CF41C File Offset: 0x003CD61C
		internal string FailureMessage
		{
			get
			{
				return this.m_FailureMessage;
			}
			set
			{
				this.m_FailureMessage = value;
			}
		}

		// Token: 0x1700292C RID: 10540
		// (get) Token: 0x060089C6 RID: 35270 RVA: 0x003CF425 File Offset: 0x003CD625
		internal bool IsBackup
		{
			get
			{
				return this.m_Settings.IsBackup;
			}
		}

		// Token: 0x1700292D RID: 10541
		// (get) Token: 0x060089C7 RID: 35271 RVA: 0x003CF432 File Offset: 0x003CD632
		internal bool ConfigurationOnly
		{
			get
			{
				return this.m_Settings.ConfigurationOnly;
			}
		}

		// Token: 0x1700292E RID: 10542
		// (get) Token: 0x060089C8 RID: 35272 RVA: 0x003CF43F File Offset: 0x003CD63F
		internal int UpdateProgress
		{
			get
			{
				return this.m_Settings.UpdateProgress;
			}
		}

		// Token: 0x1700292F RID: 10543
		// (get) Token: 0x060089C9 RID: 35273 RVA: 0x003CF44C File Offset: 0x003CD64C
		internal uint WarningCount
		{
			get
			{
				if (this.m_Logger == null)
				{
					return 0U;
				}
				return this.m_Logger.Statistics.Warnings;
			}
		}

		// Token: 0x17002930 RID: 10544
		// (get) Token: 0x060089CA RID: 35274 RVA: 0x003CF468 File Offset: 0x003CD668
		internal uint ErrorCount
		{
			get
			{
				if (this.m_Logger == null)
				{
					return 0U;
				}
				return this.m_Logger.Statistics.Errors;
			}
		}

		// Token: 0x17002931 RID: 10545
		// (get) Token: 0x060089CB RID: 35275 RVA: 0x003CF484 File Offset: 0x003CD684
		internal SPBackupDevice BackupDevice
		{
			get
			{
				return this.m_BackupDevice;
			}
		}

		// Token: 0x17002932 RID: 10546
		// (get) Token: 0x060089CC RID: 35276 RVA: 0x003CF48C File Offset: 0x003CD68C
		internal bool HasParent
		{
			get
			{
				return !this.m_ParentId.Equals(Guid.Empty);
			}
		}

		// Token: 0x17002933 RID: 10547
		// (get) Token: 0x060089CD RID: 35277 RVA: 0x003CF4A1 File Offset: 0x003CD6A1
		internal Guid ParentId
		{
			get
			{
				return this.m_ParentId;
			}
		}

		// Token: 0x060089CE RID: 35278 RVA: 0x003CF4A9 File Offset: 0x003CD6A9
		internal void SetParentId(Guid id)
		{
			this.m_ParentId = id;
		}

		// Token: 0x17002934 RID: 10548
		// (get) Token: 0x060089CF RID: 35279 RVA: 0x003CF4B2 File Offset: 0x003CD6B2
		internal SPBackupMethodType BackupMethod
		{
			get
			{
				return this.m_Settings.BackupMethod;
			}
		}

		// Token: 0x17002935 RID: 10549
		// (get) Token: 0x060089D0 RID: 35280 RVA: 0x003CF4C0 File Offset: 0x003CD6C0
		internal SPRestoreMethodType RestoreMethod
		{
			get
			{
				SPRestoreSettings sprestoreSettings = this.Settings as SPRestoreSettings;
				if (sprestoreSettings == null)
				{
					return SPRestoreMethodType.None;
				}
				return sprestoreSettings.RestoreMethod;
			}
		}

		// Token: 0x17002936 RID: 10550
		// (get) Token: 0x060089D1 RID: 35281 RVA: 0x003CF4E4 File Offset: 0x003CD6E4
		internal SPBackupRestoreSettings Settings
		{
			get
			{
				return this.m_Settings;
			}
		}

		// Token: 0x17002937 RID: 10551
		// (get) Token: 0x060089D2 RID: 35282 RVA: 0x003CF4EC File Offset: 0x003CD6EC
		internal SPBackupRestoreObject BackupRoot
		{
			get
			{
				return this.m_BackupRoot;
			}
		}

		// Token: 0x17002938 RID: 10552
		// (get) Token: 0x060089D3 RID: 35283 RVA: 0x003CF4F4 File Offset: 0x003CD6F4
		internal IDictionary BackupList
		{
			get
			{
				return this.m_BackupList;
			}
		}

		// Token: 0x17002939 RID: 10553
		// (get) Token: 0x060089D4 RID: 35284 RVA: 0x003CF4FC File Offset: 0x003CD6FC
		protected IEnumerator BackupListEnumerator
		{
			get
			{
				return this.m_BackupList.GetEnumerator();
			}
		}

		// Token: 0x060089D5 RID: 35285 RVA: 0x003CF509 File Offset: 0x003CD709
		internal void SetTopComponent(SPBackupRestoreObject node)
		{
			if (node == null)
			{
				node = this.BackupRoot;
			}
			this.SetBackupInformation(node);
			this.m_TopComponent = node;
		}

		// Token: 0x060089D6 RID: 35286 RVA: 0x003CF524 File Offset: 0x003CD724
		internal void SetParentTopComponent(string component)
		{
			this.m_ParentTopComponent = component;
		}

		// Token: 0x060089D7 RID: 35287 RVA: 0x003CF530 File Offset: 0x003CD730
		internal void SetOnlyItem(SPBackupRestoreObject item)
		{
			this.SetTopComponent(item);
			Guid id = item.Id;
			this.SetOnlyItem(this.BackupRoot, id, false);
			if (item == null || item.Id.Equals(this.BackupRoot.Id))
			{
				this.ConvertBackupTreeToBackupList();
				return;
			}
			if (this.m_BackupList == null)
			{
				this.m_BackupList = new ListDictionary();
			}
			else
			{
				this.m_BackupList.Clear();
			}
			this.ConvertTreeToList(item);
		}

		// Token: 0x060089D8 RID: 35288 RVA: 0x003CF5A8 File Offset: 0x003CD7A8
		internal void CreateTree(IBackupRestore root)
		{
			SPBackupRestoreObject spbackupRestoreObject = new SPBackupRestoreObject(null);
			this.SetBackupInformation(spbackupRestoreObject);
			root.AddBackupObjects(spbackupRestoreObject);
			this.m_BackupRoot = spbackupRestoreObject.FirstChild;
			this.m_BackupRoot.SetNullParent();
		}

		// Token: 0x060089D9 RID: 35289 RVA: 0x003CF5E4 File Offset: 0x003CD7E4
		internal void SetBackupDevice(SPBackupDevice device)
		{
			this.m_BackupDevice = device;
			this.m_Logger = new DeploymentLogger(false);
			string text = string.Empty;
			if (this.m_BackupDevice != null)
			{
				text = device.Location;
				this.m_Logger.WriteToDisk = true;
			}
			else
			{
				this.m_Logger.WriteToDisk = false;
			}
			if (this.IsBackup)
			{
				text = Path.Combine(text, "spbackup.log");
			}
			else
			{
				text = Path.Combine(text, "sprestore.log");
			}
			this.m_Logger.LogFullPathAndFileName = text;
			this.m_Logger.WriteToConsole = this.Settings.IsVerbose;
			this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("UsingDirectory", new object[] { this.BackupDevice.Location }));
		}

		// Token: 0x060089DA RID: 35290 RVA: 0x003CF6A0 File Offset: 0x003CD8A0
		internal void HandleFailureMessage(SPBackupRestoreObject node, Exception exception, string functionName)
		{
			this.FailureMessage = SPResource.GetString("OnEventNodeFailed", new object[] { functionName, node.DisplayName });
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.FailureMessage);
			if (node.Information.IsFailure)
			{
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("\t");
				stringBuilder.Append(node.Information.FailureMessage);
			}
			if (exception != null)
			{
				while (exception.InnerException != null && exception is TargetInvocationException)
				{
					exception = exception.InnerException;
				}
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("\t");
				stringBuilder.Append(exception.GetType().Name);
				stringBuilder.Append(": ");
				stringBuilder.Append(exception.Message);
			}
			string text = stringBuilder.ToString();
			if (!node.Information.IsFailure)
			{
				node.Information.FailureMessage = text;
			}
			this.Log(SPBackupRestoreLogSeverity.Error, text);
			if (exception != null)
			{
				this.Log(DeploymentLogSeverity.Debug, exception.StackTrace);
			}
		}

		// Token: 0x060089DB RID: 35291 RVA: 0x003CF7B5 File Offset: 0x003CD9B5
		internal void Log(SPBackupRestoreLogSeverity severity, string message)
		{
			this.Log((DeploymentLogSeverity)severity, message);
		}

		// Token: 0x060089DC RID: 35292 RVA: 0x003CF7BF File Offset: 0x003CD9BF
		internal void Log(Exception e)
		{
			this.Log(SPBackupRestoreLogSeverity.Error, e.Message);
			this.Log(DeploymentLogSeverity.Debug, e.StackTrace);
		}

		// Token: 0x060089DD RID: 35293 RVA: 0x003CF7DC File Offset: 0x003CD9DC
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal void Log(DeploymentLogSeverity severity, string message)
		{
			if (this.m_Logger == null)
			{
				return;
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					this.m_Logger.Log(severity, message);
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x060089DE RID: 35294 RVA: 0x003CF834 File Offset: 0x003CDA34
		internal SPBackupRestoreObjectCollection FindItems(string item)
		{
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = new SPBackupRestoreObjectCollection();
			if (string.IsNullOrEmpty(item) || this.m_BackupRoot.Name.Equals(item))
			{
				spbackupRestoreObjectCollection.Add(this.m_BackupRoot);
			}
			else
			{
				this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SearchingForItem", new object[] { item }));
				SPBackupRestoreObject spbackupRestoreObject = null;
				if (item.IndexOf(SPBackupRestore.TREE_SEPARATOR[0]) >= 0)
				{
					spbackupRestoreObject = this.FindItem(item);
				}
				else
				{
					this.FindItems(this.BackupRoot, item, spbackupRestoreObjectCollection);
				}
				if (spbackupRestoreObject != null)
				{
					spbackupRestoreObjectCollection.Add(spbackupRestoreObject);
				}
				this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("FoundNumberOfItems", new object[] { spbackupRestoreObjectCollection.Count }));
			}
			return spbackupRestoreObjectCollection;
		}

		// Token: 0x060089DF RID: 35295 RVA: 0x003CF8E9 File Offset: 0x003CDAE9
		internal void ConvertBackupTreeToBackupList()
		{
			if (this.m_BackupList == null)
			{
				this.m_BackupList = new ListDictionary();
			}
			else
			{
				this.m_BackupList.Clear();
			}
			this.ConvertTreeToList(this.BackupRoot);
		}

		// Token: 0x060089E0 RID: 35296 RVA: 0x003CF918 File Offset: 0x003CDB18
		internal StringBuilder FormatTree(IBackupRestoreTreeFormatter format)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(format.PreChildren(this.m_BackupRoot, 0));
			this.DisplayTree(stringBuilder, format, this.m_BackupRoot, 1);
			stringBuilder.Append(format.PostChildren(this.m_BackupRoot, 0));
			return stringBuilder;
		}

		// Token: 0x060089E1 RID: 35297 RVA: 0x003CF964 File Offset: 0x003CDB64
		protected bool ResetWarningErrorCount(IDictionary restoreList)
		{
			if ((this.WarningCount > 0U || this.ErrorCount > 0U) && this.m_TopComponent != null && !this.m_TopComponent.IsRoot)
			{
				IDictionaryEnumerator dictionaryEnumerator = this.BackupList.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)dictionaryEnumerator.Value;
					if (spbackupRestoreObject.Information != null && spbackupRestoreObject.Information.IsFailure)
					{
						return false;
					}
				}
				if (restoreList != null)
				{
					dictionaryEnumerator = this.BackupList.GetEnumerator();
					while (dictionaryEnumerator.MoveNext())
					{
						SPBackupRestoreObject spbackupRestoreObject2 = (SPBackupRestoreObject)dictionaryEnumerator.Value;
						if (spbackupRestoreObject2.Information != null && spbackupRestoreObject2.Information.IsFailure)
						{
							return false;
						}
					}
				}
				this.m_Logger.Statistics.Reset();
				return true;
			}
			return true;
		}

		// Token: 0x060089E2 RID: 35298 RVA: 0x003CFA2C File Offset: 0x003CDC2C
		protected void Start()
		{
			this.StartSqmData();
			int num = 0;
			while (SPFarm.Local == null && num <= 3)
			{
				num++;
				this.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("WaitingForSPFarm", new object[]
				{
					num,
					3,
					num * 1000
				}));
				Thread.Sleep(num * 1000);
			}
			if (SPFarm.Local == null)
			{
				this.Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("FailedToReferenceSPFarm", new object[0]));
				return;
			}
			SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
			if (!spbackupRestoreConfigurationSettings.IsCurrentlyRunning)
			{
				try
				{
					spbackupRestoreConfigurationSettings.IsCurrentlyRunning = true;
					spbackupRestoreConfigurationSettings.Update();
				}
				catch
				{
				}
			}
			this.m_StartTime = DateTime.UtcNow;
			if (this.m_History != null)
			{
				SPBackupRestoreHistoryObject spbackupRestoreHistoryObject = new SPBackupRestoreHistoryObject(this);
				this.m_History.Insert(spbackupRestoreHistoryObject);
			}
			this.Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("StartingImportExport", new object[] { this.IsBackup ? SPResource.GetString("Backup", new object[0]) : SPResource.GetString("Restore", new object[0]) }));
			this.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("StartTime", new object[] { DateTime.Now }));
			this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("RequestedBy", new object[] { this.m_RequestedBy }));
			this.Settings.LogSettings(this);
		}

		// Token: 0x060089E3 RID: 35299 RVA: 0x003CFBC4 File Offset: 0x003CDDC4
		protected void Stop()
		{
			this.m_CurrentItem = null;
			this.m_FinishTime = DateTime.UtcNow;
			if (this.m_History != null)
			{
				bool flag = false;
				for (int i = 0; i < this.m_History.History.Count; i++)
				{
					SPBackupRestoreHistoryObject spbackupRestoreHistoryObject = this.m_History.History[i];
					Guid guid = Guid.Empty;
					SPRestore sprestore = this as SPRestore;
					if (sprestore != null)
					{
						guid = sprestore.RestoreId;
					}
					if (spbackupRestoreHistoryObject.SelfId == this.Id && spbackupRestoreHistoryObject.RestoreId == guid)
					{
						spbackupRestoreHistoryObject.Update(this);
						this.m_History.MakeDirty();
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					SPBackupRestoreHistoryObject spbackupRestoreHistoryObject2 = new SPBackupRestoreHistoryObject(this);
					this.m_History.Insert(spbackupRestoreHistoryObject2);
				}
			}
			this.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("FinishTime", new object[] { DateTime.Now }));
			if (this.WarningCount > 0U && this.ErrorCount > 0U)
			{
				this.Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithErrorsAndWarnings", new object[0]));
			}
			else if (this.WarningCount > 0U)
			{
				this.Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithWarnings", new object[0]));
			}
			else if (this.ErrorCount > 0U)
			{
				this.Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDoneWithErrors", new object[0]));
			}
			else
			{
				this.Log(SPBackupRestoreLogSeverity.Important, SPResource.GetString("BackupRestorePhaseDone", new object[0]));
			}
			try
			{
				SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
				spbackupRestoreConfigurationSettings.IsCurrentlyRunning = false;
				spbackupRestoreConfigurationSettings.Update();
			}
			catch
			{
			}
		}

		// Token: 0x060089E4 RID: 35300 RVA: 0x003CFD68 File Offset: 0x003CDF68
		protected void LogWarningErrorCount()
		{
			this.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupRestoreWarningCount", new object[] { this.WarningCount }));
			this.Log(SPBackupRestoreLogSeverity.None, SPResource.GetString("BackupRestoreErrorCount", new object[] { this.ErrorCount }));
		}

		// Token: 0x060089E5 RID: 35301 RVA: 0x003CFDC8 File Offset: 0x003CDFC8
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal bool GenerateXml(bool forDisk)
		{
			bool flag = true;
			XmlTextWriter xmlTextWriter = null;
			StreamWriter streamWriter = null;
			StringWriter stringWriter = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						if (forDisk)
						{
							string location = this.BackupDevice.Location;
							FileInfo fileInfo = new FileInfo(Path.Combine(location, this.IsBackup ? "spbackup.xml" : "sprestore.xml"));
							if (fileInfo.Exists)
							{
								this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("DeletingReplacingFile", new object[] { fileInfo.ToString() }));
								fileInfo.Delete();
							}
							streamWriter = new StreamWriter(fileInfo.Create());
							xmlTextWriter = new XmlTextWriter(streamWriter);
							xmlTextWriter.Formatting = Formatting.Indented;
							xmlTextWriter.Indentation = 4;
						}
						else
						{
							stringWriter = new StringWriter(CultureInfo.InvariantCulture);
							xmlTextWriter = new XmlTextWriter(stringWriter);
							xmlTextWriter.Formatting = Formatting.None;
						}
						xmlTextWriter.WriteStartDocument();
						xmlTextWriter.WriteStartElement("SPBackup");
						this.SaveGlobalXml(xmlTextWriter);
						this.SaveXml(this.m_BackupRoot, xmlTextWriter, forDisk);
						xmlTextWriter.WriteEndElement();
						xmlTextWriter.WriteEndDocument();
						if (!forDisk)
						{
							SPBackupRestoreConfigurationSettings spbackupRestoreConfigurationSettings = SPBackupRestoreConfigurationSettings.CreateSettings(SPFarm.Local);
							spbackupRestoreConfigurationSettings.CurrentBackupXml = stringWriter.ToString();
							try
							{
								spbackupRestoreConfigurationSettings.Update();
							}
							catch
							{
							}
						}
					}
					catch (Exception ex)
					{
						string text = SPResource.GetString("BackupRestoreWritingXmlFailed", new object[0]) + "\n\t" + ex.Message;
						this.Log(SPBackupRestoreLogSeverity.Error, text);
						this.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
						flag = false;
					}
					finally
					{
						if (xmlTextWriter != null)
						{
							xmlTextWriter.Flush();
							xmlTextWriter.Close();
						}
						if (streamWriter != null)
						{
							streamWriter.Close();
						}
						if (stringWriter != null)
						{
							stringWriter.Close();
						}
					}
				}
			}
			catch
			{
				throw;
			}
			return flag;
		}

		// Token: 0x060089E6 RID: 35302 RVA: 0x003CFFE0 File Offset: 0x003CE1E0
		protected void LoadXml()
		{
			XmlTextReader xmlTextReader = null;
			StreamReader streamReader = null;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						string location = this.BackupDevice.Location;
						FileInfo fileInfo = new FileInfo(location + "spbackup.xml");
						if (!fileInfo.Exists)
						{
							throw new FileNotFoundException(fileInfo.ToString());
						}
						using (FileStream fileStream = fileInfo.OpenRead())
						{
							streamReader = new StreamReader(fileStream);
							xmlTextReader = new XmlTextReader(streamReader);
							xmlTextReader.Read();
							this.RetrieveGlobalXml(xmlTextReader);
							this.RetrieveXml(xmlTextReader);
						}
					}
					catch (Exception ex)
					{
						this.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
						this.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
						throw;
					}
					finally
					{
						if (xmlTextReader != null)
						{
							xmlTextReader.Close();
						}
						if (streamReader != null)
						{
							streamReader.Close();
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x060089E7 RID: 35303 RVA: 0x003D00F0 File Offset: 0x003CE2F0
		protected SPBackupRestoreObject FindTopComponent(string component)
		{
			SPBackupRestoreObject spbackupRestoreObject = null;
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = this.FindItems(component);
			if (spbackupRestoreObjectCollection.Count != 0)
			{
				if (spbackupRestoreObjectCollection.Count == 1)
				{
					spbackupRestoreObject = spbackupRestoreObjectCollection[0];
				}
				else
				{
					for (int i = 0; i < spbackupRestoreObjectCollection.Count; i++)
					{
						if (component.Equals(spbackupRestoreObjectCollection[i].ToString()))
						{
							spbackupRestoreObject = spbackupRestoreObjectCollection[i];
							break;
						}
					}
				}
			}
			return spbackupRestoreObject;
		}

		// Token: 0x060089E8 RID: 35304 RVA: 0x003D0154 File Offset: 0x003CE354
		private void StartSqmData()
		{
			StringBuilder stringBuilder = new StringBuilder("DATAID_");
			if (this.Settings.IsBackup)
			{
				stringBuilder.Append("BACKUP");
			}
			else
			{
				stringBuilder.Append("RESTORE");
			}
			if (this.TopComponentObject.IBackupRestore is SPFarm)
			{
				stringBuilder.Append("FARM");
			}
			else if (this.TopComponentObject.IBackupRestore is SPWebApplication)
			{
				stringBuilder.Append("VSERVER");
			}
			else if (this.TopComponentObject.IBackupRestore is SPDatabase)
			{
				stringBuilder.Append("DB");
			}
			else
			{
				stringBuilder.Append("OTHER");
			}
			if (this.Settings.BackupMethod == SPBackupMethodType.Differential)
			{
				stringBuilder.Append("DIFF");
			}
			else
			{
				stringBuilder.Append("FULL");
			}
			SQMDP sqmdp = (SQMDP)Enum.Parse(typeof(SQMDP), stringBuilder.ToString());
			SQM.DpIncrementOne(sqmdp);
		}

		// Token: 0x060089E9 RID: 35305 RVA: 0x003D0248 File Offset: 0x003CE448
		internal static string GetRequestedBy()
		{
			if (HttpContext.Current != null && HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
			{
				return HttpContext.Current.User.Identity.Name;
			}
			return Environment.UserDomainName + "\\" + Environment.UserName;
		}

		// Token: 0x060089EA RID: 35306 RVA: 0x003D02A4 File Offset: 0x003CE4A4
		private void FindItems(SPBackupRestoreObject currentNode, string item, SPBackupRestoreObjectCollection list)
		{
			if (string.IsNullOrEmpty(item))
			{
				list.Add(this.m_BackupRoot);
				return;
			}
			if (currentNode == null)
			{
				return;
			}
			this.SetBackupInformation(currentNode);
			string name = currentNode.Name;
			if (!this.CanSelect(currentNode))
			{
				return;
			}
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			CultureInfo serverCulture = SPGlobal.ServerCulture;
			if (string.Compare(item, name, true, serverCulture) == 0 || name.ToLower(serverCulture).IndexOf(item.ToLower(serverCulture)) >= 0)
			{
				list.Add(currentNode);
			}
			SPBackupRestoreObjectCollection children = currentNode.Children;
			for (int i = 0; i < children.Count; i++)
			{
				this.FindItems(children[i], item, list);
			}
		}

		// Token: 0x060089EB RID: 35307 RVA: 0x003D0340 File Offset: 0x003CE540
		private SPBackupRestoreObject FindItem(string item)
		{
			if (string.IsNullOrEmpty(item))
			{
				return this.m_BackupRoot;
			}
			item = item.TrimEnd(SPBackupRestore.TREE_SEPARATOR);
			string[] array = item.Split(SPBackupRestore.TREE_SEPARATOR);
			SPBackupRestoreObject spbackupRestoreObject = null;
			SPBackupRestoreObject spbackupRestoreObject2 = this.m_BackupRoot;
			bool flag = true;
			this.SetBackupInformation(spbackupRestoreObject2);
			if (array.Length >= 1)
			{
				string name = spbackupRestoreObject2.Name;
				flag = string.Compare(array[0], name, true, SPGlobal.ServerCulture) == 0;
			}
			int num = 1;
			while (num < array.Length && flag)
			{
				flag = false;
				SPBackupRestoreObjectCollection children = spbackupRestoreObject2.Children;
				for (int i = 0; i < children.Count; i++)
				{
					SPBackupRestoreObject spbackupRestoreObject3 = children[i];
					this.SetBackupInformation(spbackupRestoreObject3);
					string name2 = spbackupRestoreObject3.Name;
					if (string.Compare(array[num], name2, true, SPGlobal.ServerCulture) == 0)
					{
						flag = true;
						spbackupRestoreObject2 = spbackupRestoreObject3;
						break;
					}
				}
				num++;
			}
			if (flag && this.CanSelect(spbackupRestoreObject2))
			{
				spbackupRestoreObject = spbackupRestoreObject2;
			}
			return spbackupRestoreObject;
		}

		// Token: 0x060089EC RID: 35308 RVA: 0x003D0424 File Offset: 0x003CE624
		private void SetOnlyItem(SPBackupRestoreObject node, Guid findId, bool isParent)
		{
			if (node == null)
			{
				return;
			}
			this.SetBackupInformation(node);
			if (!isParent)
			{
				Guid id = node.Id;
				if (findId.Equals(id))
				{
					isParent = true;
				}
			}
			if (isParent)
			{
				if (this.IsBackup)
				{
					node.CanBackup = true;
				}
				else if (!this.IsBackup && node.CanBackup && this.Settings is SPRestoreSettings && !((SPRestoreSettings)this.Settings).RestoreConfigurationDatabaseOnly)
				{
					node.CanRestore = true;
				}
			}
			else
			{
				node.CanBackup = false;
				node.CanRestore = false;
			}
			SPBackupRestoreObjectCollection children = node.Children;
			if (children != null && children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					this.SetOnlyItem(children[i], findId, isParent);
				}
			}
		}

		// Token: 0x060089ED RID: 35309 RVA: 0x003D04E0 File Offset: 0x003CE6E0
		private void ConvertTreeToList(SPBackupRestoreObject node)
		{
			if (node == null)
			{
				return;
			}
			IBackupRestore ibackupRestore = node.IBackupRestore;
			string name = node.Name;
			string text;
			bool flag;
			if (this.IsBackup)
			{
				text = SPResource.GetString("Backup", new object[0]);
				flag = node.CanBackup;
			}
			else
			{
				text = SPResource.GetString("Restore", new object[0]);
				flag = node.CanRestore;
			}
			this.SetBackupInformation(node);
			if (!flag)
			{
				if (!this.IsBackup && node.Information != null && node.Information.IsFailure)
				{
					GenericBackupRestore genericBackupRestore = node.IBackupRestore as GenericBackupRestore;
					string text2;
					if (genericBackupRestore != null)
					{
						text2 = SPResource.GetString("CannotRestoreLoadFailure", new object[] { name, genericBackupRestore.ErrorMessage });
					}
					else
					{
						text2 = SPResource.GetString("CannotRestoreItem", new object[] { name });
					}
					this.Log(SPBackupRestoreLogSeverity.Warning, text2);
				}
			}
			else if (ibackupRestore.Id.Equals(Guid.Empty))
			{
				node.CanBackup = false;
				node.CanRestore = false;
				string @string = SPResource.GetString("EmptyGuid", new object[] { text, name });
				node.Information.IsReadOnly = false;
				node.Information.SetParameter(SPLogSeverity.Warning.ToString(), @string);
				node.Information.IsReadOnly = true;
				this.Log(SPBackupRestoreLogSeverity.Warning, @string);
			}
			else if (this.m_BackupList.Contains(ibackupRestore.Id))
			{
				node.CanBackup = false;
				node.CanRestore = false;
				string string2 = SPResource.GetString("DuplicateGuid", new object[] { text, name });
				node.Information.IsReadOnly = false;
				node.Information.SetParameter(SPLogSeverity.Warning.ToString(), string2);
				node.Information.IsReadOnly = true;
				this.Log(SPBackupRestoreLogSeverity.Warning, string2);
			}
			else if (string.IsNullOrEmpty(name))
			{
				node.CanBackup = false;
				node.CanRestore = false;
				string string3 = SPResource.GetString("BackupRestoreNeedName", new object[0]);
				node.Information.IsReadOnly = false;
				node.Information.SetParameter(SPLogSeverity.Warning.ToString(), string3);
				node.Information.IsReadOnly = true;
				this.Log(SPBackupRestoreLogSeverity.Warning, string3);
			}
			else
			{
				if (this.Settings.ConfigurationOnly && !this.ImplementsIBackupRestoreConfiguration(node))
				{
					node.CanBackup = false;
					node.CanRestore = false;
					return;
				}
				this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("AddingToList", new object[] { text, name }));
				this.m_BackupList.Add(ibackupRestore.Id, node);
			}
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = new SPBackupRestoreObjectCollection();
			SPBackupRestoreObjectCollection children = node.Children;
			if (children != null && children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					SPBackupRestoreObject spbackupRestoreObject = children[i];
					if (this.Settings.ConfigurationOnly && !this.ImplementsIBackupRestoreConfiguration(spbackupRestoreObject))
					{
						spbackupRestoreObjectCollection.Add(spbackupRestoreObject);
					}
					this.ConvertTreeToList(spbackupRestoreObject);
				}
				for (int j = 0; j < spbackupRestoreObjectCollection.Count; j++)
				{
					SPBackupRestoreObject spbackupRestoreObject2 = spbackupRestoreObjectCollection[j];
					spbackupRestoreObject2.Parent.Children.Remove(node);
					spbackupRestoreObject2.SetNullParent();
					node.Children.Remove(spbackupRestoreObject2);
				}
			}
		}

		// Token: 0x060089EE RID: 35310 RVA: 0x003D084C File Offset: 0x003CEA4C
		private bool ImplementsIBackupRestoreConfiguration(SPBackupRestoreObject node)
		{
			IBackupRestoreConfiguration backupRestoreConfiguration = node.IBackupRestore as IBackupRestoreConfiguration;
			return backupRestoreConfiguration != null && backupRestoreConfiguration.CanBackupRestoreAsConfiguration;
		}

		// Token: 0x060089EF RID: 35311 RVA: 0x003D0874 File Offset: 0x003CEA74
		private void SaveGlobalXml(XmlTextWriter writer)
		{
			writer.WriteStartElement("SPGlobalInformation");
			writer.WriteStartElement("SPId");
			writer.WriteString(this.m_Id.ToString());
			writer.WriteEndElement();
			if (!string.IsNullOrEmpty(this.Name))
			{
				writer.WriteStartElement("SPName");
				writer.WriteString(this.Name);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPRequestedBy");
			writer.WriteString(this.m_RequestedBy);
			writer.WriteEndElement();
			writer.WriteStartElement("SPCurrentPhase");
			writer.WriteString(this.CurrentProcess.ToString());
			writer.WriteEndElement();
			writer.WriteStartElement("SPNetworkServices");
			writer.WriteString(XmlConvert.ToString(this.UsingNetworkServices));
			writer.WriteEndElement();
			if (this.HasParent && this.BackupMethod != SPBackupMethodType.Full)
			{
				writer.WriteStartElement("SPParentID");
				writer.WriteString(this.m_ParentId.ToString());
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPBackupMethod");
			writer.WriteString(this.BackupMethod.ToString());
			writer.WriteEndElement();
			SPBackupDirectoryDevice spbackupDirectoryDevice = this.BackupDevice as SPBackupDirectoryDevice;
			if (spbackupDirectoryDevice != null)
			{
				writer.WriteStartElement("SPDirectoryNumber");
				writer.WriteString(spbackupDirectoryDevice.CurrentDirectoryNumber.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
				writer.WriteStartElement("SPDirectoryName");
				writer.WriteString(spbackupDirectoryDevice.CurrentDirectoryName);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPTopComponent");
			writer.WriteString(this.TopComponent);
			writer.WriteEndElement();
			writer.WriteStartElement("SPTopComponentId");
			writer.WriteString(this.TopComponentId.ToString());
			writer.WriteEndElement();
			if (!string.IsNullOrEmpty(this.CurrentItem))
			{
				writer.WriteStartElement("SPCurrentItemName");
				writer.WriteString(this.CurrentItem);
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPCurrentItem");
			writer.WriteString(this.NumberOfItemsCompleted.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPTotalItems");
			writer.WriteString(this.TotalBackupRestoreItems.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPStartTime");
			writer.WriteString(this.m_StartTime.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPFinishTime");
			writer.WriteString(this.m_FinishTime.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPUpdateProgress");
			writer.WriteString(this.UpdateProgress.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPConfigurationOnly");
			writer.WriteString(XmlConvert.ToString(this.Settings.ConfigurationOnly));
			writer.WriteEndElement();
			writer.WriteStartElement("SPBuildVersion");
			writer.WriteString(SPConfigurationDatabase.Local.BuildVersion.ToString());
			writer.WriteEndElement();
			SPBackupSettings spbackupSettings = this.Settings as SPBackupSettings;
			if (spbackupSettings != null && spbackupSettings.BackupThreads > 1)
			{
				writer.WriteStartElement("SPBackupThreads");
				writer.WriteString(spbackupSettings.BackupThreads.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
			}
			SPRestoreSettings sprestoreSettings = this.Settings as SPRestoreSettings;
			if (sprestoreSettings != null && sprestoreSettings.RestoreThreads > 1)
			{
				writer.WriteStartElement("SPRestoreThreads");
				writer.WriteString(sprestoreSettings.RestoreThreads.ToString(CultureInfo.InvariantCulture));
				writer.WriteEndElement();
			}
			writer.WriteStartElement("SPWarningCount");
			writer.WriteString(this.WarningCount.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			writer.WriteStartElement("SPErrorCount");
			writer.WriteString(this.ErrorCount.ToString(CultureInfo.InvariantCulture));
			writer.WriteEndElement();
			if (this.IsFailure)
			{
				writer.WriteStartElement("SPFailure");
				writer.WriteString(this.m_FailureMessage);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x060089F0 RID: 35312 RVA: 0x003D0C90 File Offset: 0x003CEE90
		private void SaveXml(SPBackupRestoreObject node, XmlTextWriter writer, bool forDisk)
		{
			if (node == null)
			{
				return;
			}
			writer.WriteStartElement("SPBackupNode");
			node.GetXml(writer, forDisk);
			SPBackupRestoreObjectCollection children = node.Children;
			if (children.Count > 0)
			{
				for (int i = 0; i < children.Count; i++)
				{
					this.SaveXml(children[i], writer, forDisk);
				}
			}
			writer.WriteEndElement();
		}

		// Token: 0x060089F1 RID: 35313 RVA: 0x003D0CEC File Offset: 0x003CEEEC
		private void RetrieveGlobalXml(XmlTextReader reader)
		{
			while (reader.Read())
			{
				if (reader.IsStartElement("SPName"))
				{
					this.m_Name = reader.ReadString();
				}
				else
				{
					if (reader.Name.Equals("SPGlobalInformation") && reader.NodeType == XmlNodeType.EndElement)
					{
						return;
					}
					if (reader.IsStartElement("SPId"))
					{
						try
						{
							this.m_Id = new Guid(reader.ReadString());
							continue;
						}
						catch (ArgumentNullException)
						{
							this.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CouldNotConvertGuid", new object[0]));
							this.m_Id = Guid.NewGuid();
							continue;
						}
						catch (FormatException)
						{
							this.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("CouldNotConvertGuid", new object[0]));
							this.m_Id = Guid.NewGuid();
							continue;
						}
					}
					if (reader.IsStartElement("SPBackupMethod"))
					{
						this.m_Settings.SetBackupMethod(reader.ReadString());
					}
					else if (reader.IsStartElement("SPDirectoryNumber"))
					{
						ushort num;
						if (ushort.TryParse(reader.ReadString(), NumberStyles.None, CultureInfo.InvariantCulture, out num))
						{
							this.m_Settings.CurrentDirectoryNumber = num - 1;
						}
						else
						{
							this.m_Settings.CurrentDirectoryNumber = 0;
						}
					}
					else if (reader.IsStartElement("SPNetworkServices"))
					{
						this.UsingNetworkServices = bool.Parse(reader.ReadString());
					}
					else if (reader.IsStartElement("SPBuildVersion"))
					{
						this.m_Settings.BuildVersion = new Version(reader.ReadString());
					}
				}
			}
		}

		// Token: 0x060089F2 RID: 35314 RVA: 0x003D0E7C File Offset: 0x003CF07C
		private void RetrieveXml(XmlTextReader reader)
		{
			SPBackupRestoreObject spbackupRestoreObject = null;
			while (reader.Read())
			{
				if (reader.IsStartElement("SPBackupNode"))
				{
					SPBackupRestoreObject spbackupRestoreObject2 = SPBackupRestoreObject.ReadXml(reader, this);
					if (spbackupRestoreObject != null)
					{
						if (spbackupRestoreObject2.IBackupRestore is SPManagedAccount)
						{
							spbackupRestoreObject.AddChildFirst(spbackupRestoreObject2);
						}
						else
						{
							spbackupRestoreObject.AddChild(spbackupRestoreObject2);
						}
					}
					else
					{
						this.m_BackupRoot = spbackupRestoreObject2;
					}
					spbackupRestoreObject = spbackupRestoreObject2;
				}
				else if (reader.Name.Equals("SPBackupNode") && reader.NodeType == XmlNodeType.EndElement && spbackupRestoreObject != null)
				{
					spbackupRestoreObject = spbackupRestoreObject.Parent;
				}
			}
		}

		// Token: 0x060089F3 RID: 35315 RVA: 0x003D0EFD File Offset: 0x003CF0FD
		internal void SetBackupInformation(SPBackupRestoreObject node)
		{
			if (node.Information == null && this.IsBackup)
			{
				node.SetInformation(new SPBackupInformation(this, node));
			}
		}

		// Token: 0x060089F4 RID: 35316 RVA: 0x003D0F1C File Offset: 0x003CF11C
		internal void SetRestoreInformation(SPBackupRestoreObject node)
		{
			if (node.Information == null && !this.IsBackup)
			{
				node.SetInformation(new SPRestoreInformation(this, node));
			}
		}

		// Token: 0x060089F5 RID: 35317 RVA: 0x003D0F3B File Offset: 0x003CF13B
		private bool CanSelect(SPBackupRestoreObject node)
		{
			return node != null && (!this.IsBackup || node.IBackupRestore.CanSelectForBackup) && (this.IsBackup || node.IBackupRestore.CanSelectForRestore);
		}

		// Token: 0x060089F6 RID: 35318 RVA: 0x003D0F70 File Offset: 0x003CF170
		private void DisplayTree(StringBuilder buffer, IBackupRestoreTreeFormatter format, SPBackupRestoreObject node, int depth)
		{
			if (node == null || string.IsNullOrEmpty(node.Name))
			{
				return;
			}
			this.SetBackupInformation(node);
			buffer.Append(format.PreObject(node, depth));
			buffer.Append(format.Object(node, depth));
			buffer.Append(format.PostObject(node, depth));
			SPBackupRestoreObjectCollection children = node.Children;
			if (children.Count > 0)
			{
				buffer.Append(format.PreChildren(node, depth));
				depth++;
				for (int i = 0; i < children.Count; i++)
				{
					SPBackupRestoreObject spbackupRestoreObject = children[i];
					this.DisplayTree(buffer, format, spbackupRestoreObject, depth);
				}
				depth--;
				buffer.Append(format.PostChildren(node, depth));
			}
		}

		// Token: 0x060089F7 RID: 35319 RVA: 0x003D1028 File Offset: 0x003CF228
		internal virtual void LogNodeName(SPBackupRestoreObject node)
		{
			this.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("CurrentObjectBackupRestore", new object[] { node.Name }));
		}

		// Token: 0x060089F8 RID: 35320 RVA: 0x003D1058 File Offset: 0x003CF258
		internal bool RunFunction(SPBackupRestoreObject node, string functionName)
		{
			bool flag = true;
			bool flag2 = false;
			try
			{
				this.LogNodeName(node);
				SPBackupRestorePhaseType spbackupRestorePhaseType;
				if (functionName == "OnAbort")
				{
					spbackupRestorePhaseType = SPBackupRestorePhaseType.Abort;
					flag2 = true;
				}
				else
				{
					spbackupRestorePhaseType = (SPBackupRestorePhaseType)Enum.Parse(typeof(SPBackupRestorePhaseType), functionName);
				}
				bool flag3 = spbackupRestorePhaseType == SPBackupRestorePhaseType.OnBackupComplete || spbackupRestorePhaseType == SPBackupRestorePhaseType.OnPostRestore;
				if (!this.IsBackup)
				{
					SPRestoreContext.Current.Phase = spbackupRestorePhaseType;
				}
				bool flag4 = true;
				if (this is SPBackup)
				{
					((SPBackup)this).SetBackupInformation(node);
				}
				else if (this is SPRestore)
				{
					SPRestore sprestore = this as SPRestore;
					sprestore.SetRestoreInformation(node);
					if (spbackupRestorePhaseType == SPBackupRestorePhaseType.OnPreRestore)
					{
						((SPRestoreInformation)node.Information).Initializing = false;
					}
					if (sprestore.RestoreSettings.RestoreConfigurationDatabaseOnly)
					{
						flag4 = false;
					}
				}
				node.CurrentPhase = spbackupRestorePhaseType;
				if (flag4)
				{
					this.GenerateXml(false);
				}
				node.Information.IsReadOnly = false;
				MethodInfo method = typeof(IBackupRestore).GetMethod(functionName);
				object obj = method.Invoke(node.IBackupRestore, new object[] { this, node.Information });
				if (!bool.Parse(obj.ToString()))
				{
					flag = false;
					this.HandleFailureMessage(node, null, functionName);
					node.CurrentPhase = SPBackupRestorePhaseType.Error;
				}
				else if (flag2)
				{
					flag = false;
					this.HandleFailureMessage(node, new SPException(SPResource.GetString("AbortingBackup", new object[0])), functionName);
					node.CurrentPhase = SPBackupRestorePhaseType.Abort;
				}
				else if (flag3)
				{
					node.CurrentPhase = SPBackupRestorePhaseType.Done;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				this.HandleFailureMessage(node, ex, functionName);
				node.CurrentPhase = SPBackupRestorePhaseType.Error;
			}
			finally
			{
				node.Information.IsReadOnly = true;
			}
			return flag;
		}

		// Token: 0x04004D88 RID: 19848
		private static readonly char[] TREE_SEPARATOR;

		// Token: 0x04004D89 RID: 19849
		private SPBackupRestoreObject m_BackupRoot;

		// Token: 0x04004D8A RID: 19850
		private IDictionary m_BackupList;

		// Token: 0x04004D8B RID: 19851
		private DateTime m_StartTime = DateTime.MinValue;

		// Token: 0x04004D8C RID: 19852
		private DateTime m_FinishTime = DateTime.MinValue;

		// Token: 0x04004D8D RID: 19853
		private Guid m_Id;

		// Token: 0x04004D8E RID: 19854
		private Guid m_ParentId;

		// Token: 0x04004D8F RID: 19855
		private SPBackupRestoreObject m_TopComponent;

		// Token: 0x04004D90 RID: 19856
		private string m_ParentTopComponent;

		// Token: 0x04004D91 RID: 19857
		private string m_CurrentItem;

		// Token: 0x04004D92 RID: 19858
		private string m_Name;

		// Token: 0x04004D93 RID: 19859
		private SPFileNameGenerator m_FileGenerator;

		// Token: 0x04004D94 RID: 19860
		private string m_FailureMessage;

		// Token: 0x04004D95 RID: 19861
		private SPBackupDevice m_BackupDevice;

		// Token: 0x04004D96 RID: 19862
		private SPBackupRestoreSettings m_Settings;

		// Token: 0x04004D97 RID: 19863
		private string m_RequestedBy;

		// Token: 0x04004D98 RID: 19864
		private DeploymentLogger m_Logger;

		// Token: 0x04004D99 RID: 19865
		private SPBackupRestoreHistory m_History;

		// Token: 0x04004D9A RID: 19866
		private bool m_UsingNetworkServices;
	}
}
