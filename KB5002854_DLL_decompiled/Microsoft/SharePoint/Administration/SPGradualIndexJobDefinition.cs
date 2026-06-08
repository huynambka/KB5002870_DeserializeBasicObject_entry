using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration;

internal class SPGradualIndexJobDefinition : SPWorkItemJobDefinition
{
	internal static readonly string DefaultName = "job-gradual-column-indexing";

	internal static readonly int DefaultIntervalInMinutes = 5;

	public static readonly Guid GradualIndexTypeId = new Guid("ec4364ac-f08d-41f2-bea9-d674b272a771");

	internal static readonly Guid AddIndexSubTypeId = new Guid("754dcf97-010c-453f-ac6c-c0d117cb8976");

	internal static readonly Guid RemoveIndexSubTypeId = new Guid("3ba9fd76-5c4f-496d-ab0f-fda939fc5b04");

	internal static readonly int DefaultBatchFetchLimit = 10;

	private int m_batchSize = DefaultBatchFetchLimit;

	private static string s_strInsertRows = "DELETE NVP FROM @tblT AS T INNER JOIN NameValuePair{0} AS NVP WITH(FORCESEEK(NameValuePair{0}_MatchUserData(ListId,ItemId,Level))) ON NVP.SiteId = @SITEID AND NVP.ListId = @LISTID AND NVP.ItemId = T.tp_ID AND NVP.Level = T.tp_Level AND NVP.FieldId = @FIELDID WHERE T.tp_IsCurrentVersion = CONVERT(bit, 1) AND T.tp_CalculatedVersion = 0 AND T.tp_RowOrdinal = 0; INSERT INTO NameValuePair{0}(SiteId, WebId, ListId, ItemId, Level, FieldId, Value) SELECT @SITEID, @WEBID, @LISTID, T.tp_ID, T.tp_Level, @FIELDID, T.{1} FROM @tblT AS T WHERE T.tp_IsCurrentVersion = CONVERT(bit, 1) AND T.tp_CalculatedVersion = 0 AND T.tp_RowOrdinal = 0 ";

	private static string s_strInsertBatch = "SET NOCOUNT ON; IF (@DTID IS NULL) BEGIN SET @DTID = 0x END DECLARE @tblT TABLE (tp_DeleteTransactionId varbinary(16), tp_IsCurrentVersion bit, tp_ID int, tp_CalculatedVersion int, tp_Level tinyint, tp_RowOrdinal int, {1} {2}, PRIMARY KEY (tp_DeleteTransactionId, tp_IsCurrentVersion, tp_ID, tp_CalculatedVersion, tp_Level, tp_RowOrdinal)) INSERT INTO @tblT SELECT TOP (@ROWLIMIT) U.tp_DeleteTransactionId, U.tp_IsCurrentVersion, U.tp_ID, U.tp_CalculatedVersion, U.tp_Level, U.tp_RowOrdinal, U.{1} FROM AllUserData AS U WITH(INDEX=AllUserData_PK, FORCESEEK) WHERE (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId > @DTID) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion > @ISCUR) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id > @ITEMID) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id = @ITEMID AND U.tp_CalculatedVersion > @CALCVER) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id = @ITEMID AND U.tp_CalculatedVersion = @CALCVER AND U.tp_Level > @LEVEL) ORDER BY U.tp_SiteId ASC, U.tp_ListId ASC, U.tp_DeleteTransactionId ASC, U.tp_IsCurrentVersion ASC, U.tp_ID ASC, U.tp_CalculatedVersion ASC, U.tp_Level ASC; SET @ITEMCOUNT = @@ROWCOUNT; SELECT TOP (1) @DTID_END = T.tp_DeleteTransactionId, @ISCUR_END = T.tp_IsCurrentVersion, @ITEMID_END = T.tp_ID, @CALCVER_END = T.tp_CalculatedVersion, @LEVEL_END = T.tp_Level FROM @tblT AS T ORDER BY T.tp_DeleteTransactionId DESC, T.tp_IsCurrentVersion DESC, T.tp_ID DESC, T.tp_CalculatedVersion DESC, T.tp_Level DESC; IF (@ITEMCOUNT > 0) BEGIN " + s_strInsertRows + "END; ";

	private static string s_strDeleteRowsFmt = "SET NOCOUNT ON; DELETE TOP ({0}) NVP FROM NameValuePair{1} AS NVP WITH(FORCESEEK(NameValuePair{1}_CI(SiteId, ListId, FieldId))) WHERE SiteId = @SITEID AND ListId = @LISTID AND FieldId = @FIELDID SET @ITEMCOUNT = @@ROWCOUNT";

	private static readonly Guid s_guidGradualIndexLoop = new Guid("3d75cb34-ae62-45fe-a062-fa8e46244265");

	public override string DisplayName => SPResource.GetString("GradualIndexTimerJobTitle");

	public override string Description => SPResource.GetString("GradualIndexTimerJobDescription");

	public override bool AutoDeleteWorkItemWhenException => false;

	public override int BatchFetchLimit => m_batchSize;

	public override bool EnableBackup => true;

	public SPGradualIndexJobDefinition()
	{
	}

	internal SPGradualIndexJobDefinition(string jobName, SPWebApplication webApplication)
		: base(jobName, webApplication)
	{
	}

	public override Guid WorkItemType()
	{
		return GradualIndexTypeId;
	}

	protected override bool ProcessWorkItem(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPWorkItem workItem, SPJobState jobState)
	{
		if (SPKillSwitch.IsActivated(SPField.s_guidGradualIndex, "11/1/2017", "SNAP_GradualIndex"))
		{
			return false;
		}
		try
		{
			string textPayload = workItem.TextPayload;
			DateTime utcNow = DateTime.UtcNow;
			if (jobState != null && jobState.ShouldStop)
			{
				return false;
			}
			if (contentDatabase == null)
			{
				ULS.SendTraceTag(34177797u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Cannot process gradual column index work item. Content database object is null.");
				return false;
			}
			if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
			{
				ULS.SendTraceTag(34177798u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Status of content database [{0}] does not allow timer job processing.", contentDatabase.Name);
				return false;
			}
			SPGradualIndexPosition sPGradualIndexPosition = SPGradualIndexPosition.ParseFromPayload(textPayload);
			ULS.SendTraceTag(34177799u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual column index work item: Database={0}, ID={1}, SubType={2}, Stage={3}, SiteId={4}, WebId={5}, ListId={6}, FieldId={7}, ColName={8}, Collation={9}, LastItemId={10}, RowsCompleted={11}, Summary={12}", contentDatabase.Name, workItem.Id, workItem.SubType, sPGradualIndexPosition.Stage, workItem.SiteId, workItem.WebId, workItem.ParentId, workItem.ItemGuid, sPGradualIndexPosition.ColName, sPGradualIndexPosition.Collation, sPGradualIndexPosition.ItemId, sPGradualIndexPosition.RowsCompleted, workItem.TextPayload);
			SPGradualIndexWorkItemStage sPGradualIndexWorkItemStage = sPGradualIndexPosition.Stage;
			if (sPGradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Starting)
			{
				sPGradualIndexWorkItemStage = HandleWorkItemStarting(workItems, workItem, sPGradualIndexPosition, sPGradualIndexWorkItemStage);
			}
			if (sPGradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Processing)
			{
				sPGradualIndexWorkItemStage = ProcessBatches(contentDatabase, workItems, workItem, sPGradualIndexPosition, utcNow);
			}
			if (sPGradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Complete)
			{
				CompleteWorkItem(workItems, workItem, sPGradualIndexPosition);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34177800u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Exception thrown in ProcessWorkItem for gradual field index: {0}", ex);
		}
		return true;
	}

	internal static void UpdateWorkItemStage(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexWorkItemStage stage)
	{
		SPGradualIndexPosition sPGradualIndexPosition = SPGradualIndexPosition.ParseFromPayload(workItem.TextPayload);
		if (sPGradualIndexPosition.Stage != stage)
		{
			sPGradualIndexPosition.Stage = stage;
			UpdateWorkItem(workItems, workItem, sPGradualIndexPosition);
		}
	}

	private SPGradualIndexWorkItemStage HandleWorkItemStarting(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos, SPGradualIndexWorkItemStage stage)
	{
		bool flag = workItem.SubType == AddIndexSubTypeId;
		try
		{
			Guid siteId = workItem.SiteId;
			Guid webId = workItem.WebId;
			Guid parentId = workItem.ParentId;
			Guid itemGuid = workItem.ItemGuid;
			using (SPSite sPSite = new SPSite(siteId))
			{
				using SPWeb sPWeb = sPSite.OpenWeb(webId);
				SPList sPList = sPWeb.Lists[parentId];
				SPField sPField = sPList.Fields[itemGuid];
				SPFieldIndexStatus sPFieldIndexStatus = (flag ? SPFieldIndexStatus.Enabling : SPFieldIndexStatus.Disabling);
				if (sPField.IndexStatus != sPFieldIndexStatus)
				{
					sPField.SetGradualIndexWorkItemId(sPFieldIndexStatus, workItem.Id);
					if (!flag)
					{
						sPField.Indexed = false;
					}
					sPField.Update();
				}
			}
			UpdateWorkItemStage(workItems, workItem, SPGradualIndexWorkItemStage.Processing);
			stage = SPGradualIndexWorkItemStage.Processing;
			pos.Stage = stage;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(34177801u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Exception thrown in ProcessWorkItem for gradual field index: {0}", ex);
		}
		return stage;
	}

	private SPGradualIndexWorkItemStage ProcessBatches(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos, DateTime dtStart)
	{
		int iLoop = 1;
		int num = -1;
		long num2 = -1L;
		int maxItemsPerFieldIndexOperation = (int)db.WebApplication.MaxItemsPerFieldIndexOperation;
		string strNVPTblSuffix = string.Empty;
		if (pos.Collation != 0)
		{
			strNVPTblSuffix = "_" + SPSqlSchema.NVPCollations[pos.Collation];
		}
		bool flag = workItem.SubType == AddIndexSubTypeId;
		bool flag2 = false;
		do
		{
			flag2 = ((!flag) ? DeleteNextBatch(workItem, pos, maxItemsPerFieldIndexOperation, strNVPTblSuffix, db) : InsertNextBatch(workItem, pos, maxItemsPerFieldIndexOperation, strNVPTblSuffix, db));
			UpdateWorkItem(workItems, workItem, pos);
			if (!flag2)
			{
				if (num2 == -1 && base.Schedule is SPMinuteSchedule && base.Schedule is SPMinuteSchedule sPMinuteSchedule)
				{
					num2 = 600000000L * (long)sPMinuteSchedule.Interval / 5 * 4;
				}
				num = GetLoopMax(dtStart, workItems.Count, num2, iLoop);
			}
		}
		while (!flag2 && iLoop++ < num);
		return pos.Stage;
	}

	private void CompleteWorkItem(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos)
	{
		Guid siteId = workItem.SiteId;
		Guid webId = workItem.WebId;
		Guid parentId = workItem.ParentId;
		Guid itemGuid = workItem.ItemGuid;
		bool flag = workItem.SubType == AddIndexSubTypeId;
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			SPList sPList = sPWeb.Lists[parentId];
			SPField sPField = sPList.Fields[itemGuid];
			SPFieldIndexStatus sPFieldIndexStatus = (flag ? SPFieldIndexStatus.Indexed : SPFieldIndexStatus.None);
			if (sPField.IndexStatus != sPFieldIndexStatus)
			{
				sPField.SetGradualIndexWorkItemId(flag ? SPFieldIndexStatus.Indexed : SPFieldIndexStatus.None, Guid.Empty);
				if (flag)
				{
					sPField.Indexed = true;
				}
				sPField.Update();
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(35787486u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Unable to open list to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", flag ? "creation" : "removal", workItem.Id, siteId, parentId, itemGuid, ex);
			throw;
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(34177802u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Unable to open site or web to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", flag ? "creation" : "removal", workItem.Id, siteId, parentId, itemGuid, ex2);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(34177803u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Unable to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", flag ? "creation" : "removal", workItem.Id, siteId, parentId, itemGuid, ex3);
			throw;
		}
		TimeSpan timeSpan = DateTime.UtcNow - workItem.Created;
		workItems.DeleteWorkItem(workItem.Id);
		ULS.SendTraceTag(34177804u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index {0} complete: TotalRows={1}, Duration={2}, SiteId={3}, ListId={4}, FieldId={5}", flag ? "creation" : "removal", pos.RowsCompleted, timeSpan.ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture), siteId, parentId, itemGuid);
	}

	private static void UpdateWorkItem(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos)
	{
		SPContentDatabase sPContentDatabase = (SPContentDatabase)workItems.Host;
		if (sPContentDatabase == null)
		{
			ULS.SendTraceTag(35787487u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Gradual index work item's Host is not an SPContentDatabase. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid);
			throw new InvalidOperationException();
		}
		SPWorkItem workItem2 = sPContentDatabase.GetWorkItem(workItem.SiteId, workItem.Id);
		if (workItem2 == null)
		{
			ULS.SendTraceTag(35787488u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Cannot update gradual index work item. It no longer exists. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid);
			throw new ArgumentOutOfRangeException("workItem");
		}
		if (workItem2.TextPayload != workItem.TextPayload)
		{
			ULS.SendTraceTag(35787489u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index work item has been updated outside of the timer job. Processing will continue during the next execution. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid);
			SPException ex = new SPException();
			ex.ErrorCode = -2130575305;
			throw ex;
		}
		bool bAdding = workItem.SubType == AddIndexSubTypeId;
		string payload = pos.GetPayload(bAdding);
		DateTime deliveryDate = DateTime.UtcNow.AddSeconds(30.0);
		workItems.UpdateWorkItem(workItem.Id, deliveryDate, null, payload);
		workItem.TextPayload = payload;
	}

	private bool InsertNextBatch(SPWorkItem workItem, SPGradualIndexPosition pos, int crowsBatch, string strNVPTblSuffix, SPContentDatabase cdb)
	{
		bool flag = false;
		byte[] deleteTransactionId = null;
		int itemId = 0;
		int num = 0;
		Guid siteId = workItem.SiteId;
		Guid webId = workItem.WebId;
		Guid parentId = workItem.ParentId;
		Guid itemGuid = workItem.ItemGuid;
		byte[] deleteTransactionId2 = pos.DeleteTransactionId;
		string cmdText = string.Format(CultureInfo.InvariantCulture, s_strInsertBatch, new object[3] { strNVPTblSuffix, pos.ColName, pos.ColType });
		bool isCurrent;
		int calculatedVersion;
		byte level;
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.AddWithValue("@ROWLIMIT", crowsBatch);
			sqlCommand.Parameters.AddWithValue("@SITEID", siteId);
			sqlCommand.Parameters.AddWithValue("@WEBID", webId);
			sqlCommand.Parameters.AddWithValue("@LISTID", parentId);
			sqlCommand.Parameters.AddWithValue("@FIELDID", itemGuid);
			sqlCommand.Parameters.AddWithValue("@ISCUR", pos.IsCurrent);
			sqlCommand.Parameters.AddWithValue("@ITEMID", pos.ItemId);
			sqlCommand.Parameters.AddWithValue("@CALCVER", pos.CalculatedVersion);
			sqlCommand.Parameters.AddWithValue("@LEVEL", pos.Level);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@DTID", SqlDbType.VarBinary, 16);
			if (deleteTransactionId2 != null)
			{
				sqlParameter.Value = deleteTransactionId2;
			}
			else
			{
				sqlParameter.Value = DBNull.Value;
			}
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DTID_END", SqlDbType.VarBinary, 16);
			sqlParameter2.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@ISCUR_END", SqlDbType.Bit);
			sqlParameter3.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@ITEMID_END", SqlDbType.Int);
			sqlParameter4.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@CALCVER_END", SqlDbType.Int);
			sqlParameter5.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@LEVEL_END", SqlDbType.TinyInt);
			sqlParameter6.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@ITEMCOUNT", SqlDbType.Int);
			sqlParameter7.Direction = ParameterDirection.Output;
			cdb.SqlSession.ExecuteNonQuery(sqlCommand);
			deleteTransactionId = ((sqlParameter2.Value is DBNull) ? null : ((byte[])sqlParameter2.Value));
			isCurrent = !(sqlParameter3.Value is DBNull) && (bool)sqlParameter3.Value;
			itemId = ((!(sqlParameter4.Value is DBNull)) ? ((int)sqlParameter4.Value) : 0);
			calculatedVersion = ((!(sqlParameter5.Value is DBNull)) ? ((int)sqlParameter5.Value) : 0);
			level = (byte)((!(sqlParameter6.Value is DBNull)) ? ((byte)sqlParameter6.Value) : 0);
			num = (int)sqlParameter7.Value;
		}
		flag = num < crowsBatch;
		if (flag)
		{
			pos.Stage = SPGradualIndexWorkItemStage.Complete;
		}
		pos.RowsCompleted += num;
		pos.DeleteTransactionId = deleteTransactionId;
		pos.IsCurrent = isCurrent;
		pos.ItemId = itemId;
		pos.CalculatedVersion = calculatedVersion;
		pos.Level = level;
		ULS.SendTraceTag(34177805u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index-insert batch processed {0} rows: SiteId={1}, ListId={2}, FieldId={3}", num, siteId, parentId, itemGuid);
		return flag;
	}

	private bool DeleteNextBatch(SPWorkItem workItem, SPGradualIndexPosition pos, int crowsBatch, string strNVPTblSuffix, SPContentDatabase cdb)
	{
		bool flag = false;
		int num = -1;
		Guid siteId = workItem.SiteId;
		Guid parentId = workItem.ParentId;
		Guid itemGuid = workItem.ItemGuid;
		string cmdText = string.Format(CultureInfo.InvariantCulture, s_strDeleteRowsFmt, new object[2] { crowsBatch, strNVPTblSuffix });
		using (SqlCommand sqlCommand = new SqlCommand(cmdText))
		{
			sqlCommand.Parameters.AddWithValue("@SITEID", siteId);
			sqlCommand.Parameters.AddWithValue("@LISTID", parentId);
			sqlCommand.Parameters.AddWithValue("@FIELDID", itemGuid);
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ITEMCOUNT", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			cdb.SqlSession.ExecuteNonQuery(sqlCommand);
			num = (int)sqlParameter.Value;
		}
		flag = num < crowsBatch;
		if (flag)
		{
			pos.Stage = SPGradualIndexWorkItemStage.Complete;
		}
		pos.RowsCompleted += num;
		ULS.SendTraceTag(34177806u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index-delete batch processed {0} rows: SiteId={1}, ListId={2}, FieldId={3}", num, siteId, parentId, itemGuid);
		return flag;
	}

	private int GetLoopMax(DateTime dtStart, int workItemCount, long jobIntervalTicks, int iLoop)
	{
		int num = 1;
		if (!SPKillSwitch.IsActivated(s_guidGradualIndexLoop, "11/1/2017", "SNAP_GradualIndexLoop") && jobIntervalTicks > 0)
		{
			long num2 = DateTime.UtcNow.Ticks - dtStart.Ticks;
			long num3 = num2 / iLoop;
			long num4 = jobIntervalTicks / workItemCount;
			num = (int)(num4 / num3);
			ULS.SendTraceTag(34177807u, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Elapsed:{0}, Loops:{1}, Avg:{2}, work item slice:{3}, new loop max:{4}", num2, iLoop, num3, num4, num);
		}
		return num;
	}
}
