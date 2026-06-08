using System;
using System.IO;
using System.IO.Packaging;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities;

internal static class SPAppFileSystemUtility
{
	private static string appInstallationTimerJobMonitoredFilePath;

	internal static string AppInstallationTimerJobMonitoredFileFolderPath
	{
		get
		{
			if (appInstallationTimerJobMonitoredFilePath == null)
			{
				appInstallationTimerJobMonitoredFilePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd('\\') + "\\Microsoft\\SharePoint\\AppInstallation";
			}
			return appInstallationTimerJobMonitoredFilePath;
		}
	}

	internal static void ElevateToDisposeTempDir(TemporaryDirectory directory)
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			try
			{
				directory.Dispose();
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(4834273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to dispose temporary directory : {0}", ex);
			}
		});
	}

	internal static TemporaryDirectory ElevateToCreateAndEnsureTemporaryDirectory()
	{
		TemporaryDirectory directory = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			directory = new TemporaryDirectory();
			directory.EnsureDirectoryExists();
		});
		return directory;
	}

	internal static FileStream ElevateToCreateFile(string filePath)
	{
		FileStream stream = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			stream = File.Create(filePath);
		});
		return stream;
	}

	internal static XDocument ElevateToLoadXDocument(string path)
	{
		XDocument doc = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			doc = XDocument.Load(path);
		});
		return doc;
	}

	internal static FileStream ElevateToReadStream(string filePath)
	{
		FileStream stream = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		});
		return stream;
	}

	internal static Package ElevateToReadPackage(string filePath)
	{
		Package result = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			result = Package.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
		});
		return result;
	}

	internal static string ElevateToGetGenericSetupPath()
	{
		string setupDir = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			setupDir = SPUtility.GetVersionedGenericSetupPath("template\\xml\\appmanifest.xsd", 15);
		});
		return setupDir;
	}

	internal static void ElevateToExtractCab(string signedFilePath, string targetDir)
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPRequest sPRequest = SPFarm.RequestNoAuth;
			sPRequest.ExtractFilesFromCabinet(targetDir, signedFilePath);
		});
	}

	internal static string[] ElevateToGetFilesInDirectory(string directoryPath)
	{
		string[] files = null;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			files = Directory.GetFiles(directoryPath);
		});
		return files;
	}

	internal static void ElevateToTouchAppInstallationTimerJobMonitoredFile(Guid contentDatabaseId)
	{
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			string appInstallationTimerJobMonitoredFileFolderPath = AppInstallationTimerJobMonitoredFileFolderPath;
			string text = GetAppInstallationTimerJobMonitoredFilePath(contentDatabaseId);
			if (!Directory.Exists(appInstallationTimerJobMonitoredFileFolderPath))
			{
				ULS.SendTraceTag(1597834u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - The folder does not exist. The job will be run at the next interval.");
			}
			else
			{
				if (!File.Exists(text))
				{
					ULS.SendTraceTag(2143306u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - Creating file {0}.", text);
					using (new FileStream(text, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read))
					{
						return;
					}
				}
				ULS.SendTraceTag(2143305u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - Touching file {0}.", text);
				File.SetLastWriteTimeUtc(text, DateTime.UtcNow);
			}
		});
	}

	internal static void ElevateToCreateAppInstallationTimerJobMonitoredFolderIfNotExists()
	{
		ULS.SendTraceTag(1597835u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppFileSystemUtility: ElevateToCreateAppInstallationTimerJobMonitoredFileIfNotExists");
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			string appInstallationTimerJobMonitoredFileFolderPath = AppInstallationTimerJobMonitoredFileFolderPath;
			if (!Directory.Exists(appInstallationTimerJobMonitoredFileFolderPath))
			{
				ULS.SendTraceTag(1597836u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppFileSystemUtility: ElevateToCreateAppInstallationTimerJobMonitoredFileIfNotExists - Directory does not exist. Creating '{0}'", appInstallationTimerJobMonitoredFileFolderPath);
				Directory.CreateDirectory(appInstallationTimerJobMonitoredFileFolderPath);
				NTAccount identity = new NTAccount(SPConstants.WorkerProcessGroupName);
				DirectorySecurity accessControl = Directory.GetAccessControl(appInstallationTimerJobMonitoredFileFolderPath);
				FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
				accessControl.AddAccessRule(rule);
				Directory.SetAccessControl(appInstallationTimerJobMonitoredFileFolderPath, accessControl);
			}
		});
	}

	internal static string GetAppInstallationTimerJobMonitoredFilePath(Guid contentdatabaseId)
	{
		return Path.Combine(AppInstallationTimerJobMonitoredFileFolderPath, contentdatabaseId.ToString() + ".txt");
	}
}
