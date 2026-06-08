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

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006F1 RID: 1777
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SprocWrappers
	{
		// Token: 0x06004517 RID: 17687 RVA: 0x00221048 File Offset: 0x0021F248
		private static void HandleGenericReturnCodes(int returnValue)
		{
			if (returnValue != 11)
			{
				return;
			}
			throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppLockDeadlock", new object[0]));
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00221078 File Offset: 0x0021F278
		public static SPApp CreateApp(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId, Guid productId, Version version, string title, string contentMarket, string assetId, SPAppSource source, string tempIconUrl)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCreateApp", null);
			ULS.SendTraceTag(1836136241U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating App from Source '{2}', ContentMarket '{3}' with fingerprint {0} to site {1}.", new object[]
			{
				Convert.ToBase64String(fingerprint),
				siteId,
				source,
				contentMarket
			});
			SPApp spapp2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateApp - siteId '{0}', productId '{1}'", new object[] { siteId, productId })))
			{
				Guid? guid = new Guid?(siteId);
				Guid? guid2 = new Guid?(productId);
				int? num = new int?(version.Major);
				int? num2 = new int?(version.Minor);
				int? num3 = new int?(version.Build);
				int? num4 = new int?(version.Revision);
				string text = ((contentMarket == null) ? null : contentMarket.ToUpperInvariant());
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CreateApp(fingerprint, guid2, num, num2, num3, num4, title, new byte?((byte)source), text, assetId, tempIconUrl, guid))
				{
					SPApp spapp = null;
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						if (flag)
						{
							spapp = SprocWrappers.ReadApp(dataReader, "App", false);
						}
					}
					if (spsqlCommand.ReturnValue == 17)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_ProductVersionAlreadyExists", new object[0]));
					}
					spapp2 = spapp;
				}
			}
			return spapp2;
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00221210 File Offset: 0x0021F410
		public static void CommitPackage(SqlSession dbSessionWrapper, byte[] fingerprint, Stream appData, Guid siteId, string title, string titleToken, Stream appManifestStream)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCommitPackage", null);
			ULS.SendTraceTag(1372380U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Committing package with fingerprint {0} and data length {1} to site {2}.", new object[]
			{
				Convert.ToBase64String(fingerprint),
				appData.Length,
				siteId
			});
			SprocWrappers.WritePackageStream(dbSessionWrapper, appData, fingerprint, siteId);
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitPackage - siteId '{0}'", new object[] { siteId })))
			{
				Guid? guid = new Guid?(siteId);
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CommitPackage(fingerprint, title, titleToken, SprocWrappers.GetBytes(appManifestStream), guid))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x002212F4 File Offset: 0x0021F4F4
		private static void WritePackageStream(SqlSession dbSessionWrapper, Stream packageStream, byte[] fingerprint, Guid siteId)
		{
			int num = 0;
			long num2 = packageStream.Length;
			do
			{
				Guid? guid = new Guid?(siteId);
				SPStoredProceduresContent.tvpStreamData tvpStreamData;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_WritePackageStream(fingerprint, out tvpStreamData, guid))
				{
					int num3 = 0;
					int num4;
					do
					{
						byte[] array = new byte[64320];
						num4 = packageStream.Read(array, 0, array.Length);
						Array.Resize<byte>(ref array, num4);
						tvpStreamData.Add(null, array, new long?((long)num), new long?((long)num4), null);
						num += num4;
						num3 += num4;
						num2 -= (long)num4;
					}
					while (num4 > 0 && num3 < SPCoordinatedStreamBufferFactory.LargestMemoryBufferedFile && num2 > 0L);
					ULS.SendTraceTag(2402500U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Writing {0} bytes to database for app with fingerprint {1}", new object[]
					{
						num3,
						Convert.ToBase64String(fingerprint)
					});
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
			while (num2 > 0L);
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x002213FC File Offset: 0x0021F5FC
		public static void UpdateDownloadProgress(SqlSession dbSessionWrapper, byte[] fingerprint, double progress, Guid siteId)
		{
			ULS.SendTraceTag(1372381U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating download progress for package with fingerprint {0} on site {1} to {2}.", new object[]
			{
				Convert.ToBase64String(fingerprint),
				siteId,
				progress
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitPackage - siteId '{0}'", new object[] { siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateDownloadProgress(fingerprint, new double?(progress), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x002214BC File Offset: 0x0021F6BC
		public static void CheckForExpiredDownloads(SqlSession dbSessionWrapper)
		{
			ULS.SendTraceTag(1372382U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Checking for expired App downloads.");
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CheckForExpiredDownloads", new object[0])))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CheckForExpiredDownloads())
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x0022154C File Offset: 0x0021F74C
		public static void InvalidatePackage(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
		{
			ULS.SendTraceTag(1372383U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Invalidating package with fingerprint {0} on site {1}.", new object[]
			{
				Convert.ToBase64String(fingerprint),
				siteId
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: InvalidatePackage - siteId '{0}'", new object[] { siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_InvalidatePackage(fingerprint, new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x00221600 File Offset: 0x0021F800
		private static byte[] GetBytes(Stream s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				s.CopyTo(memoryStream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x00221640 File Offset: 0x0021F840
		public static Guid CreateAppInstance(SqlSession dbSessionWrapper, byte[] packageFingerprint, Guid webId, Guid siteId, Guid siteSubscriptionId, Guid sourceInfoId, SPUser creator, int installationLCID, Guid productId, Version version)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCreateAppInstance", null);
			ULS.SendTraceTag(1836136242U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating AppInstance with fingerprint {0} productId {1} version {2} on web {3} on site {4} on sitesubscription {5} for user {6}", new object[]
			{
				Convert.ToBase64String(packageFingerprint),
				productId,
				version,
				webId,
				siteId,
				siteSubscriptionId,
				creator.LoginName
			});
			int id = creator.ID;
			Guid guid2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateAppInstance - webId '{0}', siteId '{1}', siteSubscriptionId {2}", new object[] { webId, siteId, siteSubscriptionId })))
			{
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CreateAppInstallation(new Guid?(sourceInfoId), new Guid?(webId), new Guid?(siteId), new Guid?(siteSubscriptionId), new int?(id), new int?(installationLCID), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 6)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationAlreadyExists", new object[0]));
					}
					if (returnValue == 9)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabled", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					Guid guid = (Guid)sqlParameter.Value;
					ULS.SendTraceTag(1836136243U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Created Installation {3} with fingerprint {0} on web {1} on site {2} with siteSubscriptionId {4}", new object[]
					{
						Convert.ToBase64String(packageFingerprint),
						webId,
						siteId,
						guid,
						siteSubscriptionId
					});
					guid2 = guid;
				}
			}
			return guid2;
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x00221848 File Offset: 0x0021FA48
		public static void DeleteAppInstance(SqlSession dbSessionWrapper, Guid instanceId, Guid siteId, Guid webId, Guid siteSubscriptionId)
		{
			ULS.SendTraceTag(1704290U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting App Instance {0} on sitesubscription {1} site {2} web {3}", new object[] { instanceId, siteSubscriptionId, siteId, webId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: DeleteAppInstance - instanceId '{0}', siteId '{1}'", new object[] { instanceId, siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_DeleteAppInstallation(new Guid?(instanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 7)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist", new object[0]));
					}
					if (returnValue == 12)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppStatusNotInitialized", new object[0]));
					}
					if (returnValue == 16)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppRegistering", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					ULS.SendTraceTag(1704291U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Deleted Installation {0} on site {1}", new object[] { instanceId, siteId });
				}
			}
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x002219C8 File Offset: 0x0021FBC8
		public static void DeleteAppIfExistsAndIsInvalidated(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
		{
			string text = Convert.ToBase64String(fingerprint);
			ULS.SendTraceTag(1876835U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Deleting App with fingerprint {0} on site {1}", new object[] { text, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: DeleteAppInstance - fingerprint '{0}', siteId '{1}'", new object[] { text, siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_DeleteInvalidatedDownloadApp(fingerprint, new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					switch (spsqlCommand.ReturnValue)
					{
					case 14:
						ULS.SendTraceTag(1876864U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The App with fingerprint {0} on site {1} was to be deleted, but it was not invalidated", new object[] { text, siteId });
						break;
					case 15:
						ULS.SendTraceTag(1876865U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "The App with fingerprint {0} on site {1} was to be deleted, but it did not exist", new object[] { text, siteId });
						break;
					default:
						SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
						break;
					}
					ULS.SendTraceTag(1876866U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Deleted App with fingerprint {0} on site {1}", new object[] { text, siteId });
				}
			}
		}

		// Token: 0x06004522 RID: 17698 RVA: 0x00221B3C File Offset: 0x0021FD3C
		public static Guid RecycleApp(SqlSession dbSessionWrapper, Guid appInstanceId, string title, Guid siteId, Guid webId, int userId)
		{
			ULS.SendTraceTag(4216008U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Recycling app with instanceId {0} and site {1}, web {2}", new object[] { appInstanceId, siteId, webId });
			Guid guid2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RecycleApp - appInstanceId '{0}', siteId '{1}', webId '{2}'", new object[] { appInstanceId, siteId, webId })))
			{
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_Recycle(new Guid?(appInstanceId), title, new Guid?(siteId), new Guid?(webId), new int?(userId), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					Guid guid = (Guid)sqlParameter.Value;
					guid2 = guid;
				}
			}
			return guid2;
		}

		// Token: 0x06004523 RID: 17699 RVA: 0x00221C3C File Offset: 0x0021FE3C
		public static void RestoreAppFromRecycleBin(SqlSession dbSessionWrapper, Guid recycleBinItemId)
		{
			ULS.SendTraceTag(4216009U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Restoring app from recycle bin with id {0} ", new object[] { recycleBinItemId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RestoreAppFromRecycleBin - recycle bin item id '{0}'", new object[] { recycleBinItemId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RestoreFromRecycleBin(new Guid?(recycleBinItemId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004524 RID: 17700 RVA: 0x00221CE4 File Offset: 0x0021FEE4
		public static Guid CreateJob(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, SPAppJobOperation operation, SPUser creator)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCreateJob", null);
			ULS.SendTraceTag(791628U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Creating Job on with instanceId {0} and site {1}, operation {2}", new object[] { appInstanceId, siteId, operation });
			Guid guid4;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CreateJob - appInstanceId '{0}', siteId '{1}', operation '{2}'", new object[] { appInstanceId, siteId, operation })))
			{
				Guid? guid = new Guid?(siteId);
				Guid? guid2 = new Guid?(appInstanceId);
				int? num = new int?((int)operation);
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CreateJob(guid, guid2, out sqlParameter, num, (creator == null) ? null : new int?(creator.ID)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					switch (spsqlCommand.ReturnValue)
					{
					case 1:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstalling", new object[0]));
					case 2:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstalled", new object[0]));
					case 3:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUninstalling", new object[0]));
					case 4:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUninstalled", new object[0]));
					case 7:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist", new object[0]));
					case 8:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppUpgrading", new object[0]));
					case 9:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabled", new object[0]));
					case 12:
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppDisabling", new object[0]));
					case 13:
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_OneJobAtATime", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					Guid guid3 = (Guid)sqlParameter.Value;
					ULS.SendTraceTag(791629U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Created job {2} with instanceId {0} and site {1}", new object[] { appInstanceId, siteId, guid3 });
					guid4 = guid3;
				}
			}
			return guid4;
		}

		// Token: 0x06004525 RID: 17701 RVA: 0x00221FA0 File Offset: 0x002201A0
		public static void CommitJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
		{
			ULS.SendTraceTag(1836136244U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Committing job with Id {0} on site {1}. The jobId will be the correlationId for the asynchronous work.", new object[] { jobId, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CommitJob - jobId '{0}', siteId '{1}'", new object[] { jobId, siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CommitJob(new Guid?(jobId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 10)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CommitJobWhenNotRegistering", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x06004526 RID: 17702 RVA: 0x00222094 File Offset: 0x00220294
		public static void CancelJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
		{
			SPUserEngagement.WriteLog("AppLifeCycleCancelJob", null);
			ULS.SendTraceTag(791630U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Cancelling job {0} on site {1}", new object[] { jobId, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: CancelJob - jobId '{0}', siteId '{1}'", new object[] { jobId, siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CancelJob(new Guid?(jobId), new Guid?(siteId), new bool?(true)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x06004527 RID: 17703 RVA: 0x00222170 File Offset: 0x00220370
		public static void FinishJob(SqlSession dbSessionWrapper, Guid jobId, Guid installationId, Guid siteId, SPAppInstanceStatus oldStatus)
		{
			SPUserEngagement.WriteLog("AppLifeCycleFinishJob", null);
			ULS.SendTraceTag(6842442U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "FinishJob - jobId '{0}', appInstallationId '{1}', siteId '{2}', oldStatus '{3}'", new object[]
			{
				jobId,
				installationId,
				siteId,
				oldStatus.ToString()
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: FinishJob - jobId '{0}', siteId '{1}'", new object[] { jobId, siteId })))
			{
				using (SPSqlCommand spsqlCommand = new SPSqlCommand())
				{
					spsqlCommand.SetStoredProcedure("sub_FinishJob");
					spsqlCommand.Parameters.AddWithValue("@SiteId", siteId);
					spsqlCommand.Parameters.AddWithValue("@JobId", jobId);
					spsqlCommand.Parameters.AddWithValue("@InstallationId", installationId);
					spsqlCommand.Parameters.AddWithValue("@OldStatus", (int)oldStatus);
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x06004528 RID: 17704 RVA: 0x002222BC File Offset: 0x002204BC
		public static Stream ReadPackage(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
		{
			string text = Convert.ToBase64String(fingerprint);
			ULS.SendTraceTag(1836136245U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package with fingerprint {0} on site {1}", new object[] { text, siteId });
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackage - siteId '{0}'", new object[] { siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadPackage(fingerprint, new Guid?(siteId)))
				{
					IDataReader dataReader = null;
					try
					{
						dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess);
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(1836136247U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package with fingerprint {0} on site {1}", new object[] { text, siteId });
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForFingerprint", new object[0]));
						}
						ULS.SendTraceTag(1836136246U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package with fingerprint {0} on site {1}", new object[] { text, siteId });
						SqlStream sqlStream = new SqlStream(dataReader, "Package", true);
						dataReader = null;
						stream = sqlStream;
					}
					finally
					{
						if (dataReader != null)
						{
							dataReader.Dispose();
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x06004529 RID: 17705 RVA: 0x0022242C File Offset: 0x0022062C
		public static Stream ReadPackageForTask(SqlSession dbSessionWrapper, Task task)
		{
			ULS.SendTraceTag(1836136248U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package for task {0} of type {2} on site {1}", new object[]
			{
				task.DatabaseTaskId,
				task.SiteId,
				task.GetType().FullName
			});
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackageForTask - databaseTaskId '{0}'", new object[] { task.DatabaseTaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadPackageForTask(new Guid?(task.DatabaseTaskId), new Guid?(task.SiteId)))
				{
					IDataReader dataReader = null;
					try
					{
						dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess);
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(1836136289U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package for task {0} of type {2} on site {1}", new object[]
							{
								task.DatabaseTaskId,
								task.SiteId,
								task.GetType().FullName
							});
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForTask", new object[0]));
						}
						ULS.SendTraceTag(1836136249U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package for task {0} of type {2} on site {1}", new object[]
						{
							task.DatabaseTaskId,
							task.SiteId,
							task.GetType().FullName
						});
						SqlStream sqlStream = new SqlStream(dataReader, "Package", true);
						dataReader = null;
						stream = sqlStream;
					}
					finally
					{
						if (dataReader != null)
						{
							dataReader.Dispose();
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x0600452A RID: 17706 RVA: 0x00222628 File Offset: 0x00220828
		public static Stream ReadPackageForAppInstance(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
		{
			ULS.SendTraceTag(1434140U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading package for app instance {0} on site {1}", new object[] { appInstanceId, siteId });
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadPackageForAppInstance - appInstanceId '{0}'", new object[] { appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadPackageForAppInstance(new Guid?(appInstanceId), new Guid?(siteId)))
				{
					IDataReader dataReader = null;
					try
					{
						dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess);
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(1434142U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find package for app instance {0} on site {1}", new object[] { appInstanceId, siteId });
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoPackageForInstance", new object[0]));
						}
						ULS.SendTraceTag(1434141U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found package for app instance {0} on site {1}", new object[] { appInstanceId, siteId });
						SqlStream sqlStream = new SqlStream(dataReader, "Package", true);
						dataReader = null;
						stream = sqlStream;
					}
					finally
					{
						if (dataReader != null)
						{
							dataReader.Dispose();
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x0600452B RID: 17707 RVA: 0x002227A4 File Offset: 0x002209A4
		public static Stream ReadManifest(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
		{
			string text = Convert.ToBase64String(fingerprint);
			ULS.SendTraceTag(1648520U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Reading manifest with package fingerprint {0} on site {1}", new object[] { text, siteId });
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadManifest - siteId '{0}'", new object[] { siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadManifest(fingerprint, new Guid?(siteId)))
				{
					IDataReader dataReader = null;
					try
					{
						dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess);
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(1648522U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Did not find manifest with package fingerprint {0} on site {1}", new object[] { text, siteId });
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoManifestForFingerprint", new object[0]));
						}
						ULS.SendTraceTag(1648521U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found manifest with package fingerprint {0} on site {1}", new object[] { text, siteId });
						SqlStream sqlStream = new SqlStream(dataReader, "Manifest", true);
						dataReader = null;
						stream = sqlStream;
					}
					finally
					{
						if (dataReader != null)
						{
							dataReader.Dispose();
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x0600452C RID: 17708 RVA: 0x00222914 File Offset: 0x00220B14
		public static List<MarketplaceAsset> GetDistinctMarkeplaceAssets(SqlSession dbSessionWrapper, string minimumAssetIdValue, int rowLimit)
		{
			ULS.SendTraceTag(905298U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read assetIds from SPContentDatabase AppPackages table greater than {0} ", new object[] { minimumAssetIdValue });
			List<MarketplaceAsset> list2;
			using (new SPMonitoredScope("SprocWrappers.GetDistinctMarkeplaceAssets"))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadDistinctAssetIds(minimumAssetIdValue, new int?(rowLimit)))
				{
					List<MarketplaceAsset> list = new List<MarketplaceAsset>();
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							int ordinal = dataReader.GetOrdinal("AssetId");
							int ordinal2 = dataReader.GetOrdinal("ContentMarket");
							string @string = dataReader.GetString(ordinal);
							string string2 = dataReader.GetString(ordinal2);
							if (!string.IsNullOrEmpty(@string) && !string.IsNullOrEmpty(string2))
							{
								list.Add(new MarketplaceAsset
								{
									AssetId = @string,
									ContentMarket = string2
								});
							}
						}
					}
					ULS.SendTraceTag(905299U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read '{0}' distinct assetIds from content database greater than {1} ", new object[] { list.Count, minimumAssetIdValue });
					list2 = list;
				}
			}
			return list2;
		}

		// Token: 0x0600452D RID: 17709 RVA: 0x00222A60 File Offset: 0x00220C60
		public static List<InternalAppAsset> GetDistinctInternalAssets(SqlSession dbSessionWrapper, InternalAppAsset minInternalAppAsset, int rowLimit)
		{
			ULS.SendTraceTag(1975773U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read product Ids of the apps whose subscription Ids are greater than {0} or subscription Ids are the same but product Ids are greater than {1}", new object[] { minInternalAppAsset.SubscriptionId, minInternalAppAsset.ProductId });
			List<InternalAppAsset> list2;
			using (new SPMonitoredScope("SprocWrappers.GetDistinctInternalAssets"))
			{
				byte[] subscriptionIdAsByteArray = SprocWrappers.GetSubscriptionIdAsByteArray(minInternalAppAsset.SubscriptionId);
				byte[] array = subscriptionIdAsByteArray;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ReadDistinctProductIds(new Guid?(minInternalAppAsset.ProductId), array, new int?(rowLimit)))
				{
					List<InternalAppAsset> list = new List<InternalAppAsset>();
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							int ordinal = dataReader.GetOrdinal("ProductId");
							if (!dataReader.IsDBNull(ordinal))
							{
								Guid guid = dataReader.GetGuid(ordinal);
								Guid empty = Guid.Empty;
								int ordinal2 = dataReader.GetOrdinal("SubscriptionId");
								if (!dataReader.IsDBNull(ordinal2))
								{
									byte[] array2 = new byte[16];
									dataReader.GetBytes(ordinal2, 0L, array2, 0, 16);
									empty = new Guid(array2);
								}
								list.Add(new InternalAppAsset(guid, minInternalAppAsset.WebApplicationId, empty));
							}
							else
							{
								ULS.SendTraceTag(1975774U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip the item that does not have a product Id");
							}
						}
					}
					ULS.SendTraceTag(1975775U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Read {0} distinct composite product Ids from content database", new object[] { list.Count });
					list2 = list;
				}
			}
			return list2;
		}

		// Token: 0x0600452E RID: 17710 RVA: 0x00222C3C File Offset: 0x00220E3C
		public static void SetStatesOnAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList)
		{
			ULS.SendTraceTag(905300U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set IsDisabled information for total number of apps = {0} ", new object[] { appStateInfoList.Count });
			using (new SPMonitoredScope("SprocWrappers.SetStatesOnAppsList"))
			{
				SPStoredProceduresContent.tvpArrayOfSPApps tvpArrayOfSPApps;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetStatesOnAppsList(out tvpArrayOfSPApps))
				{
					foreach (AppStateAssetInfo appStateAssetInfo in appStateInfoList)
					{
						bool flag = appStateAssetInfo.State == AppState.OK || appStateAssetInfo.State == AppState.Withdrawn;
						if (flag && appStateAssetInfo.UnsafeVersion != null && appStateAssetInfo.Version <= appStateAssetInfo.UnsafeVersion)
						{
							ULS.SendTraceTag(2462733U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "The target state returned by OMEX for the app with product ID {0} is a safe state, but the unsafe version is equal to or greater than the latest version. The app has the current version {1}, unsafe version {2} and the current state {3}.", new object[]
							{
								appStateAssetInfo.ProductId,
								appStateAssetInfo.Version.ToString(),
								appStateAssetInfo.UnsafeVersion.ToString(),
								Enum.GetName(typeof(AppState), appStateAssetInfo.State)
							});
							appStateAssetInfo.State = AppState.Flagged;
							appStateAssetInfo.UnsafeVersion = null;
						}
						if (appStateAssetInfo.UnsafeVersion == null || !flag)
						{
							if (appStateAssetInfo.State == AppState.Flagged)
							{
								tvpArrayOfSPApps.Add(appStateAssetInfo.Id, 3, 1, new int?(appStateAssetInfo.Version.Major), new int?(appStateAssetInfo.Version.Minor), new int?(appStateAssetInfo.Version.Build), new int?(appStateAssetInfo.Version.Revision));
							}
							else
							{
								tvpArrayOfSPApps.Add(appStateAssetInfo.Id, SprocWrappers.ConvertAppStateToDatabaseValue(appStateAssetInfo.State), 1, null, null, null, null);
							}
						}
						else
						{
							tvpArrayOfSPApps.Add(appStateAssetInfo.Id, 254, SprocWrappers.ConvertAppStateToDatabaseValue(appStateAssetInfo.State), new int?(appStateAssetInfo.UnsafeVersion.Major), new int?(appStateAssetInfo.UnsafeVersion.Minor), new int?(appStateAssetInfo.UnsafeVersion.Build), new int?(appStateAssetInfo.UnsafeVersion.Revision));
						}
					}
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600452F RID: 17711 RVA: 0x00222EF4 File Offset: 0x002210F4
		public static void SetUpdateAvailableOnAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList)
		{
			ULS.SendTraceTag(905302U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set update available information for total number of apps = {0} ", new object[] { appStateInfoList.Count });
			using (new SPMonitoredScope("SprocWrappers.SetUpdateAvailableOnAppsList"))
			{
				SPStoredProceduresContent.tvpArrayOfSPApps tvpArrayOfSPApps;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetUpdateAvailableOnAppsList(out tvpArrayOfSPApps))
				{
					foreach (AppStateAssetInfo appStateAssetInfo in appStateInfoList)
					{
						Version version;
						if (appStateAssetInfo.State == AppState.Killed || appStateAssetInfo.State == AppState.Undefined)
						{
							version = new Version(0, 0, 0, 0);
						}
						else
						{
							version = appStateAssetInfo.Version;
						}
						tvpArrayOfSPApps.Add(appStateAssetInfo.Id, SprocWrappers.ConvertAppStateToDatabaseValue(appStateAssetInfo.State), 1, new int?(version.Major), new int?(version.Minor), new int?(version.Build), new int?(version.Revision));
					}
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004530 RID: 17712 RVA: 0x00223030 File Offset: 0x00221230
		public static void SetUpdateAvailableOnInternalAppsList(SqlSession dbSessionWrapper, List<InternalAppStateInfo> internalAppStateInfoList)
		{
			ULS.SendTraceTag(1975776U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Set update available information for total number of {0} internal apps ", new object[] { internalAppStateInfoList.Count });
			using (new SPMonitoredScope("SprocWrappers.SetUpdateAvailableOnInternalAppsList"))
			{
				SPStoredProceduresContent.tvpArrayOfInternalSPApps tvpArrayOfInternalSPApps;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetUpdateAvailableOnInternalAppsList(out tvpArrayOfInternalSPApps))
				{
					foreach (InternalAppStateInfo internalAppStateInfo in internalAppStateInfoList)
					{
						byte[] array = SprocWrappers.GetSubscriptionIdAsByteArray(internalAppStateInfo.SubscriptionId);
						if (internalAppStateInfo.SubscriptionId != Guid.Empty)
						{
							array = internalAppStateInfo.SubscriptionId.ToByteArray();
						}
						tvpArrayOfInternalSPApps.Add(internalAppStateInfo.ProductIdAsGuid, array, SprocWrappers.ConvertAppStateToDatabaseValue(internalAppStateInfo.State), new int?(internalAppStateInfo.Version.Major), new int?(internalAppStateInfo.Version.Minor), new int?(internalAppStateInfo.Version.Build), new int?(internalAppStateInfo.Version.Revision));
					}
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004531 RID: 17713 RVA: 0x00223188 File Offset: 0x00221388
		public static bool AppWithFingerprintExists(SqlSession dbSessionWrapper, byte[] fingerprint, Guid siteId)
		{
			string text = Convert.ToBase64String(fingerprint);
			ULS.SendTraceTag(1836136290U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Checking for package with fingerprint {0} on site {1}", new object[] { text, siteId });
			bool flag;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AppWithFingerprintExists - siteId '{0}'", new object[] { siteId })))
			{
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_AppWithFingerprintExists(fingerprint, new Guid?(siteId), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					if ((bool)sqlParameter.Value)
					{
						ULS.SendTraceTag(1836136291U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Package exists with fingerprint {0} on site {1}", new object[] { text, siteId });
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(1836136292U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Package does not exist with fingerprint {0} on site {1}", new object[] { text, siteId });
						flag = false;
					}
				}
			}
			return flag;
		}

		// Token: 0x06004532 RID: 17714 RVA: 0x002232B8 File Offset: 0x002214B8
		public static void SetDisableAuthority(SqlSession dbSessionWrapper, SPAppDisableAuthority authority, Guid siteId, Guid appInstanceId)
		{
			ULS.SendTraceTag(2376094U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Updating app instance {0} in site {1} to have disable authority flags {2}", new object[] { appInstanceId, siteId, authority });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetDisableAuthority - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetDisableAuthority(new byte?((byte)authority), new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004533 RID: 17715 RVA: 0x00223388 File Offset: 0x00221588
		public static void UpdateAppInstanceAppWebById(SqlSession dbSessionWrapper, Guid? webId, Guid siteId, Guid appInstanceId)
		{
			ULS.SendTraceTag(791631U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have app web {2}", new object[] { appInstanceId, siteId, webId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceAppWebUrlById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceAppWebById(webId, new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004534 RID: 17716 RVA: 0x00223454 File Offset: 0x00221654
		public static void SetAppInstanceSourceInfo(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, Guid sourceInfoId)
		{
			ULS.SendTraceTag(864902U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the new fingerprint of app instance {0} in site {1} to sourceInfo {2}", new object[] { appInstanceId, siteId, sourceInfoId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstanceFingerprint - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppInstanceSourceInfoId(new Guid?(appInstanceId), new Guid?(sourceInfoId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004535 RID: 17717 RVA: 0x00223524 File Offset: 0x00221724
		public static void SetAppWebReadOnlyStatus(SqlSession dbSessionWrapper, Guid siteId, Guid webId, bool newStatus)
		{
			ULS.SendTraceTag(2479388U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting web {0} in site {1} readonly {2}", new object[] { webId, siteId, newStatus });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppWebReadOnlyStatus - siteId '{0}', webId '{1}'", new object[] { siteId, webId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppWebReadOnlyStatus(new Guid?(webId), new Guid?(siteId), new bool?(newStatus)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004536 RID: 17718 RVA: 0x002235F4 File Offset: 0x002217F4
		public static void SetTenantAppDataOnAppInstance(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, string tenantAppData)
		{
			ULS.SendTraceTag(1364575U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the TenantAppData of app instance {0} in site {1} to {2}", new object[] { appInstanceId, siteId, tenantAppData });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetTenantAppDataOnAppInstance - siteId '{0}', appInstanceId '{1}', tenantAppData '{2}'", new object[] { siteId, appInstanceId, tenantAppData })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetTenantAppDataOnAppInstance(new Guid?(siteId), new Guid?(appInstanceId), tenantAppData))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004537 RID: 17719 RVA: 0x002236BC File Offset: 0x002218BC
		public static bool GetTenantAppDataForInstance(SqlSession dbSessionWrapper, Guid siteId, Guid instanceId, out DateTime? tenantAppDataUpdateTime, out string tenantAppData)
		{
			ULS.SendTraceTag(1364576U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetTenantAppDataForInstallation for instance {0} on site {1}", new object[] { instanceId, siteId });
			bool flag = false;
			tenantAppDataUpdateTime = null;
			tenantAppData = null;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetTenantAppDataForInstallation - siteId '{0}', instanceId '{1}'", new object[] { siteId, instanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppDataForInstallation(new Guid?(siteId), new Guid?(instanceId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						flag = dataReader.Read();
						if (flag)
						{
							object obj = dataReader["TenantAppDataUpdateTime"];
							tenantAppDataUpdateTime = ((obj is DBNull) ? null : new DateTime?(DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Utc)));
							object obj2 = dataReader["TenantAppData"];
							tenantAppData = ((obj2 is DBNull) ? null : ((string)obj2));
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06004538 RID: 17720 RVA: 0x00223810 File Offset: 0x00221A10
		public static void SetOAuthAppIdOnAppInstance(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, string oauthAppId)
		{
			ULS.SendTraceTag(864903U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting the OAuthAppId of app instance {0} in site {1} to {2}", new object[] { appInstanceId, siteId, oauthAppId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetOAuthAppIdOnAppInstance - siteId '{0}', appInstanceId '{1}', oauthAppId '{2}'", new object[] { siteId, appInstanceId, oauthAppId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetOAuthAppIdOnAppInstance(new Guid?(appInstanceId), oauthAppId, new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004539 RID: 17721 RVA: 0x002238D8 File Offset: 0x00221AD8
		public static void AddAppInstanceErrorById(SqlSession dbSessionWrapper, string error, Guid siteId, Guid appInstanceId)
		{
			SPUserEngagement.WriteLog("AppLifeCycleUpdateAppInstanceError", null);
			ULS.SendTraceTag(2376223U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have error {2}", new object[] { appInstanceId, siteId, error });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AddAppInstanceErrorById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_AddAppInstanceErrorById(error, new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600453A RID: 17722 RVA: 0x00223CA8 File Offset: 0x00221EA8
		public static IEnumerable<string> GetAppInstanceErrorsById(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId)
		{
			ULS.SendTraceTag(2376224U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting error details for app instance {0} in site {1}", new object[] { appInstanceId, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceErrorsById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand cmd = SPStoredProceduresContent.proc_App_GetAppInstanceErrorsById(new Guid?(appInstanceId), new Guid?(siteId)))
				{
					using (SqlDataReader reader = dbSessionWrapper.ExecuteReader(cmd))
					{
						while (reader.Read())
						{
							yield return (string)reader["ErrorDetails"];
						}
					}
				}
			}
			yield break;
		}

		// Token: 0x0600453B RID: 17723 RVA: 0x00223CD4 File Offset: 0x00221ED4
		public static void UpdateAppInstanceRemoteAppUrlById(SqlSession dbSessionWrapper, Uri remoteAppUrl, Guid siteId, Guid appInstanceId)
		{
			string text = ((remoteAppUrl == null) ? null : remoteAppUrl.ToString());
			ULS.SendTraceTag(791632U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have remote app url {2}", new object[] { appInstanceId, siteId, remoteAppUrl });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceRemoteAppUrlById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceRemoteAppUrlById(text, new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600453C RID: 17724 RVA: 0x00223DB0 File Offset: 0x00221FB0
		public static void UpdateAppInstanceLaunchUrlById(SqlSession dbSessionWrapper, Uri launchUrl, Guid siteId, Guid appInstanceId)
		{
			string text = ((launchUrl == null) ? null : launchUrl.ToString());
			ULS.SendTraceTag(1372384U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have launch url {2}", new object[] { appInstanceId, siteId, launchUrl });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateLaunchUrlById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceLaunchUrlById(text, new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600453D RID: 17725 RVA: 0x00223E8C File Offset: 0x0022208C
		public static void UpdateAppInstanceSettingsPageUrlById(SqlSession dbSessionWrapper, Uri settingsPageUrl, Guid siteId, Guid appInstanceId)
		{
			string text = ((settingsPageUrl == null) ? null : settingsPageUrl.ToString());
			ULS.SendTraceTag(2449414U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have settings url {2}", new object[] { appInstanceId, siteId, settingsPageUrl });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateSettingsPageUrlById - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceSettingsPageUrlById(text, new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x00223F68 File Offset: 0x00222168
		public static void UpdateAppInstanceInstallationLocaleId(SqlSession dbSessionWrapper, int lcid, Guid siteId, Guid appInstanceId)
		{
			ULS.SendTraceTag(2470625U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Updating app instance {0} in site {1} to have installation lcid {2}", new object[] { appInstanceId, siteId, lcid });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: UpdateAppInstanceInstallationLocaleId - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_UpdateAppInstanceInstallationLocaleById(new int?(lcid), new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600453F RID: 17727 RVA: 0x00224038 File Offset: 0x00222238
		public static SPAppInstance GetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid)
		{
			return SprocWrappers.GetAppInstance(dbSessionWrapper, webId, siteId, sourceInfoId, lcid, true);
		}

		// Token: 0x06004540 RID: 17728 RVA: 0x00224046 File Offset: 0x00222246
		internal static bool TryGetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid, out SPAppInstance instance)
		{
			instance = SprocWrappers.GetAppInstance(dbSessionWrapper, webId, siteId, sourceInfoId, lcid, false);
			return instance != null;
		}

		// Token: 0x06004541 RID: 17729 RVA: 0x00224060 File Offset: 0x00222260
		private static SPAppInstance GetAppInstance(SqlSession dbSessionWrapper, Guid webId, Guid siteId, Guid sourceInfoId, int lcid, bool throwIfNotFound)
		{
			ULS.SendTraceTag(1836136294U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on web {0} on site {1} with sourceInfoId {2}", new object[] { webId, siteId, sourceInfoId });
			SPAppInstance spappInstance2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstance - siteId '{0}', webId '{1}'", new object[] { siteId, webId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstance(new Guid?(webId), new Guid?(sourceInfoId), new int?(lcid), new Guid?(siteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						SPAppInstance spappInstance;
						if (flag)
						{
							spappInstance = SprocWrappers.ReadAppInstance(dataReader);
						}
						else
						{
							if (throwIfNotFound)
							{
								throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite", new object[0]));
							}
							spappInstance = null;
							ULS.SendTraceTag(18118627U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "The App with sourceInfoId '{0}' is not installed on web '{1}' on site '{2}'", new object[] { sourceInfoId, webId, siteId });
						}
						spappInstance2 = spappInstance;
					}
				}
			}
			return spappInstance2;
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x002241CC File Offset: 0x002223CC
		public static SPAppInstance GetAppInstanceById(SqlSession dbSessionWrapper, Guid siteId, Guid webId, Guid instanceId, int lcid)
		{
			ULS.SendTraceTag(140625U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on site {0} with ID {1}", new object[] { siteId, instanceId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceById - siteId '{0}', webId '{1}'", new object[] { siteId, webId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstanceById(new Guid?(instanceId), new Guid?(webId), new int?(lcid), new Guid?(siteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						if (flag)
						{
							return SprocWrappers.ReadAppInstance(dataReader);
						}
					}
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 5)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_QueriedWrongWeb", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppNotInstalledOnSite", new object[0]);
					throw new InvalidOperationException(@string, new ResourceNotFoundException(@string)
					{
						ErrorInformation = 
						{
							ErrorCode = -2130575143
						}
					});
				}
			}
			SPAppInstance spappInstance;
			return spappInstance;
		}

		// Token: 0x06004543 RID: 17731 RVA: 0x00224340 File Offset: 0x00222540
		public static IList<SPAppInstance> GetAppInstancesByIds(SqlSession dbSessionWrapper, Guid siteId, int lcid, Guid[] instanceIds)
		{
			ULS.SendTraceTag(1946505U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instances on site {0} with multiple IDs", new object[] { siteId });
			IList<SPAppInstance> list2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstancesByIds - siteId '{0}'", new object[] { siteId })))
			{
				Guid? guid = new Guid?(siteId);
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesByIds(out tvpArrayOfGuids, new int?(lcid), guid))
				{
					foreach (Guid guid2 in instanceIds)
					{
						tvpArrayOfGuids.Add(guid2);
					}
					IList<SPAppInstance> list = new List<SPAppInstance>(instanceIds.Length);
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							SPAppInstance spappInstance = SprocWrappers.ReadAppInstance(dataReader);
							list.Add(spappInstance);
						}
					}
					list2 = list;
				}
			}
			return list2;
		}

		// Token: 0x06004544 RID: 17732 RVA: 0x0022446C File Offset: 0x0022266C
		public static bool TryGetAppInstanceBySiteAndAppInstanceId(SqlSession dbSessionWrapper, Guid siteId, Guid instanceId, int lcid, out SPAppInstance instance)
		{
			instance = null;
			ULS.SendTraceTag(1979586U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on site {0} with ID {1}", new object[] { siteId, instanceId });
			bool flag;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstanceBySiteAndAppInstanceId - siteId '{0}'", new object[] { siteId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstanceBySiteAndAppInstanceId(new Guid?(instanceId), new int?(lcid), new Guid?(siteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						if (!dataReader.Read())
						{
							flag = false;
						}
						else
						{
							instance = SprocWrappers.ReadAppInstance(dataReader);
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x06004545 RID: 17733 RVA: 0x00224564 File Offset: 0x00222764
		private static SPApp ReadApp(IDataReader reader, string prefix, bool allowNull)
		{
			prefix += "_";
			SPApp spapp;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadApp", new object[0])))
			{
				object obj = reader[prefix + "PackageFingerprint"];
				if (allowNull && obj is DBNull)
				{
					spapp = null;
				}
				else
				{
					byte[] array = (byte[])obj;
					Guid guid = (Guid)reader[prefix + "ProductId"];
					int num = (int)reader[prefix + "VersionMajor"];
					int num2 = (int)reader[prefix + "VersionMinor"];
					int num3 = (int)reader[prefix + "VersionBuild"];
					int num4 = (int)reader[prefix + "VersionRevision"];
					Version version = new Version(num, num2, num3, num4);
					object obj2 = reader[prefix + "AssetId"];
					string text = ((obj2 is DBNull) ? null : ((string)obj2));
					bool flag = (bool)reader[prefix + "IsDownloadInvalidated"];
					double num5 = (double)reader[prefix + "DownloadProgress"];
					bool flag2 = (bool)reader[prefix + "IsDownloadComplete"];
					DateTime dateTime = (DateTime)reader[prefix + "LastDownloadProgressUpdate"];
					bool flag3 = (bool)reader[prefix + "UpdateAvailable"];
					SPAppSource spappSource = (SPAppSource)((byte)reader[prefix + "AppSource"]);
					SPAppSourceState spappSourceState = SprocWrappers.ConvertDatabaseValueToAppSourceState((int)((byte)reader[prefix + "SourceState"]));
					Guid guid2 = (Guid)reader[prefix + "SourceInfoId"];
					object obj3 = reader[prefix + "ContentMarket"];
					string text2 = ((obj3 is DBNull) ? null : ((string)obj3));
					object obj4 = reader[prefix + "TempIconUrl"];
					string text3 = ((obj4 is DBNull) ? null : ((string)obj4));
					Guid guid3 = (Guid)reader[prefix + "SiteId"];
					spapp = new SPApp(array, guid3, guid, version, text, text2, flag3, spappSourceState, flag, flag2, num5, guid2, text3, spappSource, dateTime);
				}
			}
			return spapp;
		}

		// Token: 0x06004546 RID: 17734 RVA: 0x002247F0 File Offset: 0x002229F0
		private static string combinePrefix(string prefix, string colName)
		{
			return prefix + "_" + colName;
		}

		// Token: 0x06004547 RID: 17735 RVA: 0x00224800 File Offset: 0x00222A00
		private static SPAppInstance ReadAppInstance(IDataReader reader)
		{
			SPAppInstance spappInstance2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ReadAppInstance", new object[0])))
			{
				SPApp spapp = SprocWrappers.ReadApp(reader, "App", false);
				SPApp spapp2 = SprocWrappers.ReadApp(reader, "AsyncDownloadApp", true);
				string text = (string)reader["Title"];
				object obj = reader["LaunchUrl"];
				Uri uri = ((obj is DBNull) ? null : new Uri((string)obj, UriKind.RelativeOrAbsolute));
				Guid guid = (Guid)reader["WebId"];
				Guid guid2 = (Guid)reader[SprocWrappers.combinePrefix("App", "SiteId")];
				SPAppInstanceStatus spappInstanceStatus = (SPAppInstanceStatus)((byte)reader["Status"]);
				object obj2 = reader["RemoteAppUrl"];
				Uri uri2 = ((obj2 is DBNull) ? null : new Uri((string)obj2));
				object obj3 = reader["AppWebUrl"];
				string text2 = ((obj3 is DBNull) ? null : ((string)obj3));
				Uri uri3 = ((text2 == null) ? null : new Uri("/" + text2, UriKind.Relative));
				Guid guid3 = (Guid)reader["Id"];
				bool flag = (bool)reader["InError"];
				object obj4 = reader["OAuthAppId"];
				string text3 = ((obj4 is DBNull) ? null : ((string)obj4));
				DateTime dateTime = (DateTime)reader["CreationTime"];
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
				SPAppJobOperation spappJobOperation = (SPAppJobOperation)((int)reader["LastJobOperation"]);
				bool flag2 = (bool)reader["WasLastJobCancelled"];
				bool flag3 = (bool)reader["WasLastJobManuallyCancelled"];
				bool flag4 = (bool)reader["IsIconHosted"];
				object obj5 = reader["PreviousSourceInfoId"];
				Guid guid4;
				if (obj5 is DBNull)
				{
					guid4 = Guid.Empty;
				}
				else
				{
					guid4 = (Guid)reader["PreviousSourceInfoId"];
				}
				int num = (int)reader["CreatorId"];
				object obj6 = reader["SettingsPageUrl"];
				Uri uri4 = ((obj6 is DBNull) ? null : new Uri((string)obj6, UriKind.RelativeOrAbsolute));
				object obj7 = reader["InstallationLocale"];
				int num2 = (int)obj7;
				SPAppInstance spappInstance = new SPAppInstance(text, guid3, uri, guid2, guid, spappInstanceStatus, uri2, uri3, flag, text3, dateTime, spapp, spapp2, spappJobOperation, flag2, flag3, flag4, guid4, num, uri4, num2);
				ULS.SendTraceTag(1836136295U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Have read appInstance {0} with title '{1}' launchurl {2} siteid {3}", new object[] { spappInstance.Id, spappInstance.Title, spappInstance.LaunchUrl, guid2 });
				spappInstance2 = spappInstance;
			}
			return spappInstance2;
		}

		// Token: 0x06004548 RID: 17736 RVA: 0x00224AF8 File Offset: 0x00222CF8
		public static IList<SPAppInstance> GetAppInstances(SqlSession dbSessionWrapper, Guid webId, Guid siteId, int lcid)
		{
			ULS.SendTraceTag(1836136296U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instance on web {0} on site {1}", new object[] { webId, siteId });
			IList<SPAppInstance> list2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstances - siteId '{0}', webId '{1}'", new object[] { siteId, webId })))
			{
				using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyNoPermissionCheck, new SPNoCheckSecurableObject()))
				{
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstances(new Guid?(webId), new int?(lcid), new Guid?(siteId)))
					{
						IList<SPAppInstance> list = new List<SPAppInstance>();
						using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
						{
							while (dataReader.Read())
							{
								SPAppInstance spappInstance = SprocWrappers.ReadAppInstance(dataReader);
								list.Add(spappInstance);
							}
						}
						list2 = list;
					}
				}
			}
			return list2;
		}

		// Token: 0x06004549 RID: 17737 RVA: 0x00224C28 File Offset: 0x00222E28
		public static IList<SPAppInstance> GetAppInstancesForDisabledAppByAppsList(SqlSession dbSessionWrapper, List<AppStateAssetInfo> appStateInfoList, int lcid, bool getInstancesReadyToDisable)
		{
			IList<SPAppInstance> list2;
			using (new SPMonitoredScope("SprocWrappers: proc_App_GetAppInstancesForDisabledAppByAppsList"))
			{
				SPStoredProceduresContent.tvpArrayOfSPApps tvpArrayOfSPApps;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesForDisabledAppByAppsList(out tvpArrayOfSPApps, new int?(lcid), new bool?(getInstancesReadyToDisable)))
				{
					foreach (AppStateAssetInfo appStateAssetInfo in appStateInfoList)
					{
						tvpArrayOfSPApps.Add(appStateAssetInfo.Id, SprocWrappers.ConvertAppStateToDatabaseValue(appStateAssetInfo.State), 1, null, null, null, null);
					}
					IList<SPAppInstance> list = new List<SPAppInstance>();
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							SPAppInstance spappInstance = SprocWrappers.ReadAppInstance(dataReader);
							list.Add(spappInstance);
						}
					}
					list2 = list;
				}
			}
			return list2;
		}

		// Token: 0x0600454A RID: 17738 RVA: 0x00224D50 File Offset: 0x00222F50
		public static IList<SPAppInstance> GetAppInstancesForApp(SqlSession dbSessionWrapper, Guid siteId, Guid webId, Guid productId, int lcid)
		{
			ULS.SendTraceTag(1050844U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app instances on site {0} web {1} for productId {2}", new object[] { siteId, webId, productId });
			IList<SPAppInstance> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstancesByProductId(new Guid?(productId), new Guid?(webId), new int?(lcid), new Guid?(siteId)))
			{
				IList<SPAppInstance> list = new List<SPAppInstance>();
				using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
				{
					while (dataReader.Read())
					{
						SPAppInstance spappInstance = SprocWrappers.ReadAppInstance(dataReader);
						list.Add(spappInstance);
					}
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x0600454B RID: 17739 RVA: 0x00224E20 File Offset: 0x00223020
		public static IList<Tuple<Guid, Guid>> GetOrphanedAppInstances(SqlSession dbSessionWrapper, Guid contentDatabaseId, int lcid)
		{
			ULS.SendTraceTag(2242692U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting orphaned app instances on database {0}", new object[] { contentDatabaseId });
			IList<Tuple<Guid, Guid>> list2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetOrphanedAppInstances(new int?(lcid)))
			{
				IList<Tuple<Guid, Guid>> list = new List<Tuple<Guid, Guid>>();
				using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
				{
					string text = SprocWrappers.combinePrefix("App", "SiteId");
					while (dataReader.Read())
					{
						Guid guid;
						try
						{
							guid = (Guid)dataReader[text];
						}
						catch (IndexOutOfRangeException)
						{
							guid = (Guid)dataReader["SiteId"];
						}
						Guid guid2 = (Guid)dataReader["Id"];
						Tuple<Guid, Guid> tuple = new Tuple<Guid, Guid>(guid, guid2);
						list.Add(tuple);
					}
				}
				ULS.SendTraceTag(2242693U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Found {1} orphaned app instances on database {0}", new object[] { contentDatabaseId, list.Count });
				list2 = list;
			}
			return list2;
		}

		// Token: 0x0600454C RID: 17740 RVA: 0x00224F58 File Offset: 0x00223158
		public static SPApp GetAppAndEnsureSource(SqlSession dbSessionWrapper, Guid siteId, byte[] fingerprint, SPAppSource source, string assetId, string contentMarket, string tempIconUrl)
		{
			string text = Convert.ToBase64String(fingerprint);
			ULS.SendTraceTag(1671651U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app on site {0} with fingerprint {1} and source {2} and assetId {3} and contentMarket {4}", new object[]
			{
				siteId,
				text,
				source,
				assetId ?? "NULL",
				contentMarket ?? "NULL"
			});
			SPApp spapp2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppAndEnsureSource - siteId '{0}', fingerprint '{1}'", new object[] { siteId, text })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppAndEnsureSource(fingerprint, new byte?((byte)source), (contentMarket == null) ? null : contentMarket.ToUpperInvariant(), assetId, tempIconUrl, new Guid?(siteId)))
				{
					SPApp spapp;
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						dataReader.Read();
						spapp = SprocWrappers.ReadApp(dataReader, "App", false);
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					spapp2 = spapp;
				}
			}
			return spapp2;
		}

		// Token: 0x0600454D RID: 17741 RVA: 0x0022509C File Offset: 0x0022329C
		public static SPApp GetAppBySourceInfoId(SqlSession dbSessionWrapper, Guid siteId, Guid sourceInfoId)
		{
			ULS.SendTraceTag(1868234U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting app on site {0} with sourceInfoId {1}", new object[] { siteId, sourceInfoId });
			SPApp spapp2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppBySourceInfoId - siteId '{0}', sourceInfoId '{1}'", new object[] { siteId, sourceInfoId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppBySourceInfoId(new Guid?(sourceInfoId), new Guid?(siteId)))
				{
					SPApp spapp;
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						if (!flag)
						{
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_SpecifiedAppDoesNotExist", new object[0]));
						}
						spapp = SprocWrappers.ReadApp(dataReader, "App", false);
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					spapp2 = spapp;
				}
			}
			return spapp2;
		}

		// Token: 0x0600454E RID: 17742 RVA: 0x002251C0 File Offset: 0x002233C0
		public static void FinishTask(SqlSession dbSessionWrapper, SPAppTask databaseTask, bool successful)
		{
			Task task = databaseTask.Task;
			SPUserEngagement.WriteLog("AppLifeCycleFinishTask", null);
			ULS.SendTraceTag(1836136297U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Calling FinishTask on task {0} of type {4} with success {1} on site {2} in thread {3}", new object[]
			{
				task.DatabaseTaskId,
				successful,
				task.SiteId,
				Thread.CurrentThread.ManagedThreadId,
				task.GetType().FullName
			});
			if (databaseTask.Operation == SPAppTaskOperation.Deploy)
			{
				bool flag = !successful && task.Retries == Task.MaxRetries - 1;
				string fullName;
				if ((fullName = task.GetType().FullName) != null)
				{
					if (!(fullName == "Microsoft.SharePoint.Packaging.SPUsercodeSolutionDeploymentGroup"))
					{
						if (!(fullName == "Microsoft.SharePoint.Packaging.SPRemoteWebSiteDeploymentGroup"))
						{
							if (fullName == "Microsoft.SharePoint.Packaging.SPDatabaseDeploymentGroup")
							{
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
							}
						}
						else if (successful)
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
					}
					else if (successful)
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
				}
			}
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: FinishTask - databaseTaskId '{0}'", new object[] { databaseTask.TaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_FinishTask(new Guid?(task.DatabaseTaskId), new bool?(successful), new Guid?(task.SiteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 20)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishTaskDoesNotExist", new object[0]), new object[] { task.DatabaseTaskId, task.SiteId }));
					}
					if (spsqlCommand.ReturnValue == 18)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishTaskWithDependencies", new object[0]), new object[] { task.DatabaseTaskId, task.SiteId }));
					}
					if (spsqlCommand.ReturnValue == 19)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_CannotFinishFinishedTask", new object[0]), new object[] { task.DatabaseTaskId, task.SiteId }));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x00225560 File Offset: 0x00223760
		public static void MarkTaskForRetry(SqlSession dbSessionWrapper, SPAppTask databaseTask)
		{
			Task task = databaseTask.Task;
			ULS.SendTraceTag(791633U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Calling MarkTaskForRetry on task {0} of type {1} on site {2}", new object[]
			{
				task.DatabaseTaskId,
				task.GetType().FullName,
				task.SiteId
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: MarkTaskForRetry - taskId '{0}'", new object[] { databaseTask.TaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_MarkTaskForRetry(new Guid?(task.DatabaseTaskId), new Guid?(task.SiteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
				}
			}
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x00225654 File Offset: 0x00223854
		public static void RegisterTask(SqlSession dbSessionWrapper, SPAppTask databaseTask, Guid siteId)
		{
			SPAppTaskOperation operation = databaseTask.Operation;
			bool isRollback = databaseTask.IsRollback;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RegisterTask - siteId '{0}', taskId '{1}'", new object[] { siteId, databaseTask.TaskId })))
			{
				Task task = databaseTask.Task;
				ULS.SendTraceTag(1836136298U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling RegisterTask on task {0} of type {2} on site {1} with operation {3} and IsRollback {4}", new object[]
				{
					task.DatabaseTaskId,
					siteId,
					task.GetType().FullName,
					operation,
					isRollback
				});
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RegisterTask(new Guid?(task.JobId), task.GetType().AssemblyQualifiedName, SprocWrappers.GetBytes(task.GetSerializedTaskState()), new int?(task.GetEstimatedDurationMinutes()), new Guid?(siteId), new int?((int)operation), new bool?(isRollback), new Guid?(task.IsolationKey), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					Guid guid = (Guid)sqlParameter.Value;
					databaseTask.TaskId = guid;
					ULS.SendTraceTag(1836136299U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "RegisterTask registered task {0} of type {2} on site {1}", new object[]
					{
						task.DatabaseTaskId,
						siteId,
						task.GetType()
					});
				}
			}
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x00225814 File Offset: 0x00223A14
		public static IEnumerable<SPAppTask> GetAllTasksForJob(SqlSession dbSessionWrapper, Guid jobId, Guid siteId)
		{
			ULS.SendTraceTag(140626U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetAllTasksForJob on job {0} on site {1}", new object[] { jobId, siteId });
			IEnumerable<SPAppTask> enumerable;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllTasksForJob - siteId '{0}', jobId '{1}'", new object[] { siteId, jobId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAllTasksForJob(new Guid?(jobId), new Guid?(siteId)))
				{
					List<SPAppTask> list = new List<SPAppTask>();
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
					{
						while (dataReader.Read())
						{
							Guid guid = (Guid)dataReader["JobId"];
							Guid guid2 = (Guid)dataReader["TaskId"];
							string text = (string)dataReader["TaskType"];
							object obj = dataReader["PulledTime"];
							DateTime? dateTime = ((obj is DBNull) ? null : ((DateTime?)obj));
							object obj2 = dataReader["FinishedTime"];
							DateTime? dateTime2 = ((obj2 is DBNull) ? null : ((DateTime?)obj2));
							int num = (int)dataReader["Retries"];
							bool flag = (bool)dataReader["IsRollback"];
							SPAppTaskOperation spappTaskOperation = (SPAppTaskOperation)dataReader["TaskOperation"];
							Guid guid3 = (Guid)dataReader["IsolationKey"];
							Guid guid4 = (Guid)dataReader["SiteId"];
							Guid guid5 = (Guid)dataReader["WebId"];
							Guid guid6 = (Guid)dataReader["InstallationId"];
							Guid guid7 = (Guid)dataReader["SiteSubscriptionId"];
							object obj3 = dataReader["JobCreatorId"];
							int? num2 = ((obj3 is DBNull) ? null : ((int?)obj3));
							ULS.SendTraceTag(140627U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "GetAllTasks in thread {9} got task {0} in job {1} type {2} pulledTime {3} finishedtime {4} retries {5} operation {6} webid {7} siteid {8} isRollback {10}, siteSubscriptionId {11}", new object[]
							{
								guid2,
								jobId,
								text,
								dateTime,
								dateTime2,
								num,
								spappTaskOperation,
								guid5,
								guid4,
								Thread.CurrentThread.ManagedThreadId,
								flag,
								guid7
							});
							SPUser spuser = SprocWrappers.GetSPUser(siteId, num2);
							Task task;
							using (SqlStream sqlStream = new SqlStream(dataReader, "TaskData", false))
							{
								task = Task.DeserializeTask(jobId, guid2, text, sqlStream, dateTime, dateTime2, num, guid5, guid4, guid6, guid7, guid3, spuser);
							}
							SPAppTask spappTask = new SPAppTask(task, spappTaskOperation, flag);
							list.Add(spappTask);
						}
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					enumerable = list;
				}
			}
			return enumerable;
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x00225BA0 File Offset: 0x00223DA0
		private static SPUser GetSPUser(Guid siteId, int? jobCreatorId)
		{
			SPUser spuser = null;
			if (jobCreatorId != null)
			{
				int value = jobCreatorId.Value;
				SPSite spsite = SPSite.TryGetSiteById(siteId);
				if (spsite != null)
				{
					using (spsite)
					{
						return spsite.RootWeb.SiteUsers.GetByID(value);
					}
				}
				ULS.SendTraceTag(2397339U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "GetAllTasks: site does not exist, user cannot be found, will run anonymously");
			}
			return spuser;
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x00225C14 File Offset: 0x00223E14
		public static List<SPAppJob> GetAllJobsForInstance(SqlSession dbSessionWrapper, Guid instanceId, Guid siteId)
		{
			ULS.SendTraceTag(791635U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetAllJobsForInstance on instance {0} on site {1}", new object[] { instanceId, siteId });
			List<SPAppJob> list2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllJobsForInstance - siteId '{0}', instanceId '{1}'", new object[] { siteId, instanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAllJobsForInstallation(new Guid?(instanceId), new Guid?(siteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						List<SPAppJob> list = new List<SPAppJob>();
						while (dataReader.Read())
						{
							SPAppJob spappJob = SprocWrappers.ReadJob(dataReader);
							list.Add(spappJob);
						}
						list2 = list;
					}
				}
			}
			return list2;
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x00225D18 File Offset: 0x00223F18
		public static SPAppJob GetJobById(SqlSession dbSessionWrapper, Guid appInstanceId, Guid jobId, Guid siteId)
		{
			ULS.SendTraceTag(1115529U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetJobById on job {0} on site {1} for instance {2}", new object[] { jobId, siteId, appInstanceId });
			SPAppJob spappJob2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetJobById - siteId '{0}', job '{1}', instance '{2}'", new object[] { siteId, jobId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetJobById(new Guid?(jobId), new Guid?(siteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(1115531U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Did not find job {0} on site {1} for instance {2}", new object[] { jobId, siteId, appInstanceId });
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_JobDoesNotExist", new object[0]), new object[] { jobId, appInstanceId }));
						}
						SPAppJob spappJob = SprocWrappers.ReadJob(dataReader);
						if (spappJob.InstallationId != appInstanceId)
						{
							ULS.SendTraceTag(1115530U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Found job {0} on site {1}; but the specified instance was {2}, and the real instance was {3}. Will throw as if it were not found.", new object[] { jobId, siteId, appInstanceId, spappJob.InstallationId });
							throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_JobDoesNotExist", new object[0]), new object[] { jobId, appInstanceId }));
						}
						spappJob2 = spappJob;
					}
				}
			}
			return spappJob2;
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x00225F6C File Offset: 0x0022416C
		private static SPAppJob ReadJob(IDataReader reader)
		{
			SPAppJobOperation spappJobOperation = (SPAppJobOperation)reader["Operation"];
			Guid guid = (Guid)reader["SiteId"];
			Guid guid2 = (Guid)reader["InstallationId"];
			Guid guid3 = (Guid)reader["Id"];
			return new SPAppJob(guid3, guid2, guid, spappJobOperation);
		}

		// Token: 0x06004556 RID: 17750 RVA: 0x00225FC8 File Offset: 0x002241C8
		public static void GetProgress(SqlSession dbSessionWrapper, SPAppJob job, out int tasksCompleted, out int totalTasks)
		{
			ULS.SendTraceTag(1836136300U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling GetProgress on job {0} for installation {1} on site {2}", new object[] { job.Id, job.InstallationId, job.SiteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetProgress - siteId '{0}', jobId '{1}'", new object[] { job.SiteId, job.Id })))
			{
				SqlParameter sqlParameter;
				SqlParameter sqlParameter2;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetProgress(new Guid?(job.Id), out sqlParameter, new Guid?(job.SiteId), out sqlParameter2))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					tasksCompleted = (int)sqlParameter2.Value;
					totalTasks = (int)sqlParameter.Value;
					ULS.SendTraceTag(1836136301U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "GetProgress on job {0} for installation {1} on site {2} returned {3}/{4}", new object[] { job.Id, job.InstallationId, job.SiteId, tasksCompleted, totalTasks });
				}
			}
		}

		// Token: 0x06004557 RID: 17751 RVA: 0x0022613C File Offset: 0x0022433C
		public static void RegisterDependency(SqlSession dbSessionWrapper, SPAppTask task, SPAppTask dependsOnTask, Guid siteId)
		{
			ULS.SendTraceTag(1836136302U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Registering dependency from task {0} of type {3} to task {1} of type {4} on site {2}", new object[]
			{
				task.TaskId,
				dependsOnTask.TaskId,
				siteId,
				task.Task.GetType().FullName,
				dependsOnTask.Task.GetType().FullName
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RegisterDependency - siteId '{0}', taskId '{1}'", new object[] { siteId, task.TaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RegisterDependency(new Guid?(task.TaskId), new Guid?(dependsOnTask.TaskId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004558 RID: 17752 RVA: 0x0022624C File Offset: 0x0022444C
		public static void SetAppInstallationProperty(SqlSession dbSessionWrapper, Task task, string key, string value)
		{
			ULS.SendTraceTag(1836136303U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting or overwriting task {0} of type {4} on site {3} property[{1}] = {2}", new object[]
			{
				task.DatabaseTaskId,
				key,
				value,
				task.SiteId,
				task.GetType().FullName
			});
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstallationProperty - databaseTaskId '{0}'", new object[] { task.DatabaseTaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppInstallationProperty(new Guid?(task.AppInstanceId), task.GetType().FullName, key, value, new Guid?(task.IsolationKey), new Guid?(task.SiteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004559 RID: 17753 RVA: 0x0022634C File Offset: 0x0022454C
		public static bool TryGetAppInstallationProperty(SqlSession dbSessionWrapper, Task task, string key, out string returnValue)
		{
			ULS.SendTraceTag(1836136304U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Getting task {0} of type {3} on site {2} property[{1}]", new object[]
			{
				task.DatabaseTaskId,
				key,
				task.SiteId,
				task.GetType().FullName
			});
			bool flag2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: TryGetAppInstallationProperty - databaseTaskId '{0}'", new object[] { task.DatabaseTaskId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstallationProperty(new Guid?(task.AppInstanceId), task.GetType().FullName, key, new Guid?(task.IsolationKey), new Guid?(task.SiteId)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						bool flag = dataReader.Read();
						if (flag)
						{
							object obj = dataReader["Value"];
							string text = ((obj is DBNull) ? null : ((string)obj));
							ULS.SendTraceTag(1836136305U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Got task {0} of type {4} on site {2} property[{1}] = {3}", new object[]
							{
								task.DatabaseTaskId,
								key,
								task.SiteId,
								(text == null) ? "<null>" : text,
								task.GetType().FullName
							});
							returnValue = text;
							flag2 = true;
						}
						else
						{
							ULS.SendTraceTag(1836136306U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Property '{0}' was null for task {1} of type {2}. Its job ID is {3} and its installation ID is {4}.", new object[]
							{
								key,
								task.DatabaseTaskId,
								task.GetType().FullName,
								task.JobId,
								task.AppInstanceId
							});
							returnValue = null;
							flag2 = false;
						}
					}
				}
			}
			return flag2;
		}

		// Token: 0x0600455A RID: 17754 RVA: 0x0022658C File Offset: 0x0022478C
		public static bool PeekIfWorkExists(SqlSession dbSessionWrapper)
		{
			ULS.SendTraceTag(1861402U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling PeekIfWorkExists in thread {0}", new object[] { Thread.CurrentThread.ManagedThreadId });
			bool flag;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: PeekIfWorkExists - ThreadId '{0}'", new object[] { Thread.CurrentThread.ManagedThreadId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_PeekIfWorkExists())
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					if (spsqlCommand.ReturnValue == 0)
					{
						flag = false;
					}
					else
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600455B RID: 17755 RVA: 0x00226654 File Offset: 0x00224854
		public static bool TryPullTask(SqlSession dbSessionWrapper, out SPAppTask returnTask)
		{
			ULS.SendTraceTag(1836136307U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Calling Pulltask in thread {0}", new object[] { Thread.CurrentThread.ManagedThreadId });
			bool flag4;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: TryPullTask - ThreadId '{0}'", new object[] { Thread.CurrentThread.ManagedThreadId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_PullTask(Environment.MachineName))
				{
					bool flag3;
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess))
					{
						bool flag = dataReader.Read();
						if (flag)
						{
							Guid guid = (Guid)dataReader["JobId"];
							Guid guid2 = (Guid)dataReader["TaskId"];
							string text = (string)dataReader["TaskType"];
							object obj = dataReader["PulledTime"];
							DateTime? dateTime = (DateTime?)obj;
							object obj2 = dataReader["FinishedTime"];
							DateTime? dateTime2 = null;
							int num = (int)dataReader["Retries"];
							bool flag2 = (bool)dataReader["IsRollback"];
							SPAppTaskOperation spappTaskOperation = (SPAppTaskOperation)dataReader["TaskOperation"];
							Guid guid3 = (Guid)dataReader["IsolationKey"];
							Guid guid4 = (Guid)dataReader["SiteId"];
							Guid guid5 = (Guid)dataReader["WebId"];
							Guid guid6 = (Guid)dataReader["InstallationId"];
							Guid guid7 = (Guid)dataReader["SiteSubscriptionId"];
							object obj3 = dataReader["JobCreatorId"];
							int? num2 = ((obj3 is DBNull) ? null : ((int?)obj3));
							ULS.SendTraceTag(1836136308U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "PullTask in thread {9} got task {0} in job {1} type {2} pulledTime {3} finishedtime {4} retries {5} operation {6} webid {7} siteid {8}, isRollback {10}, siteSubscriptionId {11}", new object[]
							{
								guid2,
								guid,
								text,
								dateTime,
								dateTime2,
								num,
								spappTaskOperation,
								guid5,
								guid4,
								Thread.CurrentThread.ManagedThreadId,
								flag2,
								guid7
							});
							SPUser spuser = SprocWrappers.GetSPUser(guid4, num2);
							Task task;
							using (SqlStream sqlStream = new SqlStream(dataReader, "TaskData", false))
							{
								task = Task.DeserializeTask(guid, guid2, text, sqlStream, dateTime, dateTime2, num, guid5, guid4, guid6, guid7, guid3, spuser);
							}
							returnTask = new SPAppTask(task, spappTaskOperation, flag2);
							flag3 = true;
						}
						else
						{
							returnTask = null;
							flag3 = false;
						}
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					flag4 = flag3;
				}
			}
			return flag4;
		}

		// Token: 0x0600455C RID: 17756 RVA: 0x002269AC File Offset: 0x00224BAC
		internal static Stream GetAppIcon(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, byte[] fingerprint, out IconFormat format)
		{
			Stream stream;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppIcon - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetRuntimeIcon(new Guid?(siteId), new Guid?(appInstanceId), fingerprint))
				{
					IDataReader dataReader = null;
					try
					{
						dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess);
						bool flag = dataReader.Read();
						if (!flag)
						{
							ULS.SendTraceTag(2109973U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Did not find icon for instance {0} on site {1}", new object[] { appInstanceId, siteId });
							throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoIconForInstance", new object[0]));
						}
						ULS.SendTraceTag(2109972U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Found icon for instance {0} on site {1}", new object[] { appInstanceId, siteId });
						format = (IconFormat)dataReader["IconFormat"];
						SqlStream sqlStream = new SqlStream(dataReader, "Icon", true);
						dataReader = null;
						stream = sqlStream;
					}
					finally
					{
						if (dataReader != null)
						{
							dataReader.Dispose();
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x0600455D RID: 17757 RVA: 0x00226B10 File Offset: 0x00224D10
		public static void AddAppRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, IconFormat format, Stream icon, byte[] fingerprint, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: AddAppRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_AddRuntimeIcon(new Guid?(siteId), new Guid?(iconId), new Guid?(appInstanceId), SprocWrappers.GetBytes(icon), new byte?((byte)format), fingerprint))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600455E RID: 17758 RVA: 0x00226BB8 File Offset: 0x00224DB8
		public static void RemoveAppRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RemoveRuntimeIcon(new Guid?(siteId), new Guid?(iconId), new Guid?(appInstanceId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600455F RID: 17759 RVA: 0x00226C50 File Offset: 0x00224E50
		public static void RemoveInactiveRuntimeIcons(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveInactiveRuntimeIcons - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RemoveInactiveRuntimeIcons(new Guid?(siteId), new Guid?(appInstanceId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004560 RID: 17760 RVA: 0x00226CE0 File Offset: 0x00224EE0
		public static void ActivateRuntimeIcon(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: ActivateRuntimeIcon - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_ActivateRuntimeIcon(new Guid?(siteId), new Guid?(appInstanceId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004561 RID: 17761 RVA: 0x00226D70 File Offset: 0x00224F70
		public static void SetRuntimeIconActive(SqlSession dbSessionWrapper, Guid appInstanceId, Guid iconId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetRuntimeIconActive - siteId '{0}', appInstanceId '{1}', iconId '{2}'", new object[] { siteId, appInstanceId, iconId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetRuntimeIconActive(new Guid?(siteId), new Guid?(iconId), new Guid?(appInstanceId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004562 RID: 17762 RVA: 0x00226E10 File Offset: 0x00225010
		public static void SetAppRuntimeSubstitutionString(SqlSession dbSessionWrapper, Guid appInstanceId, string key, string value, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeSubstitutionString - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeSubstitutionString(new Guid?(appInstanceId), key, value, new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004563 RID: 17763 RVA: 0x00226EA4 File Offset: 0x002250A4
		public static void SetAppRuntimeSubstitutionWebId(SqlSession dbSessionWrapper, Guid appInstanceId, string key, Guid webIdValue, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeSubstitutionWebId - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeSubstitutionWebId(new Guid?(appInstanceId), key, new Guid?(webIdValue), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004564 RID: 17764 RVA: 0x00226F3C File Offset: 0x0022513C
		public static void SetAppRuntimeMetadataInstalled(SqlSession dbSessionWrapper, Guid appInstanceId, bool installed, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeMetadataInstalled - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeMetadataInstalled(new Guid?(appInstanceId), new bool?(installed), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004565 RID: 17765 RVA: 0x00226FD4 File Offset: 0x002251D4
		public static void SetAppRuntimeMetadataIsKilled(SqlSession dbSessionWrapper, Guid appInstanceId, bool isKilled, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppRuntimeMetadataIsKilled - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppRuntimeMetadataIsKilled(new Guid?(appInstanceId), new bool?(isKilled), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004566 RID: 17766 RVA: 0x0022706C File Offset: 0x0022526C
		public static void EnsureAppRuntimeMetadata(SqlSession dbSessionWrapper, Guid appInstanceId, string oauthAppId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: EnsureAppRuntimeMetadata - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_EnsureAppRuntimeMetadata(new Guid?(appInstanceId), oauthAppId, new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004567 RID: 17767 RVA: 0x002270FC File Offset: 0x002252FC
		public static void RemoveAppRuntimeMetadata(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppRuntimeMetadata - siteId '{0}', appInstanceId '{1}'", new object[] { siteId, appInstanceId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_RemoveAppRuntimeMetadata(new Guid?(appInstanceId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x06004568 RID: 17768 RVA: 0x0022718C File Offset: 0x0022538C
		internal static Dictionary<Guid, string> GetAssetIdsFromProductIds(SqlSession dbSessionWrapper, IEnumerable<Guid> productIds)
		{
			Dictionary<Guid, string> dictionary2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAssetIdsFromProductIds", new object[0])))
			{
				SPStoredProceduresContent.tvpArrayOfGuids tvpArrayOfGuids;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAssetIdsFromProductIds(out tvpArrayOfGuids))
				{
					foreach (Guid guid in productIds)
					{
						tvpArrayOfGuids.Add(guid);
					}
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
						while (dataReader.Read())
						{
							Guid guid2 = (Guid)dataReader["ProductId"];
							object obj = dataReader["AssetId"];
							string text = ((obj is DBNull) ? null : ((string)obj));
							if (!dictionary.ContainsKey(guid2))
							{
								dictionary.Add(guid2, text);
							}
							else if (!string.IsNullOrEmpty(text) && string.IsNullOrEmpty(dictionary[guid2]))
							{
								dictionary[guid2] = text;
							}
							else
							{
								ULS.SendTraceTag(2470596U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.High, "Duplicate entries of AssetIds corresponding to ProductId {0}", new object[] { guid2 });
							}
						}
						dictionary2 = dictionary;
					}
				}
			}
			return dictionary2;
		}

		// Token: 0x06004569 RID: 17769 RVA: 0x0022733C File Offset: 0x0022553C
		internal static void SetAsyncDownloadAppForAppInstance(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, Guid appSourceInfoId)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAsyncDownloadAppForAppInstance", new object[0])))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAsyncDownloadAppForAppInstance(new Guid?(appInstanceId), new Guid?(appSourceInfoId), new Guid?(siteId)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600456A RID: 17770 RVA: 0x002273C0 File Offset: 0x002255C0
		internal static void GetInstalledAppInstanceIdsAndWebIdsForSite(SqlSession dbSessionWrapper, Guid siteId, out List<Guid> instanceIds, out List<Guid> webIds)
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAllAppInstanceIdsForSite", new object[0])))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetInstalledAppInstanceIdsForEntireSiteCollection(new Guid?(siteId)))
				{
					instanceIds = new List<Guid>(4);
					webIds = new List<Guid>(4);
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							Guid guid = (Guid)dataReader["Id"];
							Guid guid2 = (Guid)dataReader["WebId"];
							instanceIds.Add(guid);
							webIds.Add(guid2);
						}
					}
				}
			}
		}

		// Token: 0x0600456B RID: 17771 RVA: 0x0022749C File Offset: 0x0022569C
		public static void SetAppDatabaseMetadata(SqlSession dbSessionWrapper, Guid appInstallationId, string databaseName, Guid referenceId, string targetAppId, Guid siteId, SPAppSource source)
		{
			ULS.SendTraceTag(1353350U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting or overwriting App database metadata with siteId '{4}' appInstallationId '{0}' databaseName '{1}' referenceId '{2}' targetAppId '{3}'", new object[] { appInstallationId, databaseName, referenceId, targetAppId, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppDatabaseMetadata - appInstallationId '{0}'", new object[] { appInstallationId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppDatabaseMetadata(new Guid?(appInstallationId), databaseName, new Guid?(referenceId), targetAppId, new Guid?(siteId), new byte?((byte)source)))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
				}
			}
		}

		// Token: 0x0600456C RID: 17772 RVA: 0x00227578 File Offset: 0x00225778
		public static IList<Tuple<Guid, string, Guid, string>> GetAppDatabaseMetadata(SqlSession dbSessionWrapper, string oauthAppId, Guid siteId, int principalFlags)
		{
			ULS.SendTraceTag(2488209U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting App database metadata with siteId '{1}' AppPrincipalId '{0}', flags: {2}", new object[] { oauthAppId, siteId, principalFlags });
			IList<Tuple<Guid, string, Guid, string>> list = new List<Tuple<Guid, string, Guid, string>>(1);
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppDatabaseMetadata - AppPrincipalId '{0}'", new object[] { oauthAppId })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppDatabaseMetadataByAppPrincipal(oauthAppId, new Guid?(siteId), new int?(principalFlags)))
				{
					using (SqlDataReader sqlDataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							list.Add(new Tuple<Guid, string, Guid, string>((Guid)sqlDataReader["Id"], (string)sqlDataReader["DatabaseName"], (Guid)sqlDataReader["ReferenceId"], (string)sqlDataReader["TargetAppId"]));
						}
					}
				}
			}
			ULS.SendTraceTag(2488210U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Call returned {0} entries.", new object[] { list.Count });
			return list;
		}

		// Token: 0x0600456D RID: 17773 RVA: 0x002276D8 File Offset: 0x002258D8
		public static bool SetAppInstallationQuotaCounterState(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId, int status)
		{
			ULS.SendTraceTag(2144387U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Setting App InstanceId {0} and site {1}, with Quota Management Status {2}", new object[] { appInstanceId, siteId, status });
			bool flag = false;
			bool flag2;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: SetAppInstallationQuotaCounterState - appInstanceId '{0}', siteId '{1}', NewStatus '{2}'", new object[] { appInstanceId, siteId, status })))
			{
				Guid? guid = new Guid?(siteId);
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_SetAppInstallationQuotaCounterState(new Guid?(appInstanceId), guid, new byte?((byte)status), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 7)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					switch ((int)sqlParameter.Value)
					{
					case 0:
						flag = true;
						break;
					case 1:
						flag = false;
						break;
					case 2:
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstateQuotaManagementStatusChangeNotAllowed", new object[0]));
					}
					ULS.SendTraceTag(2144388U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Setting App InstanceId {0} and site {1}, with Quota Management Status {2}", new object[] { appInstanceId, siteId, status });
					flag2 = flag;
				}
			}
			return flag2;
		}

		// Token: 0x0600456E RID: 17774 RVA: 0x0022787C File Offset: 0x00225A7C
		public static byte GetAppInstallationQuotaCounterState(SqlSession dbSessionWrapper, Guid appInstanceId, Guid siteId)
		{
			ULS.SendTraceTag(2144389U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Getting App InstanceId {0} and site {1}", new object[] { appInstanceId, siteId });
			byte b;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetAppInstallationQuotaCounterState - appInstanceId '{0}', siteId '{1}''", new object[] { appInstanceId, siteId })))
			{
				Guid? guid = new Guid?(siteId);
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetAppInstallationQuotaCounterState(new Guid?(appInstanceId), guid, out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					int returnValue = spsqlCommand.ReturnValue;
					if (returnValue == 7)
					{
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_AppInstallationDoesNotExist", new object[0]));
					}
					SprocWrappers.HandleGenericReturnCodes(spsqlCommand.ReturnValue);
					if (sqlParameter.Value.Equals(DBNull.Value))
					{
						b = 0;
					}
					else
					{
						b = (byte)sqlParameter.Value;
					}
				}
			}
			return b;
		}

		// Token: 0x0600456F RID: 17775 RVA: 0x0022799C File Offset: 0x00225B9C
		internal static Dictionary<Guid, int> GetSiteSubscriptionAppsQuotaCountMap(SqlSession dbSessionWrapper)
		{
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: GetSiteSubscriptionAppsQuotaCountMap", new object[0])))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_Get_SiteSubscription_AppsQuotaCount_Catalog())
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							Guid guid = (Guid)dataReader["SiteSubscriptionId"];
							int num = (int)dataReader["CountInstances"];
							dictionary.Add(guid, num);
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x06004570 RID: 17776 RVA: 0x00227A64 File Offset: 0x00225C64
		public static void RemoveAppInstancePerms(SqlSession dbSessionWrapper, Guid siteId, Guid appInstanceId, Guid webId, string appPrincipalId)
		{
			ULS.SendTraceTag(2196556U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "Removing app's permission for app instance '{0}' in web '{1}' site '{2}'.", new object[] { appInstanceId, webId, siteId });
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "SprocWrappers: RemoveAppInstancePerms - appInstanceId '{0}'", new object[] { appInstanceId })))
			{
				SqlParameter sqlParameter;
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SecRemoveAppInstancePerms(new Guid?(siteId), new Guid?(appInstanceId), out sqlParameter))
				{
					dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
					if (sqlParameter.Value is bool)
					{
						bool flag = (bool)sqlParameter.Value;
						if (flag)
						{
							ULS.SendTraceTag(2196558U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} in site {1} has been removed.", new object[] { appPrincipalId, siteId });
						}
						else
						{
							ULS.SendTraceTag(2196559U, ULSCat.msoulscat_WSS_AppManagement, ULSTraceLevel.Medium, "All permission of app principal {0} in web {1} of site {2} has been removed.", new object[] { appPrincipalId, webId, siteId });
						}
					}
				}
			}
		}

		// Token: 0x06004571 RID: 17777 RVA: 0x00227BB4 File Offset: 0x00225DB4
		internal static void CommitAppResources(SqlSession dbSessionWrapper, Guid siteId, byte[] packageFingerprint, IEnumerable<AppResourceEntry> appResourceEntries)
		{
			ULS.SendTraceTag(1410640U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Committing App Resources with siteId '{0}' packageFingerPrint '{1}'", new object[] { siteId, packageFingerprint });
			SPStoredProceduresContent.tvpAppResourceEntries tvpAppResourceEntries;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_CommitAppResources(new Guid?(siteId), packageFingerprint, out tvpAppResourceEntries))
			{
				foreach (AppResourceEntry appResourceEntry in appResourceEntries)
				{
					tvpAppResourceEntries.Add(appResourceEntry.LanguageCultureId, appResourceEntry.Name, appResourceEntry.Value);
				}
				dbSessionWrapper.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004572 RID: 17778 RVA: 0x00227C74 File Offset: 0x00225E74
		private static byte ConvertAppStateToDatabaseValue(AppState appState)
		{
			switch (appState)
			{
			case AppState.Undefined:
				return byte.MaxValue;
			case AppState.Killed:
				return 0;
			case AppState.OK:
				return 1;
			case AppState.Withdrawn:
				return 2;
			case AppState.Flagged:
				return 3;
			default:
				return 1;
			}
		}

		// Token: 0x06004573 RID: 17779 RVA: 0x00227CB0 File Offset: 0x00225EB0
		private static SPAppSourceState ConvertDatabaseValueToAppSourceState(int appStateInt)
		{
			switch (appStateInt)
			{
			case 0:
				return SPAppSourceState.Revoked;
			case 1:
				return SPAppSourceState.OK;
			case 2:
				return SPAppSourceState.Withdrawn;
			case 3:
				return SPAppSourceState.Flagged;
			default:
				switch (appStateInt)
				{
				case 254:
					return SPAppSourceState.UpgradeImmediately;
				case 255:
					return SPAppSourceState.Removed;
				default:
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_InvalidAppSourceState", new object[0]));
				}
				break;
			}
		}

		// Token: 0x06004574 RID: 17780 RVA: 0x00227D14 File Offset: 0x00225F14
		private static byte[] GetSubscriptionIdAsByteArray(Guid subscriptionId)
		{
			byte[] array = null;
			if (subscriptionId != Guid.Empty)
			{
				array = subscriptionId.ToByteArray();
			}
			return array;
		}

		// Token: 0x06004575 RID: 17781 RVA: 0x00227D3C File Offset: 0x00225F3C
		public static Dictionary<string, TenantAppRecord> GetTenantAppInfo(SqlSession dbSessionWrapper, SPSite corpSite, SPWeb currentWeb, int lcid, bool onlyUIVisibleApps, out uint hash)
		{
			hash = 0U;
			Dictionary<string, TenantAppRecord> dictionary = new Dictionary<string, TenantAppRecord>();
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "tenantappinfo.ashx: Try to retrieve tenant app info siteId '{0}'", new object[] { corpSite.ID })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppInfo(new Guid?(corpSite.ID), new Guid?(corpSite.RootWeb.ID), new int?(lcid)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
						while (dataReader.Read())
						{
							Guid guid = (Guid)dataReader["AppInstallationId"];
							string text = ((dataReader["ValueKey"] is DBNull) ? null : ((string)dataReader["ValueKey"]));
							if (string.Equals(text, "remoteAppUrl", StringComparison.Ordinal))
							{
								string text2 = ((dataReader["ValueString"] is DBNull) ? null : ((string)dataReader["ValueString"]));
								if (text2 != null)
								{
									dictionary2[guid] = text2;
								}
							}
						}
						dataReader.NextResult();
						while (dataReader.Read())
						{
							TenantAppRecord tenantAppRecord = SprocWrappers.ReadTenantAppRecord(dataReader, corpSite.RootWeb, currentWeb, dictionary2);
							if (!onlyUIVisibleApps || SprocWrappers.IsUIVisible(tenantAppRecord.Status))
							{
								SPTenantAppInstanceData sptenantAppInstanceData = null;
								try
								{
									sptenantAppInstanceData = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(tenantAppRecord.TenantAppData);
								}
								catch (SerializationException)
								{
									ULS.SendTraceTag(1435106U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Failed to deserialize tenant app data: {0} for app: {1}.  This app will be skipped.", new object[] { tenantAppRecord.TenantAppData, tenantAppRecord.Id });
									continue;
								}
								string text3 = tenantAppRecord.Id.ToString("D");
								hash ^= tenantAppRecord.Hash;
								if (SprocWrappers.AppliesToThisWeb(sptenantAppInstanceData, currentWeb))
								{
									dictionary[text3] = tenantAppRecord;
								}
							}
						}
						dataReader.NextResult();
						Dictionary<string, TenantAppCustomAction> dictionary3 = new Dictionary<string, TenantAppCustomAction>();
						while (dataReader.Read())
						{
							Guid guid2 = (Guid)dataReader["AppInstallationId"];
							if (dictionary.ContainsKey(guid2.ToString("D")))
							{
								TenantAppRecord tenantAppRecord2 = dictionary[guid2.ToString("D")];
								TenantAppCustomAction tenantAppCustomAction = new TenantAppCustomAction();
								tenantAppCustomAction.AppId = guid2;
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
				}
			}
			hash = SprocWrappers.AddVersionToTenantAppHash(hash);
			return dictionary;
		}

		// Token: 0x06004576 RID: 17782 RVA: 0x002280A4 File Offset: 0x002262A4
		internal static uint GetTenantAppEtagInfo(SqlSession dbSessionWrapper, SPSite corpSite, bool onlyUIVisibleApps)
		{
			uint num = 0U;
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "Retrieve tenant app etag from site '{0}'", new object[] { corpSite.ID })))
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_App_GetTenantAppEtagInfo(new Guid?(corpSite.RootWeb.ID), new Guid?(corpSite.ID)))
				{
					using (IDataReader dataReader = dbSessionWrapper.ExecuteReader(spsqlCommand))
					{
						while (dataReader.Read())
						{
							uint num2 = Convert.ToUInt32(dataReader["Status"], CultureInfo.InvariantCulture);
							SPAppInstanceStatus spappInstanceStatus = (SPAppInstanceStatus)num2;
							if (!onlyUIVisibleApps || SprocWrappers.IsUIVisible(spappInstanceStatus))
							{
								Guid guid = (Guid)dataReader["AppInstallationId"];
								uint num3 = Convert.ToUInt32(dataReader["VersionMajor"], CultureInfo.InvariantCulture);
								uint num4 = Convert.ToUInt32(dataReader["VersionMinor"], CultureInfo.InvariantCulture);
								uint num5 = Convert.ToUInt32(dataReader["VersionBuild"], CultureInfo.InvariantCulture);
								uint num6 = Convert.ToUInt32(dataReader["VersionRevision"], CultureInfo.InvariantCulture);
								object obj = dataReader["TenantAppDataUpdateTime"];
								DateTime dateTime = ((obj is DBNull) ? DateTime.MinValue : ((DateTime)obj));
								num ^= SprocWrappers.GetHashForTenantApp(guid, num3, num4, num5, num6, dateTime, num2);
							}
						}
						ULS.SendTraceTag(1435137U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "calculated new tenantapp etag: {0} for coporate gallery site {1}.", new object[]
						{
							num.ToString(CultureInfo.InvariantCulture),
							corpSite.ID
						});
					}
				}
			}
			return SprocWrappers.AddVersionToTenantAppHash(num);
		}

		// Token: 0x06004577 RID: 17783 RVA: 0x002282A8 File Offset: 0x002264A8
		private static uint AddVersionToTenantAppHash(uint hash)
		{
			return hash ^ (uint)SPVersion.FullBuildVersion.GetHashCode();
		}

		// Token: 0x06004578 RID: 17784 RVA: 0x002282B6 File Offset: 0x002264B6
		private static uint GetHashForTenantApp(Guid id, uint major, uint minor, uint build, uint revision, DateTime updateTime, uint status)
		{
			return (uint)(id.GetHashCode() ^ (int)major ^ (int)minor ^ (int)build ^ (int)revision ^ updateTime.GetHashCode() ^ (int)status);
		}

		// Token: 0x06004579 RID: 17785 RVA: 0x002282E0 File Offset: 0x002264E0
		private static TenantAppRecord ReadTenantAppRecord(IDataReader reader, SPWeb tenantAppWeb, SPWeb currentWeb, Dictionary<Guid, string> remoteAppUrlTokens)
		{
			TenantAppRecord tenantAppRecord = new TenantAppRecord();
			tenantAppRecord.Id = (Guid)reader["AppInstallationId"];
			object obj = reader["CreationTime"];
			tenantAppRecord.CreationTime = ((obj is DBNull) ? null : ((DateTime?)obj));
			object obj2 = reader["InError"];
			tenantAppRecord.InError = ((obj2 is DBNull) ? null : ((bool?)obj2));
			tenantAppRecord.LaunchUrl = ((reader["LaunchUrl"] is DBNull) ? null : ((string)reader["LaunchUrl"]));
			tenantAppRecord.RemoteAppUrl = (remoteAppUrlTokens.ContainsKey(tenantAppRecord.Id) ? remoteAppUrlTokens[tenantAppRecord.Id] : null);
			tenantAppRecord.OAuthId = ((reader["OAuthAppId"] is DBNull) ? null : ((string)reader["OAuthAppId"]));
			SPAppInstanceStatus spappInstanceStatus = (SPAppInstanceStatus)((byte)reader["Status"]);
			tenantAppRecord.Status = spappInstanceStatus;
			tenantAppRecord.Title = ((reader["Title"] is DBNull) ? null : ((string)reader["Title"]));
			tenantAppRecord.ProductId = (Guid)reader["ProductId"];
			tenantAppRecord.TenantAppData = ((reader["TenantAppData"] is DBNull) ? null : ((string)reader["TenantAppData"]));
			object obj3 = reader["TenantAppDataUpdateTime"];
			tenantAppRecord.TenantAppDataUpdateTime = ((obj3 is DBNull) ? null : ((DateTime?)obj3));
			uint num = Convert.ToUInt32(reader["VersionMajor"], CultureInfo.InvariantCulture);
			tenantAppRecord.MajorVersion = num;
			uint num2 = Convert.ToUInt32(reader["VersionMinor"], CultureInfo.InvariantCulture);
			tenantAppRecord.MinorVersion = num2;
			uint num3 = Convert.ToUInt32(reader["VersionBuild"], CultureInfo.InvariantCulture);
			tenantAppRecord.BuildVersion = num3;
			uint num4 = Convert.ToUInt32(reader["VersionRevision"], CultureInfo.InvariantCulture);
			tenantAppRecord.RevisionVersion = num4;
			tenantAppRecord.Source = Convert.ToUInt32(reader["AppSource"], CultureInfo.InvariantCulture);
			tenantAppRecord.ContentMarket = ((reader["ContentMarket"] is DBNull) ? null : ((string)reader["ContentMarket"]));
			tenantAppRecord.AssetId = ((reader["AssetId"] is DBNull) ? null : ((string)reader["AssetId"]));
			tenantAppRecord.Hash = SprocWrappers.GetHashForTenantApp(tenantAppRecord.Id, num, num2, num3, num4, (tenantAppRecord.TenantAppDataUpdateTime == null) ? DateTime.MinValue : tenantAppRecord.TenantAppDataUpdateTime.Value, Convert.ToUInt32(spappInstanceStatus, CultureInfo.InvariantCulture));
			string text = ((reader["TempIconUrl"] is DBNull) ? null : ((string)reader["TempIconUrl"]));
			byte[] array = (byte[])reader["PackageFingerprint"];
			tenantAppRecord.PackageFingerprint = array;
			bool flag = Convert.ToBoolean(reader["IsIconHosted"], CultureInfo.InvariantCulture);
			if (flag && spappInstanceStatus == SPAppInstanceStatus.Installed)
			{
				tenantAppRecord.AbsoluteIconUrl = SPUtility.GetWebLayoutsFolder(currentWeb) + SPAppInstance.GenerateRelativeIconUrl(tenantAppRecord.Id, array) + "&TenantApp=1";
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

		// Token: 0x0600457A RID: 17786 RVA: 0x002286E0 File Offset: 0x002268E0
		private static bool AppliesToThisWeb(SPTenantAppInstanceData tenantAppInstanceData, SPWeb web)
		{
			string url = web.Site.Url;
			string text = SPTenantAppInstanceData.CombineWebTemplateName(web.WebTemplateId, (int)web.Configuration);
			string text2 = string.Empty;
			text2 = web.Site.ServerRelativePath.DecodedUrl;
			Guid id = web.Site.ID;
			return tenantAppInstanceData.ShouldApplyTo(text2, url, id, text);
		}

		// Token: 0x0600457B RID: 17787 RVA: 0x00228738 File Offset: 0x00226938
		private static bool IsUIVisible(SPAppInstanceStatus status)
		{
			return status == SPAppInstanceStatus.Installed || status == SPAppInstanceStatus.Disabled || status == SPAppInstanceStatus.Disabling || status == SPAppInstanceStatus.SecretRolling;
		}

		// Token: 0x04002BBC RID: 11196
		private const string PrimaryAppPrefix = "App";

		// Token: 0x020006F2 RID: 1778
		private static class ColumnNames
		{
			// Token: 0x04002BBD RID: 11197
			public const string JobId = "JobId";

			// Token: 0x04002BBE RID: 11198
			public const string TaskId = "TaskId";

			// Token: 0x04002BBF RID: 11199
			public const string TaskType = "TaskType";

			// Token: 0x04002BC0 RID: 11200
			public const string TaskData = "TaskData";

			// Token: 0x04002BC1 RID: 11201
			public const string PulledTime = "PulledTime";

			// Token: 0x04002BC2 RID: 11202
			public const string FinishedTime = "FinishedTime";

			// Token: 0x04002BC3 RID: 11203
			public const string Retries = "Retries";

			// Token: 0x04002BC4 RID: 11204
			public const string TaskOperation = "TaskOperation";

			// Token: 0x04002BC5 RID: 11205
			public const string IsRollback = "IsRollback";

			// Token: 0x04002BC6 RID: 11206
			public const string WebId = "WebId";

			// Token: 0x04002BC7 RID: 11207
			public const string SiteId = "SiteId";

			// Token: 0x04002BC8 RID: 11208
			public const string Status = "Status";

			// Token: 0x04002BC9 RID: 11209
			public const string InstallationId = "InstallationId";

			// Token: 0x04002BCA RID: 11210
			public const string Title = "Title";

			// Token: 0x04002BCB RID: 11211
			public const string LocalizedTitle = "LocalizedTitle";

			// Token: 0x04002BCC RID: 11212
			public const string LaunchUrl = "LaunchUrl";

			// Token: 0x04002BCD RID: 11213
			public const string ProductId = "ProductId";

			// Token: 0x04002BCE RID: 11214
			public const string PackageFingerprint = "PackageFingerprint";

			// Token: 0x04002BCF RID: 11215
			public const string RemoteAppUrl = "RemoteAppUrl";

			// Token: 0x04002BD0 RID: 11216
			public const string AppWebUrl = "AppWebUrl";

			// Token: 0x04002BD1 RID: 11217
			public const string Id = "Id";

			// Token: 0x04002BD2 RID: 11218
			public const string UpdateAvailable = "UpdateAvailable";

			// Token: 0x04002BD3 RID: 11219
			public const string SourceState = "SourceState";

			// Token: 0x04002BD4 RID: 11220
			public const string InError = "InError";

			// Token: 0x04002BD5 RID: 11221
			public const string AssetId = "AssetId";

			// Token: 0x04002BD6 RID: 11222
			public const string ContentMarket = "ContentMarket";

			// Token: 0x04002BD7 RID: 11223
			public const string VersionMajor = "VersionMajor";

			// Token: 0x04002BD8 RID: 11224
			public const string VersionMinor = "VersionMinor";

			// Token: 0x04002BD9 RID: 11225
			public const string VersionBuild = "VersionBuild";

			// Token: 0x04002BDA RID: 11226
			public const string VersionRevision = "VersionRevision";

			// Token: 0x04002BDB RID: 11227
			public const string OAuthAppId = "OAuthAppId";

			// Token: 0x04002BDC RID: 11228
			public const string Operation = "Operation";

			// Token: 0x04002BDD RID: 11229
			public const string Value = "Value";

			// Token: 0x04002BDE RID: 11230
			public const string ValueKey = "ValueKey";

			// Token: 0x04002BDF RID: 11231
			public const string ValueString = "ValueString";

			// Token: 0x04002BE0 RID: 11232
			public const string Package = "Package";

			// Token: 0x04002BE1 RID: 11233
			public const string TenantAppDataUpdateTime = "TenantAppDataUpdateTime";

			// Token: 0x04002BE2 RID: 11234
			public const string TenantAppData = "TenantAppData";

			// Token: 0x04002BE3 RID: 11235
			public const string AppInstallationId = "AppInstallationId";

			// Token: 0x04002BE4 RID: 11236
			public const string DatabaseName = "DatabaseName";

			// Token: 0x04002BE5 RID: 11237
			public const string ReferenceId = "ReferenceId";

			// Token: 0x04002BE6 RID: 11238
			public const string TargetAppId = "TargetAppId";

			// Token: 0x04002BE7 RID: 11239
			public const string AppSource = "AppSource";

			// Token: 0x04002BE8 RID: 11240
			public const string IsDownloadInvalidated = "IsDownloadInvalidated";

			// Token: 0x04002BE9 RID: 11241
			public const string DownloadProgress = "DownloadProgress";

			// Token: 0x04002BEA RID: 11242
			public const string IsDownloadComplete = "IsDownloadComplete";

			// Token: 0x04002BEB RID: 11243
			public const string SiteSubscriptionId = "SiteSubscriptionId";

			// Token: 0x04002BEC RID: 11244
			public const string CreationTime = "CreationTime";

			// Token: 0x04002BED RID: 11245
			public const string CustomActionId = "CustomActionId";

			// Token: 0x04002BEE RID: 11246
			public const string CustomActionXml = "CustomActionXml";

			// Token: 0x04002BEF RID: 11247
			public const string Manifest = "Manifest";

			// Token: 0x04002BF0 RID: 11248
			public const string IsolationKey = "IsolationKey";

			// Token: 0x04002BF1 RID: 11249
			public const string LastJobOperation = "LastJobOperation";

			// Token: 0x04002BF2 RID: 11250
			public const string WasLastJobCancelled = "WasLastJobCancelled";

			// Token: 0x04002BF3 RID: 11251
			public const string WasLastJobManuallyCancelled = "WasLastJobManuallyCancelled";

			// Token: 0x04002BF4 RID: 11252
			public const string SubscriptionId = "SubscriptionId";

			// Token: 0x04002BF5 RID: 11253
			public const string IsIconHosted = "IsIconHosted";

			// Token: 0x04002BF6 RID: 11254
			public const string TempIconUrl = "TempIconUrl";

			// Token: 0x04002BF7 RID: 11255
			public const string Icon = "Icon";

			// Token: 0x04002BF8 RID: 11256
			public const string IconFormat = "IconFormat";

			// Token: 0x04002BF9 RID: 11257
			public const string PreviousSourceInfoId = "PreviousSourceInfoId";

			// Token: 0x04002BFA RID: 11258
			public const string CountInstances = "CountInstances";

			// Token: 0x04002BFB RID: 11259
			public const string CreatorId = "CreatorId";

			// Token: 0x04002BFC RID: 11260
			public const string ErrorDetails = "ErrorDetails";

			// Token: 0x04002BFD RID: 11261
			public const string SettingsPageUrl = "SettingsPageUrl";

			// Token: 0x04002BFE RID: 11262
			public const string JobCreatorId = "JobCreatorId";

			// Token: 0x04002BFF RID: 11263
			public const string AppWebDomainId = "AppWebDomainId";

			// Token: 0x04002C00 RID: 11264
			public const string IsDisabled = "IsDisabled";

			// Token: 0x04002C01 RID: 11265
			public const string SourceInfoId = "SourceInfoId";

			// Token: 0x04002C02 RID: 11266
			public const string InstallationLCID = "InstallationLocale";

			// Token: 0x04002C03 RID: 11267
			public const string LastDownloadProgressUpdate = "LastDownloadProgressUpdate";
		}
	}
}
