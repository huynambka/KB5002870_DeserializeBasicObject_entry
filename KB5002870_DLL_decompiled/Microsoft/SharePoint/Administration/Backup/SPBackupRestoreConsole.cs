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

namespace Microsoft.SharePoint.Administration.Backup;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPBackupRestoreConsole
{
	private class NativeMethods
	{
		private NativeMethods()
		{
		}

		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto)]
		internal static extern int GetDiskFreeSpaceEx(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes, out ulong totalNumberOfFreeBytes);
	}

	private static SPBackupRestoreConsole s_Console = new SPBackupRestoreConsole();

	private static SPBackupRestoreConsoleObject s_CurrentlyRunning;

	private static SPBackupRestoreConsoleObjectCollection s_BackupRestoreItems = new SPBackupRestoreConsoleObjectCollection();

	public static int CurrentTotalItems
	{
		get
		{
			ValidateUser();
			if (s_CurrentlyRunning != null)
			{
				return s_CurrentlyRunning.BackupRestore.TotalBackupRestoreItems;
			}
			return 0;
		}
	}

	public static int CurrentItem
	{
		get
		{
			ValidateUser();
			if (s_CurrentlyRunning != null)
			{
				return s_CurrentlyRunning.BackupRestore.NumberOfItemsCompleted;
			}
			return 0;
		}
	}

	public static SPBackupRestoreConsoleObject CurrentlyRunning
	{
		get
		{
			ValidateUser();
			SPBackupRestoreConsoleObject result = null;
			if (s_CurrentlyRunning != null)
			{
				result = s_CurrentlyRunning;
			}
			return result;
		}
	}

	public static SPBackupRestorePhaseType CurrentPhase
	{
		get
		{
			ValidateUser();
			if (s_CurrentlyRunning != null)
			{
				return s_CurrentlyRunning.BackupRestore.CurrentProcess;
			}
			return SPBackupRestorePhaseType.NotStarted;
		}
	}

	internal static bool IsValidUser
	{
		get
		{
			bool result = false;
			using (SPGlobalAdmin sPGlobalAdmin = new SPGlobalAdmin())
			{
				try
				{
					result = sPGlobalAdmin.IsCurrentUserGlobalAdmin();
				}
				catch
				{
					result = sPGlobalAdmin.IsCurrentUserMachineAdmin();
				}
			}
			return result;
		}
	}

	private SPBackupRestoreConsole()
	{
	}

	public static int DiskSize(string dir, out ulong freeBytesAvailable, out ulong totalBytes)
	{
		ValidateUser();
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(dir);
				if (!directoryInfo.Exists)
				{
					throw new DirectoryNotFoundException();
				}
				ulong totalNumberOfFreeBytes;
				return NativeMethods.GetDiskFreeSpaceEx(dir, out freeBytesAvailable, out totalBytes, out totalNumberOfFreeBytes);
			}
		}
		catch
		{
			throw;
		}
	}

	public static SPBackupRestoreHistoryList GetHistory(string directory)
	{
		ValidateUser();
		SPBackupRestoreHistory sPBackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(directory);
		return sPBackupRestoreHistory.History;
	}

	public static SPBackupRestoreHistoryList GetHistory(string directory, bool isBackup)
	{
		ValidateUser();
		SPBackupRestoreHistory sPBackupRestoreHistory = SPBackupRestoreHistoryCollection.Get(directory);
		SPBackupRestoreHistoryList history = sPBackupRestoreHistory.History;
		if (history == null)
		{
			return null;
		}
		SPBackupRestoreHistoryList sPBackupRestoreHistoryList = new SPBackupRestoreHistoryList();
		for (int i = 0; i < history.Count; i++)
		{
			if (history[i].IsBackup == isBackup)
			{
				sPBackupRestoreHistoryList.Add(history[i]);
			}
		}
		return sPBackupRestoreHistoryList;
	}

	public static SPBackupRestoreObject GetRoot(Guid id)
	{
		ValidateUser();
		SPBackupRestoreObject result = null;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			result = sPBackupRestoreConsoleObject.BackupRestore.BackupRoot;
		}
		return result;
	}

	internal static void Clean()
	{
		if (s_BackupRestoreItems != null)
		{
			DateTime oldest = DateTime.UtcNow.AddHours(-4.0);
			s_BackupRestoreItems.Clean(oldest);
		}
	}

	public static ulong DiskSizeRequired(Guid id)
	{
		return DiskSizeRequired(id, configurationOnly: false);
	}

	public static ulong DiskSizeRequired(Guid id, bool configurationOnly)
	{
		ValidateUser();
		ulong result = ulong.MaxValue;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = Get(id);
		if (sPBackupRestoreConsoleObject.BackupRestore is SPBackup sPBackup)
		{
			result = sPBackup.DiskSizeRequired(configurationOnly);
		}
		return result;
	}

	public static ulong DiskSizeRequired(Guid id, SPBackupRestoreObject node)
	{
		return DiskSizeRequired(id, node, configurationOnly: false);
	}

	public static ulong DiskSizeRequired(Guid id, SPBackupRestoreObject node, bool configurationOnly)
	{
		ValidateUser();
		ulong result = ulong.MaxValue;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = Get(id);
		if (sPBackupRestoreConsoleObject.BackupRestore is SPBackup sPBackup)
		{
			result = sPBackup.DiskSizeRequired(node, configurationOnly);
		}
		return result;
	}

	public static SPBackupRestoreConsoleObject Get(Guid id)
	{
		ValidateUser();
		return s_BackupRestoreItems[id];
	}

	public static bool Remove(Guid id)
	{
		ValidateUser();
		bool result = true;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (s_CurrentlyRunning != null && s_CurrentlyRunning.Id.Equals(id) && s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.Abort && s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.NotStarted && s_CurrentlyRunning.CurrentPhase != SPBackupRestorePhaseType.Done)
		{
			result = false;
		}
		else if (sPBackupRestoreConsoleObject != null)
		{
			s_BackupRestoreItems.Remove(id);
		}
		return result;
	}

	public static bool SetActive(Guid id)
	{
		ValidateUser();
		bool result = false;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			_ = sPBackupRestoreConsoleObject.BackupRestore;
			lock (s_Console)
			{
				if (s_CurrentlyRunning == null || s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.NotStarted || s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.Abort || s_CurrentlyRunning.BackupRestore.CurrentProcess == SPBackupRestorePhaseType.Done)
				{
					s_CurrentlyRunning = sPBackupRestoreConsoleObject;
					result = true;
				}
			}
		}
		return result;
	}

	public static bool SetOnlyBackupRestoreItem(Guid id, SPBackupRestoreObject item)
	{
		ValidateUser();
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			backupRestore.SetOnlyItem(item);
			return true;
		}
		return false;
	}

	public static SPBackupRestoreObjectCollection GetUserNamePasswordList(Guid id, SPBackupRestoreObject node)
	{
		ValidateUser();
		SPBackupRestoreObjectCollection result = null;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			if (backupRestore is SPRestore sPRestore)
			{
				result = sPRestore.GetUserNameList(node);
			}
		}
		return result;
	}

	public static SPBackupRestoreAppNameGroup ReOrderRenameListByAppPool(SPBackupRestoreObjectCollection userNameList)
	{
		SPBackupRestoreAppNameGroup sPBackupRestoreAppNameGroup = new SPBackupRestoreAppNameGroup();
		if (userNameList == null)
		{
			return sPBackupRestoreAppNameGroup;
		}
		foreach (SPBackupRestoreObject userName in userNameList)
		{
			string parameter = userName.Information.GetParameter("ApplicationPoolId");
			sPBackupRestoreAppNameGroup.Add(parameter, userName);
		}
		return sPBackupRestoreAppNameGroup;
	}

	public static SPBackupRestoreObjectCollection GetRestoreRenameList(Guid id, SPBackupRestoreObject node)
	{
		ValidateUser();
		SPBackupRestoreObjectCollection result = null;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			if (backupRestore is SPRestore sPRestore && backupRestore.RestoreMethod == SPRestoreMethodType.New)
			{
				result = sPRestore.GetRenameList(node);
			}
		}
		return result;
	}

	public static bool RequiresRename(Guid id)
	{
		ValidateUser();
		bool result = false;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			if (backupRestore.RestoreMethod == SPRestoreMethodType.New)
			{
				result = true;
			}
		}
		return result;
	}

	public static bool UsingNetworkServices(Guid id)
	{
		ValidateUser();
		bool result = false;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null && sPBackupRestoreConsoleObject.BackupRestore is SPRestore)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			result = backupRestore.UsingNetworkServices;
		}
		else
		{
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			if (local != null)
			{
				result = local.ApplicationPool.CurrentIdentityType != IdentityType.SpecificUser;
			}
		}
		return result;
	}

	public static bool Run(Guid id, SPBackupRestoreObject restoreItem)
	{
		ValidateUser();
		bool flag = false;
		if (s_CurrentlyRunning != null)
		{
			if (!s_CurrentlyRunning.BackupRestore.Id.Equals(id))
			{
				flag = false;
			}
			else
			{
				ValidateSettings(s_CurrentlyRunning.BackupRestore.Settings);
				if (s_CurrentlyRunning.BackupRestore is SPRestore sPRestore && sPRestore.RestoreSettings.RestoreEntireFarm)
				{
					sPRestore.RestoreSettings.RestoreConfigurationDatabaseOnly = true;
					flag = s_CurrentlyRunning.BackupRestore.Run(restoreItem);
					sPRestore.RestoreSettings.RestoreConfigurationDatabaseOnly = false;
					if (!flag)
					{
						goto IL_016c;
					}
					sPRestore.RestoreId = Guid.NewGuid();
				}
				flag = s_CurrentlyRunning.BackupRestore.Run(restoreItem);
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("BackupType", Convert.ToString(s_CurrentlyRunning.BackupRestore.Settings.BackupMethod));
				dictionary.Add("BackupOnlyConfiguration", Convert.ToString(s_CurrentlyRunning.BackupRestore.Settings.ConfigurationOnly));
				dictionary.Add("BackupLocation", s_CurrentlyRunning.BackupRestore.Settings.BackupDevice);
				Dictionary<string, string> details = dictionary;
				string target = ((restoreItem != null) ? restoreItem.Name : "Farm");
				if (s_CurrentlyRunning.BackupRestore.Settings.IsBackup)
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Backup", target, details);
				}
				else
				{
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.BackupRestore.Restore", target, details);
				}
			}
		}
		goto IL_016c;
		IL_016c:
		return flag;
	}

	public static bool Abort(Guid id)
	{
		ValidateUser();
		bool result = false;
		if (s_CurrentlyRunning != null && s_CurrentlyRunning.Id.Equals(id))
		{
			result = Abort();
		}
		return result;
	}

	internal static bool Abort()
	{
		bool result = true;
		if (s_CurrentlyRunning != null)
		{
			result = s_CurrentlyRunning.BackupRestore.Abort();
			Guid id = s_CurrentlyRunning.BackupRestore.Id;
			s_CurrentlyRunning = null;
			if (s_BackupRestoreItems.Contains(id))
			{
				s_BackupRestoreItems.Remove(id);
			}
		}
		return result;
	}

	public static SPBackupRestoreObjectCollection FindItems(Guid id, string item)
	{
		ValidateUser();
		SPBackupRestoreObjectCollection result = null;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			result = backupRestore.FindItems(item);
		}
		return result;
	}

	public static StringBuilder FormatTree(Guid id, IBackupRestoreTreeFormatter format)
	{
		ValidateUser();
		StringBuilder result = null;
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = s_BackupRestoreItems[id];
		if (sPBackupRestoreConsoleObject != null)
		{
			SPBackupRestore backupRestore = sPBackupRestoreConsoleObject.BackupRestore;
			result = backupRestore.FormatTree(format);
		}
		return result;
	}

	public static Guid CreateBackupRestore(SPBackupRestoreSettings settings)
	{
		return CreateBackupRestore(settings, showTree: false);
	}

	public static Guid CreateBackupRestore(SPBackupRestoreSettings settings, bool showTree)
	{
		ValidateUser();
		SPBackupRestore sPBackupRestore = null;
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		SPBackupRestoreHistory history = null;
		if (settings.IsBackup)
		{
			if (!showTree)
			{
				history = SPBackupRestoreHistoryCollection.Get(settings.BackupDevice);
				sPBackupRestore = CreateBackup(settings, history);
			}
			else
			{
				sPBackupRestore = new SPBackup(settings, null, null);
			}
		}
		else
		{
			history = SPBackupRestoreHistoryCollection.Get(settings.BackupDevice);
			sPBackupRestore = CreateRestore(settings as SPRestoreSettings, history);
		}
		SPBackupRestoreConsoleObject sPBackupRestoreConsoleObject = new SPBackupRestoreConsoleObject(sPBackupRestore, history);
		Guid empty = Guid.Empty;
		if (s_BackupRestoreItems.Contains(sPBackupRestoreConsoleObject.Id) && !Remove(sPBackupRestoreConsoleObject.Id))
		{
			throw new SPException(SPResource.GetString("BackupRestoreAlreadyInList"));
		}
		return s_BackupRestoreItems.Add(sPBackupRestoreConsoleObject);
	}

	private static SPBackup CreateBackup(SPBackupRestoreSettings settings, SPBackupRestoreHistory history)
	{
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
			return new SPBackup(settings, history, null);
		}
		if (settings.BackupMethod == SPBackupMethodType.Differential)
		{
			SPBackupRestoreHistoryList history3 = history.History;
			SPBackupRestoreHistoryObject sPBackupRestoreHistoryObject = null;
			bool flag = false;
			for (int j = 0; j < history3.Count; j++)
			{
				if (flag)
				{
					break;
				}
				sPBackupRestoreHistoryObject = history3[j];
				if (sPBackupRestoreHistoryObject.IsBackup)
				{
					settings.CurrentDirectoryNumber = history3[j].DirectoryNumber;
				}
				if (sPBackupRestoreHistoryObject.IsBackup && sPBackupRestoreHistoryObject.BackupMethod == SPBackupMethodType.Full)
				{
					flag = true;
				}
			}
			if (!flag || sPBackupRestoreHistoryObject == null)
			{
				throw new SPException(SPResource.GetString("FullBackupNotFound"));
			}
			return new SPBackup(settings, history, sPBackupRestoreHistoryObject);
		}
		return new SPBackup(settings, history, null);
	}

	private static SPRestore CreateRestore(SPRestoreSettings settings, SPBackupRestoreHistory history)
	{
		SPRestore sPRestore = null;
		SPBackupRestoreHistoryList history2 = history.History;
		SPBackupRestoreHistoryObject sPBackupRestoreHistoryObject = null;
		SPRestore parent = null;
		bool flag = false;
		for (int i = 0; i < history2.Count; i++)
		{
			if (flag)
			{
				break;
			}
			sPBackupRestoreHistoryObject = history2[i];
			if (!sPBackupRestoreHistoryObject.IsBackup || (!(settings.BackupId == Guid.Empty) && !(settings.BackupId == sPBackupRestoreHistoryObject.SelfId)))
			{
				continue;
			}
			if (sPBackupRestoreHistoryObject.BackupMethod == SPBackupMethodType.Full)
			{
				flag = true;
				break;
			}
			if (sPBackupRestoreHistoryObject.BackupMethod != SPBackupMethodType.Differential)
			{
				continue;
			}
			for (; i < history2.Count; i++)
			{
				if (flag)
				{
					break;
				}
				SPBackupRestoreHistoryObject sPBackupRestoreHistoryObject2 = history2[i];
				if (sPBackupRestoreHistoryObject2.IsBackup && sPBackupRestoreHistoryObject.ParentId.Equals(sPBackupRestoreHistoryObject2.SelfId))
				{
					parent = new SPRestore(settings, history, sPBackupRestoreHistoryObject2, null);
					flag = true;
				}
			}
		}
		if (!flag || sPBackupRestoreHistoryObject == null)
		{
			throw new SPException(SPResource.GetString("FullBackupNotFoundForRestore"));
		}
		sPRestore = new SPRestore(settings, history, sPBackupRestoreHistoryObject, parent);
		sPRestore.Initialize();
		return sPRestore;
	}

	private static void ValidateSettings(SPBackupRestoreSettings settings)
	{
		string backupDevice = settings.BackupDevice;
		if (string.IsNullOrEmpty(backupDevice))
		{
			throw new SPException(SPResource.GetString("InvalidDirectoryName"));
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(backupDevice);
				if (!directoryInfo.Exists)
				{
					throw new SPException(SPResource.GetString("DirectoryNotFoundExceptionMessage", backupDevice));
				}
				FileInfo[] files = directoryInfo.GetFiles("spbrtoc.xml");
				bool flag = false;
				for (int i = 0; i < files.Length; i++)
				{
					if (files[i].Name.Length != "spbrtoc.xml".Length || !(files[i].Name == "spbrtoc.xml"))
					{
						continue;
					}
					flag = true;
					try
					{
						using (files[i].OpenWrite())
						{
						}
					}
					catch (UnauthorizedAccessException inner)
					{
						throw new UnauthorizedAccessException(SPResource.GetString("BackupAccessDeniedFile", files[i].FullName, Environment.UserDomainName, Environment.UserName), inner);
					}
				}
				if (!flag)
				{
					FileInfo fileInfo = new FileInfo(Path.Combine(directoryInfo.FullName, "spbrtoc.xml"));
					using (fileInfo.OpenWrite())
					{
						return;
					}
				}
			}
		}
		catch
		{
			throw;
		}
	}

	internal static void ValidateUser()
	{
		if (!IsValidUser)
		{
			throw new SPException(SPResource.GetString("AccessDenied"));
		}
	}

	public static bool DatabaseExists(string server, string name, string username, string password)
	{
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, name, username, password);
		try
		{
			sPSqlBackupRestoreConnection.Connect();
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM {0}..sysobjects", new object[1] { SqlSession.QuoteIdentifier(name) });
			sqlCommand.Connection = sPSqlBackupRestoreConnection.Connection;
			using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				return true;
			}
		}
		catch (SqlException)
		{
		}
		finally
		{
			sPSqlBackupRestoreConnection.Close();
		}
		return false;
	}
}
