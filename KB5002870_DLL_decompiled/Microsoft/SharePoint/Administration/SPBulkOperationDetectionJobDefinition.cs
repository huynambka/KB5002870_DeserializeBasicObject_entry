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

namespace Microsoft.SharePoint.Administration;

[Guid("FF27A3BD-F4B7-4E7B-8294-64F209EC54CF")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPBulkOperationDetectionJobDefinition : SPContentDatabaseJobDefinition
{
	private enum BulkOperationRecord
	{
		Min = 0,
		SiteId = 0,
		WebId = 1,
		ListId = 2,
		ModifiedById = 3,
		Count = 4,
		ListTitle = 5,
		Max = 6
	}

	internal const string DefaultName = "job-bulk-operation-detection";

	private const string c_DBInfoTelemetryToken = "BulkOperationDetectionJobTelemetryToken";

	private const string c_EnableBulkOperationDetectionDatabase = "EnableBulkOperationDetectionJob";

	private const string c_EnableBulkOperationEmailSites = "EnableBulkOperationEmailSites";

	private const int c_DetectionWindowInMinutes = 20;

	private const int c_RowLimitReturned = 5000;

	private const int c_BulkOperationDetectionThreshold = 30;

	private const int c_NotificationSupressionWindowHours = 24;

	private string m_strSiteIds;

	private bool bSiteIdsFetched;

	public override string DisplayName => SPResource.GetString("TimerJobTitleBulkOperationDetection");

	public override string Description => SPResource.GetString("TimerJobDescriptionBulkOperationDetection");

	public override bool EnableBackup => true;

	public SPBulkOperationDetectionJobDefinition()
	{
	}

	public SPBulkOperationDetectionJobDefinition(string name, SPWebApplication webApplication)
		: base(name, webApplication)
	{
	}

	public override void Execute(SPContentDatabase db, SPJobState jobState)
	{
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(db) || !db.SupportsBulkOperationDetection || !EnableJob(db))
		{
			return;
		}
		try
		{
			DateTime utcNow = DateTime.UtcNow;
			ArrayList arrayList = DetectBulkOperations(db);
			ULS.SendTraceTag(36799517u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: {0} bulk operation records returned,", arrayList.Count);
			if (arrayList.Count >= 5000)
			{
				ULS.SendTraceTag(36799518u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Bulk operation record query maxed out.");
			}
			Guid guid = Guid.Empty;
			Guid listId = Guid.Empty;
			Guid empty = Guid.Empty;
			int num = 0;
			int num2 = 0;
			string text = null;
			int num3 = 0;
			for (int i = 0; i < arrayList.Count; i++)
			{
				try
				{
					object[] array = (object[])arrayList[i];
					guid = (Guid)array[0];
					listId = (Guid)array[2];
					empty = (Guid)array[1];
					num = (int)array[3];
					num2 = (int)array[4];
					if (array[5] is DBNull)
					{
						continue;
					}
					text = (string)array[5];
					if (guid == Guid.Empty)
					{
						ULS.SendTraceTag(36799519u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute. Ignoring Guid.Empty rows in the DB.");
						continue;
					}
					ProcessBulkOperationNotification(db, guid, empty, listId, num, num2, text);
					num3++;
					if (!jobState.ShouldStop && SPContentDatabaseJobDefinition.CanProcessContentDatabase(db))
					{
						continue;
					}
					ULS.SendTraceTag(36799520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: System asks for stop on content database {0} Id: {1} Bulk operation records processed: {2} or {3}", db.Name, db.Id.ToString(), num3, arrayList.Count);
					break;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(36799521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute. Failure while processing bulk operation detection. SiteId {0} ListId {1} ModifiedById {2} Exception: {3}", guid.ToString(), listId.ToString(), num, ex.ToString());
				}
			}
			TimeSpan timeSpan = DateTime.UtcNow - utcNow;
			ULS.SendTraceTag(36799522u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.Execute: Completed on content database {0} Id: {1} Bulk operation records processed: {2} of {3} in {4} seconds.", db.Name, db.Id.ToString(), num3, arrayList.Count, timeSpan.TotalSeconds);
			if (timeSpan.TotalMinutes >= 20.0)
			{
				ULS.SendTraceTag(36799523u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Timer job elapsed processing time exceeded {0} minutes on {1} Id: {2} Processed {3} records in {4} minutes.", 20, db.Name, db.Id.ToString(), arrayList.Count, timeSpan.TotalMinutes);
			}
			SetTelemetryTokenInDB(db);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36799552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.Execute: Exception: {0}", ex2.ToString());
		}
	}

	internal static void SetTelemetryTokenInDB(SPContentDatabase db)
	{
		string value = string.Format(CultureInfo.InvariantCulture, "{0},{1},{2}", new object[3]
		{
			DateTime.UtcNow.ToString(CultureInfo.InvariantCulture),
			Environment.MachineName,
			ULS.CorrelationGetVisibleID().ToString()
		});
		db.SetDatabaseInformation("BulkOperationDetectionJobTelemetryToken", value);
	}

	private void ProcessBulkOperationNotification(SPContentDatabase db, Guid siteId, Guid webId, Guid listId, int userId, int count, string strListTitle)
	{
		ULS.SendTraceTag(36799553u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Threshold exceeded: {0} bulk operations detected in {1} minutes. SiteId {2} WebId {3} ListId {4} UserId {5}", count, 20, siteId.ToString(), webId.ToString(), listId.ToString(), userId);
		if (EnableEmailNotifications(db, siteId))
		{
			SendBulkDeleteNotification(siteId, webId, userId);
		}
		UpdateLastBulkOperationNotificationTime(db, siteId, listId);
	}

	private ArrayList DetectBulkOperations(SPContentDatabase db)
	{
		ArrayList arrayList = new ArrayList();
		ULS.SendTraceTag(36799554u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPBulkOperationDetection.DetectBulkOperations: Running detect query on content database {0} Id: {1}", db.Name, db.Id.ToString());
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DetectBulkOperations(20, 5000, 30, 1440);
			using SqlDataReader sqlDataReader = db.SqlSession.ExecuteReader(sPSqlCommand);
			while (sqlDataReader.Read())
			{
				object[] array = new object[sqlDataReader.FieldCount];
				sqlDataReader.GetValues(array);
				arrayList.Add(array);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36799556u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.DetectBulkOperations: Failure on content database {0} Id: {1}; Exception: {2}", db.Name, db.Id.ToString(), ex);
		}
		return arrayList;
	}

	private void UpdateLastBulkOperationNotificationTime(SPContentDatabase db, Guid siteId, Guid listId)
	{
		ULS.SendTraceTag(36799557u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "UpdateLastBulkOperationNotificationTime: Running sproc on database {0} Id {1} SiteId {2} ListId {3}", db.Name, db.Id.ToString(), siteId.ToString(), listId.ToString());
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateLastBulkOperationNotificationTime(siteId, listId);
			db.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(36799558u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPBulkOperationDetection.UpdateLastBulkOperationNotificationTime: Failure on content database {0} Id: {1}; Exception: {2}", db.Name, db.Id.ToString(), ex);
		}
	}

	private bool EnableJob(SPContentDatabase db)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)1107))
		{
			string databaseInformation = db.GetDatabaseInformation("EnableBulkOperationDetectionJob");
			if (!string.IsNullOrEmpty(databaseInformation))
			{
				return true;
			}
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)1106))
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableBulkOperationDetection);
		}
		return true;
	}

	private bool EnableEmailNotifications(SPContentDatabase db, Guid siteId)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)1109))
		{
			if (!bSiteIdsFetched)
			{
				m_strSiteIds = db.GetDatabaseInformation("EnableBulkOperationEmailSites");
				bSiteIdsFetched = true;
			}
			if (!string.IsNullOrEmpty(m_strSiteIds))
			{
				char[] separator = new char[1] { ',' };
				string[] array = m_strSiteIds.Split(separator);
				string[] array2 = array;
				foreach (string input in array2)
				{
					Guid result = Guid.Empty;
					if (Guid.TryParse(input, out result) && result == siteId)
					{
						return true;
					}
				}
			}
		}
		if (!SPFarm.CheckFlag((ServerDebugFlags)1108))
		{
			return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableBulkOperationEmail);
		}
		return true;
	}

	private void SendBulkDeleteNotification(Guid siteId, Guid webId, int userId)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		if (siteId == Guid.Empty)
		{
			throw new ArgumentException("SiteId can not be empty.");
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("BulkDeleteEmailNotification", TaggingUtilities.ReserveTag(36799559u), TaggingUtilities.ReserveTag(36799560u), TaggingUtilities.ReserveTag(36799561u), SPLogType.Diagnostic);
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			string url = sPWeb.Url;
			string text = Guid.NewGuid().ToString();
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
			{
				url,
				SPUtility.GetLayoutsFolder(sPWeb.Site)
			});
			string recycleBinUrl = string.Format(CultureInfo.InvariantCulture, "{0}/RecycleBin.aspx?lsrc=bdmsg&activityId={1}", new object[2] { text2, text });
			SPUser sPUser;
			StorageItemType itemType;
			if (sPWeb.WebTemplateId == 21)
			{
				sPUser = sPSite.Owner;
				itemType = (StorageItemType)13;
			}
			else
			{
				sPUser = sPWeb.GetUserById(userId);
				itemType = (StorageItemType)12;
			}
			SharePointIdentity val = new SharePointIdentity();
			((AzureAdActivityIdentityBase)val).Email = sPUser.Email;
			((AzureAdUserActivityIdentity)val).UserPrincipalName = sPUser.Email;
			((ActivityIdentity)val).FriendlyName = sPUser.Name;
			SharePointIdentity val2 = val;
			MassDeleteActivityEvent val3 = new MassDeleteActivityEvent();
			((ActivityEvent)val3).Actor = (ActivityIdentity)new SystemActivityIdentity();
			((ActivityEvent)val3).Timestamp = DateTimeOffset.UtcNow;
			((ActivityEvent)val3).SendEmail = true;
			((ActivityEvent)val3).ActivityId = text;
			val3.DeletionTime = DateTimeOffset.UtcNow;
			SharepointItem val4 = new SharepointItem();
			((ActivityObject)val4).ItemType = itemType;
			((ActivityObject)val4).Url = url;
			val4.RecycleBinUrl = recycleBinUrl;
			((ActivityObject)val4).Owner = (ActivityIdentity)(object)val2;
			((ActivityEvent)val3).Object = (ActivityObject)(object)val4;
			MassDeleteActivityEvent activityEvent = val3;
			List<ActivityIdentity> list = new List<ActivityIdentity>();
			list.Add((ActivityIdentity)(object)val2);
			try
			{
				NotificationManager.SendPushNotification((ActivityEvent)(object)activityEvent, list, sPWeb);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(36799562u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBulkDeleteNotificationHelper.SendBulkDeleteNotification: Unmanaged NotificationManager.SendPushNotification failed. Error message: {0}", ex.Message);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36799563u), ex);
				throw;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(36799564u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPBulkDeleteNotificationHelper.SendBulkDeleteNotification: Cannot send bulk delete notification for site with id {0}; Exception {3}, error message: {1}, stack {2}", siteId, ex2.Message, ex2.StackTrace, ex2.GetType());
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(36799565u), ex2);
			throw;
		}
		sPReliabilityMonitor.Success();
	}
}
