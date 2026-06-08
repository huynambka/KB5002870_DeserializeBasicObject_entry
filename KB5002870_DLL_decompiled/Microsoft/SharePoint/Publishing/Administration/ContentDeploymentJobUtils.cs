using System;
using System.IO;
using System.IO.Packaging;
using System.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Publishing.Internal;

namespace Microsoft.SharePoint.Publishing.Administration;

internal static class ContentDeploymentJobUtils
{
	internal delegate bool ShouldRetryDelegate(Exception ex);

	private delegate void CodeToRunDelegate();

	internal const int MaxTimerJobNameLength = 128;

	private const int CopyBufferSize = 32768;

	internal static bool DoesDatabaseSupportSnapshots(SPContentDatabase database)
	{
		if ((SPPersistedObject)(object)database != (SPPersistedObject)null && ((SPDatabase)database).Snapshots != null)
		{
			return ((SPDatabase)database).Snapshots.IsSnapshotSupported;
		}
		return false;
	}

	internal static SPDatabaseSnapshot CreateSnapshot(SPContentDatabase database)
	{
		if (!DoesDatabaseSupportSnapshots(database))
		{
			throw new ContentDeploymentException(Resources.GetString("CDSqlSnapshotNotSupportedMessage"));
		}
		return ((SPDatabase)database).Snapshots.CreateSnapshot();
	}

	internal static SPDatabaseSnapshot FindSnapshot(SPContentDatabase database, string snapshotName)
	{
		if (string.IsNullOrEmpty(snapshotName))
		{
			throw new ArgumentNullException("snapshotName");
		}
		if (!DoesDatabaseSupportSnapshots(database))
		{
			throw new ContentDeploymentException(Resources.GetString("CDSqlSnapshotNotSupportedMessage"));
		}
		((SPDatabase)database).Snapshots.RefreshSnapshots();
		SPDatabaseSnapshot val = ((SPDatabase)database).Snapshots[snapshotName];
		if (val == null)
		{
			throw new ContentDeploymentException(Resources.GetFormattedString("CDSqlSnapshotSnapshotNotFoundMessage", snapshotName));
		}
		return val;
	}

	internal static void DeleteSnapshot(SPContentDatabase database, string name)
	{
		if (!DoesDatabaseSupportSnapshots(database))
		{
			throw new ContentDeploymentException(Resources.GetString("CDSqlSnapshotNotSupportedMessage"));
		}
		((SPDatabase)database).Snapshots.RefreshSnapshots();
		SPDatabaseSnapshot val = ((SPDatabase)database).Snapshots[name];
		if (val != null)
		{
			val.Delete();
			val = null;
		}
		else
		{
			ULS.SendTraceTag(1647934002u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobUtils.DeleteSnapshot(): Did not find snapshot '{0}' in the list of snapshots.", name);
		}
	}

	internal static void CleanupOldFiles(string folder, string fileNamePattern, uint maxFilesToKeep)
	{
		checked
		{
			try
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(folder);
				if (!directoryInfo.Exists)
				{
					return;
				}
				FileSystemInfo[] fileSystemInfos = directoryInfo.GetFileSystemInfos(fileNamePattern);
				if (fileSystemInfos == null || fileSystemInfos.Length <= maxFilesToKeep)
				{
					return;
				}
				Array.Sort(fileSystemInfos, CreationDateFileComparison);
				for (int num = fileSystemInfos.Length - 1; num >= maxFilesToKeep; num--)
				{
					try
					{
						fileSystemInfos[num].Delete();
					}
					catch (IOException ex)
					{
						ULS.SendTraceTag(1664693094u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentJobUtils.CleanupOldFiles(): Failed to delete log file '{0}' from: machine name = '{1}'. Exception was: '{2}'", fileSystemInfos[num].FullName, Environment.MachineName, ex.ToString());
					}
					catch (SecurityException ex2)
					{
						ULS.SendTraceTag(1664693095u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentJobUtils.CleanupOldFiles(): Failed to delete log file '{0}' from: machine name = '{1}'. Exception was: '{2}'", fileSystemInfos[num].FullName, Environment.MachineName, ex2.ToString());
					}
					catch (UnauthorizedAccessException ex3)
					{
						ULS.SendTraceTag(1664693096u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentJobUtils.CleanupOldFiles(): Failed to delete log file '{0}' from: machine name = '{1}'. Exception was: '{2}'", fileSystemInfos[num].FullName, Environment.MachineName, ex3.ToString());
					}
				}
			}
			catch (Exception ex4)
			{
				ULS.SendTraceTag(1664693097u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Unexpected, "ContentDeploymentJobUtils.CleanupOldFiles(): Failed to delete log files from: machine name = '{0}', log folder '{1}'. Exception was: '{2}'", Environment.MachineName, folder, ex4.ToString());
				ULS.SendExceptionTag(1664693098u, ULSCat.msoulscat_CMS_ContentPropagation, ex4);
			}
		}
	}

	internal static void TryCreateCompressedLogFile(ref string fileName)
	{
		string text = null;
		try
		{
			text = Path.Combine(Path.GetDirectoryName(fileName), Path.GetFileNameWithoutExtension(fileName) + ".zip");
			using FileStream fileStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
			using ZipPackage zipPackage = (ZipPackage)Package.Open(text, FileMode.Create, FileAccess.ReadWrite);
			PackagePart packagePart = zipPackage.CreatePart(PackUriHelper.CreatePartUri(new Uri(Path.GetFileName(fileName), UriKind.Relative)), "text/plain", CompressionOption.Normal);
			using Stream to = packagePart.GetStream();
			CopyStream(fileStream, to);
		}
		catch (Exception ex)
		{
			text = null;
			ULS.SendTraceTag(1664693099u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobUtils.TryCreateCompressedLogFile(): failed to compress '{0}'. Exception:'{1}'.", fileName, ex.ToString());
		}
		if (text != null)
		{
			string text2 = fileName;
			fileName = text;
			try
			{
				FileInfo fileInfo = new FileInfo(text2);
				fileInfo.Delete();
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1664693100u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobUtils.TryCreateCompressedLogFile(): failed to delete original log '{0}'. Exception:'{1}'.", text2, ex2.ToString());
			}
		}
	}

	internal static void RetryWithElevatedPrivileges(CodeToRunElevated codeToRun)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		SuppressAccessDeniedRedirectInScope val = new SuppressAccessDeniedRedirectInScope();
		try
		{
			RetryOnException(delegate
			{
				codeToRun.Invoke();
			}, (Exception ex) => ex is UnauthorizedAccessException, delegate
			{
				SPSecurity.RunWithElevatedPrivileges(codeToRun);
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal static void RetryWithProcessAccount(Microsoft.Office.Server.Security.SecurityContext.CodeToRunElevated codeToRun, ShouldRetryDelegate shouldRetry)
	{
		RetryOnException(delegate
		{
			codeToRun();
		}, shouldRetry, delegate
		{
			Microsoft.Office.Server.Security.SecurityContext.RunAsProcess(codeToRun);
		});
	}

	private static void RetryOnException(CodeToRunDelegate codeToRun, ShouldRetryDelegate shouldRetry, CodeToRunDelegate codeToRunForRetry)
	{
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		if (shouldRetry == null)
		{
			throw new ArgumentNullException("shouldRetry");
		}
		if (codeToRunForRetry == null)
		{
			codeToRunForRetry = codeToRun;
		}
		try
		{
			codeToRun();
		}
		catch (Exception ex)
		{
			ULS.SendTraceWithCallStackTag(1731292977u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobUtils.RetryOnException(): Exception occurred. Exception = '{0}'", ex.ToString());
			bool flag = false;
			if (shouldRetry(ex))
			{
				ULS.SendTraceTag(1731292978u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobUtils.RetryOnException(): We will re-try.");
				try
				{
					codeToRunForRetry();
					flag = true;
					ULS.SendTraceTag(1731292979u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Verbose, "ContentDeploymentJobUtils.RetryOnException(): Retry succeeded.");
				}
				catch (Exception ex2)
				{
					flag = false;
					ULS.SendTraceTag(1731292980u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.Medium, "ContentDeploymentJobUtils.RetryOnException(): Retry failed. Will re-throw original exception. Exception = '{0}'", ex2.ToString());
				}
			}
			if (!flag)
			{
				throw;
			}
		}
	}

	private static int CreationDateFileComparison(FileSystemInfo x, FileSystemInfo y)
	{
		int result = 0;
		if (x == null && y == null)
		{
			result = 0;
		}
		else if (x != null && y != null)
		{
			result = Math.Sign(checked(y.CreationTimeUtc.Ticks - x.CreationTimeUtc.Ticks));
		}
		else if (x != null)
		{
			result = -1;
		}
		else if (y != null)
		{
			result = 1;
		}
		return result;
	}

	private static void CopyStream(Stream from, Stream to)
	{
		int num = 0;
		byte[] array = new byte[32768];
		while ((num = from.Read(array, 0, array.Length)) > 0)
		{
			to.Write(array, 0, num);
		}
	}
}
