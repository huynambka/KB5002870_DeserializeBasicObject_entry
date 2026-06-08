using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal abstract class DataFileManager
{
	internal const string g_ExportSettingsFileName = "ExportSettings.xml";

	internal const string g_FileMapFileName = "FileMap.xml";

	internal const string g_SystemDataFileName = "SystemData.xml";

	internal const string g_RootObjectMapFileName = "RootObjectMap.xml";

	internal const string g_LookupListMapFileName = "LookupListMap.xml";

	internal const string g_UserGroupMapFileName = "UserGroup.xml";

	private string m_compressedFile;

	private string m_dataFilePath;

	private FileInfo m_exportSettingsFile;

	private List<string> m_manifestFiles;

	private int m_nextManifestFileId;

	private FileInfo m_fileMapFile;

	private FileInfo m_systemDataFile;

	private FileInfo m_rootObjectMapFile;

	private FileInfo m_lookupListMapFile;

	private FileInfo m_userGroupMapFile;

	private SPDeploymentSettings m_deploymentSettings;

	public string CompressedFile
	{
		get
		{
			if (string.IsNullOrEmpty(m_compressedFile))
			{
				if (string.IsNullOrEmpty(m_deploymentSettings.FileLocation))
				{
					m_compressedFile = Path.Combine(Directory.GetCurrentDirectory(), m_deploymentSettings.BaseFileName);
				}
				else
				{
					m_compressedFile = Path.Combine(Path.GetFullPath(m_deploymentSettings.FileLocation), m_deploymentSettings.BaseFileName);
				}
			}
			return m_compressedFile;
		}
	}

	public SPDeploymentSettings DeploymentSettings => m_deploymentSettings;

	public string DataFilePath
	{
		get
		{
			if (m_dataFilePath == null)
			{
				if (DeploymentSettings.FileCompression)
				{
					m_dataFilePath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
				}
				else
				{
					m_dataFilePath = (string.IsNullOrEmpty(DeploymentSettings.FileLocation) ? Directory.GetCurrentDirectory() : Path.GetFullPath(DeploymentSettings.FileLocation));
				}
			}
			return m_dataFilePath;
		}
	}

	public FileInfo ExportSettingsFile
	{
		get
		{
			if (m_exportSettingsFile == null)
			{
				m_exportSettingsFile = new FileInfo(Path.Combine(DataFilePath, "ExportSettings.xml"));
			}
			return m_exportSettingsFile;
		}
	}

	public FileInfo FileMapFile
	{
		get
		{
			if (m_fileMapFile == null)
			{
				m_fileMapFile = new FileInfo(Path.Combine(DataFilePath, "FileMap.xml"));
			}
			return m_fileMapFile;
		}
	}

	public FileInfo SystemDataFile
	{
		get
		{
			if (m_systemDataFile == null)
			{
				string fileName = SafePathCombine(DataFilePath, "SystemData.xml");
				m_systemDataFile = new FileInfo(fileName);
			}
			return m_systemDataFile;
		}
	}

	public FileInfo RootObjectMapFile
	{
		get
		{
			if (m_rootObjectMapFile == null)
			{
				string fileName = SafePathCombine(DataFilePath, "RootObjectMap.xml");
				m_rootObjectMapFile = new FileInfo(fileName);
			}
			return m_rootObjectMapFile;
		}
	}

	public FileInfo LookupListMapFile
	{
		get
		{
			if (m_lookupListMapFile == null)
			{
				string fileName = SafePathCombine(DataFilePath, "LookupListMap.xml");
				m_lookupListMapFile = new FileInfo(fileName);
			}
			return m_lookupListMapFile;
		}
	}

	public FileInfo UserGroupMapFile
	{
		get
		{
			if (m_userGroupMapFile == null)
			{
				string fileName = SafePathCombine(DataFilePath, "UserGroup.xml");
				m_userGroupMapFile = new FileInfo(fileName);
			}
			return m_userGroupMapFile;
		}
	}

	public List<string> ManifestFiles
	{
		get
		{
			if (m_manifestFiles == null)
			{
				m_manifestFiles = new List<string>();
			}
			return m_manifestFiles;
		}
	}

	protected int NextManifestFileId
	{
		get
		{
			return m_nextManifestFileId;
		}
		set
		{
			m_nextManifestFileId = value;
		}
	}

	public string ExportSettingsFileName => "ExportSettings.xml";

	public string FileMapFileName => "FileMap.xml";

	public string SystemDataFileName => "SystemData.xml";

	public string RootObjectMapFileName => "RootObjectMap.xml";

	public string LookupListMapFileName => "LookupListMap.xml";

	public string UserGroupMapFileName => "UserGroup.xml";

	public DataFileManager(SPDeploymentSettings settings)
	{
		m_deploymentSettings = settings;
	}

	public abstract void Initialize();

	public abstract FileInfo GetNextManifestFile();

	public abstract Stream GetNextManifestStream();

	public void CreateTempDirectory(bool allowCurrentUserWriteAccess)
	{
		CreateDirectoryAsProcessAccount(DataFilePath, allowCurrentUserWriteAccess);
	}

	public void DeleteTempDirectory()
	{
		for (int i = 1; i <= 3; i++)
		{
			if (!DeploymentSettings.FileCompression)
			{
				continue;
			}
			try
			{
				DeleteDirectoryAsProcessAccount(DataFilePath);
				break;
			}
			catch (Exception exception)
			{
				if (DeploymentSettings != null)
				{
					DeploymentSettings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
				}
				Thread.Sleep(i * 1000);
			}
		}
	}

	public static void CreateDirectoryAsProcessAccount(string strDir, bool allowCurrentUserWriteAccess)
	{
		SecurityIdentifier currentUser = WindowsIdentity.GetCurrent().User;
		SecurityContext.RunAsProcess(delegate
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
			try
			{
				directoryInfo.Create();
			}
			catch (IOException)
			{
				throw new SPException(SPResource.GetString("CannotCreateTempFolder", strDir));
			}
			if (!WindowsIdentity.GetCurrent().User.Equals(currentUser))
			{
				DirectorySecurity accessControl = directoryInfo.GetAccessControl();
				accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(currentUser, allowCurrentUserWriteAccess ? FileSystemRights.FullControl : FileSystemRights.Read, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directoryInfo.SetAccessControl(accessControl);
			}
		});
	}

	public static void DeleteDirectoryAsProcessAccount(string strDir)
	{
		SecurityContext.RunAsProcess(delegate
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(strDir);
			if (directoryInfo.Exists)
			{
				directoryInfo.Delete(recursive: true);
			}
		});
	}

	internal static string SafePathCombine(string firstPath, string secondPath)
	{
		string path = null;
		SecurityContext.RunAsProcess(delegate
		{
			path = Path.Combine(firstPath, secondPath);
		});
		return path;
	}

	public Stream FileStreamFromDataFile(string dataFileName)
	{
		string contentMD;
		return FileStreamFromDataFile(dataFileName, out contentMD);
	}

	public Stream FileStreamFromDataFile(string dataFileName, out string contentMD5, bool logIfNotExist = true)
	{
		Stream stm = null;
		contentMD5 = string.Empty;
		if (DeploymentSettings.UseBlob == BlobType.None)
		{
			string fileName = SafePathCombine(DataFilePath, dataFileName);
			FileInfo fileInfo = new FileInfo(fileName);
			if (!fileInfo.Exists)
			{
				return null;
			}
			stm = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		else
		{
			try
			{
				DeploymentSettings.AzureHelper.DownloadToStreamRequireSnapshot(null, DeploymentSettings.AzureContainerManifestUri, dataFileName, out stm, out var dateTimeOffset, out contentMD5, out var bytesInAzure);
				DeploymentSettings.Logger.Log(DeploymentLogSeverity.Important, (SPLoggerObject)null, string.Format(CultureInfo.InvariantCulture, "Downloaded {0}: SnapShotTime == {1}; MD5 == {2}; Size == {3} bytes", dataFileName, dateTimeOffset, contentMD5, bytesInAzure));
			}
			catch (Exception ex)
			{
				if (logIfNotExist)
				{
					DeploymentSettings.Logger.Log(DeploymentLogSeverity.Error, (SPLoggerObject)null, $"Unable to download {dataFileName} with exception '{ex.Message}'");
				}
				stm?.Close();
				return null;
			}
		}
		return stm;
	}
}
