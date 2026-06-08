using System;
using System.IO;
using System.IO.Packaging;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020006C8 RID: 1736
	internal static class SPAppFileSystemUtility
	{
		// Token: 0x06004408 RID: 17416 RVA: 0x0021A64C File Offset: 0x0021884C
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
					ULS.SendTraceTag(4834273U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to dispose temporary directory : {0}", new object[] { ex });
				}
			});
		}

		// Token: 0x06004409 RID: 17417 RVA: 0x0021A698 File Offset: 0x00218898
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

		// Token: 0x0600440A RID: 17418 RVA: 0x0021A6E4 File Offset: 0x002188E4
		internal static FileStream ElevateToCreateFile(string filePath)
		{
			FileStream stream = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				stream = File.Create(filePath);
			});
			return stream;
		}

		// Token: 0x0600440B RID: 17419 RVA: 0x0021A738 File Offset: 0x00218938
		internal static XDocument ElevateToLoadXDocument(string path)
		{
			XDocument doc = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				doc = XDocument.Load(path);
			});
			return doc;
		}

		// Token: 0x0600440C RID: 17420 RVA: 0x0021A790 File Offset: 0x00218990
		internal static FileStream ElevateToReadStream(string filePath)
		{
			FileStream stream = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			});
			return stream;
		}

		// Token: 0x0600440D RID: 17421 RVA: 0x0021A7E8 File Offset: 0x002189E8
		internal static Package ElevateToReadPackage(string filePath)
		{
			Package result = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				result = Package.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			});
			return result;
		}

		// Token: 0x0600440E RID: 17422 RVA: 0x0021A83C File Offset: 0x00218A3C
		internal static string ElevateToGetGenericSetupPath()
		{
			string setupDir = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				setupDir = SPUtility.GetVersionedGenericSetupPath("template\\xml\\appmanifest.xsd", 15);
			});
			return setupDir;
		}

		// Token: 0x0600440F RID: 17423 RVA: 0x0021A8BC File Offset: 0x00218ABC
		internal static void ElevateToExtractCab(string signedFilePath, string targetDir)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
				{
					requestNoAuth.ExtractFilesFromCabinet(targetDir, signedFilePath);
				}
			});
		}

		// Token: 0x06004410 RID: 17424 RVA: 0x0021A90C File Offset: 0x00218B0C
		internal static string[] ElevateToGetFilesInDirectory(string directoryPath)
		{
			string[] files = null;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				files = Directory.GetFiles(directoryPath);
			});
			return files;
		}

		// Token: 0x06004411 RID: 17425 RVA: 0x0021AA0C File Offset: 0x00218C0C
		internal static void ElevateToTouchAppInstallationTimerJobMonitoredFile(Guid contentDatabaseId)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				string appInstallationTimerJobMonitoredFileFolderPath = SPAppFileSystemUtility.AppInstallationTimerJobMonitoredFileFolderPath;
				string text = SPAppFileSystemUtility.GetAppInstallationTimerJobMonitoredFilePath(contentDatabaseId);
				if (!Directory.Exists(appInstallationTimerJobMonitoredFileFolderPath))
				{
					ULS.SendTraceTag(1597834U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - The folder does not exist. The job will be run at the next interval.");
					return;
				}
				if (File.Exists(text))
				{
					ULS.SendTraceTag(2143305U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - Touching file {0}.", new object[] { text });
					File.SetLastWriteTimeUtc(text, DateTime.UtcNow);
					return;
				}
				ULS.SendTraceTag(2143306U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppFileSystemUtility: ElevateToTouchAppInstallationTimerJobMonitoredFile - Creating file {0}.", new object[] { text });
				using (new FileStream(text, FileMode.OpenOrCreate, FileAccess.Read, FileShare.Read))
				{
				}
			});
		}

		// Token: 0x06004412 RID: 17426 RVA: 0x0021AAAE File Offset: 0x00218CAE
		internal static void ElevateToCreateAppInstallationTimerJobMonitoredFolderIfNotExists()
		{
			ULS.SendTraceTag(1597835U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppFileSystemUtility: ElevateToCreateAppInstallationTimerJobMonitoredFileIfNotExists");
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				string appInstallationTimerJobMonitoredFileFolderPath = SPAppFileSystemUtility.AppInstallationTimerJobMonitoredFileFolderPath;
				if (!Directory.Exists(appInstallationTimerJobMonitoredFileFolderPath))
				{
					ULS.SendTraceTag(1597836U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppFileSystemUtility: ElevateToCreateAppInstallationTimerJobMonitoredFileIfNotExists - Directory does not exist. Creating '{0}'", new object[] { appInstallationTimerJobMonitoredFileFolderPath });
					Directory.CreateDirectory(appInstallationTimerJobMonitoredFileFolderPath);
					NTAccount ntaccount = new NTAccount(SPConstants.WorkerProcessGroupName);
					DirectorySecurity accessControl = Directory.GetAccessControl(appInstallationTimerJobMonitoredFileFolderPath);
					FileSystemAccessRule fileSystemAccessRule = new FileSystemAccessRule(ntaccount, FileSystemRights.Write, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
					accessControl.AddAccessRule(fileSystemAccessRule);
					Directory.SetAccessControl(appInstallationTimerJobMonitoredFileFolderPath, accessControl);
				}
			});
		}

		// Token: 0x06004413 RID: 17427 RVA: 0x0021AAE8 File Offset: 0x00218CE8
		internal static string GetAppInstallationTimerJobMonitoredFilePath(Guid contentdatabaseId)
		{
			return Path.Combine(SPAppFileSystemUtility.AppInstallationTimerJobMonitoredFileFolderPath, contentdatabaseId.ToString() + ".txt");
		}

		// Token: 0x170012B9 RID: 4793
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x0021AB0C File Offset: 0x00218D0C
		internal static string AppInstallationTimerJobMonitoredFileFolderPath
		{
			get
			{
				if (SPAppFileSystemUtility.appInstallationTimerJobMonitoredFilePath == null)
				{
					SPAppFileSystemUtility.appInstallationTimerJobMonitoredFilePath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).TrimEnd(new char[] { '\\' }) + "\\Microsoft\\SharePoint\\AppInstallation";
				}
				return SPAppFileSystemUtility.appInstallationTimerJobMonitoredFilePath;
			}
		}

		// Token: 0x04002B53 RID: 11091
		private static string appInstallationTimerJobMonitoredFilePath;
	}
}
