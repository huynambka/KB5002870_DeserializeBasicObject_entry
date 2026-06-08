using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SprocWrappers
{
	private static class ColumnNames
	{
		public const string JobId = "JobId";

		public const string TaskId = "TaskId";

		public const string TaskType = "TaskType";

		public const string TaskData = "TaskData";

		public const string PulledTime = "PulledTime";

		public const string FinishedTime = "FinishedTime";

		public const string Retries = "Retries";

		public const string TaskOperation = "TaskOperation";

		public const string IsRollback = "IsRollback";

		public const string WebId = "WebId";

		public const string SiteId = "SiteId";

		public const string Status = "Status";

		public const string InstallationId = "InstallationId";

		public const string Title = "Title";

		public const string LocalizedTitle = "LocalizedTitle";

		public const string LaunchUrl = "LaunchUrl";

		public const string ProductId = "ProductId";

		public const string PackageFingerprint = "PackageFingerprint";

		public const string RemoteAppUrl = "RemoteAppUrl";

		public const string AppWebUrl = "AppWebUrl";

		public const string Id = "Id";

		public const string UpdateAvailable = "UpdateAvailable";

		public const string SourceState = "SourceState";

		public const string InError = "InError";

		public const string AssetId = "AssetId";

		public const string ContentMarket = "ContentMarket";

		public const string VersionMajor = "VersionMajor";

		public const string VersionMinor = "VersionMinor";

		public const string VersionBuild = "VersionBuild";

		public const string VersionRevision = "VersionRevision";

		public const string OAuthAppId = "OAuthAppId";

		public const string Operation = "Operation";

		public const string Value = "Value";

		public const string ValueKey = "ValueKey";

		public const string ValueString = "ValueString";

		public const string Package = "Package";

		public const string TenantAppDataUpdateTime = "TenantAppDataUpdateTime";

		public const string TenantAppData = "TenantAppData";

		public const string AppInstallationId = "AppInstallationId";

		public const string DatabaseName = "DatabaseName";

		public const string ReferenceId = "ReferenceId";

		public const string TargetAppId = "TargetAppId";

		public const string AppSource = "AppSource";

		public const string IsDownloadInvalidated = "IsDownloadInvalidated";

		public const string DownloadProgress = "DownloadProgress";

		public const string IsDownloadComplete = "IsDownloadComplete";

		public const string SiteSubscriptionId = "SiteSubscriptionId";

		public const string CreationTime = "CreationTime";

		public const string CustomActionId = "CustomActionId";

		public const string CustomActionXml = "CustomActionXml";

		public const string Manifest = "Manifest";

		public const string IsolationKey = "IsolationKey";

		public const string LastJobOperation = "LastJobOperation";

		public const string WasLastJobCancelled = "WasLastJobCancelled";

		public const string WasLastJobManuallyCancelled = "WasLastJobManuallyCancelled";

		public const string SubscriptionId = "SubscriptionId";

		public const string IsIconHosted = "IsIconHosted";

		public const string TempIconUrl = "TempIconUrl";

		public const string Icon = "Icon";

		public const string IconFormat = "IconFormat";

		public const string PreviousSourceInfoId = "PreviousSourceInfoId";

		public const string CountInstances = "CountInstances";

		public const string CreatorId = "CreatorId";

		public const string ErrorDetails = "ErrorDetails";

		public const string SettingsPageUrl = "SettingsPageUrl";

		public const string JobCreatorId = "JobCreatorId";

		public const string AppWebDomainId = "AppWebDomainId";

		public const string IsDisabled = "IsDisabled";

		public const string SourceInfoId = "SourceInfoId";

		public const string InstallationLCID = "InstallationLocale";

		public const string LastDownloadProgressUpdate = "LastDownloadProgressUpdate";
	}

	private const string PrimaryAppPrefix = "App";

	private static void HandleGenericReturnCodes(int returnValue)
	{
		if (returnValue != 11)
		{
			return;
		}
		throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppLockDeadlock"));
	}

	public static SPApp CreateApp(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId, Guid productId, Version version, string title, string contentMarket, string assetId, SPAppSource source, string tempIconUrl)
	{
		SPUserEngagement.WriteLog("AppLifeCycleCreateApp");
		ULS.SendTraceTag(1836136241u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating App from Source '{2}', ContentMarket '{3}' with fingerprint {0} to site {1}.", Convert.ToBase64String(fingerprint), siteId, source, contentMarket);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateApp - siteId '{0}', productId '{1}'", new object[2] { siteId, productId })))
		{
			Guid? siteId2 = siteId;
			Guid? productId2 = productId;
			int? versionMajor = version.Major;
			int? versionMinor = version.Minor;
			int? versionBuild = version.Build;
			int? versionRevision = version.Revision;
			string contentMarket2 = contentMarket?.ToUpperInvariant();
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CreateApp(fingerprint, productId2, versionMajor, versionMinor, versionBuild, versionRevision, title, (byte)source, contentMarket2, assetId, tempIconUrl, siteId2);
			SPApp result = null;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				if (dataReader.Read())
				{
					result = ReadApp(dataReader, "App", allowNull: false);
				}
			}
			if (sPSqlCommand.ReturnValue == 17)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_ProductVersionAlreadyExists"));
			}
			return result;
		}
	}

	public static void CommitPackage(SqlSession dbSessionWrapper, byte[] fingerprint, Stream appData, Guid siteId, string title, string titleToken, Stream appManifestStream)
	{
		SPUserEngagement.WriteLog("AppLifeCycleCommitPackage");
		ULS.SendTraceTag(1372380u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Committing package with fingerprint {0} and data length {1} to site {2}.", Convert.ToBase64String(fingerprint), appData.Length, siteId);
		WritePackageStream(dbSessionWrapper, appData, fingerprint, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitPackage - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CommitPackage(fingerprint, SiteId: siteId, Title: title, TitleToken: titleToken, Manifest: GetBytes(appManifestStream));
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	private static void WritePackageStream(SqlSession dbSessionWrapper, Stream packageStream, byte[] fingerprint, Guid siteId)
	{
		int num = 0;
		long num2 = packageStream.Length;
		do
		{
			Guid? siteId2 = siteId;
			SPStoredProceduresContent.tvpStreamData StreamData;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_WritePackageStream(fingerprint, out StreamData, siteId2);
			int num3 = 0;
			int num4;
			do
			{
				byte[] array = new byte[64320];
				num4 = packageStream.Read(array, 0, array.Length);
				Array.Resize(ref array, num4);
				StreamData.Add(null, array, num, num4, null);
				num += num4;
				num3 += num4;
				num2 -= num4;
			}
			while (num4 > 0 && num3 < SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile && num2 > 0);
			ULS.SendTraceTag(2402500u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Writing {0} bytes to database for app with fingerprint {1}", num3, Convert.ToBase64String(fingerprint));
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
		while (num2 > 0);
	}

	public static void UpdateDownloadProgress(SqlSession dbSessionWrapper, byte[] fingerprint, double progress, Guid siteId)
	{
		ULS.SendTraceTag(1372381u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating download progress for package with fingerprint {0} on site {1} to {2}.", Convert.ToBase64String(fingerprint), siteId, progress);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitPackage - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateDownloadProgress(fingerprint, progress, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void CheckForExpiredDownloads(SqlSession dbSessionWrapper)
	{
		ULS.SendTraceTag(1372382u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Checking for expired App downloads.");
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CheckForExpiredDownloads")))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CheckForExpiredDownloads();
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static void InvalidatePackage(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
	{
		ULS.SendTraceTag(1372383u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Invalidating package with fingerprint {0} on site {1}.", Convert.ToBase64String(fingerprint), siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: InvalidatePackage - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_InvalidatePackage(fingerprint, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	private static byte[] GetBytes(Stream s)
	{
		using MemoryStream memoryStream = new MemoryStream();
		s.CopyTo(memoryStream);
		return memoryStream.ToArray();
	}

	public static Guid CreateAppInstance(SqlSession dbSessionWrapper, byte[] packageFingerprint, Guid webId, Guid siteId, Guid siteSubscriptionId, Guid sourceInfoId, SPUser creator, int installationLCID, Guid productId, Version version)
	{
		SPUserEngagement.WriteLog("AppLifeCycleCreateAppInstance");
		ULS.SendTraceTag(1836136242u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating AppInstance with fingerprint {0} productId {1} version {2} on web {3} on site {4} on sitesubscription {5} for user {6}", Convert.ToBase64String(packageFingerprint), productId, version, webId, siteId, siteSubscriptionId, creator.LoginName);
		int iD = creator.ID;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateAppInstance - webId '{0}', siteId '{1}', siteSubscriptionId {2}", new object[3] { webId, siteId, siteSubscriptionId })))
		{
			SqlParameter InstallationId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CreateAppInstallation(sourceInfoId, webId, siteId, siteSubscriptionId, iD, installationLCID, out InstallationId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 6:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationAlreadyExists"));
			case 9:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabled"));
			default:
			{
				HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
				Guid guid = (Guid)InstallationId.Value;
				ULS.SendTraceTag(1836136243u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Created Installation {3} with fingerprint {0} on web {1} on site {2} with siteSubscriptionId {4}", Convert.ToBase64String(packageFingerprint), webId, siteId, guid, siteSubscriptionId);
				return guid;
			}
			}
		}
	}

	public static void DeleteAppInstance(SqlSession dbSessionWrapper, Guid instanceId, Guid siteId, Guid webId, Guid siteSubscriptionId)
	{
		ULS.SendTraceTag(1704290u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting App Instance {0} on sitesubscription {1} site {2} web {3}", instanceId, siteSubscriptionId, siteId, webId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: DeleteAppInstance - instanceId '{0}', siteId '{1}'", new object[2] { instanceId, siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_DeleteAppInstallation(instanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 7:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist"));
			case 12:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppStatusNotInitialized"));
			case 16:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppRegistering"));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			ULS.SendTraceTag(1704291u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Deleted Installation {0} on site {1}", instanceId, siteId);
		}
	}

	public static void DeleteAppIfExistsAndIsInvalidated(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
	{
		string text = Convert.ToBase64String(fingerprint);
		ULS.SendTraceTag(1876835u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting App with fingerprint {0} on site {1}", text, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: DeleteAppInstance - fingerprint '{0}', siteId '{1}'", new object[2] { text, siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_DeleteInvalidatedDownloadApp(fingerprint, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 14:
				ULS.SendTraceTag(1876864u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The App with fingerprint {0} on site {1} was to be deleted, but it was not invalidated", text, siteId);
				break;
			case 15:
				ULS.SendTraceTag(1876865u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The App with fingerprint {0} on site {1} was to be deleted, but it did not exist", text, siteId);
				break;
			default:
				HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
				break;
			}
			ULS.SendTraceTag(1876866u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Deleted App with fingerprint {0} on site {1}", text, siteId);
		}
	}

	public static Guid RecycleApp(SqlSession dbSessionWrapper, Guid appInstanceId, string title, Guid siteId, Guid webId, int userId)
	{
		ULS.SendTraceTag(4216008u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Recycling app with instanceId {0} and site {1}, web {2}", appInstanceId, siteId, webId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RecycleApp - appInstanceId '{0}', siteId '{1}', webId '{2}'", new object[3] { appInstanceId, siteId, webId })))
		{
			SqlParameter RecycleBinItemId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_Recycle(appInstanceId, title, siteId, webId, userId, out RecycleBinItemId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			return (Guid)RecycleBinItemId.Value;
		}
	}

	public static void RestoreAppFromRecycleBin(SqlSession dbSessionWrapper, Guid recycleBinItemId)
	{
		ULS.SendTraceTag(4216009u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Restoring app from recycle bin with id {0} ", recycleBinItemId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RestoreAppFromRecycleBin - recycle bin item id '{0}'", new object[1] { recycleBinItemId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RestoreFromRecycleBin(recycleBinItemId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static Guid CreateJob(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, SPAppJobOperation operation, SPUser creator)
	{
		SPUserEngagement.WriteLog("AppLifeCycleCreateJob");
		ULS.SendTraceTag(791628u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating Job on with instanceId {0} and site {1}, operation {2}", appInstanceId, siteId, operation);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateJob - appInstanceId '{0}', siteId '{1}', operation '{2}'", new object[3] { appInstanceId, siteId, operation })))
		{
			Guid? siteId2 = siteId;
			Guid? installationId = appInstanceId;
			int? operation2 = (int)operation;
			SqlParameter JobId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CreateJob(siteId2, installationId, out JobId, operation2, creator?.ID);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			switch (sPSqlCommand.ReturnValue)
			{
			case 1:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstalling"));
			case 2:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstalled"));
			case 3:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUninstalling"));
			case 4:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUninstalled"));
			case 8:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUpgrading"));
			case 7:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist"));
			case 9:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabled"));
			case 12:
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabling"));
			case 13:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_OneJobAtATime"));
			default:
			{
				HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
				Guid guid = (Guid)JobId.Value;
				ULS.SendTraceTag(791629u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Created job {2} with instanceId {0} and site {1}", appInstanceId, siteId, guid);
				return guid;
			}
			}
		}
	}

	public static void CommitJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
	{
		ULS.SendTraceTag(1836136244u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Committing job with Id {0} on site {1}. The jobId will be the correlationId for the asynchronous work.", jobId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitJob - jobId '{0}', siteId '{1}'", new object[2] { jobId, siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CommitJob(jobId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			int returnValue = sPSqlCommand.ReturnValue;
			if (returnValue == 10)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CommitJobWhenNotRegistering"));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static void CancelJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
	{
		SPUserEngagement.WriteLog("AppLifeCycleCancelJob");
		ULS.SendTraceTag(791630u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cancelling job {0} on site {1}", jobId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CancelJob - jobId '{0}', siteId '{1}'", new object[2] { jobId, siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CancelJob(jobId, siteId, true);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static void FinishJob(SqlSession dbSessionWrapper, Guid jobId, Guid installationId, Guid siteId, SPAppInstanceStatus oldStatus)
	{
		SPUserEngagement.WriteLog("AppLifeCycleFinishJob");
		ULS.SendTraceTag(6842442u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinishJob - jobId '{0}', appInstallationId '{1}', siteId '{2}', oldStatus '{3}'", jobId, installationId, siteId, oldStatus.ToString());
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: FinishJob - jobId '{0}', siteId '{1}'", new object[2] { jobId, siteId })))
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("sub_FinishJob");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", siteId);
			sPSqlCommand.Parameters.AddWithValue("@JobId", jobId);
			sPSqlCommand.Parameters.AddWithValue("@InstallationId", installationId);
			sPSqlCommand.Parameters.AddWithValue("@OldStatus", (int)oldStatus);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static Stream ReadPackage(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
	{
		string text = Convert.ToBase64String(fingerprint);
		ULS.SendTraceTag(1836136245u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package with fingerprint {0} on site {1}", text, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackage - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadPackage(fingerprint, siteId);
			IDataReader dataReader = null;
			try
			{
				dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
				if (dataReader.Read())
				{
					ULS.SendTraceTag(1836136246u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package with fingerprint {0} on site {1}", text, siteId);
					SqlStream result = new SqlStream(dataReader, "Package", ownsReader: true);
					dataReader = null;
					return result;
				}
				ULS.SendTraceTag(1836136247u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package with fingerprint {0} on site {1}", text, siteId);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForFingerprint"));
			}
			finally
			{
				dataReader?.Dispose();
			}
		}
	}

	public static Stream ReadPackageForTask(SqlSession dbSessionWrapper, Task task)
	{
		ULS.SendTraceTag(1836136248u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package for task {0} of type {2} on site {1}", task.DatabaseTaskId, task.SiteId, task.GetType().FullName);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackageForTask - databaseTaskId '{0}'", new object[1] { task.DatabaseTaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadPackageForTask(task.DatabaseTaskId, task.SiteId);
			IDataReader dataReader = null;
			try
			{
				dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
				if (dataReader.Read())
				{
					ULS.SendTraceTag(1836136249u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package for task {0} of type {2} on site {1}", task.DatabaseTaskId, task.SiteId, task.GetType().FullName);
					SqlStream result = new SqlStream(dataReader, "Package", ownsReader: true);
					dataReader = null;
					return result;
				}
				ULS.SendTraceTag(1836136289u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package for task {0} of type {2} on site {1}", task.DatabaseTaskId, task.SiteId, task.GetType().FullName);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForTask"));
			}
			finally
			{
				dataReader?.Dispose();
			}
		}
	}

	public static Stream ReadPackageForAppInstance(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
	{
		ULS.SendTraceTag(1434140u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package for app instance {0} on site {1}", appInstanceId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackageForAppInstance - appInstanceId '{0}'", new object[1] { appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadPackageForAppInstance(appInstanceId, siteId);
			IDataReader dataReader = null;
			try
			{
				dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
				if (dataReader.Read())
				{
					ULS.SendTraceTag(1434141u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package for app instance {0} on site {1}", appInstanceId, siteId);
					SqlStream result = new SqlStream(dataReader, "Package", ownsReader: true);
					dataReader = null;
					return result;
				}
				ULS.SendTraceTag(1434142u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package for app instance {0} on site {1}", appInstanceId, siteId);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForInstance"));
			}
			finally
			{
				dataReader?.Dispose();
			}
		}
	}

	public static Stream ReadManifest(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
	{
		string text = Convert.ToBase64String(fingerprint);
		ULS.SendTraceTag(1648520u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading manifest with package fingerprint {0} on site {1}", text, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadManifest - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadManifest(fingerprint, siteId);
			IDataReader dataReader = null;
			try
			{
				dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
				if (dataReader.Read())
				{
					ULS.SendTraceTag(1648521u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found manifest with package fingerprint {0} on site {1}", text, siteId);
					SqlStream result = new SqlStream(dataReader, "Manifest", ownsReader: true);
					dataReader = null;
					return result;
				}
				ULS.SendTraceTag(1648522u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find manifest with package fingerprint {0} on site {1}", text, siteId);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoManifestForFingerprint"));
			}
			finally
			{
				dataReader?.Dispose();
			}
		}
	}

	public static List<MarketplaceAsset> GetDistinctMarkeplaceAssets(SqlSession dbSessionWrapper, string minimumAssetIdValue, int rowLimit)
	{
		ULS.SendTraceTag(905298u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read assetIds from SPContentDatabase AppPackages table greater than {0} ", minimumAssetIdValue);
		using (new SPMonitoredScope("SprocWrappers.GetDistinctMarkeplaceAssets"))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadDistinctAssetIds(minimumAssetIdValue, rowLimit);
			List<MarketplaceAsset> list = new List<MarketplaceAsset>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				while (dataReader.Read())
				{
					int ordinal = dataReader.GetOrdinal("AssetId");
					int ordinal2 = dataReader.GetOrdinal("ContentMarket");
					string text = dataReader.GetString(ordinal);
					string text2 = dataReader.GetString(ordinal2);
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
					{
						list.Add(new MarketplaceAsset
						{
							AssetId = text,
							ContentMarket = text2
						});
					}
				}
			}
			ULS.SendTraceTag(905299u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read '{0}' distinct assetIds from content database greater than {1} ", list.Count, minimumAssetIdValue);
			return list;
		}
	}

	public static List<InternalAppAsset> GetDistinctInternalAssets(SqlSession dbSessionWrapper, InternalAppAsset minInternalAppAsset, int rowLimit)
	{
		ULS.SendTraceTag(1975773u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read product Ids of the apps whose subscription Ids are greater than {0} or subscription Ids are the same but product Ids are greater than {1}", minInternalAppAsset.SubscriptionId, minInternalAppAsset.ProductId);
		using (new SPMonitoredScope("SprocWrappers.GetDistinctInternalAssets"))
		{
			byte[] subscriptionIdAsByteArray = GetSubscriptionIdAsByteArray(minInternalAppAsset.SubscriptionId);
			byte[] subscriptionId = subscriptionIdAsByteArray;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ReadDistinctProductIds(minInternalAppAsset.ProductId, subscriptionId, rowLimit);
			List<InternalAppAsset> list = new List<InternalAppAsset>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				while (dataReader.Read())
				{
					int ordinal = dataReader.GetOrdinal("ProductId");
					if (!dataReader.IsDBNull(ordinal))
					{
						Guid guid = dataReader.GetGuid(ordinal);
						Guid subscriptionId2 = Guid.Empty;
						int ordinal2 = dataReader.GetOrdinal("SubscriptionId");
						if (!dataReader.IsDBNull(ordinal2))
						{
							byte[] array = new byte[16];
							dataReader.GetBytes(ordinal2, 0L, array, 0, 16);
							subscriptionId2 = new Guid(array);
						}
						list.Add(new InternalAppAsset(guid, minInternalAppAsset.WebApplicationId, subscriptionId2));
					}
					else
					{
						ULS.SendTraceTag(1975774u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip the item that does not have a product Id");
					}
				}
			}
			ULS.SendTraceTag(1975775u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read {0} distinct composite product Ids from content database", list.Count);
			return list;
		}
	}

	public static void SetStatesOnAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList)
	{
		ULS.SendTraceTag(905300u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set IsDisabled information for total number of apps = {0} ", appStateInfoList.Count);
		using (new SPMonitoredScope("SprocWrappers.SetStatesOnAppsList"))
		{
			SPStoredProceduresContent.tvpArrayOfSPApps SPApps;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetStatesOnAppsList(out SPApps);
			foreach (AppStateAssetInfo appStateInfo in appStateInfoList)
			{
				bool flag = appStateInfo.State == AppState.OK || appStateInfo.State == AppState.Withdrawn;
				if (flag && appStateInfo.UnsafeVersion != null && appStateInfo.Version <= appStateInfo.UnsafeVersion)
				{
					ULS.SendTraceTag(2462733u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "The target state returned by OMEX for the app with product ID {0} is a safe state, but the unsafe version is equal to or greater than the latest version. The app has the current version {1}, unsafe version {2} and the current state {3}.", appStateInfo.ProductId, appStateInfo.Version.ToString(), appStateInfo.UnsafeVersion.ToString(), Enum.GetName(typeof(AppState), appStateInfo.State));
					appStateInfo.State = AppState.Flagged;
					appStateInfo.UnsafeVersion = null;
				}
				if (appStateInfo.UnsafeVersion == null || !flag)
				{
					if (appStateInfo.State == AppState.Flagged)
					{
						SPApps.Add(appStateInfo.Id, 3, 1, appStateInfo.Version.Major, appStateInfo.Version.Minor, appStateInfo.Version.Build, appStateInfo.Version.Revision);
					}
					else
					{
						SPApps.Add(appStateInfo.Id, ConvertAppStateToDatabaseValue(appStateInfo.State), 1, null, null, null, null);
					}
				}
				else
				{
					SPApps.Add(appStateInfo.Id, 254, ConvertAppStateToDatabaseValue(appStateInfo.State), appStateInfo.UnsafeVersion.Major, appStateInfo.UnsafeVersion.Minor, appStateInfo.UnsafeVersion.Build, appStateInfo.UnsafeVersion.Revision);
				}
			}
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetUpdateAvailableOnAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList)
	{
		ULS.SendTraceTag(905302u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set update available information for total number of apps = {0} ", appStateInfoList.Count);
		using (new SPMonitoredScope("SprocWrappers.SetUpdateAvailableOnAppsList"))
		{
			SPStoredProceduresContent.tvpArrayOfSPApps SPApps;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetUpdateAvailableOnAppsList(out SPApps);
			foreach (AppStateAssetInfo appStateInfo in appStateInfoList)
			{
				Version version = null;
				version = ((appStateInfo.State != AppState.Killed && appStateInfo.State != AppState.Undefined) ? appStateInfo.Version : new Version(0, 0, 0, 0));
				SPApps.Add(appStateInfo.Id, ConvertAppStateToDatabaseValue(appStateInfo.State), 1, version.Major, version.Minor, version.Build, version.Revision);
			}
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetUpdateAvailableOnInternalAppsList(SqlSession dbSessionWrapper, List<InternalAppStateInfo> internalAppStateInfoList)
	{
		ULS.SendTraceTag(1975776u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set update available information for total number of {0} internal apps ", internalAppStateInfoList.Count);
		using (new SPMonitoredScope("SprocWrappers.SetUpdateAvailableOnInternalAppsList"))
		{
			SPStoredProceduresContent.tvpArrayOfInternalSPApps SPApps;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetUpdateAvailableOnInternalAppsList(out SPApps);
			foreach (InternalAppStateInfo internalAppStateInfo in internalAppStateInfoList)
			{
				byte[] subscriptionId = GetSubscriptionIdAsByteArray(internalAppStateInfo.SubscriptionId);
				if (internalAppStateInfo.SubscriptionId != Guid.Empty)
				{
					subscriptionId = internalAppStateInfo.SubscriptionId.ToByteArray();
				}
				SPApps.Add(internalAppStateInfo.ProductIdAsGuid, subscriptionId, ConvertAppStateToDatabaseValue(internalAppStateInfo.State), internalAppStateInfo.Version.Major, internalAppStateInfo.Version.Minor, internalAppStateInfo.Version.Build, internalAppStateInfo.Version.Revision);
			}
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static bool AppWithFingerprintExists(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
	{
		string text = Convert.ToBase64String(fingerprint);
		ULS.SendTraceTag(1836136290u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Checking for package with fingerprint {0} on site {1}", text, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AppWithFingerprintExists - siteId '{0}'", new object[1] { siteId })))
		{
			SqlParameter Exists;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_AppWithFingerprintExists(fingerprint, siteId, out Exists);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			if ((bool)Exists.Value)
			{
				ULS.SendTraceTag(1836136291u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Package exists with fingerprint {0} on site {1}", text, siteId);
				return true;
			}
			ULS.SendTraceTag(1836136292u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Package does not exist with fingerprint {0} on site {1}", text, siteId);
			return false;
		}
	}

	public static void SetDisableAuthority(SqlSession dbSessionWrapper, SPAppDisableAuthority authority, Guid siteId, Guid appInstanceId)
	{
		ULS.SendTraceTag(2376094u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Updating app instance {0} in site {1} to have disable authority flags {2}", appInstanceId, siteId, authority);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetDisableAuthority - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetDisableAuthority((byte)authority, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void UpdateAppInstanceAppWebById(SqlSession dbSessionWrapper, Guid? webId, Guid siteId, Guid appInstanceId)
	{
		ULS.SendTraceTag(791631u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have app web {2}", appInstanceId, siteId, webId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceAppWebUrlById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceAppWebById(webId, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppInstanceSourceInfo(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, Guid sourceInfoId)
	{
		ULS.SendTraceTag(864902u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the new fingerprint of app instance {0} in site {1} to sourceInfo {2}", appInstanceId, siteId, sourceInfoId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstanceFingerprint - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppInstanceSourceInfoId(appInstanceId, sourceInfoId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppWebReadOnlyStatus(SqlSession dbSessionWrapper, Guid siteId, Guid webId, bool newStatus)
	{
		ULS.SendTraceTag(2479388u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting web {0} in site {1} readonly {2}", webId, siteId, newStatus);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppWebReadOnlyStatus - siteId '{0}', webId '{1}'", new object[2] { siteId, webId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppWebReadOnlyStatus(webId, siteId, newStatus);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetTenantAppDataOnAppInstance(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, string tenantAppData)
	{
		ULS.SendTraceTag(1364575u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the TenantAppData of app instance {0} in site {1} to {2}", appInstanceId, siteId, tenantAppData);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetTenantAppDataOnAppInstance - siteId '{0}', appInstanceId '{1}', tenantAppData '{2}'", new object[3] { siteId, appInstanceId, tenantAppData })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetTenantAppDataOnAppInstance(siteId, appInstanceId, tenantAppData);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static bool GetTenantAppDataForInstance(SqlSession dbSessionWrapper, Guid siteId, Guid instanceId, out DateTime? tenantAppDataUpdateTime, out string tenantAppData)
	{
		ULS.SendTraceTag(1364576u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetTenantAppDataForInstallation for instance {0} on site {1}", instanceId, siteId);
		bool flag = false;
		tenantAppDataUpdateTime = null;
		tenantAppData = null;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetTenantAppDataForInstallation - siteId '{0}', instanceId '{1}'", new object[2] { siteId, instanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppDataForInstallation(siteId, instanceId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			flag = dataReader.Read();
			if (flag)
			{
				object obj = dataReader["TenantAppDataUpdateTime"];
				tenantAppDataUpdateTime = ((obj is DBNull) ? ((DateTime?)null) : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
				object obj2 = dataReader["TenantAppData"];
				tenantAppData = ((obj2 is DBNull) ? null : ((string)obj2));
			}
		}
		return flag;
	}

	public static void SetOAuthAppIdOnAppInstance(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, string oauthAppId)
	{
		ULS.SendTraceTag(864903u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the OAuthAppId of app instance {0} in site {1} to {2}", appInstanceId, siteId, oauthAppId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetOAuthAppIdOnAppInstance - siteId '{0}', appInstanceId '{1}', oauthAppId '{2}'", new object[3] { siteId, appInstanceId, oauthAppId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetOAuthAppIdOnAppInstance(appInstanceId, oauthAppId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void AddAppInstanceErrorById(SqlSession dbSessionWrapper, string error, Guid siteId, Guid appInstanceId)
	{
		SPUserEngagement.WriteLog("AppLifeCycleUpdateAppInstanceError");
		ULS.SendTraceTag(2376223u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have error {2}", appInstanceId, siteId, error);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AddAppInstanceErrorById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_AddAppInstanceErrorById(error, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static IEnumerable<string> GetAppInstanceErrorsById(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId)
	{
		ULS.SendTraceTag(2376224u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting error details for app instance {0} in site {1}", appInstanceId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceErrorsById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand cmd = SPStoredProceduresContent.proc_App_GetAppInstanceErrorsById(appInstanceId, siteId);
			using SqlDataReader reader = dbSessionWrapper.ExecuteReader(cmd);
			while (reader.Read())
			{
				yield return (string)reader["ErrorDetails"];
			}
		}
	}

	public static void UpdateAppInstanceRemoteAppUrlById(SqlSession dbSessionWrapper, Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
	{
		string remoteAppUrl2 = ((remoteAppUrl == null) ? null : remoteAppUrl.ToString());
		ULS.SendTraceTag(791632u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have remote app url {2}", appInstanceId, siteId, remoteAppUrl);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceRemoteAppUrlById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceRemoteAppUrlById(remoteAppUrl2, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void UpdateAppInstanceLaunchUrlById(SqlSession dbSessionWrapper, Uri launchUrl, Guid siteId, Guid appInstanceId)
	{
		string launchUrl2 = ((launchUrl == null) ? null : launchUrl.ToString());
		ULS.SendTraceTag(1372384u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have launch url {2}", appInstanceId, siteId, launchUrl);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateLaunchUrlById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceLaunchUrlById(launchUrl2, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void UpdateAppInstanceSettingsPageUrlById(SqlSession dbSessionWrapper, Uri settingsPageUrl, Guid siteId, Guid appInstanceId)
	{
		string settingsPageUrl2 = ((settingsPageUrl == null) ? null : settingsPageUrl.ToString());
		ULS.SendTraceTag(2449414u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have settings url {2}", appInstanceId, siteId, settingsPageUrl);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateSettingsPageUrlById - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceSettingsPageUrlById(settingsPageUrl2, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void UpdateAppInstanceInstallationLocaleId(SqlSession dbSessionWrapper, int lcid, Guid siteId, Guid appInstanceId)
	{
		ULS.SendTraceTag(2470625u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have installation lcid {2}", appInstanceId, siteId, lcid);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceInstallationLocaleId - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceInstallationLocaleById(lcid, appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static SPAppInstance GetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid)
	{
		return GetAppInstance(dbSessionWrapper, webId, siteId, sourceInfoId, lcid, throwIfNotFound: true);
	}

	internal static bool TryGetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid, out SPAppInstance instance)
	{
		instance = GetAppInstance(dbSessionWrapper, webId, siteId, sourceInfoId, lcid, throwIfNotFound: false);
		return instance != null;
	}

	private static SPAppInstance GetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid, bool throwIfNotFound)
	{
		ULS.SendTraceTag(1836136294u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on web {0} on site {1} with sourceInfoId {2}", webId, siteId, sourceInfoId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstance - siteId '{0}', webId '{1}'", new object[2] { siteId, webId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstance(webId, sourceInfoId, lcid, siteId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			SPAppInstance result;
			if (dataReader.Read())
			{
				result = ReadAppInstance(dataReader);
			}
			else
			{
				if (throwIfNotFound)
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite"));
				}
				result = null;
				ULS.SendTraceTag(18118627u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "The App with sourceInfoId '{0}' is not installed on web '{1}' on site '{2}'", sourceInfoId, webId, siteId);
			}
			return result;
		}
	}

	public static SPAppInstance GetAppInstanceById(SqlSession dbSessionWrapper, Guid siteId, Guid webId, Guid instanceId, int lcid)
	{
		ULS.SendTraceTag(140625u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on site {0} with ID {1}", siteId, instanceId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceById - siteId '{0}', webId '{1}'", new object[2] { siteId, webId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstanceById(instanceId, webId, lcid, siteId);
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				if (dataReader.Read())
				{
					return ReadAppInstance(dataReader);
				}
			}
			int returnValue = sPSqlCommand.ReturnValue;
			if (returnValue == 5)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_QueriedWrongWeb"));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			string message = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite");
			ResourceNotFoundException ex = new ResourceNotFoundException(message);
			ex.ErrorInformation.ErrorCode = -2130575143;
			throw new InvalidOperationException(message, ex);
		}
	}

	public static IList<SPAppInstance> GetAppInstancesByIds(SqlSession dbSessionWrapper, Guid siteId, int lcid, Guid[] instanceIds)
	{
		ULS.SendTraceTag(1946505u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instances on site {0} with multiple IDs", siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstancesByIds - siteId '{0}'", new object[1] { siteId })))
		{
			SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids = default(SPStoredProceduresContent.tvpArrayOfGuids);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesByIds(out tvpArrayOfGuids, SiteId: siteId, LCID: lcid);
			foreach (Guid guidValue in instanceIds)
			{
				tvpArrayOfGuids.Add(guidValue);
			}
			IList<SPAppInstance> list = new List<SPAppInstance>(instanceIds.Length);
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				while (dataReader.Read())
				{
					SPAppInstance item = ReadAppInstance(dataReader);
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static bool TryGetAppInstanceBySiteAndAppInstanceId(SqlSession dbSessionWrapper, Guid siteId, Guid instanceId, int lcid, out SPAppInstance instance)
	{
		instance = null;
		ULS.SendTraceTag(1979586u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on site {0} with ID {1}", siteId, instanceId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceBySiteAndAppInstanceId - siteId '{0}'", new object[1] { siteId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstanceBySiteAndAppInstanceId(instanceId, lcid, siteId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			if (!dataReader.Read())
			{
				return false;
			}
			instance = ReadAppInstance(dataReader);
			return true;
		}
	}

	private static SPApp ReadApp(IDataReader reader, string prefix, bool allowNull)
	{
		prefix += "_";
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadApp")))
		{
			object obj = reader[prefix + "PackageFingerprint"];
			if (allowNull && obj is DBNull)
			{
				return null;
			}
			byte[] fingerprint = (byte[])obj;
			Guid productId = (Guid)reader[prefix + "ProductId"];
			int major = (int)reader[prefix + "VersionMajor"];
			int minor = (int)reader[prefix + "VersionMinor"];
			int build = (int)reader[prefix + "VersionBuild"];
			int revision = (int)reader[prefix + "VersionRevision"];
			Version version = new Version(major, minor, build, revision);
			object obj2 = reader[prefix + "AssetId"];
			string assetId = ((obj2 is DBNull) ? null : ((string)obj2));
			bool downloadInvalidated = (bool)reader[prefix + "IsDownloadInvalidated"];
			double downloadProgress = (double)reader[prefix + "DownloadProgress"];
			bool downloadComplete = (bool)reader[prefix + "IsDownloadComplete"];
			DateTime lastDownloadProgressUpdateUtc = (DateTime)reader[prefix + "LastDownloadProgressUpdate"];
			bool updateAvailable = (bool)reader[prefix + "UpdateAvailable"];
			SPAppSource source = (SPAppSource)(byte)reader[prefix + "AppSource"];
			SPAppSourceState sourceState = ConvertDatabaseValueToAppSourceState((byte)reader[prefix + "SourceState"]);
			Guid sourceInfoId = (Guid)reader[prefix + "SourceInfoId"];
			object obj3 = reader[prefix + "ContentMarket"];
			string contentMarket = ((obj3 is DBNull) ? null : ((string)obj3));
			object obj4 = reader[prefix + "TempIconUrl"];
			string tempIconUrl = ((obj4 is DBNull) ? null : ((string)obj4));
			Guid siteId = (Guid)reader[prefix + "SiteId"];
			return new SPApp(fingerprint, siteId, productId, version, assetId, contentMarket, updateAvailable, sourceState, downloadInvalidated, downloadComplete, downloadProgress, sourceInfoId, tempIconUrl, source, lastDownloadProgressUpdateUtc);
		}
	}

	private static string combinePrefix(string prefix, string colName)
	{
		return prefix + "_" + colName;
	}

	private static SPAppInstance ReadAppInstance(IDataReader reader)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadAppInstance")))
		{
			SPApp app = ReadApp(reader, "App", allowNull: false);
			SPApp asyncDownloadApp = ReadApp(reader, "AsyncDownloadApp", allowNull: true);
			string title = (string)reader["Title"];
			object obj = reader["LaunchUrl"];
			Uri launchUrl = ((obj is DBNull) ? null : new Uri((string)obj, UriKind.RelativeOrAbsolute));
			Guid webId = (Guid)reader["WebId"];
			Guid guid = (Guid)reader[combinePrefix("App", "SiteId")];
			SPAppInstanceStatus status = (SPAppInstanceStatus)(byte)reader["Status"];
			object obj2 = reader["RemoteAppUrl"];
			Uri remoteAppUrl = ((obj2 is DBNull) ? null : new Uri((string)obj2));
			object obj3 = reader["AppWebUrl"];
			string text = ((obj3 is DBNull) ? null : ((string)obj3));
			Uri appWebUrl = ((text == null) ? null : new Uri("/" + text, UriKind.Relative));
			Guid id = (Guid)reader["Id"];
			bool inError = (bool)reader["InError"];
			object obj4 = reader["OAuthAppId"];
			string oauthAppId = ((obj4 is DBNull) ? null : ((string)obj4));
			DateTime value = (DateTime)reader["CreationTime"];
			value = DateTime.SpecifyKind(value, DateTimeKind.Utc);
			SPAppJobOperation lastJobOperation = (SPAppJobOperation)(int)reader["LastJobOperation"];
			bool wasLastJobCancelled = (bool)reader["WasLastJobCancelled"];
			bool wasLastJobManuallyCancelled = (bool)reader["WasLastJobManuallyCancelled"];
			bool isIconHosted = (bool)reader["IsIconHosted"];
			object obj5 = reader["PreviousSourceInfoId"];
			Guid previousSourceInfoId = ((!(obj5 is DBNull)) ? ((Guid)reader["PreviousSourceInfoId"]) : Guid.Empty);
			int creatorId = (int)reader["CreatorId"];
			object obj6 = reader["SettingsPageUrl"];
			Uri settingsPageUrl = ((obj6 is DBNull) ? null : new Uri((string)obj6, UriKind.RelativeOrAbsolute));
			object obj7 = reader["InstallationLocale"];
			int installationLCID = (int)obj7;
			SPAppInstance sPAppInstance = new SPAppInstance(title, id, launchUrl, guid, webId, status, remoteAppUrl, appWebUrl, inError, oauthAppId, value, app, asyncDownloadApp, lastJobOperation, wasLastJobCancelled, wasLastJobManuallyCancelled, isIconHosted, previousSourceInfoId, creatorId, settingsPageUrl, installationLCID);
			ULS.SendTraceTag(1836136295u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Have read appInstance {0} with title '{1}' launchurl {2} siteid {3}", sPAppInstance.Id, sPAppInstance.Title, sPAppInstance.LaunchUrl, guid);
			return sPAppInstance;
		}
	}

	public static IList<SPAppInstance> GetAppInstances(SqlSession dbSessionWrapper, Guid webId, Guid siteId, int lcid)
	{
		ULS.SendTraceTag(1836136296u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on web {0} on site {1}", webId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstances - siteId '{0}', webId '{1}'", new object[2] { siteId, webId })))
		{
			using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
			{
				using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstances(webId, lcid, siteId);
				IList<SPAppInstance> list = new List<SPAppInstance>();
				using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
				{
					while (dataReader.Read())
					{
						SPAppInstance item = ReadAppInstance(dataReader);
						list.Add(item);
					}
				}
				return list;
			}
		}
	}

	public static IList<SPAppInstance> GetAppInstancesForDisabledAppByAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList, int lcid, bool getInstancesReadyToDisable)
	{
		using (new SPMonitoredScope("SprocWrappers: proc_App_GetAppInstancesForDisabledAppByAppsList"))
		{
			SPStoredProceduresContent.tvpArrayOfSPApps SPApps;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesForDisabledAppByAppsList(out SPApps, lcid, getInstancesReadyToDisable);
			foreach (AppStateAssetInfo appStateInfo in appStateInfoList)
			{
				SPApps.Add(appStateInfo.Id, ConvertAppStateToDatabaseValue(appStateInfo.State), 1, null, null, null, null);
			}
			IList<SPAppInstance> list = new List<SPAppInstance>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				while (dataReader.Read())
				{
					SPAppInstance item = ReadAppInstance(dataReader);
					list.Add(item);
				}
			}
			return list;
		}
	}

	public static IList<SPAppInstance> GetAppInstancesForApp(SqlSession dbSessionWrapper, Guid siteId, Guid webId, Guid productId, int lcid)
	{
		ULS.SendTraceTag(1050844u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instances on site {0} web {1} for productId {2}", siteId, webId, productId);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesByProductId(productId, webId, lcid, siteId);
		IList<SPAppInstance> list = new List<SPAppInstance>();
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
		{
			while (dataReader.Read())
			{
				SPAppInstance item = ReadAppInstance(dataReader);
				list.Add(item);
			}
		}
		return list;
	}

	public static IList<Tuple<Guid, Guid>> GetOrphanedAppInstances(SqlSession dbSessionWrapper, Guid contentDatabaseId, int lcid)
	{
		ULS.SendTraceTag(2242692u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting orphaned app instances on database {0}", contentDatabaseId);
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetOrphanedAppInstances(lcid);
		IList<Tuple<Guid, Guid>> list = new List<Tuple<Guid, Guid>>();
		using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
		{
			string name = combinePrefix("App", "SiteId");
			while (dataReader.Read())
			{
				Guid item;
				try
				{
					item = (Guid)dataReader[name];
				}
				catch (IndexOutOfRangeException)
				{
					item = (Guid)dataReader["SiteId"];
				}
				Guid item2 = (Guid)dataReader["Id"];
				Tuple<Guid, Guid> item3 = new Tuple<Guid, Guid>(item, item2);
				list.Add(item3);
			}
		}
		ULS.SendTraceTag(2242693u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Found {1} orphaned app instances on database {0}", contentDatabaseId, list.Count);
		return list;
	}

	public static SPApp GetAppAndEnsureSource(SqlSession dbSessionWrapper, Guid siteId, byte[] fingerprint, SPAppSource source, string assetId, string contentMarket, string tempIconUrl)
	{
		string text = Convert.ToBase64String(fingerprint);
		ULS.SendTraceTag(1671651u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app on site {0} with fingerprint {1} and source {2} and assetId {3} and contentMarket {4}", siteId, text, source, assetId ?? "NULL", contentMarket ?? "NULL");
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppAndEnsureSource - siteId '{0}', fingerprint '{1}'", new object[2] { siteId, text })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppAndEnsureSource(fingerprint, (byte)source, contentMarket?.ToUpperInvariant(), assetId, tempIconUrl, siteId);
			SPApp result;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				dataReader.Read();
				result = ReadApp(dataReader, "App", allowNull: false);
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			return result;
		}
	}

	public static SPApp GetAppBySourceInfoId(SqlSession dbSessionWrapper, Guid siteId, Guid sourceInfoId)
	{
		ULS.SendTraceTag(1868234u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app on site {0} with sourceInfoId {1}", siteId, sourceInfoId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppBySourceInfoId - siteId '{0}', sourceInfoId '{1}'", new object[2] { siteId, sourceInfoId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppBySourceInfoId(sourceInfoId, siteId);
			SPApp result;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand))
			{
				if (!dataReader.Read())
				{
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SpecifiedAppDoesNotExist"));
				}
				result = ReadApp(dataReader, "App", allowNull: false);
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			return result;
		}
	}

	public static void FinishTask(SqlSession dbSessionWrapper, SPAppTask databaseTask, bool successful)
	{
		Task task = databaseTask.Task;
		SPUserEngagement.WriteLog("AppLifeCycleFinishTask");
		ULS.SendTraceTag(1836136297u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Calling FinishTask on task {0} of type {4} with success {1} on site {2} in thread {3}", task.DatabaseTaskId, successful, task.SiteId, Thread.CurrentThread.ManagedThreadId, task.GetType().FullName);
		if (databaseTask.Operation == SPAppTaskOperation.Deploy)
		{
			bool flag = !successful && task.Retries == Task.MaxRetries - 1;
			switch (task.GetType().FullName)
			{
			case "Microsoft.SharePoint.Packaging.SPUsercodeSolutionDeploymentGroup":
				if (successful)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskUsercodeSolutionDeploymentRollbackSuccesses, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskUsercodeSolutionDeploymentSuccesses, 1L);
					}
				}
				else if (flag)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskUsercodeSolutionDeploymentRollbackFailures, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskUsercodeSolutionDeploymentFailures, 1L);
					}
				}
				break;
			case "Microsoft.SharePoint.Packaging.SPRemoteWebSiteDeploymentGroup":
				if (successful)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskRemoteWebSiteDeploymentRollbackSuccesses, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskRemoteWebSiteDeploymentSuccesses, 1L);
					}
				}
				else if (flag)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskRemoteWebSiteDeploymentRollbackFailures, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskRemoteWebSiteDeploymentFailures, 1L);
					}
				}
				break;
			case "Microsoft.SharePoint.Packaging.SPDatabaseDeploymentGroup":
				if (successful)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskDatabaseDeploymentRollbackSuccesses, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskDatabaseDeploymentSuccesses, 1L);
					}
				}
				else if (flag)
				{
					if (databaseTask.IsRollback)
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskDatabaseDeploymentRollbackFailures, 1L);
					}
					else
					{
						ULS.PerfmonIncrement(PCID.SPAppTaskDatabaseDeploymentFailures, 1L);
					}
				}
				break;
			}
		}
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: FinishTask - databaseTaskId '{0}'", new object[1] { databaseTask.TaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_FinishTask(task.DatabaseTaskId, successful, task.SiteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 20)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishTaskDoesNotExist"), new object[2] { task.DatabaseTaskId, task.SiteId }));
			}
			if (sPSqlCommand.ReturnValue == 18)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishTaskWithDependencies"), new object[2] { task.DatabaseTaskId, task.SiteId }));
			}
			if (sPSqlCommand.ReturnValue == 19)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishFinishedTask"), new object[2] { task.DatabaseTaskId, task.SiteId }));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static void MarkTaskForRetry(SqlSession dbSessionWrapper, SPAppTask databaseTask)
	{
		Task task = databaseTask.Task;
		ULS.SendTraceTag(791633u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Calling MarkTaskForRetry on task {0} of type {1} on site {2}", task.DatabaseTaskId, task.GetType().FullName, task.SiteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: MarkTaskForRetry - taskId '{0}'", new object[1] { databaseTask.TaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_MarkTaskForRetry(task.DatabaseTaskId, task.SiteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
		}
	}

	public static void RegisterTask(SqlSession dbSessionWrapper, SPAppTask databaseTask, Guid siteId)
	{
		SPAppTaskOperation operation = databaseTask.Operation;
		bool isRollback = databaseTask.IsRollback;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RegisterTask - siteId '{0}', taskId '{1}'", new object[2] { siteId, databaseTask.TaskId })))
		{
			Task task = databaseTask.Task;
			ULS.SendTraceTag(1836136298u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling RegisterTask on task {0} of type {2} on site {1} with operation {3} and IsRollback {4}", task.DatabaseTaskId, siteId, task.GetType().FullName, operation, isRollback);
			SqlParameter TaskId;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RegisterTask(task.JobId, task.GetType().AssemblyQualifiedName, GetBytes(task.GetSerializedTaskState()), task.GetEstimatedDurationMinutes(), siteId, (int)operation, isRollback, task.IsolationKey, out TaskId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			Guid taskId = (Guid)TaskId.Value;
			databaseTask.TaskId = taskId;
			ULS.SendTraceTag(1836136299u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RegisterTask registered task {0} of type {2} on site {1}", task.DatabaseTaskId, siteId, task.GetType());
		}
	}

	public static IEnumerable<SPAppTask> GetAllTasksForJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
	{
		ULS.SendTraceTag(140626u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetAllTasksForJob on job {0} on site {1}", jobId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllTasksForJob - siteId '{0}', jobId '{1}'", new object[2] { siteId, jobId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAllTasksForJob(jobId, siteId);
			List<SPAppTask> list = new List<SPAppTask>();
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
			{
				while (dataReader.Read())
				{
					_ = (Guid)dataReader["JobId"];
					Guid guid = (Guid)dataReader["TaskId"];
					string text = (string)dataReader["TaskType"];
					object obj = dataReader["PulledTime"];
					DateTime? dateTime = ((obj is DBNull) ? ((DateTime?)null) : ((DateTime?)obj));
					object obj2 = dataReader["FinishedTime"];
					DateTime? dateTime2 = ((obj2 is DBNull) ? ((DateTime?)null) : ((DateTime?)obj2));
					int num = (int)dataReader["Retries"];
					bool flag = (bool)dataReader["IsRollback"];
					SPAppTaskOperation sPAppTaskOperation = (SPAppTaskOperation)dataReader["TaskOperation"];
					Guid isolationKey = (Guid)dataReader["IsolationKey"];
					Guid guid2 = (Guid)dataReader["SiteId"];
					Guid guid3 = (Guid)dataReader["WebId"];
					Guid appInstanceId = (Guid)dataReader["InstallationId"];
					Guid guid4 = (Guid)dataReader["SiteSubscriptionId"];
					object obj3 = dataReader["JobCreatorId"];
					int? jobCreatorId = ((obj3 is DBNull) ? ((int?)null) : ((int?)obj3));
					ULS.SendTraceTag(140627u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "GetAllTasks in thread {9} got task {0} in job {1} type {2} pulledTime {3} finishedtime {4} retries {5} operation {6} webid {7} siteid {8} isRollback {10}, siteSubscriptionId {11}", guid, jobId, text, dateTime, dateTime2, num, sPAppTaskOperation, guid3, guid2, Thread.CurrentThread.ManagedThreadId, flag, guid4);
					SPUser sPUser = GetSPUser(siteId, jobCreatorId);
					Task task;
					using (SqlStream taskData = new SqlStream(dataReader, "TaskData", ownsReader: false))
					{
						task = Task.DeserializeTask(jobId, guid, text, taskData, dateTime, dateTime2, num, guid3, guid2, appInstanceId, guid4, isolationKey, sPUser);
					}
					SPAppTask item = new SPAppTask(task, sPAppTaskOperation, flag);
					list.Add(item);
				}
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			return list;
		}
	}

	private static SPUser GetSPUser(Guid siteId, int? jobCreatorId)
	{
		SPUser result = null;
		if (jobCreatorId.HasValue)
		{
			int value = jobCreatorId.Value;
			SPSite sPSite = SPSite.TryGetSiteById(siteId);
			if (sPSite != null)
			{
				using (sPSite)
				{
					result = sPSite.RootWeb.SiteUsers.GetByID(value);
				}
			}
			else
			{
				ULS.SendTraceTag(2397339u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "GetAllTasks: site does not exist, user cannot be found, will run anonymously");
			}
		}
		return result;
	}

	public static List<SPAppJob> GetAllJobsForInstance(SqlSession dbSessionWrapper, Guid instanceId, Guid siteId)
	{
		ULS.SendTraceTag(791635u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetAllJobsForInstance on instance {0} on site {1}", instanceId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllJobsForInstance - siteId '{0}', instanceId '{1}'", new object[2] { siteId, instanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAllJobsForInstallation(instanceId, siteId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			List<SPAppJob> list = new List<SPAppJob>();
			while (dataReader.Read())
			{
				SPAppJob item = ReadJob(dataReader);
				list.Add(item);
			}
			return list;
		}
	}

	public static SPAppJob GetJobById(SqlSession dbSessionWrapper, Guid appInstanceId, Guid jobId, Guid siteId)
	{
		ULS.SendTraceTag(1115529u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetJobById on job {0} on site {1} for instance {2}", jobId, siteId, appInstanceId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetJobById - siteId '{0}', job '{1}', instance '{2}'", new object[3] { siteId, jobId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetJobById(jobId, siteId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			if (dataReader.Read())
			{
				SPAppJob sPAppJob = ReadJob(dataReader);
				if (sPAppJob.InstallationId != appInstanceId)
				{
					ULS.SendTraceTag(1115530u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Found job {0} on site {1}; but the specified instance was {2}, and the real instance was {3}. Will throw as if it were not found.", jobId, siteId, appInstanceId, sPAppJob.InstallationId);
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_JobDoesNotExist"), new object[2] { jobId, appInstanceId }));
				}
				return sPAppJob;
			}
			ULS.SendTraceTag(1115531u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Did not find job {0} on site {1} for instance {2}", jobId, siteId, appInstanceId);
			throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_JobDoesNotExist"), new object[2] { jobId, appInstanceId }));
		}
	}

	private static SPAppJob ReadJob(IDataReader reader)
	{
		SPAppJobOperation operation = (SPAppJobOperation)reader["Operation"];
		Guid siteId = (Guid)reader["SiteId"];
		Guid installationId = (Guid)reader["InstallationId"];
		Guid jobId = (Guid)reader["Id"];
		return new SPAppJob(jobId, installationId, siteId, operation);
	}

	public static void GetProgress(SqlSession dbSessionWrapper, SPAppJob job, out int tasksCompleted, out int totalTasks)
	{
		ULS.SendTraceTag(1836136300u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetProgress on job {0} for installation {1} on site {2}", job.Id, job.InstallationId, job.SiteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetProgress - siteId '{0}', jobId '{1}'", new object[2] { job.SiteId, job.Id })))
		{
			SqlParameter TotalTasks;
			SqlParameter TasksCompleted;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetProgress(job.Id, out TotalTasks, job.SiteId, out TasksCompleted);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			tasksCompleted = (int)TasksCompleted.Value;
			totalTasks = (int)TotalTasks.Value;
			ULS.SendTraceTag(1836136301u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "GetProgress on job {0} for installation {1} on site {2} returned {3}/{4}", job.Id, job.InstallationId, job.SiteId, tasksCompleted, totalTasks);
		}
	}

	public static void RegisterDependency(SqlSession dbSessionWrapper, SPAppTask task, SPAppTask dependsOnTask, Guid siteId)
	{
		ULS.SendTraceTag(1836136302u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Registering dependency from task {0} of type {3} to task {1} of type {4} on site {2}", task.TaskId, dependsOnTask.TaskId, siteId, task.Task.GetType().FullName, dependsOnTask.Task.GetType().FullName);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RegisterDependency - siteId '{0}', taskId '{1}'", new object[2] { siteId, task.TaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RegisterDependency(task.TaskId, dependsOnTask.TaskId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppInstallationProperty(SqlSession dbSessionWrapper, Task task, string key, string value)
	{
		ULS.SendTraceTag(1836136303u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting or overwriting task {0} of type {4} on site {3} property[{1}] = {2}", task.DatabaseTaskId, key, value, task.SiteId, task.GetType().FullName);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstallationProperty - databaseTaskId '{0}'", new object[1] { task.DatabaseTaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppInstallationProperty(task.AppInstanceId, task.GetType().FullName, key, value, task.IsolationKey, task.SiteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static bool TryGetAppInstallationProperty(SqlSession dbSessionWrapper, Task task, string key, out string returnValue)
	{
		ULS.SendTraceTag(1836136304u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting task {0} of type {3} on site {2} property[{1}]", task.DatabaseTaskId, key, task.SiteId, task.GetType().FullName);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: TryGetAppInstallationProperty - databaseTaskId '{0}'", new object[1] { task.DatabaseTaskId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstallationProperty(task.AppInstanceId, task.GetType().FullName, key, task.IsolationKey, task.SiteId);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			if (dataReader.Read())
			{
				object obj = dataReader["Value"];
				string text = ((obj is DBNull) ? null : ((string)obj));
				ULS.SendTraceTag(1836136305u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Got task {0} of type {4} on site {2} property[{1}] = {3}", task.DatabaseTaskId, key, task.SiteId, (text == null) ? "<null>" : text, task.GetType().FullName);
				returnValue = text;
				return true;
			}
			ULS.SendTraceTag(1836136306u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Property '{0}' was null for task {1} of type {2}. Its job ID is {3} and its installation ID is {4}.", key, task.DatabaseTaskId, task.GetType().FullName, task.JobId, task.AppInstanceId);
			returnValue = null;
			return false;
		}
	}

	public static bool PeekIfWorkExists(SqlSession dbSessionWrapper)
	{
		ULS.SendTraceTag(1861402u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling PeekIfWorkExists in thread {0}", Thread.CurrentThread.ManagedThreadId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: PeekIfWorkExists - ThreadId '{0}'", new object[1] { Thread.CurrentThread.ManagedThreadId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_PeekIfWorkExists();
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				return false;
			}
			return true;
		}
	}

	public static bool TryPullTask(SqlSession dbSessionWrapper, out SPAppTask returnTask)
	{
		ULS.SendTraceTag(1836136307u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling Pulltask in thread {0}", Thread.CurrentThread.ManagedThreadId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: TryPullTask - ThreadId '{0}'", new object[1] { Thread.CurrentThread.ManagedThreadId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_PullTask(Environment.MachineName);
			bool result;
			using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess))
			{
				if (dataReader.Read())
				{
					Guid guid = (Guid)dataReader["JobId"];
					Guid guid2 = (Guid)dataReader["TaskId"];
					string text = (string)dataReader["TaskType"];
					object obj = dataReader["PulledTime"];
					DateTime? dateTime = (DateTime?)obj;
					_ = dataReader["FinishedTime"];
					DateTime? dateTime2 = null;
					int num = (int)dataReader["Retries"];
					bool flag = (bool)dataReader["IsRollback"];
					SPAppTaskOperation sPAppTaskOperation = (SPAppTaskOperation)dataReader["TaskOperation"];
					Guid isolationKey = (Guid)dataReader["IsolationKey"];
					Guid guid3 = (Guid)dataReader["SiteId"];
					Guid guid4 = (Guid)dataReader["WebId"];
					Guid appInstanceId = (Guid)dataReader["InstallationId"];
					Guid guid5 = (Guid)dataReader["SiteSubscriptionId"];
					object obj2 = dataReader["JobCreatorId"];
					int? jobCreatorId = ((obj2 is DBNull) ? ((int?)null) : ((int?)obj2));
					ULS.SendTraceTag(1836136308u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "PullTask in thread {9} got task {0} in job {1} type {2} pulledTime {3} finishedtime {4} retries {5} operation {6} webid {7} siteid {8}, isRollback {10}, siteSubscriptionId {11}", guid2, guid, text, dateTime, dateTime2, num, sPAppTaskOperation, guid4, guid3, Thread.CurrentThread.ManagedThreadId, flag, guid5);
					SPUser sPUser = GetSPUser(guid3, jobCreatorId);
					Task task;
					using (SqlStream taskData = new SqlStream(dataReader, "TaskData", ownsReader: false))
					{
						task = Task.DeserializeTask(guid, guid2, text, taskData, dateTime, dateTime2, num, guid4, guid3, appInstanceId, guid5, isolationKey, sPUser);
					}
					returnTask = new SPAppTask(task, sPAppTaskOperation, flag);
					result = true;
				}
				else
				{
					returnTask = null;
					result = false;
				}
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			return result;
		}
	}

	internal static Stream GetAppIcon(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, byte[] fingerprint, out IconFormat format)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppIcon - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetRuntimeIcon(siteId, appInstanceId, fingerprint);
			IDataReader dataReader = null;
			try
			{
				dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand, CommandBehavior.SequentialAccess);
				if (dataReader.Read())
				{
					ULS.SendTraceTag(2109972u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found icon for instance {0} on site {1}", appInstanceId, siteId);
					format = (IconFormat)dataReader["IconFormat"];
					SqlStream result = new SqlStream(dataReader, "Icon", ownsReader: true);
					dataReader = null;
					return result;
				}
				ULS.SendTraceTag(2109973u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Did not find icon for instance {0} on site {1}", appInstanceId, siteId);
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoIconForInstance"));
			}
			finally
			{
				dataReader?.Dispose();
			}
		}
	}

	public static void AddAppRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, IconFormat format, Stream icon, byte[] fingerprint, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AddAppRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_AddRuntimeIcon(siteId, iconId, appInstanceId, GetBytes(icon), (byte)format, fingerprint);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void RemoveAppRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RemoveRuntimeIcon(siteId, iconId, appInstanceId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void RemoveInactiveRuntimeIcons(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveInactiveRuntimeIcons - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RemoveInactiveRuntimeIcons(siteId, appInstanceId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void ActivateRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ActivateRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_ActivateRuntimeIcon(siteId, appInstanceId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetRuntimeIconActive(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetRuntimeIconActive - siteId '{0}', appInstanceId '{1}', iconId '{2}'", new object[3] { siteId, appInstanceId, iconId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetRuntimeIconActive(siteId, iconId, appInstanceId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppRuntimeSubstitutionString(SqlSession dbSessionWrapper, Guid appInstanceId, string key, string value, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeSubstitutionString - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeSubstitutionString(appInstanceId, key, value, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppRuntimeSubstitutionWebId(SqlSession dbSessionWrapper, Guid appInstanceId, string key, Guid webIdValue, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeSubstitutionWebId - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeSubstitutionWebId(appInstanceId, key, webIdValue, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppRuntimeMetadataInstalled(SqlSession dbSessionWrapper, Guid appInstanceId, bool installed, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeMetadataInstalled - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeMetadataInstalled(appInstanceId, installed, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void SetAppRuntimeMetadataIsKilled(SqlSession dbSessionWrapper, Guid appInstanceId, bool isKilled, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeMetadataIsKilled - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeMetadataIsKilled(appInstanceId, isKilled, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void EnsureAppRuntimeMetadata(SqlSession dbSessionWrapper, Guid appInstanceId, string oauthAppId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: EnsureAppRuntimeMetadata - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_EnsureAppRuntimeMetadata(appInstanceId, oauthAppId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static void RemoveAppRuntimeMetadata(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppRuntimeMetadata - siteId '{0}', appInstanceId '{1}'", new object[2] { siteId, appInstanceId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_RemoveAppRuntimeMetadata(appInstanceId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	internal static Dictionary<Guid, string> GetAssetIdsFromProductIds(SqlSession dbSessionWrapper, IEnumerable<Guid> productIds)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAssetIdsFromProductIds")))
		{
			SPStoredProceduresContent.tvpArrayOfGuids ProductIds;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAssetIdsFromProductIds(out ProductIds);
			foreach (Guid productId in productIds)
			{
				ProductIds.Add(productId);
			}
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			while (dataReader.Read())
			{
				Guid guid = (Guid)dataReader["ProductId"];
				object obj = dataReader["AssetId"];
				string value = ((obj is DBNull) ? null : ((string)obj));
				if (!dictionary.ContainsKey(guid))
				{
					dictionary.Add(guid, value);
					continue;
				}
				if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(dictionary[guid]))
				{
					dictionary[guid] = value;
					continue;
				}
				ULS.SendTraceTag(2470596u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Duplicate entries of AssetIds corresponding to ProductId {0}", guid);
			}
			return dictionary;
		}
	}

	internal static void SetAsyncDownloadAppForAppInstance(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, Guid appSourceInfoId)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAsyncDownloadAppForAppInstance")))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAsyncDownloadAppForAppInstance(appInstanceId, appSourceInfoId, siteId);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	internal static void GetInstalledAppInstanceIdsAndWebIdsForSite(SqlSession dbSessionWrapper, Guid siteId, out List<Guid> instanceIds, out List<Guid> webIds)
	{
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllAppInstanceIdsForSite")))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetInstalledAppInstanceIdsForEntireSiteCollection(siteId);
			instanceIds = new List<Guid>(4);
			webIds = new List<Guid>(4);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			while (dataReader.Read())
			{
				Guid item = (Guid)dataReader["Id"];
				Guid item2 = (Guid)dataReader["WebId"];
				instanceIds.Add(item);
				webIds.Add(item2);
			}
		}
	}

	public static void SetAppDatabaseMetadata(SqlSession dbSessionWrapper, Guid appInstallationId, string databaseName, Guid referenceId, string targetAppId, Guid siteId, SPAppSource source)
	{
		ULS.SendTraceTag(1353350u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting or overwriting App database metadata with siteId '{4}' appInstallationId '{0}' databaseName '{1}' referenceId '{2}' targetAppId '{3}'", appInstallationId, databaseName, referenceId, targetAppId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppDatabaseMetadata - appInstallationId '{0}'", new object[1] { appInstallationId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppDatabaseMetadata(appInstallationId, databaseName, referenceId, targetAppId, siteId, (byte)source);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
		}
	}

	public static IList<Tuple<Guid, string, Guid, string>> GetAppDatabaseMetadata(SqlSession dbSessionWrapper, string oauthAppId, Guid siteId, int principalFlags)
	{
		ULS.SendTraceTag(2488209u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting App database metadata with siteId '{1}' AppPrincipalId '{0}', flags: {2}", oauthAppId, siteId, principalFlags);
		IList<Tuple<Guid, string, Guid, string>> list = new List<Tuple<Guid, string, Guid, string>>(1);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppDatabaseMetadata - AppPrincipalId '{0}'", new object[1] { oauthAppId })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppDatabaseMetadataByAppPrincipal(oauthAppId, siteId, principalFlags);
			using SqlDataReader sqlDataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				list.Add(new Tuple<Guid, string, Guid, string>((Guid)sqlDataReader["Id"], (string)sqlDataReader["DatabaseName"], (Guid)sqlDataReader["ReferenceId"], (string)sqlDataReader["TargetAppId"]));
			}
		}
		ULS.SendTraceTag(2488210u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Call returned {0} entries.", list.Count);
		return list;
	}

	public static bool SetAppInstallationQuotaCounterState(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, int status)
	{
		ULS.SendTraceTag(2144387u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting App InstanceId {0} and site {1}, with Quota Management Status {2}", appInstanceId, siteId, status);
		bool result = false;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstallationQuotaCounterState - appInstanceId '{0}', siteId '{1}', NewStatus '{2}'", new object[3] { appInstanceId, siteId, status })))
		{
			Guid? siteId2 = siteId;
			SqlParameter TransitionStatus;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_SetAppInstallationQuotaCounterState(appInstanceId, siteId2, (byte)status, out TransitionStatus);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			int returnValue = sPSqlCommand.ReturnValue;
			if (returnValue == 7)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist"));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			switch ((int)TransitionStatus.Value)
			{
			case 1:
				result = false;
				break;
			case 0:
				result = true;
				break;
			case 2:
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstateQuotaManagementStatusChangeNotAllowed"));
			}
			ULS.SendTraceTag(2144388u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting App InstanceId {0} and site {1}, with Quota Management Status {2}", appInstanceId, siteId, status);
			return result;
		}
	}

	public static byte GetAppInstallationQuotaCounterState(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
	{
		ULS.SendTraceTag(2144389u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting App InstanceId {0} and site {1}", appInstanceId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstallationQuotaCounterState - appInstanceId '{0}', siteId '{1}''", new object[2] { appInstanceId, siteId })))
		{
			Guid? siteId2 = siteId;
			SqlParameter Status;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetAppInstallationQuotaCounterState(appInstanceId, siteId2, out Status);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			int returnValue = sPSqlCommand.ReturnValue;
			if (returnValue == 7)
			{
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist"));
			}
			HandleGenericReturnCodes(sPSqlCommand.ReturnValue);
			if (Status.Value.Equals(DBNull.Value))
			{
				return 0;
			}
			return (byte)Status.Value;
		}
	}

	internal static Dictionary<Guid, int> GetSiteSubscriptionAppsQuotaCountMap(SqlSession dbSessionWrapper)
	{
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetSiteSubscriptionAppsQuotaCountMap")))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_Get_SiteSubscription_AppsQuotaCount_Catalog();
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			while (dataReader.Read())
			{
				Guid key = (Guid)dataReader["SiteSubscriptionId"];
				int value = (int)dataReader["CountInstances"];
				dictionary.Add(key, value);
			}
			return dictionary;
		}
	}

	public static void RemoveAppInstancePerms(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, Guid webId, string appPrincipalId)
	{
		ULS.SendTraceTag(2196556u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removing app's permission for app instance '{0}' in web '{1}' site '{2}'.", appInstanceId, webId, siteId);
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppInstancePerms - appInstanceId '{0}'", new object[1] { appInstanceId })))
		{
			SqlParameter AllPermsRemoved;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecRemoveAppInstancePerms(siteId, appInstanceId, out AllPermsRemoved);
			dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
			if (AllPermsRemoved.Value is bool)
			{
				if ((bool)AllPermsRemoved.Value)
				{
					ULS.SendTraceTag(2196558u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} in site {1} has been removed.", appPrincipalId, siteId);
				}
				else
				{
					ULS.SendTraceTag(2196559u, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} in web {1} of site {2} has been removed.", appPrincipalId, webId, siteId);
				}
			}
		}
	}

	internal static void CommitAppResources(SqlSession dbSessionWrapper, Guid siteId, byte[] packageFingerprint, IEnumerable<AppResourceEntry> appResourceEntries)
	{
		ULS.SendTraceTag(1410640u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Committing App Resources with siteId '{0}' packageFingerPrint '{1}'", siteId, packageFingerprint);
		SPStoredProceduresContent.tvpAppResourceEntries AppResources;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_CommitAppResources(siteId, packageFingerprint, out AppResources);
		foreach (AppResourceEntry appResourceEntry in appResourceEntries)
		{
			AppResources.Add(appResourceEntry.LanguageCultureId, appResourceEntry.Name, appResourceEntry.Value);
		}
		dbSessionWrapper.ExecuteNonQuery(sPSqlCommand);
	}

	private static byte ConvertAppStateToDatabaseValue(AppState appState)
	{
		return appState switch
		{
			AppState.Killed => 0, 
			AppState.OK => 1, 
			AppState.Withdrawn => 2, 
			AppState.Flagged => 3, 
			AppState.Undefined => byte.MaxValue, 
			_ => 1, 
		};
	}

	private static SPAppSourceState ConvertDatabaseValueToAppSourceState(int appStateInt)
	{
		return appStateInt switch
		{
			0 => SPAppSourceState.Revoked, 
			1 => SPAppSourceState.OK, 
			2 => SPAppSourceState.Withdrawn, 
			3 => SPAppSourceState.Flagged, 
			255 => SPAppSourceState.Removed, 
			254 => SPAppSourceState.UpgradeImmediately, 
			_ => throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InvalidAppSourceState")), 
		};
	}

	private static byte[] GetSubscriptionIdAsByteArray(Guid subscriptionId)
	{
		byte[] result = null;
		if (subscriptionId != Guid.Empty)
		{
			result = subscriptionId.ToByteArray();
		}
		return result;
	}

	public static Dictionary<string, TenantAppRecord> GetTenantAppInfo(SqlSession dbSessionWrapper, SPSite corpSite, SPWeb currentWeb, int lcid, bool onlyUIVisibleApps, out uint hash)
	{
		hash = 0u;
		Dictionary<string, TenantAppRecord> dictionary = new Dictionary<string, TenantAppRecord>();
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "tenantappinfo.ashx: Try to retrieve tenant app info siteId '{0}'", new object[1] { corpSite.ID })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppInfo(corpSite.ID, corpSite.RootWeb.ID, lcid);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
			while (dataReader.Read())
			{
				Guid key = (Guid)dataReader["AppInstallationId"];
				string a = ((dataReader["ValueKey"] is DBNull) ? null : ((string)dataReader["ValueKey"]));
				if (string.Equals(a, "remoteAppUrl", StringComparison.Ordinal))
				{
					string text = ((dataReader["ValueString"] is DBNull) ? null : ((string)dataReader["ValueString"]));
					if (text != null)
					{
						dictionary2[key] = text;
					}
				}
			}
			dataReader.NextResult();
			while (dataReader.Read())
			{
				TenantAppRecord tenantAppRecord = ReadTenantAppRecord(dataReader, corpSite.RootWeb, currentWeb, dictionary2);
				if (!onlyUIVisibleApps || IsUIVisible(tenantAppRecord.Status))
				{
					SPTenantAppInstanceData sPTenantAppInstanceData = null;
					try
					{
						sPTenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(tenantAppRecord.TenantAppData);
					}
					catch (SerializationException)
					{
						ULS.SendTraceTag(1435106u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to deserialize tenant app data: {0} for app: {1}.  This app will be skipped.", tenantAppRecord.TenantAppData, tenantAppRecord.Id);
						continue;
					}
					string key2 = tenantAppRecord.Id.ToString("D");
					hash ^= tenantAppRecord.Hash;
					if (AppliesToThisWeb(sPTenantAppInstanceData, currentWeb))
					{
						dictionary[key2] = tenantAppRecord;
					}
				}
			}
			dataReader.NextResult();
			Dictionary<string, TenantAppCustomAction> dictionary3 = new Dictionary<string, TenantAppCustomAction>();
			while (dataReader.Read())
			{
				Guid appId = (Guid)dataReader["AppInstallationId"];
				if (dictionary.ContainsKey(appId.ToString("D")))
				{
					TenantAppRecord tenantAppRecord2 = dictionary[appId.ToString("D")];
					TenantAppCustomAction tenantAppCustomAction = new TenantAppCustomAction();
					tenantAppCustomAction.AppId = appId;
					tenantAppCustomAction.Xml = ((dataReader["CustomActionXml"] is DBNull) ? null : ((string)dataReader["CustomActionXml"]));
					tenantAppCustomAction.Id = (Guid)dataReader["CustomActionId"];
					if (tenantAppRecord2.CustomActions == null)
					{
						tenantAppRecord2.CustomActions = new List<TenantAppCustomAction>();
					}
					if (!dictionary3.ContainsKey(tenantAppCustomAction.Id.ToString("D")))
					{
						tenantAppRecord2.CustomActions.Add(tenantAppCustomAction);
						dictionary3[tenantAppCustomAction.Id.ToString("D")] = tenantAppCustomAction;
					}
				}
			}
		}
		hash = AddVersionToTenantAppHash(hash);
		return dictionary;
	}

	internal static uint GetTenantAppEtagInfo(SqlSession dbSessionWrapper, SPSite corpSite, bool onlyUIVisibleApps)
	{
		uint num = 0u;
		using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Retrieve tenant app etag from site '{0}'", new object[1] { corpSite.ID })))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppEtagInfo(corpSite.RootWeb.ID, corpSite.ID);
			using IDataReader dataReader = dbSessionWrapper.ExecuteReader(sPSqlCommand);
			while (dataReader.Read())
			{
				uint num2 = Convert.ToUInt32(dataReader["Status"], CultureInfo.InvariantCulture);
				SPAppInstanceStatus status = (SPAppInstanceStatus)num2;
				if (!onlyUIVisibleApps || IsUIVisible(status))
				{
					Guid id = (Guid)dataReader["AppInstallationId"];
					uint major = Convert.ToUInt32(dataReader["VersionMajor"], CultureInfo.InvariantCulture);
					uint minor = Convert.ToUInt32(dataReader["VersionMinor"], CultureInfo.InvariantCulture);
					uint build = Convert.ToUInt32(dataReader["VersionBuild"], CultureInfo.InvariantCulture);
					uint revision = Convert.ToUInt32(dataReader["VersionRevision"], CultureInfo.InvariantCulture);
					object obj = dataReader["TenantAppDataUpdateTime"];
					DateTime updateTime = ((obj is DBNull) ? DateTime.MinValue : ((DateTime)obj));
					num ^= GetHashForTenantApp(id, major, minor, build, revision, updateTime, num2);
				}
			}
			ULS.SendTraceTag(1435137u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "calculated new tenantapp etag: {0} for coporate gallery site {1}.", num.ToString(CultureInfo.InvariantCulture), corpSite.ID);
		}
		return AddVersionToTenantAppHash(num);
	}

	private static uint AddVersionToTenantAppHash(uint hash)
	{
		return hash ^ (uint)SPVersion.FullBuildVersion.GetHashCode();
	}

	private static uint GetHashForTenantApp(Guid id, uint major, uint minor, uint build, uint revision, DateTime updateTime, uint status)
	{
		return (uint)id.GetHashCode() ^ major ^ minor ^ build ^ revision ^ (uint)updateTime.GetHashCode() ^ status;
	}

	private static TenantAppRecord ReadTenantAppRecord(IDataReader reader, SPWeb tenantAppWeb, SPWeb currentWeb, Dictionary<Guid, string> remoteAppUrlTokens)
	{
		TenantAppRecord tenantAppRecord = new TenantAppRecord();
		tenantAppRecord.Id = (Guid)reader["AppInstallationId"];
		object obj = reader["CreationTime"];
		tenantAppRecord.CreationTime = ((obj is DBNull) ? ((DateTime?)null) : ((DateTime?)obj));
		object obj2 = reader["InError"];
		tenantAppRecord.InError = ((obj2 is DBNull) ? ((bool?)null) : ((bool?)obj2));
		tenantAppRecord.LaunchUrl = ((reader["LaunchUrl"] is DBNull) ? null : ((string)reader["LaunchUrl"]));
		tenantAppRecord.RemoteAppUrl = (remoteAppUrlTokens.ContainsKey(tenantAppRecord.Id) ? remoteAppUrlTokens[tenantAppRecord.Id] : null);
		tenantAppRecord.OAuthId = ((reader["OAuthAppId"] is DBNull) ? null : ((string)reader["OAuthAppId"]));
		SPAppInstanceStatus sPAppInstanceStatus = (tenantAppRecord.Status = (SPAppInstanceStatus)(byte)reader["Status"]);
		tenantAppRecord.Title = ((reader["Title"] is DBNull) ? null : ((string)reader["Title"]));
		tenantAppRecord.ProductId = (Guid)reader["ProductId"];
		tenantAppRecord.TenantAppData = ((reader["TenantAppData"] is DBNull) ? null : ((string)reader["TenantAppData"]));
		object obj3 = reader["TenantAppDataUpdateTime"];
		tenantAppRecord.TenantAppDataUpdateTime = ((obj3 is DBNull) ? ((DateTime?)null) : ((DateTime?)obj3));
		uint major = (tenantAppRecord.MajorVersion = Convert.ToUInt32(reader["VersionMajor"], CultureInfo.InvariantCulture));
		uint minor = (tenantAppRecord.MinorVersion = Convert.ToUInt32(reader["VersionMinor"], CultureInfo.InvariantCulture));
		uint build = (tenantAppRecord.BuildVersion = Convert.ToUInt32(reader["VersionBuild"], CultureInfo.InvariantCulture));
		uint revision = (tenantAppRecord.RevisionVersion = Convert.ToUInt32(reader["VersionRevision"], CultureInfo.InvariantCulture));
		tenantAppRecord.Source = Convert.ToUInt32(reader["AppSource"], CultureInfo.InvariantCulture);
		tenantAppRecord.ContentMarket = ((reader["ContentMarket"] is DBNull) ? null : ((string)reader["ContentMarket"]));
		tenantAppRecord.AssetId = ((reader["AssetId"] is DBNull) ? null : ((string)reader["AssetId"]));
		tenantAppRecord.Hash = GetHashForTenantApp(tenantAppRecord.Id, major, minor, build, revision, (!tenantAppRecord.TenantAppDataUpdateTime.HasValue) ? DateTime.MinValue : tenantAppRecord.TenantAppDataUpdateTime.Value, Convert.ToUInt32(sPAppInstanceStatus, CultureInfo.InvariantCulture));
		string text = ((reader["TempIconUrl"] is DBNull) ? null : ((string)reader["TempIconUrl"]));
		byte[] fingerprint = (tenantAppRecord.PackageFingerprint = (byte[])reader["PackageFingerprint"]);
		if (Convert.ToBoolean(reader["IsIconHosted"], CultureInfo.InvariantCulture) && sPAppInstanceStatus == SPAppInstanceStatus.Installed)
		{
			tenantAppRecord.AbsoluteIconUrl = SPUtility.GetWebLayoutsFolder(currentWeb) + SPAppInstance.GenerateRelativeIconUrl(tenantAppRecord.Id, fingerprint) + "&TenantApp=1";
		}
		else if (text != null)
		{
			tenantAppRecord.AbsoluteIconUrl = text;
		}
		else
		{
			tenantAppRecord.AbsoluteIconUrl = null;
		}
		string text2 = ((reader["AppWebUrl"] is DBNull) ? null : ((string)reader["AppWebUrl"]));
		string text3 = ((reader["AppWebDomainId"] is DBNull) ? null : ((string)reader["AppWebDomainId"]));
		if (text2 != null && !string.IsNullOrEmpty(text3))
		{
			tenantAppRecord.AppWebFullUrl = tenantAppWeb.Site.BuildFullAppWebUrl(text3, "/" + text2);
		}
		tenantAppRecord.IconFallbackUrlAbsolute = text;
		return tenantAppRecord;
	}

	private static bool AppliesToThisWeb(SPTenantAppInstanceData tenantAppInstanceData, SPWeb web)
	{
		string url = web.Site.Url;
		string templateName = SPTenantAppInstanceData.CombineWebTemplateName(web.WebTemplateId, web.Configuration);
		string empty = string.Empty;
		empty = web.Site.ServerRelativePath.DecodedUrl;
		Guid iD = web.Site.ID;
		return tenantAppInstanceData.ShouldApplyTo(empty, url, iD, templateName);
	}

	private static bool IsUIVisible(SPAppInstanceStatus status)
	{
		return status == SPAppInstanceStatus.Installed || status == SPAppInstanceStatus.Disabled || status == SPAppInstanceStatus.Disabling || status == SPAppInstanceStatus.SecretRolling;
	}
}
