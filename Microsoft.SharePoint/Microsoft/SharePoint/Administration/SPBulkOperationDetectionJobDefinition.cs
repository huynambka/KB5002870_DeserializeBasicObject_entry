using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.MicroService;
using Microsoft.SharePoint.Utilities;
using OneDrive.Activity.Events;
using OneDrive.Activity.Identity;
using OneDrive.Activity.Objects;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020002B9 RID: 697
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("FF27A3BD-F4B7-4E7B-8294-64F209EC54CF")]
	internal class SPBulkOperationDetectionJobDefinition : SPContentDatabaseJobDefinition
	{
		// Token: 0x060022D0 RID: 8912 RVA: 0x001E42C7 File Offset: 0x001E24C7
		public SPBulkOperationDetectionJobDefinition()
		{
		}

		// Token: 0x060022D1 RID: 8913 RVA: 0x001E42CF File Offset: 0x001E24CF
		public SPBulkOperationDetectionJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060022D2 RID: 8914 RVA: 0x001E42D9 File Offset: 0x001E24D9
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleBulkOperationDetection", new object[0]);
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060022D3 RID: 8915 RVA: 0x001E42EB File Offset: 0x001E24EB
		public override string Description
		{
			get
			{
				return SPResource.GetString("TimerJobDescriptionBulkOperationDetection", new object[0]);
			}
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x001E4300 File Offset: 0x001E2500
		public override void Execute(SPContentDatabase db, SPJobState jobState)
		{
			if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
			{
				return;
			}
			if (!db.SupportsBulkOperationDetection)
			{
				return;
			}
			if (!this.EnableJob(db))
			{
				return;
			}
			try
			{
				DateTime utcNow = DateTime.UtcNow;
				ArrayList arrayList = this.DetectBulkOperations(db);
				ULS.SendTraceTag(36799517U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: {0} bulk operation records returned,", new object[] { arrayList.Count });
				if (arrayList.Count >= 5000)
				{
					ULS.SendTraceTag(36799518U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Bulk operation record query maxed out.");
				}
				Guid guid = Guid.Empty;
				Guid guid2 = Guid.Empty;
				Guid guid3 = Guid.Empty;
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < arrayList.Count; i++)
				{
					try
					{
						object[] array = (object[])arrayList[i];
						guid = (Guid)array[(int)((UIntPtr)0)];
						guid2 = (Guid)array[(int)((UIntPtr)2)];
						guid3 = (Guid)array[(int)((UIntPtr)1)];
						num = (int)array[(int)((UIntPtr)3)];
						int num3 = (int)array[(int)((UIntPtr)4)];
						if (!(array[(int)((UIntPtr)5)] is DBNull))
						{
							string text = (string)array[(int)((UIntPtr)5)];
							if (guid == Guid.Empty)
							{
								ULS.SendTraceTag(36799519U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute. Ignoring Guid.Empty rows in the DB.");
							}
							else
							{
								this.ProcessBulkOperationNotification(db, guid, guid3, guid2, num, num3, text);
								num2++;
								if (jobState.ShouldStop || !SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
								{
									ULS.SendTraceTag(36799520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: System asks for stop on content database {0} Id: {1} Bulk operation records processed: {2} or {3}", new object[]
									{
										db.Name,
										db.Id.ToString(),
										num2,
										arrayList.Count
									});
									break;
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(36799521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute. Failure while processing bulk operation detection. SiteId {0} ListId {1} ModifiedById {2} Exception: {3}", new object[]
						{
							guid.ToString(),
							guid2.ToString(),
							num,
							ex.ToString()
						});
					}
				}
				TimeSpan timeSpan = DateTime.UtcNow - utcNow;
				ULS.SendTraceTag(36799522U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: Completed on content database {0} Id: {1} Bulk operation records processed: {2} of {3} in {4} seconds.", new object[]
				{
					db.Name,
					db.Id.ToString(),
					num2,
					arrayList.Count,
					timeSpan.TotalSeconds
				});
				if (timeSpan.TotalMinutes >= 20.0)
				{
					ULS.SendTraceTag(36799523U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Timer job elapsed processing time exceeded {0} minutes on {1} Id: {2} Processed {3} records in {4} minutes.", new object[]
					{
						20,
						db.Name,
						db.Id.ToString(),
						arrayList.Count,
						timeSpan.TotalMinutes
					});
				}
				SPBulkOperationDetectionJobDefinition.SetTelemetryTokenInDB(db);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(36799552U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Exception: {0}", new object[] { ex2.ToString() });
			}
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x001E469C File Offset: 0x001E289C
		internal static void SetTelemetryTokenInDB(SPContentDatabase db)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2}", new object[]
			{
				DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
				Environment.MachineName,
				ULS.CorrelationGetVisibleID().ToString()
			});
			db.SetDatabaseInformation("BulkOperationDetectionJobTelemetryToken", text);
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x001E4700 File Offset: 0x001E2900
		private void ProcessBulkOperationNotification(SPContentDatabase db, Guid siteId, Guid webId, Guid listId, int userId, int count, string strListTitle)
		{
			ULS.SendTraceTag(36799553U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Threshold exceeded: {0} bulk operations detected in {1} minutes. SiteId {2} WebId {3} ListId {4} UserId {5}", new object[]
			{
				count,
				20,
				siteId.ToString(),
				webId.ToString(),
				listId.ToString(),
				userId
			});
			if (this.EnableEmailNotifications(db, siteId))
			{
				this.SendBulkDeleteNotification(siteId, webId, userId);
			}
			this.UpdateLastBulkOperationNotificationTime(db, siteId, listId);
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x001E4798 File Offset: 0x001E2998
		private ArrayList DetectBulkOperations(SPContentDatabase db)
		{
			ArrayList arrayList = new ArrayList();
			ULS.SendTraceTag(36799554U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.DetectBulkOperations: Running detect query on content database {0} Id: {1}", new object[]
			{
				db.Name,
				db.Id.ToString()
			});
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DetectBulkOperations(new int?(20), new int?(5000), new int?(30), new int?(1440)))
				{
					using (SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(spsqlCommand))
					{
						while (sqlDataReader.Read())
						{
							object[] array = new object[sqlDataReader.FieldCount];
							sqlDataReader.GetValues(array);
							arrayList.Add(array);
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36799556U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.DetectBulkOperations: Failure on content database {0} Id: {1}; Exception: {2}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					ex
				});
			}
			return arrayList;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x001E48E0 File Offset: 0x001E2AE0
		private void UpdateLastBulkOperationNotificationTime(SPContentDatabase db, Guid siteId, Guid listId)
		{
			ULS.SendTraceTag(36799557U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateLastBulkOperationNotificationTime: Running sproc on database {0} Id {1} SiteId {2} ListId {3}", new object[]
			{
				db.Name,
				db.Id.ToString(),
				siteId.ToString(),
				listId.ToString()
			});
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateLastBulkOperationNotificationTime(new Guid?(siteId), new Guid?(listId)))
				{
					db.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36799558U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.UpdateLastBulkOperationNotificationTime: Failure on content database {0} Id: {1}; Exception: {2}", new object[]
				{
					db.Name,
					db.Id.ToString(),
					ex
				});
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x001E49E4 File Offset: 0x001E2BE4
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x001E49E8 File Offset: 0x001E2BE8
		private bool EnableJob(SPContentDatabase db)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableBulkOperationDetectionDatabase))
			{
				string databaseInformation = db.GetDatabaseInformation("EnableBulkOperationDetectionJob");
				if (!string.IsNullOrEmpty(databaseInformation))
				{
					return true;
				}
			}
			return SPFarm.CheckFlag(ServerDebugFlags.EnableBulkOperationDetection) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableBulkOperationDetection);
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x001E4A30 File Offset: 0x001E2C30
		private bool EnableEmailNotifications(SPContentDatabase db, Guid siteId)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableBulkOperationEmailSite))
			{
				if (!this.bSiteIdsFetched)
				{
					this.m_strSiteIds = db.GetDatabaseInformation("EnableBulkOperationEmailSites");
					this.bSiteIdsFetched = true;
				}
				if (!string.IsNullOrEmpty(this.m_strSiteIds))
				{
					char[] array = new char[] { ',' };
					string[] array2 = this.m_strSiteIds.Split(array);
					foreach (string text in array2)
					{
						Guid empty = Guid.Empty;
						if (Guid.TryParse(text, out empty) && empty == siteId)
						{
							return true;
						}
					}
				}
			}
			return SPFarm.CheckFlag(ServerDebugFlags.EnableBulkOperationEmail) || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableBulkOperationEmail);
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x001E4AEC File Offset: 0x001E2CEC
		private void SendBulkDeleteNotification(Guid siteId, Guid webId, int userId)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException("SiteId can not be empty.");
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("BulkDeleteEmailNotification", TaggingUtilities.ReserveTag(36799559U), TaggingUtilities.ReserveTag(36799560U), TaggingUtilities.ReserveTag(36799561U), SPLogType.Diagnostic, null))
			{
				try
				{
					using (SPSite spsite = new SPSite(siteId))
					{
						using (SPWeb spweb = spsite.OpenWeb(webId))
						{
							string url = spweb.Url;
							string text = Guid.NewGuid().ToString();
							string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								url,
								SPUtility.GetLayoutsFolder(spweb.Site)
							});
							string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/RecycleBin.aspx?lsrc=bdmsg&activityId={1}", new object[] { text2, text });
							SPUser spuser;
							StorageItemType storageItemType;
							if (spweb.WebTemplateId == 21)
							{
								spuser = spsite.Owner;
								storageItemType = StorageItemType.MySite;
							}
							else
							{
								spuser = spweb.GetUserById(userId);
								storageItemType = StorageItemType.TeamSite;
							}
							SharePointIdentity sharePointIdentity = new SharePointIdentity
							{
								Email = spuser.Email,
								UserPrincipalName = spuser.Email,
								FriendlyName = spuser.Name
							};
							MassDeleteActivityEvent massDeleteActivityEvent = new MassDeleteActivityEvent
							{
								Actor = new SystemActivityIdentity(),
								Timestamp = DateTimeOffset.UtcNow,
								SendEmail = true,
								ActivityId = text,
								DeletionTime = DateTimeOffset.UtcNow,
								Object = new SharepointItem
								{
									ItemType = storageItemType,
									Url = url,
									RecycleBinUrl = text3,
									Owner = sharePointIdentity
								}
							};
							List<ActivityIdentity> list = new List<ActivityIdentity>();
							list.Add(sharePointIdentity);
							try
							{
								NotificationManager.SendPushNotification(massDeleteActivityEvent, list, spweb);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(36799562U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBulkDeleteNotificationHelper.SendBulkDeleteNotification: Unmanaged NotificationManager.SendPushNotification failed. Error message: {0}", new object[] { ex.Message });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36799563U), ex, null);
								throw;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(36799564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBulkDeleteNotificationHelper.SendBulkDeleteNotification: Cannot send bulk delete notification for site with id {0}; Exception {3}, error message: {1}, stack {2}", new object[]
					{
						siteId,
						ex2.Message,
						ex2.StackTrace,
						ex2.GetType()
					});
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36799565U), ex2, null);
					throw;
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x04001740 RID: 5952
		internal const string DefaultName = "job-bulk-operation-detection";

		// Token: 0x04001741 RID: 5953
		private const string c_DBInfoTelemetryToken = "BulkOperationDetectionJobTelemetryToken";

		// Token: 0x04001742 RID: 5954
		private const string c_EnableBulkOperationDetectionDatabase = "EnableBulkOperationDetectionJob";

		// Token: 0x04001743 RID: 5955
		private const string c_EnableBulkOperationEmailSites = "EnableBulkOperationEmailSites";

		// Token: 0x04001744 RID: 5956
		private const int c_DetectionWindowInMinutes = 20;

		// Token: 0x04001745 RID: 5957
		private const int c_RowLimitReturned = 5000;

		// Token: 0x04001746 RID: 5958
		private const int c_BulkOperationDetectionThreshold = 30;

		// Token: 0x04001747 RID: 5959
		private const int c_NotificationSupressionWindowHours = 24;

		// Token: 0x04001748 RID: 5960
		private string m_strSiteIds;

		// Token: 0x04001749 RID: 5961
		private bool bSiteIdsFetched;

		// Token: 0x020002BA RID: 698
		private enum BulkOperationRecord
		{
			// Token: 0x0400174B RID: 5963
			Min,
			// Token: 0x0400174C RID: 5964
			SiteId = 0,
			// Token: 0x0400174D RID: 5965
			WebId,
			// Token: 0x0400174E RID: 5966
			ListId,
			// Token: 0x0400174F RID: 5967
			ModifiedById,
			// Token: 0x04001750 RID: 5968
			Count,
			// Token: 0x04001751 RID: 5969
			ListTitle,
			// Token: 0x04001752 RID: 5970
			Max
		}
	}
}
