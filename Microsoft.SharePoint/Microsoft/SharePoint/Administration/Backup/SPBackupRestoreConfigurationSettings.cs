using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000C9E RID: 3230
	[Guid("2A3FB569-7520-4651-8FC4-E9F4F5887688")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreConfigurationSettings : SPPersistedObject
	{
		// Token: 0x17002954 RID: 10580
		// (get) Token: 0x06008A6C RID: 35436 RVA: 0x003D3DA7 File Offset: 0x003D1FA7
		// (set) Token: 0x06008A6D RID: 35437 RVA: 0x003D3DAF File Offset: 0x003D1FAF
		public bool IsCurrentlyRunning
		{
			get
			{
				return this.m_CurrentlyRunning;
			}
			internal set
			{
				this.m_CurrentlyRunning = value;
			}
		}

		// Token: 0x17002955 RID: 10581
		// (get) Token: 0x06008A6E RID: 35438 RVA: 0x003D3DB8 File Offset: 0x003D1FB8
		// (set) Token: 0x06008A6F RID: 35439 RVA: 0x003D3DC0 File Offset: 0x003D1FC0
		public string CurrentBackupLocation
		{
			get
			{
				return this.m_CurrentBackupLocation;
			}
			internal set
			{
				this.m_CurrentBackupLocation = value;
			}
		}

		// Token: 0x17002956 RID: 10582
		// (get) Token: 0x06008A70 RID: 35440 RVA: 0x003D3DC9 File Offset: 0x003D1FC9
		// (set) Token: 0x06008A71 RID: 35441 RVA: 0x003D3DD1 File Offset: 0x003D1FD1
		public bool CurrentIsBackup
		{
			get
			{
				return this.m_IsBackup;
			}
			internal set
			{
				this.m_IsBackup = value;
			}
		}

		// Token: 0x17002957 RID: 10583
		// (get) Token: 0x06008A72 RID: 35442 RVA: 0x003D3DDA File Offset: 0x003D1FDA
		// (set) Token: 0x06008A73 RID: 35443 RVA: 0x003D3DE2 File Offset: 0x003D1FE2
		public int BackupThreads
		{
			get
			{
				return this.m_BackupThreads;
			}
			set
			{
				if (value < 1 || value > 10)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.m_BackupThreads != value)
				{
					this.Details["BackupThreads"] = Convert.ToString(value);
					this.m_BackupThreads = value;
				}
			}
		}

		// Token: 0x17002958 RID: 10584
		// (get) Token: 0x06008A74 RID: 35444 RVA: 0x003D3E19 File Offset: 0x003D2019
		// (set) Token: 0x06008A75 RID: 35445 RVA: 0x003D3E21 File Offset: 0x003D2021
		public int RestoreThreads
		{
			get
			{
				return this.m_RestoreThreads;
			}
			set
			{
				if (value < 1 || value > 10)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.m_RestoreThreads != value)
				{
					this.Details["RestoreThreads"] = Convert.ToString(value);
					this.m_RestoreThreads = value;
				}
			}
		}

		// Token: 0x17002959 RID: 10585
		// (get) Token: 0x06008A76 RID: 35446 RVA: 0x003D3E58 File Offset: 0x003D2058
		private Dictionary<string, string> Details
		{
			get
			{
				return this.m_Details.Value;
			}
		}

		// Token: 0x1700295A RID: 10586
		// (get) Token: 0x06008A77 RID: 35447 RVA: 0x003D3E65 File Offset: 0x003D2065
		// (set) Token: 0x06008A78 RID: 35448 RVA: 0x003D3E6D File Offset: 0x003D206D
		public string CurrentBackupXml
		{
			get
			{
				return this.m_CurrentBackupXml;
			}
			internal set
			{
				this.m_CurrentBackupXml = value;
			}
		}

		// Token: 0x1700295B RID: 10587
		// (get) Token: 0x06008A79 RID: 35449 RVA: 0x003D3E76 File Offset: 0x003D2076
		// (set) Token: 0x06008A7A RID: 35450 RVA: 0x003D3E7E File Offset: 0x003D207E
		public string PreviousBackupLocation
		{
			get
			{
				return this.m_PreviousBackupLocation;
			}
			internal set
			{
				if (!string.IsNullOrEmpty(value) && this.m_PreviousBackupLocation != value)
				{
					this.Details["BackupLocation"] = value;
					this.m_PreviousBackupLocation = value;
				}
			}
		}

		// Token: 0x1700295C RID: 10588
		// (get) Token: 0x06008A7B RID: 35451 RVA: 0x003D3EAE File Offset: 0x003D20AE
		// (set) Token: 0x06008A7C RID: 35452 RVA: 0x003D3EB6 File Offset: 0x003D20B6
		internal Guid PreviousSiteCollectionBackupJobId
		{
			get
			{
				return this.m_PreviousSiteCollectionBackupJobId;
			}
			set
			{
				this.m_PreviousSiteCollectionBackupJobId = value;
			}
		}

		// Token: 0x1700295D RID: 10589
		// (get) Token: 0x06008A7D RID: 35453 RVA: 0x003D3EBF File Offset: 0x003D20BF
		// (set) Token: 0x06008A7E RID: 35454 RVA: 0x003D3EC7 File Offset: 0x003D20C7
		internal Guid PreviousFarmBackupJobId
		{
			get
			{
				return this.m_PreviousFarmBackupJobId;
			}
			set
			{
				this.m_PreviousFarmBackupJobId = value;
			}
		}

		// Token: 0x1700295E RID: 10590
		// (get) Token: 0x06008A7F RID: 35455 RVA: 0x003D3ED0 File Offset: 0x003D20D0
		// (set) Token: 0x06008A80 RID: 35456 RVA: 0x003D3ED8 File Offset: 0x003D20D8
		internal Guid PreviousExportJobId
		{
			get
			{
				return this.m_PreviousExportJobId;
			}
			set
			{
				this.m_PreviousExportJobId = value;
			}
		}

		// Token: 0x06008A81 RID: 35457 RVA: 0x003D3EE8 File Offset: 0x003D20E8
		public SPBackupRestoreConfigurationSettings()
		{
		}

		// Token: 0x06008A82 RID: 35458 RVA: 0x003D3F40 File Offset: 0x003D2140
		private SPBackupRestoreConfigurationSettings(SPFarm farm)
			: base(string.Empty, farm)
		{
			this.m_PreviousBackupLocation = string.Empty;
			this.m_Instantiated = true;
		}

		// Token: 0x06008A83 RID: 35459 RVA: 0x003D4000 File Offset: 0x003D2200
		public static SPBackupRestoreConfigurationSettings CreateSettings(SPFarm farm)
		{
			if (farm == null)
			{
				return null;
			}
			SPBackupRestoreConsole.ValidateUser();
			SPPersistedObject sppersistedObject = (SPPersistedObject)SPBackupRestoreConfigurationSettings.RunGetObjectRetries(() => farm.GetObject(string.Empty, farm.Id, typeof(SPBackupRestoreConfigurationSettings)));
			if (sppersistedObject == null)
			{
				SPConfigurationDatabase.Local.InvalidateNameCache(new SPBackupRestoreConfigurationSettings(farm));
				sppersistedObject = (SPPersistedObject)SPBackupRestoreConfigurationSettings.RunGetObjectRetries(() => farm.GetObject(string.Empty, farm.Id, typeof(SPBackupRestoreConfigurationSettings)));
			}
			if (sppersistedObject == null)
			{
				sppersistedObject = new SPBackupRestoreConfigurationSettings(farm);
			}
			return (SPBackupRestoreConfigurationSettings)sppersistedObject;
		}

		// Token: 0x06008A84 RID: 35460 RVA: 0x003D40A0 File Offset: 0x003D22A0
		private static object RunGetObjectRetries(SPBackupRestoreConfigurationSettings.GetObjectDelegated getObjectDelegate)
		{
			object obj = null;
			int num = 10;
			int num2 = 1;
			bool flag = true;
			do
			{
				try
				{
					obj = getObjectDelegate();
					break;
				}
				catch (Exception ex)
				{
					if (!flag)
					{
						throw;
					}
					int delay = SPProvisioningAssistant.GetDelay(num2);
					ULS.SendTraceTag(1731488098U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "The object could not be retrieved. Trying again in {0} milliseconds in case this is just a temporary failure " + ex.StackTrace, new object[] { delay });
					Thread.Sleep(delay);
					num2++;
					flag = num2 <= num;
				}
			}
			while (flag);
			return obj;
		}

		// Token: 0x06008A85 RID: 35461 RVA: 0x003D4130 File Offset: 0x003D2330
		public void ClearPreviousBackupLocation()
		{
			this.m_PreviousBackupLocation = string.Empty;
		}

		// Token: 0x06008A86 RID: 35462 RVA: 0x003D413D File Offset: 0x003D233D
		protected override void OnDeserialization()
		{
			this.m_Instantiated = true;
			base.OnDeserialization();
		}

		// Token: 0x06008A87 RID: 35463 RVA: 0x003D414C File Offset: 0x003D234C
		public override void Update()
		{
			if (!this.m_Instantiated)
			{
				throw new SPException(SPResource.GetString("SPBackupRestoreConfigurationSettingsNotInstantiated", new object[0]));
			}
			base.Update();
			if (this.Details.Count != 0)
			{
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Settings.Update", "BackupRestore Settings", this.Details);
			}
		}

		// Token: 0x04004DEB RID: 19947
		[Persisted]
		private string m_PreviousBackupLocation;

		// Token: 0x04004DEC RID: 19948
		[Persisted]
		private string m_CurrentBackupLocation;

		// Token: 0x04004DED RID: 19949
		[Persisted]
		private bool m_IsBackup = true;

		// Token: 0x04004DEE RID: 19950
		[Persisted]
		private string m_CurrentBackupXml;

		// Token: 0x04004DEF RID: 19951
		[Persisted]
		private bool m_CurrentlyRunning;

		// Token: 0x04004DF0 RID: 19952
		[Persisted]
		private int m_BackupThreads = 3;

		// Token: 0x04004DF1 RID: 19953
		[Persisted]
		private int m_RestoreThreads = 3;

		// Token: 0x04004DF2 RID: 19954
		[Persisted]
		private Guid m_PreviousSiteCollectionBackupJobId;

		// Token: 0x04004DF3 RID: 19955
		[Persisted]
		private Guid m_PreviousFarmBackupJobId;

		// Token: 0x04004DF4 RID: 19956
		[Persisted]
		private Guid m_PreviousExportJobId;

		// Token: 0x04004DF5 RID: 19957
		private bool m_Instantiated;

		// Token: 0x04004DF6 RID: 19958
		private Lazy<Dictionary<string, string>> m_Details = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>());

		// Token: 0x02000C9F RID: 3231
		// (Invoke) Token: 0x06008A8B RID: 35467
		private delegate object GetObjectDelegated();
	}
}
