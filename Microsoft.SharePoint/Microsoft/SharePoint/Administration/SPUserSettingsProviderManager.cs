using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A4E RID: 2638
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPUserSettingsProviderManager : SPPersistedObject, IBackupRestore
	{
		// Token: 0x06006E11 RID: 28177 RVA: 0x00338778 File Offset: 0x00336978
		public SPUserSettingsProviderManager()
		{
		}

		// Token: 0x06006E12 RID: 28178 RVA: 0x00338780 File Offset: 0x00336980
		internal SPUserSettingsProviderManager(SPFarm farm)
			: base("LocalUserSettingsProviderManager", farm)
		{
			this.m_userSettingsProviderDefinitions = new Dictionary<Guid, SPUserSettingsProviderDefinition>();
		}

		// Token: 0x17001F2B RID: 7979
		// (get) Token: 0x06006E13 RID: 28179 RVA: 0x0033879C File Offset: 0x0033699C
		public static SPUserSettingsProviderManager Local
		{
			get
			{
				SPFarm local = SPFarm.Local;
				if (null == local)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
				}
				SPUserSettingsProviderManager spuserSettingsProviderManager = (SPUserSettingsProviderManager)local.GetObject("LocalUserSettingsProviderManager", local.Id, typeof(SPUserSettingsProviderManager));
				if (null == spuserSettingsProviderManager)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable", new object[0]));
				}
				return spuserSettingsProviderManager;
			}
		}

		// Token: 0x06006E14 RID: 28180 RVA: 0x0033881C File Offset: 0x00336A1C
		private void EnsureUserSettingsProviderLoaded()
		{
			if (this.m_userSettingsProviders == null)
			{
				this.m_userSettingsProviders = new Dictionary<Guid, SPUserSettingsProvider>();
				foreach (KeyValuePair<Guid, SPUserSettingsProviderDefinition> keyValuePair in this.m_userSettingsProviderDefinitions)
				{
					this.m_userSettingsProviders.Add(keyValuePair.Key, this.CreateUserSettingsProvider(keyValuePair.Key, keyValuePair.Value));
				}
			}
		}

		// Token: 0x06006E15 RID: 28181 RVA: 0x003388A4 File Offset: 0x00336AA4
		private SPUserSettingsProvider CreateUserSettingsProvider(Guid uspIdentifier, SPUserSettingsProviderDefinition uspDefinition)
		{
			SPUserSettingsProvider spuserSettingsProvider = null;
			Type userSettingsProviderType = uspDefinition.UserSettingsProviderType;
			if (null != userSettingsProviderType)
			{
				spuserSettingsProvider = (SPUserSettingsProvider)Activator.CreateInstance(userSettingsProviderType);
				if (spuserSettingsProvider != null)
				{
					spuserSettingsProvider.ProviderDefinition = uspDefinition;
					spuserSettingsProvider.ProviderIdentifier = uspIdentifier;
				}
			}
			return spuserSettingsProvider;
		}

		// Token: 0x06006E16 RID: 28182 RVA: 0x003388E4 File Offset: 0x00336AE4
		internal static void CreateGlobalUserSettingsProviderManager(SPFarm farm)
		{
			SPUserSettingsProviderManager spuserSettingsProviderManager = (SPUserSettingsProviderManager)farm.GetObject("LocalUserSettingsProviderManager", farm.Id, typeof(SPUserSettingsProviderManager));
			if (spuserSettingsProviderManager == null)
			{
				spuserSettingsProviderManager = new SPUserSettingsProviderManager(farm);
				spuserSettingsProviderManager.Update();
			}
		}

		// Token: 0x06006E17 RID: 28183 RVA: 0x00338928 File Offset: 0x00336B28
		internal void AddUserSettingsProvider(Guid uspIdentifier, SPUserSettingsProviderDefinition uspDefinition)
		{
			if (uspDefinition == null)
			{
				throw new ArgumentNullException("uspDefinition");
			}
			this.EnsureUserSettingsProviderLoaded();
			this.m_userSettingsProviderDefinitions.Add(uspIdentifier, uspDefinition);
			this.m_userSettingsProviders.Add(uspIdentifier, this.CreateUserSettingsProvider(uspIdentifier, uspDefinition));
		}

		// Token: 0x06006E18 RID: 28184 RVA: 0x0033895F File Offset: 0x00336B5F
		internal void RemoveUserSettingsProvider(Guid providerId)
		{
			this.EnsureUserSettingsProviderLoaded();
			this.m_userSettingsProviderDefinitions.Remove(providerId);
			this.m_userSettingsProviders.Remove(providerId);
		}

		// Token: 0x06006E19 RID: 28185 RVA: 0x00338984 File Offset: 0x00336B84
		public SPUserSettingsProvider GetUserSettingsProvider(Guid providerId)
		{
			SPUserSettingsProvider spuserSettingsProvider = null;
			if (providerId != Guid.Empty)
			{
				this.EnsureUserSettingsProviderLoaded();
				if (!this.m_userSettingsProviders.TryGetValue(providerId, out spuserSettingsProvider))
				{
					ULS.SendTraceTag(820618U, ULSCat.msoulscat_WSS_UserSettingsProvider, ULSTraceLevel.High, "Unable to retrieve User Settings Provider: '{0}'", new object[] { providerId });
					spuserSettingsProvider = null;
				}
			}
			return spuserSettingsProvider;
		}

		// Token: 0x17001F2C RID: 7980
		// (get) Token: 0x06006E1A RID: 28186 RVA: 0x003389E0 File Offset: 0x00336BE0
		public IEnumerable<SPUserSettingsProvider> UserSettingsProviders
		{
			get
			{
				this.EnsureUserSettingsProviderLoaded();
				return this.m_userSettingsProviders.Values.AsEnumerable<SPUserSettingsProvider>();
			}
		}

		// Token: 0x17001F2D RID: 7981
		// (get) Token: 0x06006E1B RID: 28187 RVA: 0x003389F8 File Offset: 0x00336BF8
		// (set) Token: 0x06006E1C RID: 28188 RVA: 0x003389FB File Offset: 0x00336BFB
		bool IBackupRestore.CanSelectForBackup
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x17001F2E RID: 7982
		// (get) Token: 0x06006E1D RID: 28189 RVA: 0x003389FD File Offset: 0x00336BFD
		ulong IBackupRestore.DiskSizeRequired
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return 0UL;
			}
		}

		// Token: 0x17001F2F RID: 7983
		// (get) Token: 0x06006E1E RID: 28190 RVA: 0x00338A01 File Offset: 0x00336C01
		// (set) Token: 0x06006E1F RID: 28191 RVA: 0x00338A04 File Offset: 0x00336C04
		bool IBackupRestore.CanSelectForRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return true;
			}
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			set
			{
			}
		}

		// Token: 0x17001F30 RID: 7984
		// (get) Token: 0x06006E20 RID: 28192 RVA: 0x00338A06 File Offset: 0x00336C06
		bool IBackupRestore.CanRenameOnRestore
		{
			[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x06006E21 RID: 28193 RVA: 0x00338A09 File Offset: 0x00336C09
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnAbort(object sender, SPBackupRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06006E22 RID: 28194 RVA: 0x00338A0C File Offset: 0x00336C0C
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPrepareBackup(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06006E23 RID: 28195 RVA: 0x00338A0F File Offset: 0x00336C0F
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackup(object sender, SPBackupInformation args)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06006E24 RID: 28196 RVA: 0x00338A16 File Offset: 0x00336C16
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnBackupComplete(object sender, SPBackupInformation args)
		{
			return true;
		}

		// Token: 0x06006E25 RID: 28197 RVA: 0x00338A19 File Offset: 0x00336C19
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		void IBackupRestore.AddBackupObjects(SPBackupRestoreObject parent)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06006E26 RID: 28198 RVA: 0x00338A20 File Offset: 0x00336C20
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPreRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x06006E27 RID: 28199 RVA: 0x00338A24 File Offset: 0x00336C24
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnRestore(object sender, SPRestoreInformation args)
		{
			args.CurrentProgress = 50;
			SPFarm local = SPFarm.Local;
			if (null == local)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "NoFarmObject", new object[0]));
			}
			SPUserSettingsProviderManager spuserSettingsProviderManager = args.Self.IBackupRestore as SPUserSettingsProviderManager;
			SPUserSettingsProviderManager local2 = SPUserSettingsProviderManager.Local;
			if (local2 == null)
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderBRManagerNotFound", new object[0]));
				args.ChangePersistedObjectParentId(local.Id);
				spuserSettingsProviderManager.Update();
			}
			else
			{
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderBRManagerFoundAndOverwritten", new object[0]));
				if (spuserSettingsProviderManager != null)
				{
					foreach (SPUserSettingsProvider spuserSettingsProvider in spuserSettingsProviderManager.UserSettingsProviders)
					{
						if (local2.GetUserSettingsProvider(spuserSettingsProvider.ProviderIdentifier) != null)
						{
							local2.RemoveUserSettingsProvider(spuserSettingsProvider.ProviderIdentifier);
						}
					}
				}
				args.MergeSPPersistedObjectState(local2);
				local2.Update();
			}
			args.CurrentProgress = 100;
			return true;
		}

		// Token: 0x06006E28 RID: 28200 RVA: 0x00338B48 File Offset: 0x00336D48
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		bool IBackupRestore.OnPostRestore(object sender, SPRestoreInformation args)
		{
			return true;
		}

		// Token: 0x0400406D RID: 16493
		private const string LocalUserSettingsProviderManagerName = "LocalUserSettingsProviderManager";

		// Token: 0x0400406E RID: 16494
		[Persisted]
		private Dictionary<Guid, SPUserSettingsProviderDefinition> m_userSettingsProviderDefinitions;

		// Token: 0x0400406F RID: 16495
		private Dictionary<Guid, SPUserSettingsProvider> m_userSettingsProviders;
	}
}
