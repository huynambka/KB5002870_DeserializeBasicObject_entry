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

namespace Microsoft.SharePoint.Upgrade;

internal static class SPUtility
{
	private const string stmtGetFilteredWebsOfSite = "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ";

	private static ArrayList s_rglstLogFileNames = new ArrayList(8);

	private static Version s_verCurrentBuild;

	private static Version s_verCurrentSPSiteWssSequence;

	private static Version s_verPreviousSPSiteWssSequence;

	private static readonly Guid ProvisionMasterPageKillSwitch = new Guid("ED1A534B-498C-4D38-A092-BF719F3C3E92");

	private static SPLog Log => SPLog.GetInstance(typeof(SPUtility));

	public static ArrayList LogFileNames => s_rglstLogFileNames;

	internal static string WMSDEDataPath => SPUtilityInternal.GetLocalMachineRegistryValue("Software\\Microsoft\\Shared Tools\\Web Server Extensions", "SQLDataRoot");

	internal static Version CurrentBuildVersion
	{
		get
		{
			if (null == s_verCurrentBuild)
			{
				s_verCurrentBuild = SPProvisioningAssistant.GetBuildVersion();
			}
			return s_verCurrentBuild;
		}
	}

	internal static Version CurrentSPSiteWssTargetSchemaVersion
	{
		get
		{
			if (null == s_verCurrentSPSiteWssSequence)
			{
				s_verCurrentSPSiteWssSequence = GetLatestTargetSchemaVersionByMajorVersion(typeof(SPSiteWssSequence), GetMajorSchemaVersionByMajorBuild(16));
			}
			return s_verCurrentSPSiteWssSequence;
		}
	}

	internal static Version PreviousSPSiteWssTargetSchemaVersion
	{
		get
		{
			if (null == s_verPreviousSPSiteWssSequence)
			{
				s_verPreviousSPSiteWssSequence = GetLatestTargetSchemaVersionByMajorVersion(typeof(SPSiteWssSequence), GetMajorSchemaVersionByMajorBuild(14));
			}
			return s_verPreviousSPSiteWssSequence;
		}
	}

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
		string path = Environment.GetEnvironmentVariable("windir") + "\\system32\\logfiles\\STS";
		DirectoryInfo directoryInfo = new DirectoryInfo(path);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		string text = AppendPathSeparator(path) + stringBuilder;
		LogFileNames.Add(text);
		int num = 1;
		string text2 = text;
		while (File.Exists(text2))
		{
			text2 = text + " [" + num + "]";
			num++;
		}
		return text2;
	}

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
		return AppendPathSeparator(environmentVariable) + logName + ".log";
	}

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
			return Assembly.Load(assemblyName);
		}
		catch (Exception exception)
		{
			Log.DebugTag(2459218u, "Failed to retrieve assembly [" + strAssemblyName + "].", exception);
			return null;
		}
	}

	internal static Attribute GetAttribute(Type classType, Type attributeType, bool bRequired)
	{
		object[] customAttributes = classType.GetCustomAttributes(attributeType, inherit: false);
		if (customAttributes == null || customAttributes.Length == 0)
		{
			if (bRequired)
			{
				string text = "No [" + attributeType.Name + "] defined, offending class [" + classType.FullName + "].";
				Log.ErrorTag(2459219u, text);
				throw new SPMissingAttributeException(text);
			}
			return null;
		}
		if (customAttributes.Length > 1)
		{
			string text2 = "More than one [" + attributeType.Name + "] defined, offending class [" + classType.FullName + "].";
			Log.ErrorTag(2459220u, text2);
			throw new SPDuplicateAttributeException(text2);
		}
		return (Attribute)customAttributes[0];
	}

	internal static AttrType GetAttribute<ObjType, AttrType>()
	{
		object[] customAttributes = typeof(ObjType).GetCustomAttributes(typeof(AttrType), inherit: false);
		if (customAttributes == null)
		{
			throw new SPMissingAttributeException(string.Format(CultureInfo.InvariantCulture, "Cannot fetch attribute [{0]] from class [{1}]", new object[2]
			{
				typeof(AttrType).Name,
				typeof(ObjType).FullName
			}));
		}
		if (customAttributes.Length != 1)
		{
			throw new SPDuplicateAttributeException(string.Format(CultureInfo.InvariantCulture, "Attribute [{0]] from class [{1}] has duplicates", new object[2]
			{
				typeof(AttrType).Name,
				typeof(ObjType).FullName
			}));
		}
		return (AttrType)customAttributes[0];
	}

	internal static bool IsMarkedUpgradable(object o)
	{
		return o.GetType().GetCustomAttributes(typeof(UpgradableAttribute), inherit: true).Length > 0;
	}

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

	internal static void UpdatePermissionForWebConfig(string webconfigFilePath, SPApplicationPool applicationPool)
	{
		if (!(null == applicationPool) && !string.IsNullOrWhiteSpace(webconfigFilePath))
		{
			FileSecurity accessControl = File.GetAccessControl(webconfigFilePath);
			if (accessControl != null)
			{
				accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: true);
				File.SetAccessControl(webconfigFilePath, accessControl);
			}
			accessControl = File.GetAccessControl(webconfigFilePath);
			if (accessControl != null)
			{
				accessControl.RemoveAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.WorldSid, null), FileSystemRights.Read, AccessControlType.Allow));
				bool modified = false;
				FileSystemAccessRule rule = new FileSystemAccessRule(new NTAccount("WSS_WPG"), FileSystemRights.ReadAndExecute, AccessControlType.Allow);
				accessControl.ModifyAccessRule(AccessControlModification.RemoveAll, rule, out modified);
				accessControl.AddAccessRule(new FileSystemAccessRule(new NTAccount("IIS AppPool", applicationPool.Name), FileSystemRights.ReadAndExecute, AccessControlType.Allow));
				File.SetAccessControl(webconfigFilePath, accessControl);
			}
		}
	}

	internal static Version FormatVVersionAsOVersion(Version version)
	{
		return new Version(version.Major, version.Minor, version.Revision, 0);
	}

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
			Log.ErrorTag(2459221u, text, ex);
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
			Log.ErrorTag(2459222u, text2, ex2);
			throw new SPUpgradeException(text2, ex2);
		}
		string fileVersion = fileVersionInfo.FileVersion;
		Log.DebugTag(2459223u, "File version is [" + fileVersion + "].");
		try
		{
			return new Version(fileVersion);
		}
		catch (Exception rootCause)
		{
			throw new SPUpgradeException("Failed to retrieve file version.", rootCause);
		}
	}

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
			Log.DebugTag(2459224u, "Starting service [" + serviceName + "].");
			if (serviceController.Status != ServiceControllerStatus.Running)
			{
				serviceController.Start();
				Log.DebugTag(2459225u, "Started service [" + serviceName + "].");
			}
		}
		catch (Exception exception)
		{
			Log.DebugTag(2459226u, "Failed to start service [" + serviceName + "].", exception);
		}
		finally
		{
			serviceController.Dispose();
		}
	}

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
			Log.DebugTag(2459227u, "The current service[" + serviceName + "] status is " + serviceController.Status);
			Log.DebugTag(2459228u, "Stopping service [" + serviceName + "].");
			int num = 0;
			while (serviceController.Status != ServiceControllerStatus.Stopped)
			{
				Log.DebugTag(2459229u, "The current service[" + serviceName + "] status is " + serviceController.Status);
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
			Log.DebugTag(2459230u, " service [" + serviceName + "] is " + serviceController.Status);
			serviceController.Refresh();
			if (serviceController.Status != ServiceControllerStatus.Stopped)
			{
				throw new SPUpgradeException("Stop Service [" + serviceName + "] failed.");
			}
			Log.DebugTag(2459231u, " Stopped service [" + serviceName + "]");
			Log.DebugTag(2459232u, "The current service[" + serviceName + "] status is " + serviceController.Status);
			Log.DebugTag(2459233u, "Starting service [" + serviceName + "].");
			num = 0;
			while (serviceController.Status != ServiceControllerStatus.Running)
			{
				Log.DebugTag(2459234u, "The current service[" + serviceName + "] status is " + serviceController.Status);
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
			Log.DebugTag(2459235u, " service [" + serviceName + "] is " + serviceController.Status);
			serviceController.Refresh();
			if (serviceController.Status != ServiceControllerStatus.Running)
			{
				throw new SPUpgradeException("Start Service [" + serviceName + "] failed.");
			}
		}
		finally
		{
			serviceController?.Dispose();
		}
	}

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
			Log.DebugTag(2459264u, "Stopping service [" + serviceName + "].");
			if (serviceController.Status != ServiceControllerStatus.Stopped)
			{
				serviceController.Stop();
				Log.DebugTag(2459265u, "Stopped service [" + serviceName + "].");
			}
		}
		catch (Exception exception)
		{
			Log.DebugTag(2459266u, "Failed to stop service [" + serviceName + "].", exception);
		}
		finally
		{
			serviceController?.Dispose();
		}
	}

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

	internal static void ExecuteSqlFile(SqlSession sqlSession, SqlFile sqlFileId)
	{
		ExecuteSqlFile(sqlSession, null, sqlFileId, 0);
	}

	internal static void ExecuteSqlFile(SqlSession sqlSession, SqlFile sqlFileId, int timeOut)
	{
		ExecuteSqlFile(sqlSession, null, sqlFileId, timeOut);
	}

	internal static void ExecuteSqlFile(SqlSession sqlSession, ISqlSession isqlSession, SqlFile sqlFileId, int timeOut)
	{
		if (sqlFileId == SqlFile.ContentDatabase)
		{
			bool flag = false;
			string cmdText = "SELECT TOP 1 1 FROM sys.fn_helpcollations() WHERE name = N'Chinese_Simplified_Pinyin_160_CI_AI_SC_UTF8'";
			if (isqlSession != null)
			{
				using SqlDataReader sqlDataReader = isqlSession.ExecuteReader(new SqlCommand(cmdText));
				flag = sqlDataReader.HasRows;
			}
			else
			{
				using SqlDataReader sqlDataReader2 = sqlSession.ExecuteReader(new SqlCommand(cmdText));
				flag = sqlDataReader2.HasRows;
			}
			if (flag)
			{
				sqlFileId = SqlFile.ContentDatabaseWithGB180302022;
			}
		}
		string currentGenericSetupPath = Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[(int)sqlFileId]);
		if (!File.Exists(currentGenericSetupPath))
		{
			throw new SPException(SPResource.GetString("FileNotFound"));
		}
		ULS.SendTraceTag(929457016u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Executing sql file {0} with timeout {1}", sqlFileId.ToString(), timeOut.ToString(NumberFormatInfo.InvariantInfo));
		Log.DebugTag(2459267u, string.Format(CultureInfo.InvariantCulture, "File {0}, Time out = {1} sec", new object[2] { currentGenericSetupPath, timeOut }));
		if (isqlSession != null)
		{
			isqlSession.ExecuteScript(currentGenericSetupPath, timeOut);
		}
		else
		{
			sqlSession.ExecuteScript(currentGenericSetupPath, timeOut);
		}
	}

	internal static string AlterColumns(Dictionary<string, string[,]> alteredColumns)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in alteredColumns.Keys)
		{
			string text = key;
			string[,] array = alteredColumns[key];
			for (int i = 0; i < array.GetLength(0); i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "ALTER TABLE {0} ALTER COLUMN {1} {2} NULL;", new object[3]
				{
					text,
					(array[i, 0] == "File") ? "[File]" : array[i, 0],
					array[i, 1]
				});
			}
		}
		return stringBuilder.ToString();
	}

	internal static string FixNULLBecomeEmptyString(Dictionary<string, string[,]> alteredColumns)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in alteredColumns.Keys)
		{
			string text = key;
			string[,] array = alteredColumns[key];
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "UPDATE {0} SET ", new object[1] { text });
			for (int i = 0; i < array.GetLength(0); i++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} = CASE WHEN {0} IS NOT NULL AND CONVERT({1},{0}) IS NULL THEN NULL ELSE {0} END,", new object[2]
				{
					(array[i, 0] == "File") ? "[File]" : array[i, 0],
					(array[i, 1] == "varbinary(max)") ? "image" : "ntext"
				});
			}
			stringBuilder[stringBuilder.Length - 1] = ' ';
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " WHERE");
			for (int j = 0; j < array.GetLength(0); j++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " datalength({0})=0 OR", new object[1] { (array[j, 0] == "File") ? "[File]" : array[j, 0] });
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
			stringBuilder.Append(";");
		}
		return stringBuilder.ToString();
	}

	internal static Version GetLatestTargetSchemaVersionBeforeMajorVersion(Type typeActionSequence, int majorVer)
	{
		Version version = null;
		if (typeActionSequence != null && typeActionSequence.IsSubclassOf(typeof(SPActionSequence)))
		{
			ConstructorInfo constructor = typeActionSequence.GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				SPActionSequence sPActionSequence = (SPActionSequence)constructor.Invoke(SPConstant.EmptyObjectArray);
				foreach (SPAction item in sPActionSequence.ActionsInternal)
				{
					Version targetSchemaVersion = item.TargetSchemaVersion;
					if (targetSchemaVersion.Major < majorVer && (version == null || targetSchemaVersion > version))
					{
						version = targetSchemaVersion;
					}
				}
			}
		}
		return version;
	}

	private static Version GetLatestTargetSchemaVersionByMajorVersion(Type typeActionSequence, int majorVer)
	{
		Version version = new Version(majorVer, 0, 0, 0);
		if (typeActionSequence != null && typeActionSequence.IsSubclassOf(typeof(SPActionSequence)))
		{
			ConstructorInfo constructor = typeActionSequence.GetConstructor(Type.EmptyTypes);
			if (constructor != null)
			{
				SPActionSequence sPActionSequence = (SPActionSequence)constructor.Invoke(SPConstant.EmptyObjectArray);
				foreach (SPAction item in sPActionSequence.ActionsInternal)
				{
					Version targetSchemaVersion = item.TargetSchemaVersion;
					if (targetSchemaVersion.Major == majorVer && targetSchemaVersion > version)
					{
						version = targetSchemaVersion;
					}
				}
			}
		}
		return version;
	}

	internal static List<typeAction> GetActionsBySequence<typeSequence, typeAction>() where typeSequence : SPActionSequence, new() where typeAction : SPAction
	{
		SPActionSequence sPActionSequence = new typeSequence();
		return sPActionSequence.GetActionsAs<typeAction>();
	}

	internal static int GetMajorSchemaVersionByMajorBuild(int majorVer)
	{
		switch (majorVer)
		{
		case 2:
		case 3:
		case 4:
		case 12:
		case 13:
		case 14:
			return 4;
		default:
			return 15;
		}
	}

	internal static SPContentType AddContentTypeToList(SPList list, SPContentType contentType)
	{
		if (list == null || contentType == null)
		{
			return null;
		}
		SPContentType result = null;
		try
		{
			result = list.ContentTypes.AddContentType(contentType, updateResourceFileProperty: true, checkName: false, setNextChildByte: false);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == 183)
			{
				Log.InfoTag(2459268u, "Content type (id=" + contentType.Id.ToString() + ") already exists on list : " + list.Title);
			}
		}
		return result;
	}

	internal static void UpdateContentTypeOfListItems(SPList list, SPContentType ctypeOld, SPContentType ctypeNew)
	{
		string sqlstrCmd = "\r\n                UPDATE\r\n                    AUD\r\n                SET\r\n                    AUD.tp_ContentTypeId = @ContentTypeId\r\n                FROM\r\n                    TVF_AllUserData_List(@SiteId, @ListId) AS AUD\r\n                WHERE\r\n                    master.dbo.fn_varbintohexstr(AUD.tp_ContentTypeId) LIKE @TargetContentTypeId\r\n            ";
		using SqlCommand sqlCommand = SPSqlCommandFactory.Make(sqlstrCmd);
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.Parameters.AddWithValue("@SiteId", list.ParentWeb.Site.ID);
		sqlCommand.Parameters.AddWithValue("@ListId", list.ID);
		sqlCommand.Parameters.AddWithValue("@ContentTypeId", ctypeNew.Id.ToByteArray());
		sqlCommand.Parameters.AddWithValue("@TargetContentTypeId", ctypeOld.Id.ToString() + "%");
		list.ParentWeb.Site.SqlSession.ExecuteNonQuery(sqlCommand);
	}

	internal static List<Guid> GetWebsByWebTemplate(SPSite site, int webTemplateId)
	{
		return GetFilteredWebsOfSiteInternal(site, webTemplateId, -1);
	}

	internal static List<Guid> GetWebsByWebLcid(SPSite site, int Lcid)
	{
		return GetFilteredWebsOfSiteInternal(site, -1, Lcid);
	}

	internal static List<Guid> GetWebsByWebTemplateAndLcid(SPSite site, int webTemplateId, int Lcid)
	{
		return GetFilteredWebsOfSiteInternal(site, webTemplateId, Lcid);
	}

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
				stringBuilder.AppendFormat("EXEC sp_executesql N'{0} AND WebTemplate = @WebTemplateId AND Locale = @Lcid', N'@SiteId uniqueidentifier, @WebTemplateId int, @Lcid int', '{1}',{2},{3}", "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ", site.ID, webTemplateId, Lcid);
			}
		}
		else
		{
			stringBuilder.AppendFormat("EXEC sp_executesql N'{0} AND Locale = @Lcid', N'@SiteId uniqueidentifier, @Lcid int', '{1}',{2}", "\r\n                                        SELECT\r\n                                            Id\r\n                                        FROM\r\n                                            Webs\r\n                                        WHERE\r\n                                            SiteId = @SiteId \r\n                                        ", site.ID, Lcid);
		}
		try
		{
			using SqlCommand command = SPSqlCommandFactory.Make(stringBuilder.ToString());
			using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(command);
			while (sqlDataReader.Read())
			{
				list.Add(sqlDataReader.GetGuid(0));
			}
		}
		catch (Exception ex)
		{
			Log.DebugTag(2459269u, string.Format(CultureInfo.InvariantCulture, "Exception thrown while getting webs for a site \"{0}\".\r\n web template: \"{1}\", LCID: \"{2}\".\r\nContinue Upgrading.\r\nException: {3}, \nException Callstack: {4}", site.Url, webTemplateId, Lcid, ex.Message, ex.StackTrace));
		}
		return list;
	}

	internal static SPFile ProvisionMasterPage(SPWeb web, string filename, string sourcesubdir, string targetsubdir, string logname)
	{
		SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
		if (catalog != null)
		{
			return ProvisionMasterPage(web, catalog, filename, sourcesubdir, targetsubdir, logname);
		}
		Log.WarningTag(2466697u, "{0} master page failed to provision: could not find master page gallery.", logname);
		return null;
	}

	internal static SPFile ProvisionMasterPage(SPWeb web, SPList mplist, string filename, string sourcesubdir, string targetsubdir, string logname)
	{
		SPFile result = null;
		SPFolder rootFolder = mplist.RootFolder;
		SPListItem sPListItem = null;
		string text = ((!string.IsNullOrEmpty(targetsubdir)) ? SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(targetsubdir, filename)) : SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename));
		try
		{
			if (string.IsNullOrEmpty(targetsubdir) || filename.Equals("seattle.master"))
			{
				sPListItem = rootFolder.Files.GetItem(text);
			}
			else
			{
				string strUrl = SPUrlUtility.CombineUrl(rootFolder.Url, "OLD");
				if (web.GetFolder(strUrl).Exists)
				{
					sPListItem = rootFolder.SubFolders["OLD"].Files.GetItem(text);
				}
			}
		}
		catch (Exception exception)
		{
			Log.VerboseTag(2459270u, "{0} master page was not found due to an exception. Upgrade will continue on the assumption that the file does not already exist.", exception, logname);
			sPListItem = null;
		}
		if (sPListItem == null)
		{
			try
			{
				string text2 = "global\\";
				if (!string.IsNullOrEmpty(sourcesubdir))
				{
					rootFolder.SubFolders.Add(sourcesubdir);
					text2 = text2 + sourcesubdir + "\\";
				}
				text2 += filename;
				result = rootFolder.Files.AddGhosted(text2, text, bIsPublishing: true);
				Log.InfoTag(2459271u, "Successfully provisioned {0} master page into the master page gallery.", logname);
			}
			catch (ArgumentException exception2)
			{
				Log.ErrorTag(2459272u, "{0} master page failed to provision: couldn't add ghosted file.", exception2, logname);
			}
			catch (SPException)
			{
				Log.WarningTag(2459273u, "{0} master page failed to provision. It may already be present in the master page gallery.", logname);
			}
		}
		else
		{
			if (!SPKillSwitch.IsActivated(ProvisionMasterPageKillSwitch, "05/31/2016", "ProvisionMasterPageKillSwitch"))
			{
				result = sPListItem.File;
			}
			Log.InfoTag(2459274u, "Master page '{0}' already exists in the master page gallery, so there is no need to provision it.", filename);
		}
		return result;
	}

	internal static void RemoveFileFromMasterPageGallery(SPWeb web, string filename, string subdir, bool keepFileIfCustomized)
	{
		SPList catalog = web.GetCatalog(SPListTemplateType.MasterPageCatalog);
		if (catalog != null)
		{
			RemoveFileFromMasterPageGallery(web, catalog, filename, subdir, keepFileIfCustomized, throwOnFailure: true);
			return;
		}
		Log.WarningTag(2466698u, "Could not remove file '{0}': could not find the master page gallery.", filename);
	}

	internal static void RemoveFileFromMasterPageGallery(SPWeb web, SPList mplist, string filename, string subdir, bool keepFileIfCustomized, bool throwOnFailure)
	{
		SPFolder rootFolder = mplist.RootFolder;
		SPListItem sPListItem = null;
		string strFileRef = ((!string.IsNullOrEmpty(subdir)) ? SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(subdir, filename)) : SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename));
		try
		{
			if (string.IsNullOrEmpty(subdir))
			{
				sPListItem = rootFolder.Files.GetItem(strFileRef);
			}
			else
			{
				string strUrl = SPUrlUtility.CombineUrl(rootFolder.Url, subdir);
				if (web.GetFolder(strUrl).Exists)
				{
					sPListItem = rootFolder.SubFolders[subdir].Files.GetItem(strFileRef);
				}
			}
		}
		catch (Exception exception)
		{
			Log.VerboseTag(2459276u, "'{0}' was not found due to an exception. Upgrade will continue on the assumption that the file does not exist.", exception, filename);
			sPListItem = null;
		}
		if (sPListItem != null)
		{
			if (keepFileIfCustomized && sPListItem.File != null && sPListItem.File.CustomizedPageStatus == SPCustomizedPageStatus.Customized)
			{
				Log.InfoTag(2459277u, "'{0}' is present in the master page gallery, but it has been customized, so it will not be deleted.", filename);
				return;
			}
			try
			{
				sPListItem.Delete();
			}
			catch (Exception ex)
			{
				Log.ErrorTag(2466699u, "Unable to delete '{0}' from the master page gallery due to an exception: {1}", ex, filename, ex.Message);
				if (throwOnFailure)
				{
					throw;
				}
				return;
			}
			Log.InfoTag(2459278u, "'{0}' successfully deleted from the master page gallery.", filename);
		}
		else
		{
			Log.InfoTag(2459279u, "'{0}' is not present in the master page gallery so there is no need to remove it.", filename);
		}
	}

	internal static void ProvisionFileInThemeGallery(SPSite site, string filename, string sourcesubdir, string targetsubdir, string logname)
	{
		SPList catalog = site.GetCatalog(SPListTemplateType.ThemeCatalog);
		if (catalog != null)
		{
			ProvisionFileInThemeGallery(site, catalog, filename, sourcesubdir, targetsubdir, logname);
			return;
		}
		Log.WarningTag(2459285u, "{0} failed to provision: could not find theme gallery.", logname);
	}

	internal static void ProvisionFileInThemeGallery(SPSite site, SPList themelist, string filename, string sourcesubdir, string targetsubdir, string logname)
	{
		if (themelist == null)
		{
			throw new ArgumentNullException("themelist");
		}
		SPFolder rootFolder = themelist.RootFolder;
		SPListItem sPListItem = null;
		string text = ((!string.IsNullOrEmpty(targetsubdir)) ? SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(targetsubdir, filename)) : SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename));
		bool flag = false;
		try
		{
			if (string.IsNullOrEmpty(targetsubdir))
			{
				sPListItem = rootFolder.Files.GetItem(text);
			}
			else
			{
				string strUrl = SPUrlUtility.CombineUrl(rootFolder.Url, targetsubdir);
				if (site.RootWeb.GetFolder(strUrl).Exists)
				{
					flag = true;
					sPListItem = rootFolder.SubFolders[targetsubdir].Files.GetItem(text);
				}
			}
		}
		catch (Exception exception)
		{
			Log.VerboseTag(2459281u, "{0} was not found due to an exception. Upgrade will continue on the assumption that the file does not already exist.", exception, logname);
			sPListItem = null;
		}
		if (sPListItem == null)
		{
			try
			{
				string text2 = "global\\";
				if (!string.IsNullOrEmpty(sourcesubdir))
				{
					text2 = text2 + sourcesubdir + "\\";
				}
				text2 += filename;
				if (!string.IsNullOrEmpty(targetsubdir) && !flag)
				{
					rootFolder.SubFolders.Add(targetsubdir);
				}
				rootFolder.Files.AddGhosted(text2, text, bIsPublishing: true);
				return;
			}
			catch (SPException)
			{
				Log.WarningTag(2459282u, "{0} failed to provision. It may already be present in the theme gallery.", logname);
				return;
			}
			catch (Exception exception2)
			{
				Log.ErrorTag(2459283u, "{0} failed to provision: couldn't add ghosted file.", exception2, logname);
				throw;
			}
		}
		Log.InfoTag(2459284u, "'{0}' already exists in the theme gallery, so there is no need to provision it.", filename);
	}

	internal static void RemoveFileFromThemeGallery(SPSite site, string filename, string subdir)
	{
		SPList catalog = site.GetCatalog(SPListTemplateType.ThemeCatalog);
		if (catalog != null)
		{
			SPFolder rootFolder = catalog.RootFolder;
			SPListItem sPListItem = null;
			string strFileRef = ((!string.IsNullOrEmpty(subdir)) ? SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, SPUrlUtility.CombineUrl(subdir, filename)) : SPUrlUtility.CombineUrl(rootFolder.ServerRelativeUrl, filename));
			try
			{
				if (string.IsNullOrEmpty(subdir))
				{
					sPListItem = rootFolder.Files.GetItem(strFileRef);
				}
				else
				{
					string strUrl = SPUrlUtility.CombineUrl(rootFolder.Url, subdir);
					if (site.RootWeb.GetFolder(strUrl).Exists)
					{
						sPListItem = rootFolder.SubFolders[subdir].Files.GetItem(strFileRef);
					}
				}
			}
			catch (Exception exception)
			{
				Log.VerboseTag(2459286u, "'{0}' was not found due to an exception. Upgrade will continue on the assumption that the file does not exist.", exception, filename);
				sPListItem = null;
			}
			if (sPListItem != null)
			{
				sPListItem.Delete();
				Log.InfoTag(2459287u, "'{0}' successfully deleted from the theme gallery.", filename);
			}
			else
			{
				Log.InfoTag(2459288u, "'{0}' is not present in the theme gallery so there is no need to remove it.", filename);
			}
		}
		else
		{
			Log.WarningTag(2459289u, "Could not remove file '{0}': could not find theme gallery.", filename);
		}
	}
}
