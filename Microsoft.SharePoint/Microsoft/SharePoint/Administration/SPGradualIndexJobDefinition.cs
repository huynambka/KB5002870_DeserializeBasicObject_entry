using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008F6 RID: 2294
	internal class SPGradualIndexJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06005EF1 RID: 24305 RVA: 0x002D3381 File Offset: 0x002D1581
		public SPGradualIndexJobDefinition()
		{
		}

		// Token: 0x06005EF2 RID: 24306 RVA: 0x002D3394 File Offset: 0x002D1594
		internal SPGradualIndexJobDefinition(string jobName, SPWebApplication webApplication)
			: base(jobName, webApplication)
		{
		}

		// Token: 0x17001AA3 RID: 6819
		// (get) Token: 0x06005EF3 RID: 24307 RVA: 0x002D33A9 File Offset: 0x002D15A9
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("GradualIndexTimerJobTitle", new object[0]);
			}
		}

		// Token: 0x17001AA4 RID: 6820
		// (get) Token: 0x06005EF4 RID: 24308 RVA: 0x002D33BB File Offset: 0x002D15BB
		public override string Description
		{
			get
			{
				return SPResource.GetString("GradualIndexTimerJobDescription", new object[0]);
			}
		}

		// Token: 0x06005EF5 RID: 24309 RVA: 0x002D33CD File Offset: 0x002D15CD
		public override Guid WorkItemType()
		{
			return SPGradualIndexJobDefinition.GradualIndexTypeId;
		}

		// Token: 0x17001AA5 RID: 6821
		// (get) Token: 0x06005EF6 RID: 24310 RVA: 0x002D33D4 File Offset: 0x002D15D4
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001AA6 RID: 6822
		// (get) Token: 0x06005EF7 RID: 24311 RVA: 0x002D33D7 File Offset: 0x002D15D7
		public override int BatchFetchLimit
		{
			get
			{
				return this.m_batchSize;
			}
		}

		// Token: 0x17001AA7 RID: 6823
		// (get) Token: 0x06005EF8 RID: 24312 RVA: 0x002D33DF File Offset: 0x002D15DF
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06005EF9 RID: 24313 RVA: 0x002D33E4 File Offset: 0x002D15E4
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
					ULS.SendTraceTag(34177797U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Cannot process gradual column index work item. Content database object is null.");
					return false;
				}
				if (!SPContentDatabaseLockManager.CanProcessContentDatabase(contentDatabase))
				{
					ULS.SendTraceTag(34177798U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Monitorable, "Status of content database [{0}] does not allow timer job processing.", new object[] { contentDatabase.Name });
					return false;
				}
				SPGradualIndexPosition spgradualIndexPosition = SPGradualIndexPosition.ParseFromPayload(textPayload);
				ULS.SendTraceTag(34177799U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual column index work item: Database={0}, ID={1}, SubType={2}, Stage={3}, SiteId={4}, WebId={5}, ListId={6}, FieldId={7}, ColName={8}, Collation={9}, LastItemId={10}, RowsCompleted={11}, Summary={12}", new object[]
				{
					contentDatabase.Name, workItem.Id, workItem.SubType, spgradualIndexPosition.Stage, workItem.SiteId, workItem.WebId, workItem.ParentId, workItem.ItemGuid, spgradualIndexPosition.ColName, spgradualIndexPosition.Collation,
					spgradualIndexPosition.ItemId, spgradualIndexPosition.RowsCompleted, workItem.TextPayload
				});
				SPGradualIndexWorkItemStage spgradualIndexWorkItemStage = spgradualIndexPosition.Stage;
				if (spgradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Starting)
				{
					spgradualIndexWorkItemStage = this.HandleWorkItemStarting(workItems, workItem, spgradualIndexPosition, spgradualIndexWorkItemStage);
				}
				if (spgradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Processing)
				{
					spgradualIndexWorkItemStage = this.ProcessBatches(contentDatabase, workItems, workItem, spgradualIndexPosition, utcNow);
				}
				if (spgradualIndexWorkItemStage == SPGradualIndexWorkItemStage.Complete)
				{
					this.CompleteWorkItem(workItems, workItem, spgradualIndexPosition);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34177800U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Exception thrown in ProcessWorkItem for gradual field index: {0}", new object[] { ex });
			}
			return true;
		}

		// Token: 0x06005EFA RID: 24314 RVA: 0x002D35EC File Offset: 0x002D17EC
		internal static void UpdateWorkItemStage(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexWorkItemStage stage)
		{
			SPGradualIndexPosition spgradualIndexPosition = SPGradualIndexPosition.ParseFromPayload(workItem.TextPayload);
			if (spgradualIndexPosition.Stage != stage)
			{
				spgradualIndexPosition.Stage = stage;
				SPGradualIndexJobDefinition.UpdateWorkItem(workItems, workItem, spgradualIndexPosition);
			}
		}

		// Token: 0x06005EFB RID: 24315 RVA: 0x002D3620 File Offset: 0x002D1820
		private SPGradualIndexWorkItemStage HandleWorkItemStarting(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos, SPGradualIndexWorkItemStage stage)
		{
			bool flag = workItem.SubType == SPGradualIndexJobDefinition.AddIndexSubTypeId;
			try
			{
				Guid siteId = workItem.SiteId;
				Guid webId = workItem.WebId;
				Guid parentId = workItem.ParentId;
				Guid itemGuid = workItem.ItemGuid;
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						SPList splist = spweb.Lists[parentId];
						SPField spfield = splist.Fields[itemGuid];
						SPFieldIndexStatus spfieldIndexStatus = (flag ? SPFieldIndexStatus.Enabling : SPFieldIndexStatus.Disabling);
						if (spfield.IndexStatus != spfieldIndexStatus)
						{
							spfield.SetGradualIndexWorkItemId(spfieldIndexStatus, workItem.Id);
							if (!flag)
							{
								spfield.Indexed = false;
							}
							spfield.Update();
						}
					}
				}
				SPGradualIndexJobDefinition.UpdateWorkItemStage(workItems, workItem, SPGradualIndexWorkItemStage.Processing);
				stage = SPGradualIndexWorkItemStage.Processing;
				pos.Stage = stage;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34177801U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Exception thrown in ProcessWorkItem for gradual field index: {0}", new object[] { ex });
			}
			return stage;
		}

		// Token: 0x06005EFC RID: 24316 RVA: 0x002D3748 File Offset: 0x002D1948
		private SPGradualIndexWorkItemStage ProcessBatches(SPContentDatabase db, SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos, DateTime dtStart)
		{
			int num = 1;
			int num2 = -1;
			long num3 = -1L;
			int maxItemsPerFieldIndexOperation = (int)db.WebApplication.MaxItemsPerFieldIndexOperation;
			string text = string.Empty;
			if (pos.Collation != 0)
			{
				text = "_" + SPSqlSchema.NVPCollations[pos.Collation];
			}
			bool flag = workItem.SubType == SPGradualIndexJobDefinition.AddIndexSubTypeId;
			bool flag2;
			do
			{
				if (flag)
				{
					flag2 = this.InsertNextBatch(workItem, pos, maxItemsPerFieldIndexOperation, text, db);
				}
				else
				{
					flag2 = this.DeleteNextBatch(workItem, pos, maxItemsPerFieldIndexOperation, text, db);
				}
				SPGradualIndexJobDefinition.UpdateWorkItem(workItems, workItem, pos);
				if (!flag2)
				{
					if (num3 == -1L && base.Schedule is SPMinuteSchedule)
					{
						SPMinuteSchedule spminuteSchedule = base.Schedule as SPMinuteSchedule;
						if (spminuteSchedule != null)
						{
							num3 = 600000000L * (long)spminuteSchedule.Interval / 5L * 4L;
						}
					}
					num2 = this.GetLoopMax(dtStart, workItems.Count, num3, num);
				}
			}
			while (!flag2 && num++ < num2);
			return pos.Stage;
		}

		// Token: 0x06005EFD RID: 24317 RVA: 0x002D3838 File Offset: 0x002D1A38
		private void CompleteWorkItem(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos)
		{
			Guid siteId = workItem.SiteId;
			Guid webId = workItem.WebId;
			Guid parentId = workItem.ParentId;
			Guid itemGuid = workItem.ItemGuid;
			bool flag = workItem.SubType == SPGradualIndexJobDefinition.AddIndexSubTypeId;
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						SPList splist = spweb.Lists[parentId];
						SPField spfield = splist.Fields[itemGuid];
						SPFieldIndexStatus spfieldIndexStatus = (flag ? SPFieldIndexStatus.Indexed : SPFieldIndexStatus.None);
						if (spfield.IndexStatus != spfieldIndexStatus)
						{
							spfield.SetGradualIndexWorkItemId(flag ? SPFieldIndexStatus.Indexed : SPFieldIndexStatus.None, Guid.Empty);
							if (flag)
							{
								spfield.Indexed = true;
							}
							spfield.Update();
						}
					}
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(35787486U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Unable to open list to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", new object[]
				{
					flag ? "creation" : "removal",
					workItem.Id,
					siteId,
					parentId,
					itemGuid,
					ex
				});
				throw;
			}
			catch (FileNotFoundException ex2)
			{
				ULS.SendTraceTag(34177802U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Unable to open site or web to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", new object[]
				{
					flag ? "creation" : "removal",
					workItem.Id,
					siteId,
					parentId,
					itemGuid,
					ex2
				});
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(34177803U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Unable to update list schema after completing gradual index {0}. WorkItemId={1}, SiteId={2}, ListId={3}, FieldId={4}, Exception: {5}", new object[]
				{
					flag ? "creation" : "removal",
					workItem.Id,
					siteId,
					parentId,
					itemGuid,
					ex3
				});
				throw;
			}
			TimeSpan timeSpan = DateTime.UtcNow - workItem.Created;
			workItems.DeleteWorkItem(workItem.Id);
			ULS.SendTraceTag(34177804U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index {0} complete: TotalRows={1}, Duration={2}, SiteId={3}, ListId={4}, FieldId={5}", new object[]
			{
				flag ? "creation" : "removal",
				pos.RowsCompleted,
				timeSpan.ToString("d\\.hh\\:mm\\:ss", CultureInfo.InvariantCulture),
				siteId,
				parentId,
				itemGuid
			});
		}

		// Token: 0x06005EFE RID: 24318 RVA: 0x002D3B18 File Offset: 0x002D1D18
		private static void UpdateWorkItem(SPWorkItemCollection workItems, SPWorkItem workItem, SPGradualIndexPosition pos)
		{
			SPContentDatabase spcontentDatabase = (SPContentDatabase)workItems.Host;
			if (spcontentDatabase == null)
			{
				ULS.SendTraceTag(35787487U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Unexpected, "Gradual index work item's Host is not an SPContentDatabase. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", new object[] { workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid });
				throw new InvalidOperationException();
			}
			SPWorkItem workItem2 = spcontentDatabase.GetWorkItem(workItem.SiteId, workItem.Id);
			if (workItem2 == null)
			{
				ULS.SendTraceTag(35787488U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.High, "Cannot update gradual index work item. It no longer exists. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", new object[] { workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid });
				throw new ArgumentOutOfRangeException("workItem");
			}
			if (workItem2.TextPayload != workItem.TextPayload)
			{
				ULS.SendTraceTag(35787489U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index work item has been updated outside of the timer job. Processing will continue during the next execution. WorkItemId={0}, SiteId={1}, ListId={2}, FieldId={3}", new object[] { workItem.Id, workItem.SiteId, workItem.ParentId, workItem.ItemGuid });
				throw new SPException
				{
					ErrorCode = -2130575305
				};
			}
			bool flag = workItem.SubType == SPGradualIndexJobDefinition.AddIndexSubTypeId;
			string payload = pos.GetPayload(flag);
			DateTime dateTime = DateTime.UtcNow.AddSeconds(30.0);
			workItems.UpdateWorkItem(workItem.Id, dateTime, null, payload);
			workItem.TextPayload = payload;
		}

		// Token: 0x06005EFF RID: 24319 RVA: 0x002D3CE8 File Offset: 0x002D1EE8
		private bool InsertNextBatch(SPWorkItem workItem, SPGradualIndexPosition pos, int crowsBatch, string strNVPTblSuffix, SPContentDatabase cdb)
		{
			byte[] array = null;
			int num = 0;
			int num2 = 0;
			Guid siteId = workItem.SiteId;
			Guid webId = workItem.WebId;
			Guid parentId = workItem.ParentId;
			Guid itemGuid = workItem.ItemGuid;
			byte[] deleteTransactionId = pos.DeleteTransactionId;
			string text = string.Format(CultureInfo.InvariantCulture, SPGradualIndexJobDefinition.s_strInsertBatch, new object[] { strNVPTblSuffix, pos.ColName, pos.ColType });
			bool flag;
			int num3;
			byte b;
			using (SqlCommand sqlCommand = new SqlCommand(text))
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
				if (deleteTransactionId != null)
				{
					sqlParameter.Value = deleteTransactionId;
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
				if (!(sqlParameter2.Value is DBNull))
				{
					array = (byte[])sqlParameter2.Value;
				}
				else
				{
					array = null;
				}
				flag = !(sqlParameter3.Value is DBNull) && (bool)sqlParameter3.Value;
				if (!(sqlParameter4.Value is DBNull))
				{
					num = (int)sqlParameter4.Value;
				}
				else
				{
					num = 0;
				}
				if (!(sqlParameter5.Value is DBNull))
				{
					num3 = (int)sqlParameter5.Value;
				}
				else
				{
					num3 = 0;
				}
				if (!(sqlParameter6.Value is DBNull))
				{
					b = (byte)sqlParameter6.Value;
				}
				else
				{
					b = 0;
				}
				num2 = (int)sqlParameter7.Value;
			}
			bool flag2 = num2 < crowsBatch;
			if (flag2)
			{
				pos.Stage = SPGradualIndexWorkItemStage.Complete;
			}
			pos.RowsCompleted += num2;
			pos.DeleteTransactionId = array;
			pos.IsCurrent = flag;
			pos.ItemId = num;
			pos.CalculatedVersion = num3;
			pos.Level = b;
			ULS.SendTraceTag(34177805U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index-insert batch processed {0} rows: SiteId={1}, ListId={2}, FieldId={3}", new object[] { num2, siteId, parentId, itemGuid });
			return flag2;
		}

		// Token: 0x06005F00 RID: 24320 RVA: 0x002D40AC File Offset: 0x002D22AC
		private bool DeleteNextBatch(SPWorkItem workItem, SPGradualIndexPosition pos, int crowsBatch, string strNVPTblSuffix, SPContentDatabase cdb)
		{
			int num = -1;
			Guid siteId = workItem.SiteId;
			Guid parentId = workItem.ParentId;
			Guid itemGuid = workItem.ItemGuid;
			string text = string.Format(CultureInfo.InvariantCulture, SPGradualIndexJobDefinition.s_strDeleteRowsFmt, new object[] { crowsBatch, strNVPTblSuffix });
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				sqlCommand.Parameters.AddWithValue("@SITEID", siteId);
				sqlCommand.Parameters.AddWithValue("@LISTID", parentId);
				sqlCommand.Parameters.AddWithValue("@FIELDID", itemGuid);
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@ITEMCOUNT", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				cdb.SqlSession.ExecuteNonQuery(sqlCommand);
				num = (int)sqlParameter.Value;
			}
			bool flag = num < crowsBatch;
			if (flag)
			{
				pos.Stage = SPGradualIndexWorkItemStage.Complete;
			}
			pos.RowsCompleted += num;
			ULS.SendTraceTag(34177806U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Medium, "Gradual index-delete batch processed {0} rows: SiteId={1}, ListId={2}, FieldId={3}", new object[] { num, siteId, parentId, itemGuid });
			return flag;
		}

		// Token: 0x06005F01 RID: 24321 RVA: 0x002D4210 File Offset: 0x002D2410
		private int GetLoopMax(DateTime dtStart, int workItemCount, long jobIntervalTicks, int iLoop)
		{
			int num = 1;
			if (!SPKillSwitch.IsActivated(SPGradualIndexJobDefinition.s_guidGradualIndexLoop, "11/1/2017", "SNAP_GradualIndexLoop") && jobIntervalTicks > 0L)
			{
				long num2 = DateTime.UtcNow.Ticks - dtStart.Ticks;
				long num3 = num2 / (long)iLoop;
				long num4 = jobIntervalTicks / (long)workItemCount;
				num = (int)(num4 / num3);
				ULS.SendTraceTag(34177807U, ULSCat.msoulscat_WSS_Fields, ULSTraceLevel.Verbose, "Elapsed:{0}, Loops:{1}, Avg:{2}, work item slice:{3}, new loop max:{4}", new object[] { num2, iLoop, num3, num4, num });
			}
			return num;
		}

		// Token: 0x0400393E RID: 14654
		internal static readonly string DefaultName = "job-gradual-column-indexing";

		// Token: 0x0400393F RID: 14655
		internal static readonly int DefaultIntervalInMinutes = 5;

		// Token: 0x04003940 RID: 14656
		public static readonly Guid GradualIndexTypeId = new Guid("ec4364ac-f08d-41f2-bea9-d674b272a771");

		// Token: 0x04003941 RID: 14657
		internal static readonly Guid AddIndexSubTypeId = new Guid("754dcf97-010c-453f-ac6c-c0d117cb8976");

		// Token: 0x04003942 RID: 14658
		internal static readonly Guid RemoveIndexSubTypeId = new Guid("3ba9fd76-5c4f-496d-ab0f-fda939fc5b04");

		// Token: 0x04003943 RID: 14659
		internal static readonly int DefaultBatchFetchLimit = 10;

		// Token: 0x04003944 RID: 14660
		private int m_batchSize = SPGradualIndexJobDefinition.DefaultBatchFetchLimit;

		// Token: 0x04003945 RID: 14661
		private static string s_strInsertRows = "DELETE NVP FROM @tblT AS T INNER JOIN NameValuePair{0} AS NVP WITH(FORCESEEK(NameValuePair{0}_MatchUserData(ListId,ItemId,Level))) ON NVP.SiteId = @SITEID AND NVP.ListId = @LISTID AND NVP.ItemId = T.tp_ID AND NVP.Level = T.tp_Level AND NVP.FieldId = @FIELDID WHERE T.tp_IsCurrentVersion = CONVERT(bit, 1) AND T.tp_CalculatedVersion = 0 AND T.tp_RowOrdinal = 0; INSERT INTO NameValuePair{0}(SiteId, WebId, ListId, ItemId, Level, FieldId, Value) SELECT @SITEID, @WEBID, @LISTID, T.tp_ID, T.tp_Level, @FIELDID, T.{1} FROM @tblT AS T WHERE T.tp_IsCurrentVersion = CONVERT(bit, 1) AND T.tp_CalculatedVersion = 0 AND T.tp_RowOrdinal = 0 ";

		// Token: 0x04003946 RID: 14662
		private static string s_strInsertBatch = "SET NOCOUNT ON; IF (@DTID IS NULL) BEGIN SET @DTID = 0x END DECLARE @tblT TABLE (tp_DeleteTransactionId varbinary(16), tp_IsCurrentVersion bit, tp_ID int, tp_CalculatedVersion int, tp_Level tinyint, tp_RowOrdinal int, {1} {2}, PRIMARY KEY (tp_DeleteTransactionId, tp_IsCurrentVersion, tp_ID, tp_CalculatedVersion, tp_Level, tp_RowOrdinal)) INSERT INTO @tblT SELECT TOP (@ROWLIMIT) U.tp_DeleteTransactionId, U.tp_IsCurrentVersion, U.tp_ID, U.tp_CalculatedVersion, U.tp_Level, U.tp_RowOrdinal, U.{1} FROM AllUserData AS U WITH(INDEX=AllUserData_PK, FORCESEEK) WHERE (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId > @DTID) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion > @ISCUR) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id > @ITEMID) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id = @ITEMID AND U.tp_CalculatedVersion > @CALCVER) OR (U.tp_SiteId = @SITEID AND U.tp_ListId = @LISTID AND U.tp_DeleteTransactionId = @DTID AND U.tp_IsCurrentVersion = @ISCUR AND U.tp_Id = @ITEMID AND U.tp_CalculatedVersion = @CALCVER AND U.tp_Level > @LEVEL) ORDER BY U.tp_SiteId ASC, U.tp_ListId ASC, U.tp_DeleteTransactionId ASC, U.tp_IsCurrentVersion ASC, U.tp_ID ASC, U.tp_CalculatedVersion ASC, U.tp_Level ASC; SET @ITEMCOUNT = @@ROWCOUNT; SELECT TOP (1) @DTID_END = T.tp_DeleteTransactionId, @ISCUR_END = T.tp_IsCurrentVersion, @ITEMID_END = T.tp_ID, @CALCVER_END = T.tp_CalculatedVersion, @LEVEL_END = T.tp_Level FROM @tblT AS T ORDER BY T.tp_DeleteTransactionId DESC, T.tp_IsCurrentVersion DESC, T.tp_ID DESC, T.tp_CalculatedVersion DESC, T.tp_Level DESC; IF (@ITEMCOUNT > 0) BEGIN " + SPGradualIndexJobDefinition.s_strInsertRows + "END; ";

		// Token: 0x04003947 RID: 14663
		private static string s_strDeleteRowsFmt = "SET NOCOUNT ON; DELETE TOP ({0}) NVP FROM NameValuePair{1} AS NVP WITH(FORCESEEK(NameValuePair{1}_CI(SiteId, ListId, FieldId))) WHERE SiteId = @SITEID AND ListId = @LISTID AND FieldId = @FIELDID SET @ITEMCOUNT = @@ROWCOUNT";

		// Token: 0x04003948 RID: 14664
		private static readonly Guid s_guidGradualIndexLoop = new Guid("3d75cb34-ae62-45fe-a062-fa8e46244265");
	}
}
