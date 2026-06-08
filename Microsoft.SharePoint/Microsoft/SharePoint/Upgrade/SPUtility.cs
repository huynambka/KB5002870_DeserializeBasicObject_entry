using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.AccessControl;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AC RID: 12460
	internal static class SPUtility
	{
		// Token: 0x17009B39 RID: 39737
		// (get) Token: 0x0601E338 RID: 123704 RVA: 0x00A73BA7 File Offset: 0x00A71DA7
		private static SPLog Log
		{
			get
			{
				return SPLog.GetInstance(typeof(SPUtility));
			}
		}

		// Token: 0x17009B3A RID: 39738
		// (get) Token: 0x0601E339 RID: 123705 RVA: 0x00A73BB8 File Offset: 0x00A71DB8
		public static ArrayList LogFileNames
		{
			get
			{
				return SPUtility.s_rglstLogFileNames;
			}
		}

		// Token: 0x17009B3B RID: 39739
		// (get) Token: 0x0601E33A RID: 123706 RVA: 0x00A73BBF File Offset: 0x00A71DBF
		internal static string WMSDEDataPath
		{
			get
			{
				return SPUtilityInternal.GetLocalMachineRegistryValue("Software\\Microsoft\\Shared Tools\\Web Server Extensions", "SQLDataRoot");
			}
		}

		// Token: 0x0601E33B RID: 123707 RVA: 0x00A73BD0 File Offset: 0x00A71DD0
		public static string GetUniqueLogFilePath(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			DateTime now = DateTime.Now;
			StringBuilder stringBuilder = new StringBuilder(prefix);
			stringBuilder.Append("_");
			stringBuilder.Append(now.Month);
			stringBuilder.Append("_");
			stringBuilder.Append(now.Day);
			stringBuilder.Append("_");
			stringBuilder.Append(now.Hour);
			stringBuilder.Append("_");
			stringBuilder.Append(now.Minute);
			stringBuilder.Append(".log");
			string text = Environment.GetEnvironmentVariable("windir") + "\\system32\\logfiles\\STS";
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			string text2 = SPUtility.AppendPathSeparator(text) + stringBuilder;
			SPUtility.LogFileNames.Add(text2);
			int num = 1;
			string text3 = text2;
			while (File.Exists(text3))
			{
				text3 = string.Concat(new object[] { text2, " [", num, "]" });
				num++;
			}
			return text3;
		}

		// Token: 0x0601E33C RID: 123708 RVA: 0x00A73D00 File Offset: 0x00A71F00
		public static string GetLogFilePath(string logName)
		{
			if (logName == null)
			{
				throw new ArgumentNullException("logName");
			}
			string environmentVariable = Environment.GetEnvironmentVariable("TEMP");
			DirectoryInfo directoryInfo = new DirectoryInfo(environmentVariable);
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			return SPUtility.AppendPathSeparator(environmentVariable) + logName + ".log";
		}

		// Token: 0x0601E33D RID: 123709 RVA: 0x00A73D50 File Offset: 0x00A71F50
		public static Assembly GetAssemblyByName(string strAssemblyName)
		{
			if (strAssemblyName == null)
			{
				throw new ArgumentNullException("strAssemblyName");
			}
			Assembly assembly = null;
			try
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				AssemblyName name = executingAssembly.GetName();
				AssemblyName assemblyName = new AssemblyName();
				assemblyName.Name = strAssemblyName;
				assemblyName.Version = name.Version;
				assemblyName.SetPublicKey(name.GetPublicKey());
				assemblyName.CultureInfo = name.CultureInfo;
				assembly = Assembly.Load(assemblyName);
			}
			catch (Exception ex)
			{
				SPUtility.Log.DebugTag(2459218U, "Failed to retrieve assembly [" + strAssemblyName + "].", ex);
				return null;
			}
			return assembly;
		}

		// Token: 0x0601E33E RID: 123710 RVA: 0x00A73DF0 File Offset: 0x00A71FF0
		internal static Attribute GetAttribute(Type classType, Type attributeType, bool bRequired)
		{
			object[] customAttributes = classType.GetCustomAttributes(attributeType, false);
			if (customAttributes == null || customAttributes.Length == 0)
			{
				if (bRequired)
				{
					string text = string.Concat(new string[] { "No [", attributeType.Name, "] defined, offending class [", classType.FullName, "]." });
					SPUtility.Log.ErrorTag(2459219U, text);
					throw new SPMissingAttributeException(text);
				}
				return null;
			}
			else
			{
				if (customAttributes.Length > 1)
				{
					string text2 = string.Concat(new string[] { "More than one [", attributeType.Name, "] defined, offending class [", classType.FullName, "]." });
					SPUtility.Log.ErrorTag(2459220U, text2);
					throw new SPDuplicateAttributeException(text2);
				}
				return (Attribute)customAttributes[0];
			}
		}

		// Token: 0x0601E33F RID: 123711 RVA: 0x00A73EC8 File Offset: 0x00A720C8
		internal static AttrType GetAttribute<ObjType, AttrType>()
		{
			object[] customAttributes = typeof(ObjType).GetCustomAttributes(typeof(AttrType), false);
			if (customAttributes == null)
			{
				throw new SPMissingAttributeException(string.Format(CultureInfo.InvariantCulture, "Cannot fetch attribute [{0]] from class [{1}]", new object[]
				{
					typeof(AttrType).Name,
					typeof(ObjType).FullName
				}));
			}
			if (customAttributes.Length != 1)
			{
				throw new SPDuplicateAttributeException(string.Format(CultureInfo.InvariantCulture, "Attribute [{0]] from class [{1}] has duplicates", new object[]
				{
					typeof(AttrType).Name,
					typeof(ObjType).FullName
				}));
			}
			return (AttrType)((object)customAttributes[0]);
		}

		// Token: 0x0601E340 RID: 123712 RVA: 0x00A73F83 File Offset: 0x00A72183
		internal static bool IsMarkedUpgradable(object o)
		{
			return o.GetType().GetCustomAttributes(typeof(UpgradableAttribute), true).Length > 0;
		}

		// Token: 0x0601E341 RID: 123713 RVA: 0x00A73FA0 File Offset: 0x00A721A0
		internal static string AppendPathSeparator(string path)
		{
			if (path == null)
			{
				throw new ArgumentNullException("path");
			}
			if (path.EndsWith("\\"))
			{
				return path;
			}
			return path + "\\";
		}

		// Token: 0x0601E342 RID: 123714 RVA: 0x00A73FCC File Offset: 0x00A721CC
		internal static void UpdatePermissionForWebConfig(string webconfigFilePath, SPApplicationPool applicationPool)
		{
			if (null == applicationPool || string.IsNullOrWhiteSpace(webconfigFilePath))
			{
				return;
			}
			FileSecurity fileSecurity = File.GetAccessControl(webconfigFilePath);
			if (fileSecurity != null)
			{
				fileSecurity.SetAccessRuleProtection(true, true);
				File.SetAccessControl(webconfigFilePath, fileSecurity);
			}
			fileSecurity = File.GetAccessControl(webconfigFilePath);
			if (fileSecurity != null)
			{
				fileSecurity.RemoveAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, AccessControlType.Allow));
				bool flag = false;
				FileSystemAccessRule fileSystemAccessRule = new FileSystemAccessRule(new NTAccount("WSS_WPG"), FileSystemRights.ReadAndExecute, AccessControlType.Allow);
				fileSecurity.ModifyAccessRule(AccessControlModification.RemoveAll, fileSystemAccessRule, out flag);
				fileSecurity.AddAccessRule(new FileSystemAccessRule(new NTAccount("IIS AppPool", applicationPool.Name), FileSystemRights.ReadAndExecute, AccessControlType.Allow));
				File.SetAccessControl(webconfigFilePath, fileSecurity);
			}
		}

		// Token: 0x0601E343 RID: 123715 RVA: 0x00A74072 File Offset: 0x00A72272
		internal static Version FormatVVersionAsOVersion(Version version)
		{
			return new Version(version.Major, version.Minor, version.Revision, 0);
		}

		// Token: 0x0601E344 RID: 123716 RVA: 0x00A7408C File Offset: 0x00A7228C
		private static Version GetFileVersion(string filePath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			FileInfo fileInfo = null;
			try
			{
				fileInfo = new FileInfo(filePath);
			}
			catch (Exception ex)
			{
				string text = "Failed to retrieve file information for [" + filePath + "].";
				SPUtility.Log.ErrorTag(2459221U, text, ex);
				throw new SPUpgradeException(text, ex);
			}
			FileVersionInfo fileVersionInfo = null;
			try
			{
				fileVersionInfo = FileVersionInfo.GetVersionInfo(fileInfo.FullName);
			}
			catch (Exception ex2)
			{
				string text2 = "Failed to retrieve version info for file " + fileInfo.FullName;
				SPUtility.Log.ErrorTag(2459222U, text2, ex2);
				throw new SPUpgradeException(text2, ex2);
			}
			string fileVersion = fileVersionInfo.FileVersion;
			SPUtility.Log.DebugTag(2459223U, "File version is [" + fileVersion + "].");
			Version version;
			try
			{
				version = new Version(fileVersion);
			}
			catch (Exception ex3)
			{
				throw new SPUpgradeException("Failed to retrieve file version.", ex3);
			}
			return version;
		}

		// Token: 0x0601E345 RID: 123717 RVA: 0x00A7418C File Offset: 0x00A7238C
		private static void StartServiceIgnoreError(string serviceName)
		{
			if (serviceName == null)
			{
				throw new ArgumentNullException("serviceName");
			}
			ServiceController serviceController = null;
			try
			{
				serviceController = new ServiceController(serviceName);
				SPUtility.Log.DebugTag(2459224U, "Starting service [" + serviceName + "].");
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					serviceController.Start();
					SPUtility.Log.DebugTag(2459225U, "Started service [" + serviceName + "].");
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.DebugTag(2459226U, "Failed to start service [" + serviceName + "].", ex);
			}
			finally
			{
				serviceController.Dispose();
			}
		}

		// Token: 0x0601E346 RID: 123718 RVA: 0x00A74248 File Offset: 0x00A72448
		internal static void RestartService(string serviceName)
		{
			if (serviceName == null)
			{
				throw new ArgumentNullException("serviceName");
			}
			ServiceController serviceController = null;
			try
			{
				serviceController = new ServiceController(serviceName);
				SPUtility.Log.DebugTag(2459227U, string.Concat(new object[] { "The current service[", serviceName, "] status is ", serviceController.Status }));
				SPUtility.Log.DebugTag(2459228U, "Stopping service [" + serviceName + "].");
				int num = 0;
				while (serviceController.Status != ServiceControllerStatus.Stopped)
				{
					SPUtility.Log.DebugTag(2459229U, string.Concat(new object[] { "The current service[", serviceName, "] status is ", serviceController.Status }));
					try
					{
						serviceController.Stop();
					}
					catch
					{
					}
					Thread.Sleep(5000);
					serviceController.Refresh();
					if (++num > 120)
					{
						break;
					}
				}
				SPUtility.Log.DebugTag(2459230U, string.Concat(new object[] { " service [", serviceName, "] is ", serviceController.Status }));
				serviceController.Refresh();
				if (serviceController.Status != ServiceControllerStatus.Stopped)
				{
					throw new SPUpgradeException("Stop Service [" + serviceName + "] failed.");
				}
				SPUtility.Log.DebugTag(2459231U, " Stopped service [" + serviceName + "]");
				SPUtility.Log.DebugTag(2459232U, string.Concat(new object[] { "The current service[", serviceName, "] status is ", serviceController.Status }));
				SPUtility.Log.DebugTag(2459233U, "Starting service [" + serviceName + "].");
				num = 0;
				while (serviceController.Status != ServiceControllerStatus.Running)
				{
					SPUtility.Log.DebugTag(2459234U, string.Concat(new object[] { "The current service[", serviceName, "] status is ", serviceController.Status }));
					try
					{
						serviceController.Start();
					}
					catch
					{
					}
					Thread.Sleep(5000);
					serviceController.Refresh();
					if (++num > 120)
					{
						break;
					}
				}
				SPUtility.Log.DebugTag(2459235U, string.Concat(new object[] { " service [", serviceName, "] is ", serviceController.Status }));
				serviceController.Refresh();
				if (serviceController.Status != ServiceControllerStatus.Running)
				{
					throw new SPUpgradeException("Start Service [" + serviceName + "] failed.");
				}
			}
			finally
			{
				if (serviceController != null)
				{
					serviceController.Dispose();
				}
			}
		}

		// Token: 0x0601E347 RID: 123719 RVA: 0x00A7455C File Offset: 0x00A7275C
		private static void StopServiceIgnoreError(string serviceName)
		{
			if (serviceName == null)
			{
				throw new ArgumentNullException("serviceName");
			}
			ServiceController serviceController = null;
			try
			{
				serviceController = new ServiceController(serviceName);
				SPUtility.Log.DebugTag(2459264U, "Stopping service [" + serviceName + "].");
				if (serviceController.Status != ServiceControllerStatus.Stopped)
				{
					serviceController.Stop();
					SPUtility.Log.DebugTag(2459265U, "Stopped service [" + serviceName + "].");
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.DebugTag(2459266U, "Failed to stop service [" + serviceName + "].", ex);
			}
			finally
			{
				if (serviceController != null)
				{
					serviceController.Dispose();
				}
			}
		}

		// Token: 0x0601E348 RID: 123720 RVA: 0x00A7461C File Offset: 0x00A7281C
		internal static void AddRunOnceKey(string name, string command)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			SPUtilityInternal.SetLocalMachineRegistryValue("Software\\Microsoft\\Windows\\CurrentVersion\\RunOnce", name, command);
		}

		// Token: 0x0601E349 RID: 123721 RVA: 0x00A74646 File Offset: 0x00A72846
		internal static void ExecuteSqlFile(SqlSession sqlSession, SqlFile sqlFileId)
		{
			SPUtility.ExecuteSqlFile(sqlSession, null, sqlFileId, 0);
		}

		// Token: 0x0601E34A RID: 123722 RVA: 0x00A74651 File Offset: 0x00A72851
		internal static void ExecuteSqlFile(SqlSession sqlSession, SqlFile sqlFileId, int timeOut)
		{
			SPUtility.ExecuteSqlFile(sqlSession, null, sqlFileId, timeOut);
		}

		// Token: 0x0601E34B RID: 123723 RVA: 0x00A7465C File Offset: 0x00A7285C
		internal static void ExecuteSqlFile(SqlSession sqlSession, ISqlSession isqlSession, SqlFile sqlFileId, int timeOut)
		{
			if (sqlFileId == SqlFile.ContentDatabase)
			{
				bool flag = false;
				string text = "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8'";
				if (isqlSession != null)
				{
					using (SqlDataReader sqlDataReader = isqlSession.ExecuteReader(new SqlCommand(text)))
					{
						flag = sqlDataReader.HasRows;
						goto IL_0053;
					}
				}
				using (SqlDataReader sqlDataReader2 = sqlSession.ExecuteReader(new SqlCommand(text)))
				{
					flag = sqlDataReader2.HasRows;
				}
				IL_0053:
				if (flag)
				{
					sqlFileId = SqlFile.ContentDatabaseWithGB180302022;
				}
			}
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[(int)sqlFileId]);
			if (!File.Exists(currentGenericSetupPath))
			{
				throw new SPException(SPResource.GetString("FileNotFound", new object[0]));
			}
			ULS.SendTraceTag(929457016U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Executing sql file {0} with timeout {1}", new object[]
			{
				sqlFileId.ToString(),
				timeOut.ToString(NumberFormatInfo.InvariantInfo)
			});
			SPUtility.Log.DebugTag(2459267U, string.Format(CultureInfo.InvariantCulture, "File {0}, Time out = {1} sec", new object[] { currentGenericSetupPath, timeOut }));
			if (isqlSession != null)
			{
				isqlSession.ExecuteScript(currentGenericSetupPath, timeOut);
				return;
			}
			sqlSession.ExecuteScript(currentGenericSetupPath, timeOut);
		}

		// Token: 0x0601E34C RID: 123724 RVA: 0x00A74794 File Offset: 0x00A72994
		internal static string AlterColumns(Dictionary<string, string[,]> alteredColumns)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in alteredColumns.Keys)
			{
				string text2 = text;
				string[,] array = alteredColumns[text];
				for (int i = 0; i < array.GetLength(0); i++)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ALTER TABLE {0} ALTER COLUMN {1} {2} NULL;", new object[]
					{
						text2,
						(array[i, 0] == "File") ? "[File]" : array[i, 0],
						array[i, 1]
					});
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601E34D RID: 123725 RVA: 0x00A74868 File Offset: 0x00A72A68
		internal static string FixNULLBecomeEmptyString(Dictionary<string, string[,]> alteredColumns)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in alteredColumns.Keys)
			{
				string text2 = text;
				string[,] array = alteredColumns[text];
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "UPDATE {0} SET ", new object[] { text2 });
				for (int i = 0; i < array.GetLength(0); i++)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} = CASE WHEN {0} IS NOT NULL AND CONVERT({1},{0}) IS NULL THEN NULL ELSE {0} END,", new object[]
					{
						(array[i, 0] == "File") ? "[File]" : array[i, 0],
						(array[i, 1] == "varbinary(max)") ? "image" : "ntext"
					});
				}
				stringBuilder[stringBuilder.Length - 1] = ' ';
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " WHERE", new object[0]);
				for (int j = 0; j < array.GetLength(0); j++)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " datalength({0})=0 OR", new object[] { (array[j, 0] == "File") ? "[File]" : array[j, 0] });
				}
				stringBuilder.Remove(stringBuilder.Length - 2, 2);
				stringBuilder.Append(";");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601E34E RID: 123726 RVA: 0x00A74A1C File Offset: 0x00A72C1C
		internal static Version GetLatestTargetSchemaVersionBeforeMajorVersion(Type typeActionSequence, int majorVer)
		{
			Version version = null;
			if (typeActionSequence != null && typeActionSequence.IsSubclassOf(typeof(SPActionSequence)))
			{
				ConstructorInfo constructor = typeActionSequence.GetConstructor(Type.EmptyTypes);
				if (constructor != null)
				{
					SPActionSequence spactionSequence = (SPActionSequence)constructor.Invoke(SPConstant.EmptyObjectArray);
					foreach (SPAction spaction in spactionSequence.ActionsInternal)
					{
						Version targetSchemaVersion = spaction.TargetSchemaVersion;
						if (targetSchemaVersion.Major < majorVer && (version == null || targetSchemaVersion > version))
						{
							version = targetSchemaVersion;
						}
					}
				}
			}
			return version;
		}

		// Token: 0x17009B3C RID: 39740
		// (get) Token: 0x0601E34F RID: 123727 RVA: 0x00A74AD8 File Offset: 0x00A72CD8
		internal static Version CurrentBuildVersion
		{
			get
			{
				if (null == SPUtility.s_verCurrentBuild)
				{
					SPUtility.s_verCurrentBuild = SPProvisioningAssistant.GetBuildVersion();
				}
				return SPUtility.s_verCurrentBuild;
			}
		}

		// Token: 0x17009B3D RID: 39741
		// (get) Token: 0x0601E350 RID: 123728 RVA: 0x00A74AF6 File Offset: 0x00A72CF6
		internal static Version CurrentSPSiteWssTargetSchemaVersion
		{
			get
			{
				if (null == SPUtility.s_verCurrentSPSiteWssSequence)
				{
					SPUtility.s_verCurrentSPSiteWssSequence = SPUtility.GetLatestTargetSchemaVersionByMajorVersion(typeof(SPSiteWssSequence), SPUtility.GetMajorSchemaVersionByMajorBuild(16));
				}
				return SPUtility.s_verCurrentSPSiteWssSequence;
			}
		}

		// Token: 0x17009B3E RID: 39742
		// (get) Token: 0x0601E351 RID: 123729 RVA: 0x00A74B25 File Offset: 0x00A72D25
		internal static Version PreviousSPSiteWssTargetSchemaVersion
		{
			get
			{
				if (null == SPUtility.s_verPreviousSPSiteWssSequence)
				{
					SPUtility.s_verPreviousSPSiteWssSequence = SPUtility.GetLatestTargetSchemaVersionByMajorVersion(typeof(SPSiteWssSequence), SPUtility.GetMajorSchemaVersionByMajorBuild(14));
				}
				return SPUtility.s_verPreviousSPSiteWssSequence;
			}
		}

		// Token: 0x0601E352 RID: 123730 RVA: 0x00A74B54 File Offset: 0x00A72D54
		private static Version GetLatestTargetSchemaVersionByMajorVersion(Type typeActionSequence, int majorVer)
		{
			Version version = new Version(majorVer, 0, 0, 0);
			if (typeActionSequence != null && typeActionSequence.IsSubclassOf(typeof(SPActionSequence)))
			{
				ConstructorInfo constructor = typeActionSequence.GetConstructor(Type.EmptyTypes);
				if (constructor != null)
				{
					SPActionSequence spactionSequence = (SPActionSequence)constructor.Invoke(SPConstant.EmptyObjectArray);
					foreach (SPAction spaction in spactionSequence.ActionsInternal)
					{
						Version targetSchemaVersion = spaction.TargetSchemaVersion;
						if (targetSchemaVersion.Major == majorVer && targetSchemaVersion > version)
						{
							version = targetSchemaVersion;
						}
					}
				}
			}
			return version;
		}

		// Token: 0x0601E353 RID: 123731 RVA: 0x00A74C10 File Offset: 0x00A72E10
		internal static List<typeAction> GetActionsBySequence<typeSequence, typeAction>() where typeSequence : SPActionSequence, new() where typeAction : SPAction
		{
			SPActionSequence spactionSequence = new typeSequence();
			return spactionSequence.GetActionsAs<typeAction>();
		}

		// Token: 0x0601E354 RID: 123732 RVA: 0x00A74C30 File Offset: 0x00A72E30
		internal static int GetMajorSchemaVersionByMajorBuild(int majorVer)
		{
			switch (majorVer)
			{
			case 2:
			case 3:
			case 4:
				break;
			default:
				switch (majorVer)
				{
				case 12:
				case 13:
				case 14:
					break;
				default:
					return 15;
				}
				break;
			}
			return 4;
		}

		// Token: 0x0601E355 RID: 123733 RVA: 0x00A74C70 File Offset: 0x00A72E70
		internal static SPContentType AddContentTypeToList(SPList list, SPContentType contentType)
		{
			if (list == null || contentType == null)
			{
				return null;
			}
			SPContentType spcontentType = null;
			try
			{
				spcontentType = list.ContentTypes.AddContentType(contentType, true, false, false);
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == 183)
				{
					SPUtility.Log.InfoTag(2459268U, "Content type (id=" + contentType.Id.ToString() + ") already exists on list : " + list.Title);
				}
			}
			return spcontentType;
		}

		// Token: 0x0601E356 RID: 123734 RVA: 0x00A74CF4 File Offset: 0x00A72EF4
		internal static void UpdateContentTypeOfListItems(SPList list, SPContentType ctypeOld, SPContentType ctypeNew)
		{
			string text = "\r\n                UPDATE\r\n                    AUD\r\n                SET\r\n                    AUD.tp_ContentTypeId = @ContentTypeId\r\n                FROM\r\n                    TVF_AllUserData_List(@SiteId, @ListId) AS AUD\r\n                WHERE\r\n                    master.dbo.fn_varbintohexstr(AUD.tp_ContentTypeId) LIKE @TargetContentTypeId\r\n            ";
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Parameters.AddWithValue("@SiteId", list.ParentWeb.Site.ID);
				sqlCommand.Parameters.AddWithValue("@ListId", list.ID);
				sqlCommand.Parameters.AddWithValue("@ContentTypeId", ctypeNew.Id.ToByteArray());
				sqlCommand.Parameters.AddWithValue("@TargetContentTypeId", ctypeOld.Id.ToString() + "%");
				list.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0601E357 RID: 123735 RVA: 0x00A74DD8 File Offset: 0x00A72FD8
		internal static List<Guid> GetWebsByWebTemplate(SPSite site, int webTemplateId)
		{
			return SPUtility.GetFilteredWebsOfSiteInternal(site, webTemplateId, -1);
		}

		// Token: 0x0601E358 RID: 123736 RVA: 0x00A74DE2 File Offset: 0x00A72FE2
		internal static List<Guid> GetWebsByWebLcid(SPSite site, int Lcid)
		{
			return SPUtility.GetFilteredWebsOfSiteInternal(site, -1, Lcid);
		}

		// Token: 0x0601E359 RID: 123737 RVA: 0x00A74DEC File Offset: 0x00A72FEC
		internal static List<Guid> GetWebsByWebTemplateAndLcid(SPSite site, int webTemplateId, int Lcid)
		{
			return SPUtility.GetFilteredWebsOfSiteInternal(site, webTemplateId, Lcid);
		}

		// Token: 0x0601E35A RID: 123738 RVA: 0x00A74DF8 File Offset: 0x00A72FF8
		private static List<Guid> GetFilteredWebsOfSiteInternal(SPSite site, int webTemplateId, int Lcid)
		{
			List<Guid> list = new List<Guid>();
			if (site == null || (webTemplateId == -1 && Lcid < 0))
			{
				return list;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (webTemplateId != -1)
			{
				if (Lcid < 0)
				{
					stringBuilder.AppendFormat("EXEC sp_executesql N'{0} AND WebTemplate = @WebTemplateId', N'@SiteId uniqueidentifier, @WebTemplateId int', '{1}',{2}", "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ", site.ID, webTemplateId);
				}
				else
				{
					stringBuilder.AppendFormat("EXEC sp_executesql N'{0} AND WebTemplate = @WebTemplateId AND Locale = @Lcid', N'@SiteId uniqueidentifier, @WebTemplateId int, @Lcid int', '{1}',{2},{3}", new object[] { "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ", site.ID, webTemplateId, Lcid });
				}
			}
			else
			{
				stringBuilder.AppendFormat("EXEC sp_executesql N'{0} AND Locale = @Lcid', N'@SiteId uniqueidentifier, @Lcid int', '{1}',{2}", "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ", site.ID, Lcid);
			}
			try
			{
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(stringBuilder.ToString()))
				{
					using (SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
					}
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.DebugTag(2459269U, string.Format(CultureInfo.InvariantCulture, "Exception thrown while getting webs for a site \"{0}\".\r\n web template: \"{1}\", LCID: \"{2}\".\r\nContinue Upgrading.\r\nException: {3}, \nException Callstack: {4}", new object[] { site.Url, webTemplateId, Lcid, ex.Message, ex.StackTrace }));
			}
			return list;
		}

		// Token: 0x0601E35B RID: 123739 RVA: 0x00A74F84 File Offset: 0x00A73184
		internal static SPFile ProvisionMasterPage(SPWeb web, string filename, string sourcesubdir, string targetsubdir, string logname)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog != null)
			{
				return SPUtility.ProvisionMasterPage(web, catalog, filename, sourcesubdir, targetsubdir, logname);
			}
			SPUtility.Log.WarningTag(2466697U, "{0} master page failed to provision: could not find master page gallery.", new object[] { logname });
			return null;
		}

		// Token: 0x0601E35C RID: 123740 RVA: 0x00A74FCC File Offset: 0x00A731CC
		internal static SPFile ProvisionMasterPage(SPWeb web, SPList mplist, string filename, string sourcesubdir, string targetsubdir, string logname)
		{
			SPFile spfile = null;
			SPFolder rootFolder = mplist.RootFolder;
			SPListItem splistItem = null;
			string text;
			if (string.IsNullOrEmpty(targetsubdir))
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename);
			}
			else
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(targetsubdir, filename));
			}
			try
			{
				if (string.IsNullOrEmpty(targetsubdir) || filename.Equals("seattle.master"))
				{
					splistItem = rootFolder.Files.GetItem(text);
				}
				else
				{
					string text2 = SPUrlUtility.CombineUrl(rootFolder.Url, "OLD");
					if (web.GetFolder(text2).Exists)
					{
						splistItem = rootFolder.SubFolders["OLD"].Files.GetItem(text);
					}
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.VerboseTag(2459270U, "{0} master page was not found due to an exception. Upgrade will continue on the assumption that the file does not already exist.", ex, new object[] { logname });
				splistItem = null;
			}
			if (splistItem == null)
			{
				try
				{
					string text3 = "global\\";
					if (!string.IsNullOrEmpty(sourcesubdir))
					{
						rootFolder.SubFolders.Add(sourcesubdir);
						text3 = text3 + sourcesubdir + "\\";
					}
					text3 += filename;
					spfile = rootFolder.Files.AddGhosted(text3, text, true);
					SPUtility.Log.InfoTag(2459271U, "Successfully provisioned {0} master page into the master page gallery.", new object[] { logname });
					return spfile;
				}
				catch (ArgumentException ex2)
				{
					SPUtility.Log.ErrorTag(2459272U, "{0} master page failed to provision: couldn't add ghosted file.", ex2, new object[] { logname });
					return spfile;
				}
				catch (SPException)
				{
					SPUtility.Log.WarningTag(2459273U, "{0} master page failed to provision. It may already be present in the master page gallery.", new object[] { logname });
					return spfile;
				}
			}
			if (!SPKillSwitch.IsActivated(SPUtility.ProvisionMasterPageKillSwitch, "05/31/2016", "ProvisionMasterPageKillSwitch"))
			{
				spfile = splistItem.File;
			}
			SPUtility.Log.InfoTag(2459274U, "Master page '{0}' already exists in the master page gallery, so there is no need to provision it.", new object[] { filename });
			return spfile;
		}

		// Token: 0x0601E35D RID: 123741 RVA: 0x00A751D0 File Offset: 0x00A733D0
		internal static void RemoveFileFromMasterPageGallery(SPWeb web, string filename, string subdir, bool keepFileIfCustomized)
		{
			SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog != null)
			{
				SPUtility.RemoveFileFromMasterPageGallery(web, catalog, filename, subdir, keepFileIfCustomized, true);
				return;
			}
			SPUtility.Log.WarningTag(2466698U, "Could not remove file '{0}': could not find the master page gallery.", new object[] { filename });
		}

		// Token: 0x0601E35E RID: 123742 RVA: 0x00A75218 File Offset: 0x00A73418
		internal static void RemoveFileFromMasterPageGallery(SPWeb web, SPList mplist, string filename, string subdir, bool keepFileIfCustomized, bool throwOnFailure)
		{
			SPFolder rootFolder = mplist.RootFolder;
			SPListItem splistItem = null;
			string text;
			if (string.IsNullOrEmpty(subdir))
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename);
			}
			else
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(subdir, filename));
			}
			try
			{
				if (string.IsNullOrEmpty(subdir))
				{
					splistItem = rootFolder.Files.GetItem(text);
				}
				else
				{
					string text2 = SPUrlUtility.CombineUrl(rootFolder.Url, subdir);
					if (web.GetFolder(text2).Exists)
					{
						splistItem = rootFolder.SubFolders[subdir].Files.GetItem(text);
					}
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.VerboseTag(2459276U, "'{0}' was not found due to an exception. Upgrade will continue on the assumption that the file does not exist.", ex, new object[] { filename });
				splistItem = null;
			}
			if (splistItem != null)
			{
				if (keepFileIfCustomized && splistItem.File != null && splistItem.File.CustomizedPageStatus == SPCustomizedPageStatus.Customized)
				{
					SPUtility.Log.InfoTag(2459277U, "'{0}' is present in the master page gallery, but it has been customized, so it will not be deleted.", new object[] { filename });
					return;
				}
				try
				{
					splistItem.Delete();
				}
				catch (Exception ex2)
				{
					SPUtility.Log.ErrorTag(2466699U, "Unable to delete '{0}' from the master page gallery due to an exception: {1}", ex2, new object[] { filename, ex2.Message });
					if (throwOnFailure)
					{
						throw;
					}
					return;
				}
				SPUtility.Log.InfoTag(2459278U, "'{0}' successfully deleted from the master page gallery.", new object[] { filename });
				return;
			}
			else
			{
				SPUtility.Log.InfoTag(2459279U, "'{0}' is not present in the master page gallery so there is no need to remove it.", new object[] { filename });
			}
		}

		// Token: 0x0601E35F RID: 123743 RVA: 0x00A753B8 File Offset: 0x00A735B8
		internal static void ProvisionFileInThemeGallery(SPSite site, string filename, string sourcesubdir, string targetsubdir, string logname)
		{
			SPList catalog = site.GetCatalog(SPListTemplateType.ThemeCatalog);
			if (catalog != null)
			{
				SPUtility.ProvisionFileInThemeGallery(site, catalog, filename, sourcesubdir, targetsubdir, logname);
				return;
			}
			SPUtility.Log.WarningTag(2459285U, "{0} failed to provision: could not find theme gallery.", new object[] { logname });
		}

		// Token: 0x0601E360 RID: 123744 RVA: 0x00A75400 File Offset: 0x00A73600
		internal static void ProvisionFileInThemeGallery(SPSite site, SPList themelist, string filename, string sourcesubdir, string targetsubdir, string logname)
		{
			if (themelist == null)
			{
				throw new ArgumentNullException("themelist");
			}
			SPFolder rootFolder = themelist.RootFolder;
			SPListItem splistItem = null;
			string text;
			if (string.IsNullOrEmpty(targetsubdir))
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename);
			}
			else
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(targetsubdir, filename));
			}
			bool flag = false;
			try
			{
				if (string.IsNullOrEmpty(targetsubdir))
				{
					splistItem = rootFolder.Files.GetItem(text);
				}
				else
				{
					string text2 = SPUrlUtility.CombineUrl(rootFolder.Url, targetsubdir);
					if (site.RootWeb.GetFolder(text2).Exists)
					{
						flag = true;
						splistItem = rootFolder.SubFolders[targetsubdir].Files.GetItem(text);
					}
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.VerboseTag(2459281U, "{0} was not found due to an exception. Upgrade will continue on the assumption that the file does not already exist.", ex, new object[] { logname });
				splistItem = null;
			}
			if (splistItem == null)
			{
				try
				{
					string text3 = "global\\";
					if (!string.IsNullOrEmpty(sourcesubdir))
					{
						text3 = text3 + sourcesubdir + "\\";
					}
					text3 += filename;
					if (!string.IsNullOrEmpty(targetsubdir) && !flag)
					{
						rootFolder.SubFolders.Add(targetsubdir);
					}
					rootFolder.Files.AddGhosted(text3, text, true);
					return;
				}
				catch (SPException)
				{
					SPUtility.Log.WarningTag(2459282U, "{0} failed to provision. It may already be present in the theme gallery.", new object[] { logname });
					return;
				}
				catch (Exception ex2)
				{
					SPUtility.Log.ErrorTag(2459283U, "{0} failed to provision: couldn't add ghosted file.", ex2, new object[] { logname });
					throw;
				}
			}
			SPUtility.Log.InfoTag(2459284U, "'{0}' already exists in the theme gallery, so there is no need to provision it.", new object[] { filename });
		}

		// Token: 0x0601E361 RID: 123745 RVA: 0x00A755CC File Offset: 0x00A737CC
		internal static void RemoveFileFromThemeGallery(SPSite site, string filename, string subdir)
		{
			SPList catalog = site.GetCatalog(SPListTemplateType.ThemeCatalog);
			if (catalog == null)
			{
				SPUtility.Log.WarningTag(2459289U, "Could not remove file '{0}': could not find theme gallery.", new object[] { filename });
				return;
			}
			SPFolder rootFolder = catalog.RootFolder;
			SPListItem splistItem = null;
			string text;
			if (string.IsNullOrEmpty(subdir))
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename);
			}
			else
			{
				text = SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(subdir, filename));
			}
			try
			{
				if (string.IsNullOrEmpty(subdir))
				{
					splistItem = rootFolder.Files.GetItem(text);
				}
				else
				{
					string text2 = SPUrlUtility.CombineUrl(rootFolder.Url, subdir);
					if (site.RootWeb.GetFolder(text2).Exists)
					{
						splistItem = rootFolder.SubFolders[subdir].Files.GetItem(text);
					}
				}
			}
			catch (Exception ex)
			{
				SPUtility.Log.VerboseTag(2459286U, "'{0}' was not found due to an exception. Upgrade will continue on the assumption that the file does not exist.", ex, new object[] { filename });
				splistItem = null;
			}
			if (splistItem != null)
			{
				splistItem.Delete();
				SPUtility.Log.InfoTag(2459287U, "'{0}' successfully deleted from the theme gallery.", new object[] { filename });
				return;
			}
			SPUtility.Log.InfoTag(2459288U, "'{0}' is not present in the theme gallery so there is no need to remove it.", new object[] { filename });
		}

		// Token: 0x04019299 RID: 103065
		private const string stmtGetFilteredWebsOfSite = "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ";

		// Token: 0x0401929A RID: 103066
		private static ArrayList s_rglstLogFileNames = new ArrayList(8);

		// Token: 0x0401929B RID: 103067
		private static Version s_verCurrentBuild;

		// Token: 0x0401929C RID: 103068
		private static Version s_verCurrentSPSiteWssSequence;

		// Token: 0x0401929D RID: 103069
		private static Version s_verPreviousSPSiteWssSequence;

		// Token: 0x0401929E RID: 103070
		private static readonly Guid ProvisionMasterPageKillSwitch = new Guid("ED1A534B-498C-4D38-A092-BF719F3C3E92");
	}
}
