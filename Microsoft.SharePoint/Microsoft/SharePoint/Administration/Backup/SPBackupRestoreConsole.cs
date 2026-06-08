using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CA0 RID: 3232
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPBackupRestoreConsole
	{
		// Token: 0x06008A8E RID: 35470 RVA: 0x003D419F File Offset: 0x003D239F
		private SPBackupRestoreConsole()
		{
		}

		// Token: 0x1700295F RID: 10591
		// (get) Token: 0x06008A8F RID: 35471 RVA: 0x003D41A8 File Offset: 0x003D23A8
		public static int CurrentTotalItems
		{
			get
			{
				SPBackupRestoreConsole.ValidateUser();
				int num;
				if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
				{
					num = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.TotalBackupRestoreItems;
				}
				else
				{
					num = 0;
				}
				return num;
			}
		}

		// Token: 0x17002960 RID: 10592
		// (get) Token: 0x06008A90 RID: 35472 RVA: 0x003D41D8 File Offset: 0x003D23D8
		public static int CurrentItem
		{
			get
			{
				SPBackupRestoreConsole.ValidateUser();
				int num;
				if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
				{
					num = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.NumberOfItemsCompleted;
				}
				else
				{
					num = 0;
				}
				return num;
			}
		}

		// Token: 0x17002961 RID: 10593
		// (get) Token: 0x06008A91 RID: 35473 RVA: 0x003D4208 File Offset: 0x003D2408
		public static SPBackupRestoreConsoleObject CurrentlyRunning
		{
			get
			{
				SPBackupRestoreConsole.ValidateUser();
				SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = null;
				if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
				{
					spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_CurrentlyRunning;
				}
				return spbackupRestoreConsoleObject;
			}
		}

		// Token: 0x17002962 RID: 10594
		// (get) Token: 0x06008A92 RID: 35474 RVA: 0x003D422C File Offset: 0x003D242C
		public static SPBackupRestorePhaseType CurrentPhase
		{
			get
			{
				SPBackupRestoreConsole.ValidateUser();
				SPBackupRestorePhaseType spbackupRestorePhaseType;
				if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
				{
					spbackupRestorePhaseType = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.CurrentProcess;
				}
				else
				{
					spbackupRestorePhaseType = SPBackupRestorePhaseType.NotStarted;
				}
				return spbackupRestorePhaseType;
			}
		}

		// Token: 0x06008A93 RID: 35475 RVA: 0x003D425C File Offset: 0x003D245C
		public static int DiskSize(string dir, out ulong freeBytesAvailable, out ulong totalBytes)
		{
			SPBackupRestoreConsole.ValidateUser();
			int diskFreeSpaceEx;
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(dir);
					if (!directoryInfo.Exists)
					{
						throw new DirectoryNotFoundException();
					}
					ulong num;
					diskFreeSpaceEx = SPBackupRestoreConsole.NativeMethods.GetDiskFreeSpaceEx(dir, out freeBytesAvailable, out totalBytes, out num);
				}
			}
			catch
			{
				throw;
			}
			return diskFreeSpaceEx;
		}

		// Token: 0x06008A94 RID: 35476 RVA: 0x003D42C0 File Offset: 0x003D24C0
		public static SPBackupRestoreHistoryList GetHistory(string directory)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreHistory spbackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(directory);
			return spbackupRestoreHistory.History;
		}

		// Token: 0x06008A95 RID: 35477 RVA: 0x003D42E0 File Offset: 0x003D24E0
		public static SPBackupRestoreHistoryList GetHistory(string directory, bool isBackup)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreHistory spbackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(directory);
			SPBackupRestoreHistoryList history = spbackupRestoreHistory.History;
			if (history == null)
			{
				return null;
			}
			SPBackupRestoreHistoryList spbackupRestoreHistoryList = new SPBackupRestoreHistoryList();
			for (int i = 0; i < history.Count; i++)
			{
				if (history[i].IsBackup == isBackup)
				{
					spbackupRestoreHistoryList.Add(history[i]);
				}
			}
			return spbackupRestoreHistoryList;
		}

		// Token: 0x06008A96 RID: 35478 RVA: 0x003D433C File Offset: 0x003D253C
		public static SPBackupRestoreObject GetRoot(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreObject spbackupRestoreObject = null;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				spbackupRestoreObject = spbackupRestoreConsoleObject.BackupRestore.BackupRoot;
			}
			return spbackupRestoreObject;
		}

		// Token: 0x06008A97 RID: 35479 RVA: 0x003D436C File Offset: 0x003D256C
		internal static void Clean()
		{
			if (SPBackupRestoreConsole.s_BackupRestoreItems != null)
			{
				DateTime dateTime = DateTime.UtcNow.AddHours(-4.0);
				SPBackupRestoreConsole.s_BackupRestoreItems.Clean(dateTime);
			}
		}

		// Token: 0x06008A98 RID: 35480 RVA: 0x003D43A2 File Offset: 0x003D25A2
		public static ulong DiskSizeRequired(Guid id)
		{
			return SPBackupRestoreConsole.DiskSizeRequired(id, false);
		}

		// Token: 0x06008A99 RID: 35481 RVA: 0x003D43AC File Offset: 0x003D25AC
		public static ulong DiskSizeRequired(Guid id, bool configurationOnly)
		{
			SPBackupRestoreConsole.ValidateUser();
			ulong num = ulong.MaxValue;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.Get(id);
			SPBackup spbackup = spbackupRestoreConsoleObject.BackupRestore as SPBackup;
			if (spbackup != null)
			{
				num = spbackup.DiskSizeRequired(configurationOnly);
			}
			return num;
		}

		// Token: 0x06008A9A RID: 35482 RVA: 0x003D43E0 File Offset: 0x003D25E0
		public static ulong DiskSizeRequired(Guid id, SPBackupRestoreObject node)
		{
			return SPBackupRestoreConsole.DiskSizeRequired(id, node, false);
		}

		// Token: 0x06008A9B RID: 35483 RVA: 0x003D43EC File Offset: 0x003D25EC
		public static ulong DiskSizeRequired(Guid id, SPBackupRestoreObject node, bool configurationOnly)
		{
			SPBackupRestoreConsole.ValidateUser();
			ulong num = ulong.MaxValue;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.Get(id);
			SPBackup spbackup = spbackupRestoreConsoleObject.BackupRestore as SPBackup;
			if (spbackup != null)
			{
				num = spbackup.DiskSizeRequired(node, configurationOnly);
			}
			return num;
		}

		// Token: 0x06008A9C RID: 35484 RVA: 0x003D4421 File Offset: 0x003D2621
		public static SPBackupRestoreConsoleObject Get(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			return SPBackupRestoreConsole.s_BackupRestoreItems[id];
		}

		// Token: 0x06008A9D RID: 35485 RVA: 0x003D4434 File Offset: 0x003D2634
		public static bool Remove(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = true;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (SPBackupRestoreConsole.s_CurrentlyRunning != null && SPBackupRestoreConsole.s_CurrentlyRunning.Id.Equals(id) && SPBackupRestoreConsole.s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.Abort && SPBackupRestoreConsole.s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.NotStarted && SPBackupRestoreConsole.s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.Done)
			{
				flag = false;
			}
			else if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestoreConsole.s_BackupRestoreItems.Remove(id);
			}
			return flag;
		}

		// Token: 0x06008A9E RID: 35486 RVA: 0x003D44AC File Offset: 0x003D26AC
		public static bool SetActive(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = false;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				lock (SPBackupRestoreConsole.s_Console)
				{
					if (SPBackupRestoreConsole.s_CurrentlyRunning == null || SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.NotStarted || SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.Abort || SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.Done)
					{
						SPBackupRestoreConsole.s_CurrentlyRunning = spbackupRestoreConsoleObject;
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x06008A9F RID: 35487 RVA: 0x003D4548 File Offset: 0x003D2748
		public static bool SetOnlyBackupRestoreItem(Guid id, SPBackupRestoreObject item)
		{
			SPBackupRestoreConsole.ValidateUser();
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				backupRestore.SetOnlyItem(item);
				return true;
			}
			return false;
		}

		// Token: 0x06008AA0 RID: 35488 RVA: 0x003D4588 File Offset: 0x003D2788
		public static SPBackupRestoreObjectCollection GetUserNamePasswordList(Guid id, SPBackupRestoreObject node)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = null;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				SPRestore sprestore = backupRestore as SPRestore;
				if (sprestore != null)
				{
					spbackupRestoreObjectCollection = sprestore.GetUserNameList(node);
				}
			}
			return spbackupRestoreObjectCollection;
		}

		// Token: 0x06008AA1 RID: 35489 RVA: 0x003D45C8 File Offset: 0x003D27C8
		public static SPBackupRestoreAppNameGroup ReOrderRenameListByAppPool(SPBackupRestoreObjectCollection userNameList)
		{
			SPBackupRestoreAppNameGroup spbackupRestoreAppNameGroup = new SPBackupRestoreAppNameGroup();
			if (userNameList == null)
			{
				return spbackupRestoreAppNameGroup;
			}
			foreach (object obj in userNameList)
			{
				SPBackupRestoreObject spbackupRestoreObject = (SPBackupRestoreObject)obj;
				string parameter = spbackupRestoreObject.Information.GetParameter("ApplicationPoolId");
				spbackupRestoreAppNameGroup.Add(parameter, spbackupRestoreObject);
			}
			return spbackupRestoreAppNameGroup;
		}

		// Token: 0x06008AA2 RID: 35490 RVA: 0x003D4640 File Offset: 0x003D2840
		public static SPBackupRestoreObjectCollection GetRestoreRenameList(Guid id, SPBackupRestoreObject node)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = null;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				SPRestore sprestore = backupRestore as SPRestore;
				if (sprestore != null && backupRestore.RestoreMethod == SPRestoreMethodType.New)
				{
					spbackupRestoreObjectCollection = sprestore.GetRenameList(node);
				}
			}
			return spbackupRestoreObjectCollection;
		}

		// Token: 0x06008AA3 RID: 35491 RVA: 0x003D4688 File Offset: 0x003D2888
		public static bool RequiresRename(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = false;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				if (backupRestore.RestoreMethod == SPRestoreMethodType.New)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06008AA4 RID: 35492 RVA: 0x003D46C0 File Offset: 0x003D28C0
		public static bool UsingNetworkServices(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = false;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null && spbackupRestoreConsoleObject.BackupRestore is SPRestore)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				flag = backupRestore.UsingNetworkServices;
			}
			else
			{
				SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
				if (local != null)
				{
					flag = local.ApplicationPool.CurrentIdentityType != IdentityType.SpecificUser;
				}
			}
			return flag;
		}

		// Token: 0x06008AA5 RID: 35493 RVA: 0x003D4724 File Offset: 0x003D2924
		public static bool Run(Guid id, SPBackupRestoreObject restoreItem)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = false;
			if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
			{
				if (!SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Id.Equals(id))
				{
					flag = false;
				}
				else
				{
					SPBackupRestoreConsole.ValidateSettings(SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Settings);
					SPRestore sprestore = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore as SPRestore;
					if (sprestore != null && sprestore.RestoreSettings.RestoreEntireFarm)
					{
						sprestore.RestoreSettings.RestoreConfigurationDatabaseOnly = true;
						flag = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Run(restoreItem);
						sprestore.RestoreSettings.RestoreConfigurationDatabaseOnly = false;
						if (!flag)
						{
							return flag;
						}
						sprestore.RestoreId = Guid.NewGuid();
					}
					flag = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Run(restoreItem);
					Dictionary<string, string> dictionary = new Dictionary<string, string>
					{
						{
							"BackupType",
							Convert.ToString(SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Settings.BackupMethod)
						},
						{
							"BackupOnlyConfiguration",
							Convert.ToString(SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Settings.ConfigurationOnly)
						},
						{
							"BackupLocation",
							SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Settings.BackupDevice
						}
					};
					string text = ((restoreItem != null) ? restoreItem.Name : "Farm");
					if (SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Settings.IsBackup)
					{
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Backup", text, dictionary);
					}
					else
					{
						SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Restore", text, dictionary);
					}
				}
			}
			return flag;
		}

		// Token: 0x06008AA6 RID: 35494 RVA: 0x003D48A0 File Offset: 0x003D2AA0
		public static bool Abort(Guid id)
		{
			SPBackupRestoreConsole.ValidateUser();
			bool flag = false;
			if (SPBackupRestoreConsole.s_CurrentlyRunning != null && SPBackupRestoreConsole.s_CurrentlyRunning.Id.Equals(id))
			{
				flag = SPBackupRestoreConsole.Abort();
			}
			return flag;
		}

		// Token: 0x06008AA7 RID: 35495 RVA: 0x003D48D8 File Offset: 0x003D2AD8
		internal static bool Abort()
		{
			bool flag = true;
			if (SPBackupRestoreConsole.s_CurrentlyRunning != null)
			{
				flag = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Abort();
				Guid id = SPBackupRestoreConsole.s_CurrentlyRunning.BackupRestore.Id;
				SPBackupRestoreConsole.s_CurrentlyRunning = null;
				if (SPBackupRestoreConsole.s_BackupRestoreItems.Contains(id))
				{
					SPBackupRestoreConsole.s_BackupRestoreItems.Remove(id);
				}
			}
			return flag;
		}

		// Token: 0x06008AA8 RID: 35496 RVA: 0x003D4930 File Offset: 0x003D2B30
		public static SPBackupRestoreObjectCollection FindItems(Guid id, string item)
		{
			SPBackupRestoreConsole.ValidateUser();
			SPBackupRestoreObjectCollection spbackupRestoreObjectCollection = null;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				spbackupRestoreObjectCollection = backupRestore.FindItems(item);
			}
			return spbackupRestoreObjectCollection;
		}

		// Token: 0x06008AA9 RID: 35497 RVA: 0x003D4964 File Offset: 0x003D2B64
		public static StringBuilder FormatTree(Guid id, IBackupRestoreTreeFormatter format)
		{
			SPBackupRestoreConsole.ValidateUser();
			StringBuilder stringBuilder = null;
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = SPBackupRestoreConsole.s_BackupRestoreItems[id];
			if (spbackupRestoreConsoleObject != null)
			{
				SPBackupRestore backupRestore = spbackupRestoreConsoleObject.BackupRestore;
				stringBuilder = backupRestore.FormatTree(format);
			}
			return stringBuilder;
		}

		// Token: 0x06008AAA RID: 35498 RVA: 0x003D4997 File Offset: 0x003D2B97
		public static Guid CreateBackupRestore(SPBackupRestoreSettings settings)
		{
			return SPBackupRestoreConsole.CreateBackupRestore(settings, false);
		}

		// Token: 0x06008AAB RID: 35499 RVA: 0x003D49A0 File Offset: 0x003D2BA0
		public static Guid CreateBackupRestore(SPBackupRestoreSettings settings, bool showTree)
		{
			SPBackupRestoreConsole.ValidateUser();
			if (settings == null)
			{
				throw new ArgumentNullException("settings");
			}
			SPBackupRestoreHistory spbackupRestoreHistory = null;
			SPBackupRestore spbackupRestore;
			if (settings.IsBackup)
			{
				if (!showTree)
				{
					spbackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(settings.BackupDevice);
					spbackupRestore = SPBackupRestoreConsole.CreateBackup(settings, spbackupRestoreHistory);
				}
				else
				{
					spbackupRestore = new SPBackup(settings, null, null);
				}
			}
			else
			{
				spbackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(settings.BackupDevice);
				spbackupRestore = SPBackupRestoreConsole.CreateRestore(settings as SPRestoreSettings, spbackupRestoreHistory);
			}
			SPBackupRestoreConsoleObject spbackupRestoreConsoleObject = new SPBackupRestoreConsoleObject(spbackupRestore, spbackupRestoreHistory);
			Guid empty = Guid.Empty;
			if (SPBackupRestoreConsole.s_BackupRestoreItems.Contains(spbackupRestoreConsoleObject.Id) && !SPBackupRestoreConsole.Remove(spbackupRestoreConsoleObject.Id))
			{
				throw new SPException(SPResource.GetString("BackupRestoreAlreadyInList", new object[0]));
			}
			return SPBackupRestoreConsole.s_BackupRestoreItems.Add(spbackupRestoreConsoleObject);
		}

		// Token: 0x06008AAC RID: 35500 RVA: 0x003D4A5C File Offset: 0x003D2C5C
		private static SPBackup CreateBackup(SPBackupRestoreSettings settings, SPBackupRestoreHistory history)
		{
			SPBackup spbackup;
			if (settings.BackupMethod == SPBackupMethodType.Full)
			{
				SPBackupRestoreHistoryList history2 = history.History;
				for (int i = 0; i < history2.Count; i++)
				{
					if (history2[i].IsBackup)
					{
						settings.CurrentDirectoryNumber = history2[i].DirectoryNumber;
						break;
					}
				}
				spbackup = new SPBackup(settings, history, null);
			}
			else if (settings.BackupMethod == SPBackupMethodType.Differential)
			{
				SPBackupRestoreHistoryList history3 = history.History;
				SPBackupRestoreHistoryObject spbackupRestoreHistoryObject = null;
				bool flag = false;
				int num = 0;
				while (num < history3.Count && !flag)
				{
					spbackupRestoreHistoryObject = history3[num];
					if (spbackupRestoreHistoryObject.IsBackup)
					{
						settings.CurrentDirectoryNumber = history3[num].DirectoryNumber;
					}
					if (spbackupRestoreHistoryObject.IsBackup && spbackupRestoreHistoryObject.BackupMethod == SPBackupMethodType.Full)
					{
						flag = true;
					}
					num++;
				}
				if (!flag || spbackupRestoreHistoryObject == null)
				{
					throw new SPException(SPResource.GetString("FullBackupNotFound", new object[0]));
				}
				spbackup = new SPBackup(settings, history, spbackupRestoreHistoryObject);
			}
			else
			{
				spbackup = new SPBackup(settings, history, null);
			}
			return spbackup;
		}

		// Token: 0x06008AAD RID: 35501 RVA: 0x003D4B5C File Offset: 0x003D2D5C
		private static SPRestore CreateRestore(SPRestoreSettings settings, SPBackupRestoreHistory history)
		{
			SPBackupRestoreHistoryList history2 = history.History;
			SPBackupRestoreHistoryObject spbackupRestoreHistoryObject = null;
			SPRestore sprestore = null;
			bool flag = false;
			int num = 0;
			while (num < history2.Count && !flag)
			{
				spbackupRestoreHistoryObject = history2[num];
				if (spbackupRestoreHistoryObject.IsBackup && (settings.BackupId == Guid.Empty || settings.BackupId == spbackupRestoreHistoryObject.SelfId))
				{
					if (spbackupRestoreHistoryObject.BackupMethod == SPBackupMethodType.Full)
					{
						flag = true;
						break;
					}
					if (spbackupRestoreHistoryObject.BackupMethod == SPBackupMethodType.Differential)
					{
						while (num < history2.Count && !flag)
						{
							SPBackupRestoreHistoryObject spbackupRestoreHistoryObject2 = history2[num];
							if (spbackupRestoreHistoryObject2.IsBackup && spbackupRestoreHistoryObject.ParentId.Equals(spbackupRestoreHistoryObject2.SelfId))
							{
								sprestore = new SPRestore(settings, history, spbackupRestoreHistoryObject2, null);
								flag = true;
							}
							num++;
						}
					}
				}
				num++;
			}
			if (!flag || spbackupRestoreHistoryObject == null)
			{
				throw new SPException(SPResource.GetString("FullBackupNotFoundForRestore", new object[0]));
			}
			SPRestore sprestore2 = new SPRestore(settings, history, spbackupRestoreHistoryObject, sprestore);
			sprestore2.Initialize();
			return sprestore2;
		}

		// Token: 0x06008AAE RID: 35502 RVA: 0x003D4C68 File Offset: 0x003D2E68
		private static void ValidateSettings(SPBackupRestoreSettings settings)
		{
			string backupDevice = settings.BackupDevice;
			if (string.IsNullOrEmpty(backupDevice))
			{
				throw new SPException(SPResource.GetString("InvalidDirectoryName", new object[0]));
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(backupDevice);
					if (!directoryInfo.Exists)
					{
						throw new SPException(SPResource.GetString("DirectoryNotFoundExceptionMessage", new object[] { backupDevice }));
					}
					FileInfo[] files = directoryInfo.GetFiles("spbrtoc.xml");
					bool flag = false;
					for (int i = 0; i < files.Length; i++)
					{
						if (files[i].Name.Length == "spbrtoc.xml".Length && files[i].Name == "spbrtoc.xml")
						{
							flag = true;
							try
							{
								using (files[i].OpenWrite())
								{
								}
							}
							catch (UnauthorizedAccessException ex)
							{
								throw new UnauthorizedAccessException(SPResource.GetString("BackupAccessDeniedFile", new object[]
								{
									files[i].FullName,
									Environment.UserDomainName,
									Environment.UserName
								}), ex);
							}
						}
					}
					if (!flag)
					{
						FileInfo fileInfo = new FileInfo(Path.Combine(directoryInfo.FullName, "spbrtoc.xml"));
						using (fileInfo.OpenWrite())
						{
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06008AAF RID: 35503 RVA: 0x003D4E40 File Offset: 0x003D3040
		internal static void ValidateUser()
		{
			if (!SPBackupRestoreConsole.IsValidUser)
			{
				throw new SPException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x17002963 RID: 10595
		// (get) Token: 0x06008AB0 RID: 35504 RVA: 0x003D4E60 File Offset: 0x003D3060
		internal static bool IsValidUser
		{
			get
			{
				bool flag = false;
				using (SPGlobalAdmin spglobalAdmin = new SPGlobalAdmin())
				{
					try
					{
						flag = spglobalAdmin.IsCurrentUserGlobalAdmin();
					}
					catch
					{
						flag = spglobalAdmin.IsCurrentUserMachineAdmin();
					}
				}
				return flag;
			}
		}

		// Token: 0x06008AB1 RID: 35505 RVA: 0x003D4EB4 File Offset: 0x003D30B4
		public static bool DatabaseExists(string server, string name, string username, string password)
		{
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, name, username, password);
			try
			{
				spsqlBackupRestoreConnection.Connect();
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM {0}..sysobjects", new object[] { SqlSession.QuoteIdentifier(name) });
					sqlCommand.Connection = spsqlBackupRestoreConnection.Connection;
					using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
					{
						if (sqlDataReader.Read())
						{
							return true;
						}
					}
				}
			}
			catch (SqlException)
			{
			}
			finally
			{
				spsqlBackupRestoreConnection.Close();
			}
			return false;
		}

		// Token: 0x04004DF9 RID: 19961
		private static SPBackupRestoreConsole s_Console = new SPBackupRestoreConsole();

		// Token: 0x04004DFA RID: 19962
		private static SPBackupRestoreConsoleObject s_CurrentlyRunning;

		// Token: 0x04004DFB RID: 19963
		private static SPBackupRestoreConsoleObjectCollection s_BackupRestoreItems = new SPBackupRestoreConsoleObjectCollection();

		// Token: 0x02000CA1 RID: 3233
		private class NativeMethods
		{
			// Token: 0x06008AB3 RID: 35507 RVA: 0x003D4F92 File Offset: 0x003D3192
			private NativeMethods()
			{
			}

			// Token: 0x06008AB4 RID: 35508
			[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto)]
			internal static extern int GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);
		}
	}
}
