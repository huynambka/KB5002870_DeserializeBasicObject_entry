using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020015D8 RID: 5592
	internal static class SPRecycleBinUtility
	{
		// Token: 0x1700459B RID: 17819
		// (get) Token: 0x0600E3FB RID: 58363 RVA: 0x00599ABD File Offset: 0x00597CBD
		internal static bool IsAuditRecycleBinKillswitchActive
		{
			get
			{
				return SPKillSwitch.IsActivated(SPRecycleBinUtility.auditRecycleBinKillswitch, SPRecycleBinUtility.auditRecycleBinKillswitchDate, SPRecycleBinUtility.auditRecycleBinKillswitchDesc);
			}
		}

		// Token: 0x1700459C RID: 17820
		// (get) Token: 0x0600E3FC RID: 58364 RVA: 0x00599AD3 File Offset: 0x00597CD3
		internal static bool IsDisallowRBOpWhenReadOnlyKillSwitchActive
		{
			get
			{
				return SPKillSwitch.IsActivated(SPRecycleBinUtility.disallowRBOpWhenReadOnlyKillSwitch, "4/3/2018", "SNAP_DisallowRecycleBinOperationWhenReadOnly");
			}
		}

		// Token: 0x0600E3FD RID: 58365 RVA: 0x00599AE9 File Offset: 0x00597CE9
		public static int Delete(SPSite site, SPWeb web, Guid id)
		{
			if (web == null)
			{
				site.Request.ManageAdminRecycleBin(site.Url);
			}
			else
			{
				web.Request.ManageRecycleBin(web.Url);
			}
			return SPRecycleBinUtility.DeleteSingle(site, web, id, true);
		}

		// Token: 0x0600E3FE RID: 58366 RVA: 0x00599B1C File Offset: 0x00597D1C
		internal static int DeleteSingle(SPSite site, SPWeb web, Guid id, bool showOnlyMyItems)
		{
			if (site != null || web != null)
			{
				Guid guid = ((site != null) ? site.ID : web.Site.ID);
				ULS.SendTraceTag(18212769U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin delete operation. ID: {0} SiteId: {1}", new object[]
				{
					id.ToString("B"),
					guid.ToString("B")
				});
			}
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			SqlParameter sqlParameter3;
			SqlParameter sqlParameter4;
			SqlParameter sqlParameter5;
			SPSqlCommand spsqlCommand;
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableRecycleBin3Experiment) && site.ContentDatabase.SupportsDeleteRecycleBinItemV2)
			{
				Guid? guid2 = new Guid?(site.ID);
				Guid? guid3 = new Guid?((web == null) ? Guid.Empty : web.ID);
				int? num = new int?((web == null || !showOnlyMyItems) ? 0 : web.CurrentUser.ID);
				int? num2 = new int?(SPRecycleBinUtility.GetEffectiveRBThresholdRowCount(site));
				byte[] array = id.ToByteArray();
				bool? flag = new bool?(true);
				spsqlCommand = SPStoredProceduresContent.proc_MoveRecycleBinItemToThirdStage(guid2, guid3, num, num2, array, out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4, out sqlParameter5, flag);
				if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
				{
					spsqlCommand.Parameters.RemoveAt("@DocId");
					spsqlCommand.Parameters.RemoveAt("@LeafName");
					spsqlCommand.Parameters.RemoveAt("@DirName");
					spsqlCommand.Parameters.RemoveAt("@ItemType");
					spsqlCommand.Parameters.RemoveAt("@BinId");
				}
			}
			else
			{
				spsqlCommand = SPStoredProceduresContent.proc_DeleteRecycleBinItem(new Guid?(site.ID), new Guid?((web == null) ? Guid.Empty : web.ID), new int?((web == null || !showOnlyMyItems) ? 0 : web.CurrentUser.ID), new int?((web == null) ? 0 : web.CurrentSiteAppPrincipalId), new int?(SPRecycleBinUtility.GetEffectiveRBThresholdRowCount(site)), id.ToByteArray(), out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4, out sqlParameter5);
				if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
				{
					spsqlCommand.Parameters.RemoveAt("@DocId");
					spsqlCommand.Parameters.RemoveAt("@LeafName");
					spsqlCommand.Parameters.RemoveAt("@DirName");
					spsqlCommand.Parameters.RemoveAt("@ItemType");
					spsqlCommand.Parameters.RemoveAt("@BinId");
				}
			}
			int returnValue;
			using (spsqlCommand)
			{
				spsqlCommand.CommandTimeout = 1000;
				SqlSession sqlSession = site.SqlSession;
				sqlSession.ExecuteNonQuery(spsqlCommand);
				if (!SPRecycleBinUtility.IsAuditRecycleBinKillswitchActive && site.ContentDatabase.SupportsAuditRecycleBinDelete)
				{
					SPRecycleBinUtility.WriteAuditRecycleBinOperation(web, site, sqlParameter, sqlParameter2, sqlParameter4, sqlParameter5, sqlParameter3, showOnlyMyItems, SPRecycleBinUtility.SPRecycleBinActionType.RecycleBinDelete);
				}
				returnValue = spsqlCommand.ReturnValue;
			}
			return returnValue;
		}

		// Token: 0x0600E3FF RID: 58367 RVA: 0x00599DBC File Offset: 0x00597FBC
		public static void Delete(SPSite site, SPWeb web, Guid[] ids, bool ignoreNotFound, out int returnValue, out Guid failedItem, bool showOnlyMyItems, bool skipSecurityCheck)
		{
			if (web == null)
			{
				site.Request.ManageAdminRecycleBin(site.Url);
			}
			else
			{
				web.Request.ManageRecycleBin(web.Url);
				if (!showOnlyMyItems && !skipSecurityCheck)
				{
					SPRecycleBinItemCollection recycleBinItemsByIds = SPRecycleBinUtility.GetRecycleBinItemsByIds(site, web, ids, true);
					if (!ignoreNotFound && recycleBinItemsByIds.Count != ids.Length)
					{
						IEnumerable<Guid> enumerable = ids.Except<Guid>(recycleBinItemsByIds.GetItemIds());
						returnValue = 1168;
						failedItem = enumerable.First<Guid>();
						return;
					}
				}
			}
			SPRecycleBinUtility.DeleteMultiple(site, web, ids, ignoreNotFound, out returnValue, out failedItem, showOnlyMyItems);
		}

		// Token: 0x0600E400 RID: 58368 RVA: 0x00599E44 File Offset: 0x00598044
		private static void DeleteMultiple(SPSite site, SPWeb web, Guid[] ids, bool ignoreNotFound, out int returnValue, out Guid failedItem, bool showOnlyMyItems)
		{
			returnValue = 0;
			failedItem = Guid.Empty;
			if (ids.Length == 0)
			{
				return;
			}
			if (ids.Length == 1)
			{
				returnValue = SPRecycleBinUtility.DeleteSingle(site, web, ids[0], showOnlyMyItems);
				if (ignoreNotFound && returnValue == 1168)
				{
					returnValue = 0;
					return;
				}
				if (returnValue != 0)
				{
					failedItem = ids[0];
					return;
				}
			}
			else
			{
				int num2;
				int num = Math.DivRem(ids.Length, 10, out num2);
				if (num2 > 0)
				{
					num++;
				}
				for (int i = 0; i < num; i++)
				{
					SPRecycleBinUtility.DeleteHelper(site, web, ids, i * 10, i * 10 + 10, ignoreNotFound, out returnValue, out failedItem, showOnlyMyItems);
					if (returnValue != 0)
					{
						return;
					}
				}
			}
		}

		// Token: 0x0600E401 RID: 58369 RVA: 0x00599EF4 File Offset: 0x005980F4
		private static void DeleteHelper(SPSite site, SPWeb web, Guid[] ids, int startIndex, int endIndex, bool ignoreNotFound, out int returnValue, out Guid failedItem, bool showOnlyMyItems)
		{
			SPSqlCommand spsqlCommand = null;
			SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData;
			SqlParameter sqlParameter;
			if (!SPFarm.CheckFlag(ServerDebugFlags.DisableRecycleBin3Experiment) && site.ContentDatabase.SupportsDeleteRecycleBinItemV2)
			{
				spsqlCommand = SPStoredProceduresContent.proc_MoveRecycleBinItemTVPToThirdStage(new Guid?(site.ID), new Guid?((web == null) ? Guid.Empty : web.ID), new int?((web == null || !showOnlyMyItems) ? 0 : web.CurrentUser.ID), new int?(SPRecycleBinUtility.GetEffectiveRBThresholdRowCount(site)), new bool?(ignoreNotFound), out tvpDeleteTransactionData, out sqlParameter);
			}
			else
			{
				spsqlCommand = SPStoredProceduresContent.proc_DeleteRecycleBinItemTVP(new Guid?(site.ID), new Guid?((web == null) ? Guid.Empty : web.ID), new int?((web == null || !showOnlyMyItems) ? 0 : web.CurrentUser.ID), new int?((web == null) ? 0 : web.CurrentSiteAppPrincipalId), new int?(SPRecycleBinUtility.GetEffectiveRBThresholdRowCount(site)), new bool?(ignoreNotFound), out tvpDeleteTransactionData, out sqlParameter);
			}
			using (spsqlCommand)
			{
				spsqlCommand.CommandTimeout = 1000;
				int num = startIndex;
				while (num < ids.Length && num < endIndex)
				{
					if (!(ids[num] == Guid.Empty))
					{
						if (site != null || web != null)
						{
							Guid guid = ((site != null) ? site.ID : web.Site.ID);
							ULS.SendTraceTag(18212770U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin delete operation. ID: {0} SiteId: {1}", new object[]
							{
								ids[num].ToString("B"),
								guid.ToString("B")
							});
						}
						tvpDeleteTransactionData.Add(ids[num].ToByteArray());
					}
					num++;
				}
				SqlSession sqlSession = site.SqlSession;
				if (SPRecycleBinUtility.IsAuditRecycleBinKillswitchActive || !site.ContentDatabase.SupportsAuditRecycleBinDelete)
				{
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				else
				{
					if (site.ContentDatabase.SupportsAuditRecycleBinDelete)
					{
						using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
						{
							while (sqlDataReader.Read())
							{
								Guid guid2 = sqlDataReader.GetGuid(0);
								string @string = sqlDataReader.GetString(1);
								SPRecycleBinItemState @byte = (SPRecycleBinItemState)sqlDataReader.GetByte(4);
								SPRecycleBinUtility.AuditRecycleBinOperation(web, site, guid2, @string, (SPRecycleBinItemType)sqlDataReader.GetByte(3), @byte, sqlDataReader.GetString(2), showOnlyMyItems, SPRecycleBinUtility.SPRecycleBinActionType.RecycleBinDelete);
							}
							goto IL_0233;
						}
					}
					sqlSession.ExecuteNonQuery(spsqlCommand);
				}
				IL_0233:
				returnValue = spsqlCommand.ReturnValue;
				if (returnValue == 0)
				{
					failedItem = Guid.Empty;
				}
				else
				{
					failedItem = (Guid)sqlParameter.Value;
				}
			}
		}

		// Token: 0x0600E402 RID: 58370 RVA: 0x0059A1A4 File Offset: 0x005983A4
		private static int AttemptToMoveToSecondStage(SPSite site, SPWeb web, Guid id, out long spaceRequired, bool showOnlyMyItems = true)
		{
			if (!SPRecycleBinUtility.IsDisallowRBOpWhenReadOnlyKillSwitchActive && site.ReadOnly)
			{
				throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly", new object[0]));
			}
			SqlParameter sqlParameter;
			SqlParameter sqlParameter2;
			SqlParameter sqlParameter3;
			SqlParameter sqlParameter4;
			SqlParameter sqlParameter5;
			SqlParameter sqlParameter6;
			SqlParameter sqlParameter7;
			SqlParameter sqlParameter8;
			SqlParameter sqlParameter9;
			int returnValue;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_MoveRecycleBinItemToSecondStage(new Guid?(site.ID), new Guid?((web == null) ? Guid.Empty : web.ID), new int?((web == null || !showOnlyMyItems) ? 0 : web.CurrentUser.ID), new int?((web == null) ? 0 : web.CurrentSiteAppPrincipalId), new int?(SPRecycleBinUtility.GetEffectiveRBThresholdRowCount(site)), id.ToByteArray(), new int?(site.WebApplication.SecondStageRecycleBinQuota), out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4, out sqlParameter5, out sqlParameter6, out sqlParameter7, out sqlParameter8, out sqlParameter9))
			{
				if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
				{
					spsqlCommand.Parameters.RemoveAt("@DocId");
					spsqlCommand.Parameters.RemoveAt("@LeafName");
					spsqlCommand.Parameters.RemoveAt("@ItemType");
					spsqlCommand.Parameters.RemoveAt("@DirName");
					spsqlCommand.Parameters.RemoveAt("@BinId");
				}
				SqlSession sqlSession = site.SqlSession;
				sqlSession.ExecuteNonQuery(spsqlCommand);
				if (spsqlCommand.ReturnValue == 112)
				{
					spaceRequired = (long)sqlParameter.Value;
				}
				else
				{
					spaceRequired = 0L;
					double num = Convert.ToDouble(sqlParameter2.Value, CultureInfo.InvariantCulture);
					double num2 = Convert.ToDouble(sqlParameter3.Value, CultureInfo.InvariantCulture);
					double num3 = Convert.ToDouble(sqlParameter4.Value, CultureInfo.InvariantCulture);
					if (num2 > 0.0 && num3 > 0.0 && num / num3 < 0.9 && num2 / num3 > 0.9)
					{
						ULSEvent.eventWSSSecondStageRecycleFull.Send(site.Url);
					}
					if (!SPRecycleBinUtility.IsAuditRecycleBinKillswitchActive && site.ContentDatabase.SupportsAuditRecycleBinDelete)
					{
						SPRecycleBinUtility.WriteAuditRecycleBinOperation(web, site, sqlParameter5, sqlParameter6, sqlParameter8, sqlParameter9, sqlParameter7, showOnlyMyItems, SPRecycleBinUtility.SPRecycleBinActionType.RecycleBinDelete);
					}
				}
				returnValue = spsqlCommand.ReturnValue;
			}
			return returnValue;
		}

		// Token: 0x0600E403 RID: 58371 RVA: 0x0059A3D4 File Offset: 0x005985D4
		public static bool MoveToSecondStage(SPSite site, SPWeb web, Guid id)
		{
			if (web == null)
			{
				site.Request.ManageAdminRecycleBin(site.Url);
			}
			else
			{
				web.Request.ManageRecycleBin(web.Url);
			}
			long num2;
			int num = SPRecycleBinUtility.AttemptToMoveToSecondStage(site, web, id, out num2, true);
			if (num == 112)
			{
				SPRecycleBinUtility.FreeSecondStageQuota(site, num2);
				SPRecycleBinUtility.AttemptToMoveToSecondStage(site, web, id, out num2, true);
				return true;
			}
			if (num == 1168)
			{
				return false;
			}
			if (num != 0)
			{
				throw new SPException(SPResource.GetString("UnknownRecycleBinError", new object[0]));
			}
			return true;
		}

		// Token: 0x0600E404 RID: 58372 RVA: 0x0059A454 File Offset: 0x00598654
		internal static bool MoveToSecondStage(SPSite site, SPWeb web, Guid[] ids, bool skipSecurityCheck, bool showOnlyMyItems)
		{
			if (web == null)
			{
				site.Request.ManageAdminRecycleBin(site.Url);
			}
			else
			{
				web.Request.ManageRecycleBin(web.Url);
			}
			Dictionary<Guid, bool> dictionary = null;
			bool flag = true;
			if (SPUtility.ShouldSecurityTrimRecycleBin(web) && !showOnlyMyItems && !skipSecurityCheck)
			{
				dictionary = SPRecycleBinUtility.CanManageRecycleBinItemByIds(web, ids);
				if (dictionary.Count != ids.Length)
				{
					ULS.SendTraceTag(22913304U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation MoveToSecondStage error: canMoveToSecondStage.Count ({0}) != ids.Length ({1})", new object[] { dictionary.Count, ids.Length });
				}
			}
			for (int i = 0; i < ids.Length; i++)
			{
				if (dictionary == null || dictionary[ids[i]])
				{
					long num2;
					int num = SPRecycleBinUtility.AttemptToMoveToSecondStage(site, web, ids[i], out num2, showOnlyMyItems);
					if (num == 112)
					{
						SPRecycleBinUtility.FreeSecondStageQuota(site, num2);
						SPRecycleBinUtility.AttemptToMoveToSecondStage(site, web, ids[i], out num2, showOnlyMyItems);
					}
					else if (num == 1168)
					{
						ULS.SendTraceTag(19738632U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item not found in RecycleBin when attempting a move to second stage operation. ID: {0}", new object[] { ids[i].ToString("B") });
						flag = false;
					}
					else if (num != 0)
					{
						throw new SPException(SPResource.GetString("UnknownRecycleBinError", new object[0]));
					}
				}
				else
				{
					flag = false;
				}
			}
			return flag;
		}

		// Token: 0x0600E405 RID: 58373 RVA: 0x0059A5BC File Offset: 0x005987BC
		private static void FreeSecondStageQuota(SPSite site, long quota)
		{
			List<Guid> list = new List<Guid>();
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnumRecycleBinToFreeSecondStageQuota(new Guid?(site.ID)))
			{
				SqlSession sqlSession = site.SqlSession;
				long num = 0L;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand))
				{
					while (sqlDataReader.Read())
					{
						Guid guid = sqlDataReader.GetGuid(0);
						num += sqlDataReader.GetInt64(1);
						list.Add(guid);
						if (num >= quota)
						{
							break;
						}
					}
				}
			}
			int num2;
			Guid guid2;
			SPRecycleBinUtility.DeleteMultiple(site, null, list.ToArray(), true, out num2, out guid2, true);
		}

		// Token: 0x0600E406 RID: 58374 RVA: 0x0059A670 File Offset: 0x00598870
		private static void GetErrorFieldsInfo(SPRecycleBinRestoreErrorData errorData, out string listTitle, out string invalidFields)
		{
			listTitle = null;
			invalidFields = null;
			if (errorData.ItemType == SPRecycleBinItemType.Web)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			SPWeb lastItemWeb = errorData.LastItemWeb;
			Guid containerId = errorData.ContainerId;
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					SPList splist = lastItemWeb.Lists[containerId];
					if (splist.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
					{
						bool flag = true;
						foreach (Guid guid in errorData.InvalidFieldIds)
						{
							SPField spfield = splist.Fields[guid];
							if (!flag)
							{
								stringBuilder.Append(", ");
							}
							stringBuilder.Append(spfield.Title);
							flag = false;
						}
						listTitle = splist.Title;
						invalidFields = stringBuilder.ToString();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1664250218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception thrown while accessing fields list. Details: " + ex.Message);
					listTitle = null;
					invalidFields = null;
				}
			}
		}

		// Token: 0x0600E407 RID: 58375 RVA: 0x0059A798 File Offset: 0x00598998
		internal static SPRecycleBinItemCollection GetRecycleBinItemsByIds(SPSite site, SPWeb web, Guid[] ids, bool showOnlyMyItems)
		{
			SPRecycleBinUtility.ISPScopedRecycleBinAccessor scopedRecycleBinAccessor = SPRecycleBinUtility.GetScopedRecycleBinAccessor(site, web, showOnlyMyItems);
			scopedRecycleBinAccessor.CheckGetRecycleBinItemsPerms();
			SPRecycleBinItemCollection sprecycleBinItemCollection2;
			try
			{
				int num = 0;
				int num2 = 29;
				object[,] array = null;
				SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData;
				using (SPSqlCommand recycleBinItemsByIdsCommand = scopedRecycleBinAccessor.GetRecycleBinItemsByIdsCommand(out tvpDeleteTransactionData))
				{
					if (tvpDeleteTransactionData == null)
					{
						throw new InvalidOperationException("Unable to fetch tvpDeleteTransactionData");
					}
					foreach (Guid guid in ids)
					{
						tvpDeleteTransactionData.Add(guid.ToByteArray());
					}
					SqlSession sqlSession = scopedRecycleBinAccessor.SqlSession;
					using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(recycleBinItemsByIdsCommand, CommandBehavior.CloseConnection))
					{
						List<object[]> list = new List<object[]>();
						while (sqlDataReader.Read())
						{
							bool flag = scopedRecycleBinAccessor.CanManageRecycleBinItem(sqlDataReader);
							if (flag)
							{
								object[] array2 = new object[num2];
								array2[0] = ((!sqlDataReader.IsDBNull(0)) ? sqlDataReader.GetString(0) : null);
								array2[1] = ((!sqlDataReader.IsDBNull(1)) ? sqlDataReader.GetString(1) : null);
								array2[2] = ((!sqlDataReader.IsDBNull(2)) ? sqlDataReader.GetString(2) : null);
								array2[3] = ((!sqlDataReader.IsDBNull(3)) ? sqlDataReader.GetInt32(3) : 0);
								array2[4] = null;
								array2[5] = null;
								array2[6] = SPUtility.CreateSqlStringFromDateTime(default(DateTime));
								array2[7] = 0L;
								array2[8] = ((!sqlDataReader.IsDBNull(8)) ? sqlDataReader.GetInt32(8) : 0);
								array2[9] = null;
								array2[10] = null;
								array2[11] = null;
								if (!sqlDataReader.IsDBNull(11))
								{
									byte[] array3 = new byte[16];
									sqlDataReader.GetBytes(11, 0L, array3, 0, 16);
									array2[11] = array3;
								}
								array2[12] = ((!sqlDataReader.IsDBNull(12)) ? sqlDataReader.GetByte(12) : 0);
								array2[13] = ((!sqlDataReader.IsDBNull(13)) ? sqlDataReader.GetByte(13) : 0);
								array2[14] = ((!sqlDataReader.IsDBNull(14)) ? sqlDataReader.GetByte(14) : 0);
								array2[15] = null;
								array2[16] = null;
								array2[17] = ((!sqlDataReader.IsDBNull(17)) ? sqlDataReader.GetGuid(17).ToByteArray() : null);
								int fieldCount = sqlDataReader.FieldCount;
								list.Add(array2);
								num++;
							}
							else
							{
								ULS.SendTraceTag(19957335U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecycleBinItemsByIds Permission Denied");
							}
						}
						array = new object[num2, num];
						int num3 = 0;
						foreach (object[] array4 in list)
						{
							for (int j = 0; j < num2; j++)
							{
								array[j, num3] = array4[j];
							}
							num3++;
						}
					}
					SPRecycleBinItemCollection sprecycleBinItemCollection = scopedRecycleBinAccessor.CreateRecycleBinItemCollection(array, num);
					sprecycleBinItemCollection2 = sprecycleBinItemCollection;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8943433U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				throw;
			}
			return sprecycleBinItemCollection2;
		}

		// Token: 0x0600E408 RID: 58376 RVA: 0x0059AB20 File Offset: 0x00598D20
		internal static void ThrowAppropriateRestoreException(SPRecycleBinRestoreErrorData errorData)
		{
			SPRecycleBinItemType sprecycleBinItemType = errorData.ItemType;
			int exceptionCode = errorData.ExceptionCode;
			string exceptionMessage = errorData.ExceptionMessage;
			string itemTitle = errorData.ItemTitle;
			string itemDirName = errorData.ItemDirName;
			string itemLeafName = errorData.ItemLeafName;
			if (exceptionCode == -2147022917)
			{
				string text = null;
				if (sprecycleBinItemType == SPRecycleBinItemType.CascadeParent)
				{
					sprecycleBinItemType = errorData.CascadeParent.OriginalItemType;
				}
				switch (sprecycleBinItemType)
				{
				case SPRecycleBinItemType.File:
					text = "RecycleBinFileMissingContainerError";
					break;
				case SPRecycleBinItemType.FileVersion:
					text = "RecycleBinFileVersionMissingContainerError";
					break;
				case SPRecycleBinItemType.ListItem:
					text = "RecycleBinListItemMissingContainerError";
					break;
				case SPRecycleBinItemType.Folder:
					text = "RecycleBinFolderMissingContainerError";
					break;
				case SPRecycleBinItemType.Attachment:
					text = "RecycleBinAttachmentMissingContainerError";
					break;
				case SPRecycleBinItemType.Web:
					text = "RecycleBinWebMissingContainerError";
					break;
				}
				if (text != null)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
					string text2 = SPResource.GetString(text, new object[]
					{
						string.IsNullOrEmpty(itemTitle) ? SPRecycleBinItem.GetTitleAlternative(itemLeafName) : itemTitle,
						itemTitle
					});
					if (errorData.IsCascadeRestoreOperation)
					{
						text2 = SPResource.GetString("RecycleBinCascadeRestoreError", new object[]
						{
							string.IsNullOrEmpty(errorData.CascadeParent.Title) ? SPRecycleBinItem.GetTitleAlternative(errorData.CascadeParent.LeafName) : errorData.CascadeParent.Title,
							text2
						});
					}
					throw new SPException(text2, exceptionCode);
				}
			}
			else if (exceptionCode == -2147024713)
			{
				string text3 = null;
				SPRecycleBinItemType sprecycleBinItemType2 = sprecycleBinItemType;
				if (sprecycleBinItemType2 != SPRecycleBinItemType.List)
				{
					if (sprecycleBinItemType2 == SPRecycleBinItemType.App)
					{
						text3 = "RecycleBinAppRestoreConflict";
					}
				}
				else
				{
					text3 = "RecycleBinListNameConflictError";
				}
				if (text3 != null)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORENAMECONFLICTS);
					throw new SPException(SPResource.GetString(text3, new object[] { itemTitle, itemDirName }), exceptionCode);
				}
			}
			else if (exceptionCode == -2147024816)
			{
				string text4 = null;
				string text5 = itemTitle;
				string text6 = itemDirName;
				switch (sprecycleBinItemType)
				{
				case SPRecycleBinItemType.File:
					text4 = "RecycleBinFileNameConflictError";
					break;
				case SPRecycleBinItemType.List:
					try
					{
						string text7 = SPUtility.StoreUrlComponentsToServerUrl(itemDirName, itemLeafName);
						text6 = text7;
						SPWeb lastItemWeb = errorData.LastItemWeb;
						SPList list = lastItemWeb.GetList(text7);
						if (list != null)
						{
							text5 = list.Title;
						}
					}
					catch (Exception)
					{
					}
					text4 = "RecycleBinListFolderNameConflictError";
					break;
				case SPRecycleBinItemType.Folder:
					text4 = "RecycleBinFolderNameConflictError";
					break;
				}
				if (text4 != null)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORENAMECONFLICTS);
					string text2 = SPResource.GetString(text4, new object[] { text5, text6 });
					if (errorData.IsCascadeRestoreOperation)
					{
						text2 = SPResource.GetString("RecycleBinCascadeRestoreError", new object[]
						{
							errorData.CascadeParent.Title,
							text2
						});
					}
					throw new SPException(text2, exceptionCode);
				}
			}
			SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
			if (exceptionCode == -2130575168)
			{
				string text8 = null;
				string text9 = null;
				switch (sprecycleBinItemType)
				{
				case SPRecycleBinItemType.File:
					text8 = "RecycleBinFileDuplicateFieldError";
					text9 = "RecycleBinFileDuplicateFieldErrorGeneric";
					break;
				case SPRecycleBinItemType.ListItem:
					text8 = "RecycleBinItemDuplicateFieldError";
					text9 = "RecycleBinItemDuplicateFieldErrorGeneric";
					break;
				case SPRecycleBinItemType.Folder:
					text8 = "RecycleBinFolderDuplicateFieldError";
					text9 = "RecycleBinFolderDuplicateFieldErrorGeneric";
					break;
				}
				if (text8 != null)
				{
					string text10 = null;
					string text11 = null;
					SPRecycleBinUtility.GetErrorFieldsInfo(errorData, out text10, out text11);
					string text2;
					if (text10 == null || text11 == null)
					{
						text2 = SPResource.GetString(text9, new object[] { itemTitle });
					}
					else
					{
						text2 = SPResource.GetString(text8, new object[] { itemTitle, text11, text10 });
					}
					if (errorData.IsCascadeRestoreOperation)
					{
						text2 = SPResource.GetString("RecycleBinCascadeRestoreError", new object[]
						{
							string.IsNullOrEmpty(errorData.CascadeParent.Title) ? SPRecycleBinItem.GetTitleAlternative(errorData.CascadeParent.LeafName) : errorData.CascadeParent.Title,
							text2
						});
					}
					throw new SPException(text2, exceptionCode);
				}
			}
			else if (exceptionCode == -2130575156)
			{
				string text12 = null;
				string text13 = null;
				switch (sprecycleBinItemType)
				{
				case SPRecycleBinItemType.File:
					text12 = "RecycleBinFileInvalidLookupParentError";
					text13 = "RecycleBinFileInvalidLookupParentErrorGeneric";
					break;
				case SPRecycleBinItemType.ListItem:
					text12 = "RecycleBinItemInvalidLookupParentError";
					text13 = "RecycleBinItemInvalidLookupParentErrorGeneric";
					break;
				case SPRecycleBinItemType.Folder:
					text12 = "RecycleBinFolderInvalidLookupParentError";
					text13 = "RecycleBinFolderInvalidLookupParentErrorGeneric";
					break;
				}
				if (text12 != null)
				{
					string text14 = null;
					string text15 = null;
					SPRecycleBinUtility.GetErrorFieldsInfo(errorData, out text14, out text15);
					string text2;
					if (text14 == null || text15 == null)
					{
						text2 = SPResource.GetString(text13, new object[] { itemTitle });
					}
					else
					{
						text2 = SPResource.GetString(text12, new object[] { itemTitle, text15, text14 });
					}
					if (errorData.IsCascadeRestoreOperation)
					{
						text2 = SPResource.GetString("RecycleBinCascadeRestoreError", new object[]
						{
							errorData.CascadeParent.Title,
							text2
						});
					}
					throw new SPException(text2, exceptionCode);
				}
			}
			string text16;
			if (exceptionCode == -2130575223)
			{
				text16 = exceptionMessage;
			}
			else if (exceptionCode == -2147024816 && sprecycleBinItemType == SPRecycleBinItemType.ListItem)
			{
				text16 = SPResource.GetString("RecycleBinSurveyItemExists", new object[0]);
			}
			else
			{
				text16 = SPResource.GetString("GenericRecycleBinRestoreError", new object[] { itemTitle });
			}
			throw new SPException(text16, exceptionCode);
		}

		// Token: 0x0600E409 RID: 58377 RVA: 0x0059B04C File Offset: 0x0059924C
		public static SPRecycleBinItemCollection GetRecycleBinItems(SPSite site, SPWeb web, SPRecycleBinQuery query)
		{
			SPRecycleBinOrderBy orderBy = query.OrderBy;
			int rowLimit = query.RowLimit;
			if (query.ItemCollectionPosition == null)
			{
				throw new ArgumentNullException("query.ItemCollectionPosition");
			}
			if (orderBy < SPRecycleBinOrderBy.Min || orderBy > SPRecycleBinOrderBy.None)
			{
				throw new ArgumentOutOfRangeException("query.OrderBy");
			}
			if (rowLimit <= 0)
			{
				throw new ArgumentOutOfRangeException("query.RowLimit");
			}
			if (orderBy == SPRecycleBinOrderBy.None && query.ItemCollectionPosition != SPRecycleBinItemCollectionPosition.FirstPage)
			{
				throw new ArgumentException("SPRecycleBinOrderBy.None can be used only with SPRecycleBinItemCollectionPosition.FirstPage", "query", null);
			}
			Guid guid = Guid.Empty;
			string text = null;
			object obj = null;
			if (query.ItemCollectionPosition != SPRecycleBinItemCollectionPosition.FirstPage)
			{
				string[] array = query.ItemCollectionPosition.PagingInfo.Split(new char[] { '=', '&' }, 1204);
				int num = array.Length;
				for (int i = 0; i < num - 1; i++)
				{
					string text2 = array[i];
					string text3 = SPHttpUtility.UrlKeyValueDecode(array[i + 1]);
					if (text2 == "id")
					{
						guid = new Guid(text3);
					}
					else if (text2 == "title")
					{
						text = text3;
					}
					else if (text2 == "searchValue")
					{
						if (orderBy == SPRecycleBinOrderBy.DeletedDate)
						{
							obj = DateTime.Parse(text3, CultureInfo.InvariantCulture);
						}
						else if (orderBy == SPRecycleBinOrderBy.Size)
						{
							obj = Convert.ToInt32(text3, CultureInfo.InvariantCulture);
						}
						else
						{
							obj = text3;
						}
					}
				}
				if (guid == Guid.Empty || text == null)
				{
					throw new ArgumentOutOfRangeException("searchPosition");
				}
			}
			uint count;
			object[,] array2;
			if (site != null)
			{
				object obj2;
				site.Request.GetAdminRecycleBinItemsForUI(site.Url, query.ItemState == SPRecycleBinItemState.SecondStageRecycleBin, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage, obj, text, guid, (uint)(rowLimit + 1), out obj2, out count);
				array2 = (object[,])obj2;
			}
			else
			{
				if (web == null)
				{
					throw new SPException("Internal Error");
				}
				if (SPUtility.ShouldSecurityTrimRecycleBin(web) && !query.ShowOnlyMyItems)
				{
					int num2 = 0;
					List<object[]> list = new List<object[]>();
					int num3 = rowLimit * 3;
					bool flag = true;
					do
					{
						object obj2;
						web.Request.GetRecycleBinItemsForUI(web.Url, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage && flag, obj, text, guid, (uint)(num3 + 1), !query.ShowOnlyMyItems, out obj2, out count);
						int num4 = SPRecycleBinUtility.RecycleBinItemsSecurityTrim(web, obj2, count, rowLimit + 1, list);
						if (list.Count > rowLimit || (ulong)count < (ulong)((long)rowLimit))
						{
							break;
						}
						num2++;
						string text4;
						SPRecycleBinUtility.GetPagingParameters(orderBy, num4 - 1, (object[,])obj2, out guid, out text, out text4, out obj);
						flag = false;
					}
					while (num2 < 5 && list.Count <= rowLimit);
					ULS.SendTraceTag(19523419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items in Trimmed: {0}, Row limit: {1}, SQL Iterations: {2}", new object[] { list.Count, rowLimit, num2 });
					count = (uint)list.Count;
					array2 = new object[29, list.Count];
					for (int j = 0; j < list.Count; j++)
					{
						for (int k = 0; k < 29; k++)
						{
							array2[k, j] = list[j][k];
						}
					}
				}
				else
				{
					object obj2;
					web.Request.GetRecycleBinItemsForUI(web.Url, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage, obj, text, guid, (uint)(rowLimit + 1), false, out obj2, out count);
					array2 = (object[,])obj2;
				}
			}
			if ((ulong)count <= (ulong)((long)rowLimit))
			{
				if (site != null)
				{
					return new SPRecycleBinItemCollection(site, array2, (int)count, null);
				}
				return new SPRecycleBinItemCollection(web, array2, (int)count, null, query.ShowOnlyMyItems);
			}
			else
			{
				string text5;
				if (orderBy == SPRecycleBinOrderBy.Min)
				{
					text5 = null;
				}
				else if (orderBy == SPRecycleBinOrderBy.DirName)
				{
					text5 = (string)array2[1, rowLimit];
				}
				else if (orderBy == SPRecycleBinOrderBy.Author)
				{
					text5 = (string)array2[4, rowLimit];
				}
				else if (orderBy == SPRecycleBinOrderBy.DeletedDate)
				{
					text5 = SPUtility.CreateDateTimeFromSqlString((string)array2[6, rowLimit]).ToString(CultureInfo.InvariantCulture);
				}
				else if (orderBy == SPRecycleBinOrderBy.Size)
				{
					text5 = array2[7, rowLimit].ToString();
				}
				else
				{
					if (orderBy != SPRecycleBinOrderBy.DeletedBy)
					{
						throw new ArgumentOutOfRangeException("query.OrderBy");
					}
					text5 = (string)array2[9, rowLimit];
				}
				text = (string)array2[0, rowLimit];
				guid = new Guid((byte[])array2[11, rowLimit]);
				StringBuilder stringBuilder = new StringBuilder(100);
				stringBuilder.Append("id=");
				stringBuilder.Append(guid);
				stringBuilder.Append("&title=");
				stringBuilder.Append(SPEncode.UrlEncode(text));
				stringBuilder.Append("&searchValue=");
				stringBuilder.Append(SPEncode.UrlEncode(text5));
				SPRecycleBinItemCollectionPosition sprecycleBinItemCollectionPosition = new SPRecycleBinItemCollectionPosition(stringBuilder.ToString());
				if (site != null)
				{
					return new SPRecycleBinItemCollection(site, array2, rowLimit, sprecycleBinItemCollectionPosition);
				}
				return new SPRecycleBinItemCollection(web, array2, rowLimit, sprecycleBinItemCollectionPosition, query.ShowOnlyMyItems);
			}
		}

		// Token: 0x0600E40A RID: 58378 RVA: 0x0059B544 File Offset: 0x00599744
		private static void GetPagingParameters(SPRecycleBinOrderBy orderBy, int rowLimit, object[,] items, out Guid id, out string title, out string searchValueString, out object searchValue)
		{
			searchValue = null;
			if (orderBy == SPRecycleBinOrderBy.Min)
			{
				searchValueString = null;
			}
			else if (orderBy == SPRecycleBinOrderBy.DirName)
			{
				searchValueString = (string)items[1, rowLimit];
			}
			else if (orderBy == SPRecycleBinOrderBy.Author)
			{
				searchValueString = (string)items[4, rowLimit];
			}
			else if (orderBy == SPRecycleBinOrderBy.DeletedDate)
			{
				searchValue = SPUtility.CreateDateTimeFromSqlString((string)items[6, rowLimit]).ToString(CultureInfo.InvariantCulture);
				searchValueString = (string)searchValue;
			}
			else if (orderBy == SPRecycleBinOrderBy.Size)
			{
				searchValue = Convert.ToInt32(items[7, rowLimit], CultureInfo.InvariantCulture);
				searchValueString = items[7, rowLimit].ToString();
			}
			else
			{
				if (orderBy != SPRecycleBinOrderBy.DeletedBy)
				{
					throw new ArgumentOutOfRangeException("orderBy");
				}
				searchValueString = (string)items[9, rowLimit];
			}
			if (orderBy != SPRecycleBinOrderBy.DeletedDate && orderBy != SPRecycleBinOrderBy.Size)
			{
				searchValue = searchValueString;
			}
			title = (string)items[0, rowLimit];
			id = new Guid((byte[])items[11, rowLimit]);
		}

		// Token: 0x0600E40B RID: 58379 RVA: 0x0059B650 File Offset: 0x00599850
		private static int RecycleBinItemsSecurityTrim(SPWeb web, object o, uint itemCount, int rowLimit, List<object[]> list)
		{
			if (web == null || itemCount == 0U || o == null || list == null)
			{
				return 0;
			}
			object[,] array = (object[,])o;
			if (array.GetLength(0) < 29)
			{
				throw new ArgumentException("o does not have the necessary columns");
			}
			int num = 0;
			int num2 = 0;
			while ((long)num2 < (long)((ulong)itemCount) && list.Count < rowLimit)
			{
				if (SPRecycleBinUtility.IsValidRecycleBinItem(web, array, num2))
				{
					object[] array2 = new object[29];
					for (int i = 0; i < 29; i++)
					{
						array2[i] = array[i, num2];
					}
					list.Add(array2);
				}
				num++;
				num2++;
			}
			return num;
		}

		// Token: 0x0600E40C RID: 58380 RVA: 0x0059B6E0 File Offset: 0x005998E0
		private static bool IsValidRecycleBinItem(SPWeb web, object[,] items, int colNumber)
		{
			List<int> list = new List<int>();
			foreach (int num in SPRecycleBinUtility.watchProperties)
			{
				if (items[num, colNumber] == null)
				{
					list.Add(num);
				}
			}
			Guid guid = ((items[11, colNumber] == null) ? Guid.Empty : new Guid((byte[])items[11, colNumber]));
			if (list.Count != 0)
			{
				byte? b = (byte?)items[12, colNumber];
				SPRecycleBinItemType? sprecycleBinItemType = ((b != null) ? new SPRecycleBinItemType?((SPRecycleBinItemType)b.GetValueOrDefault()) : null);
				if (sprecycleBinItemType == null || sprecycleBinItemType != SPRecycleBinItemType.List)
				{
					ULS.SendTraceTag(23863878U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin Item ID ({0}) in site ({1}) retrieval error - trimming properties missing: {2}", new object[]
					{
						guid,
						web.Site.ID,
						string.Join<int>(";", list)
					});
				}
				return items[8, colNumber] != null && (int)items[8, colNumber] == web.CurrentUser.ID;
			}
			byte[] array2 = (byte[])items[18, colNumber];
			byte? b2 = (byte?)items[12, colNumber];
			SPRecycleBinItemType? sprecycleBinItemType2 = ((b2 != null) ? new SPRecycleBinItemType?((SPRecycleBinItemType)b2.GetValueOrDefault()) : null);
			long? num2 = (long?)items[23, colNumber];
			SPListPropertyFlags? splistPropertyFlags = ((num2 != null) ? new SPListPropertyFlags?((SPListPropertyFlags)num2.GetValueOrDefault()) : null);
			byte? b3 = (byte?)items[19, colNumber];
			SPFileLevel? spfileLevel = ((b3 != null) ? new SPFileLevel?((SPFileLevel)b3.GetValueOrDefault()) : null);
			int? num3 = (int?)items[24, colNumber];
			SPReadSecurity? spreadSecurity = ((num3 != null) ? new SPReadSecurity?((SPReadSecurity)num3.GetValueOrDefault()) : null);
			int? num4 = (int?)items[25, colNumber];
			return SPSecurity.CanOperateOnRecycleBinObject(web, array2, sprecycleBinItemType2, splistPropertyFlags, spfileLevel, spreadSecurity, (num4 != null) ? new SPWriteSecurity?((SPWriteSecurity)num4.GetValueOrDefault()) : null, (int?)items[8, colNumber], (int?)items[3, colNumber], (int?)items[27, colNumber], (bool?)items[26, colNumber], (long?)items[28, colNumber], SPBasePermissions.EmptyMask);
		}

		// Token: 0x0600E40D RID: 58381 RVA: 0x0059B970 File Offset: 0x00599B70
		internal static Dictionary<Guid, bool> CanManageRecycleBinItemByIds(SPWeb web, Guid[] ids)
		{
			Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>(ids.Length);
			SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData;
			Dictionary<Guid, bool> dictionary2;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetRecycleBinItemsByIdsForPermissionsCheck(new Guid?(web.Site.ID), new Guid?(web.ID), out tvpDeleteTransactionData))
			{
				foreach (Guid guid in ids)
				{
					tvpDeleteTransactionData.Add(guid.ToByteArray());
				}
				SqlSession sqlSession = web.Site.SqlSession;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
				{
					Guid empty = Guid.Empty;
					byte[] array = new byte[16];
					while (sqlDataReader.Read())
					{
						sqlDataReader.GetBytes(11, 0L, array, 0, 16);
						empty = new Guid(array);
						if (dictionary.ContainsKey(empty))
						{
							ULS.SendTraceTag(22157384U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CanManageRecycleBinItemByIds duplicate rows for DeleteTransactionId: [{0}], site: [{1}]", new object[]
							{
								empty,
								web.Site.ID
							});
						}
						dictionary[empty] = SPRecycleBinUtility.CanOperateOnRecycleBinItem(web, sqlDataReader);
					}
					if (ids.Length != dictionary.Count)
					{
						ULS.SendTraceTag(22157385U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CanManageRecycleBinItemByIds ids.Length != canManage.Count");
					}
					dictionary2 = dictionary;
				}
			}
			return dictionary2;
		}

		// Token: 0x0600E40E RID: 58382 RVA: 0x0059BAFC File Offset: 0x00599CFC
		internal static bool CanOperateOnRecycleBinItem(SPWeb web, SqlDataReader reader)
		{
			List<int> list = new List<int>();
			foreach (int num in SPRecycleBinUtility.watchProperties)
			{
				if (reader.IsDBNull(num))
				{
					list.Add(num);
				}
			}
			Guid empty = Guid.Empty;
			if (!reader.IsDBNull(11))
			{
				long bytes = reader.GetBytes(11, 0L, null, 0, 0);
				byte[] array2 = new byte[bytes];
				reader.GetBytes(18, 0L, array2, 0, (int)bytes);
				empty = new Guid(array2);
			}
			if (list.Count != 0)
			{
				SPRecycleBinItemType? sprecycleBinItemType = (reader.IsDBNull(12) ? null : new SPRecycleBinItemType?((SPRecycleBinItemType)reader.GetByte(12)));
				if (sprecycleBinItemType == null || sprecycleBinItemType != SPRecycleBinItemType.List)
				{
					ULS.SendTraceTag(23863879U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin Item ID ({0}) in site ({1}) operation error - trimming properties missing: {2}", new object[]
					{
						empty,
						web.Site.ID,
						string.Join<int>(";", list)
					});
				}
				return !reader.IsDBNull(8) && reader.GetInt32(8) == web.CurrentUser.ID;
			}
			long bytes2 = reader.GetBytes(18, 0L, null, 0, 0);
			byte[] array3 = new byte[bytes2];
			reader.GetBytes(18, 0L, array3, 0, (int)bytes2);
			return SPSecurity.CanOperateOnRecycleBinObject(web, array3, reader.IsDBNull(12) ? null : new SPRecycleBinItemType?((SPRecycleBinItemType)reader.GetByte(12)), reader.IsDBNull(23) ? null : new SPListPropertyFlags?((SPListPropertyFlags)reader.GetInt64(23)), reader.IsDBNull(19) ? null : new SPFileLevel?((SPFileLevel)reader.GetByte(19)), reader.IsDBNull(24) ? null : new SPReadSecurity?((SPReadSecurity)reader.GetInt32(24)), reader.IsDBNull(25) ? null : new SPWriteSecurity?((SPWriteSecurity)reader.GetInt32(25)), reader.IsDBNull(8) ? null : new int?(reader.GetInt32(8)), reader.IsDBNull(3) ? null : new int?(reader.GetInt32(3)), reader.IsDBNull(27) ? null : new int?(reader.GetInt32(27)), reader.IsDBNull(26) ? null : new bool?(reader.GetBoolean(26)), (reader.FieldCount <= 28 || reader.IsDBNull(28)) ? null : new long?(reader.GetInt64(28)), SPBasePermissions.EmptyMask);
		}

		// Token: 0x0600E40F RID: 58383 RVA: 0x0059BDDC File Offset: 0x00599FDC
		private static int GetEffectiveRBThresholdRowCount(SPSite site)
		{
			int num = 0;
			if (!site.WebApplication.CurrentUserIgnoreThrottle())
			{
				num = (int)site.WebApplication.MaxItemsPerThrottledOperation;
				if (!site.WebApplication.Farm.ServerDebugFlags.Contains(5001))
				{
					int num2 = num * 20;
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			return num;
		}

		// Token: 0x0600E410 RID: 58384 RVA: 0x0059BE2C File Offset: 0x0059A02C
		private static Exception GetDeleteRecycleBinItemFailedException(int errorCode)
		{
			if (errorCode == 1168 || errorCode == -2147024893)
			{
				return new FileNotFoundException();
			}
			return new SPException(SPResource.GetString("UnknownRecycleBinError", new object[0]), errorCode);
		}

		// Token: 0x0600E411 RID: 58385 RVA: 0x0059BE5A File Offset: 0x0059A05A
		private static SPRecycleBinUtility.ISPScopedRecycleBinAccessor GetScopedRecycleBinAccessor(SPSite site, SPWeb web, bool showOnlyMyItems)
		{
			if (web != null)
			{
				if (SPUtility.ShouldSecurityTrimRecycleBin(web) && !showOnlyMyItems)
				{
					return new SPRecycleBinUtility.SPUserScopedSecurityCheckedRecycleBinAccessor(web);
				}
				return new SPRecycleBinUtility.SPUserScopedRecycleBinAccessor(web);
			}
			else
			{
				if (site != null)
				{
					return new SPRecycleBinUtility.SPAdminScopedRecycleBinAccessor(site);
				}
				throw new InvalidOperationException("both site and web cannot be null");
			}
		}

		// Token: 0x0600E412 RID: 58386 RVA: 0x0059BE8C File Offset: 0x0059A08C
		private static void WriteAuditRecycleBinOperation(SPWeb web, SPSite site, SqlParameter docIdParameter, SqlParameter itemNameParameter, SqlParameter itemTypeParameter, SqlParameter binIdParameter, SqlParameter folderNameParameter, bool showOnlyMyItems, SPRecycleBinUtility.SPRecycleBinActionType actionType)
		{
			Guid guid = ((docIdParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)docIdParameter.Value));
			SPRecycleBinItemType sprecycleBinItemType = (SPRecycleBinItemType)((itemTypeParameter.Value == DBNull.Value) ? 0 : ((byte)itemTypeParameter.Value));
			SPRecycleBinItemState sprecycleBinItemState = (SPRecycleBinItemState)((binIdParameter.Value == DBNull.Value) ? 0 : ((byte)binIdParameter.Value));
			if (guid != Guid.Empty && sprecycleBinItemType != SPRecycleBinItemType.Invalid && sprecycleBinItemState != SPRecycleBinItemState.InvalidStage)
			{
				Guid guid2 = guid;
				Guid guid3 = guid2;
				string text = itemNameParameter.Value.ToString();
				SPRecycleBinItemState sprecycleBinItemState2 = sprecycleBinItemState;
				SPRecycleBinUtility.AuditRecycleBinOperation(web, site, guid3, text, sprecycleBinItemType, sprecycleBinItemState2, folderNameParameter.Value.ToString(), showOnlyMyItems, actionType);
				return;
			}
			ULS.SendTraceTag(20992655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.WriteAuditRecycleBinOperation cannot audit operation because of an unsupported property. DocumentId should be non-empty. RecycleBin Type  should NOT be 'InvalidState'. RecycleBin ItemType should not be 'Invalid'. Actual values: DocumentId [{0}] RecycleBin Type [{1}] RecycleBin ItemType [{2}].", new object[]
			{
				guid,
				sprecycleBinItemState.ToString(),
				sprecycleBinItemType.ToString()
			});
		}

		// Token: 0x0600E413 RID: 58387 RVA: 0x0059BF7C File Offset: 0x0059A17C
		private static bool GetAuditOperationType(SPRecycleBinUtility.SPRecycleBinActionType actionType, SPRecycleBinItemState rbType, SPRecycleBinItemType itemType, out SharePointAuditOperation auditOperation)
		{
			bool flag = false;
			auditOperation = SharePointAuditOperation.FileDeletedFirstStageRecycleBin;
			if (actionType == SPRecycleBinUtility.SPRecycleBinActionType.RecycleBinDelete)
			{
				if (itemType == SPRecycleBinItemType.File)
				{
					if (rbType == SPRecycleBinItemState.FirstStageRecycleBin)
					{
						auditOperation = SharePointAuditOperation.FileDeletedFirstStageRecycleBin;
						flag = true;
					}
					else if (rbType == SPRecycleBinItemState.SecondStageRecycleBin)
					{
						auditOperation = SharePointAuditOperation.FileDeletedSecondStageRecycleBin;
						flag = true;
					}
				}
				else if (itemType == SPRecycleBinItemType.Folder)
				{
					if (rbType == SPRecycleBinItemState.FirstStageRecycleBin)
					{
						auditOperation = SharePointAuditOperation.FolderDeletedFirstStageRecycleBin;
						flag = true;
					}
					else if (rbType == SPRecycleBinItemState.SecondStageRecycleBin)
					{
						auditOperation = SharePointAuditOperation.FolderDeletedSecondStageRecycleBin;
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600E414 RID: 58388 RVA: 0x0059BFD8 File Offset: 0x0059A1D8
		private static void AuditRecycleBinOperation(SPWeb web, SPSite site, Guid documentId, string itemName, SPRecycleBinItemType itemType, SPRecycleBinItemState rbType, string folderName, bool showOnlyMyItems, SPRecycleBinUtility.SPRecycleBinActionType actionType)
		{
			if (SPRecycleBinUtility.IsAuditRecycleBinKillswitchActive)
			{
				return;
			}
			if (web == null && site == null)
			{
				ULS.SendTraceTag(20992657U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.AuditRecycleBinOperation cannot perform auditing because SPWeb and SPSite objects are invalid. DocumentId [{0}] Item Type [{1}] Action Type [{2}] RecycleBinId [{3}]", new object[]
				{
					documentId.ToString(),
					itemType.ToString(),
					actionType.ToString(),
					rbType.ToString()
				});
				return;
			}
			SharePointAuditOperation sharePointAuditOperation;
			if (SPRecycleBinUtility.GetAuditOperationType(actionType, rbType, itemType, out sharePointAuditOperation))
			{
				SPWeb spweb = ((web == null) ? site.RootWeb : web);
				SPFile.WriteFileActivityLog(spweb, documentId, Guid.Empty, itemName, (itemType == SPRecycleBinItemType.File) ? SPFileSystemObjectType.File : SPFileSystemObjectType.Folder, string.Empty, folderName, spweb.WebTemplateId, (spweb.CurrentUser == null) ? string.Empty : spweb.CurrentUser.Name, string.Empty, string.Empty, sharePointAuditOperation, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
				return;
			}
			ULS.SendTraceTag(20992656U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.AuditRecycleBinOperation encountered unsupported Item type. DocumentId [{0}] Item Type [{1}] Action Type [{2}] RecycleBinId [{3}]", new object[]
			{
				documentId.ToString(),
				itemType.ToString(),
				actionType.ToString(),
				rbType.ToString()
			});
		}

		// Token: 0x04008FB9 RID: 36793
		public const int ERROR_DISK_FULL = 112;

		// Token: 0x04008FBA RID: 36794
		public const int ERROR_NOT_FOUND = 1168;

		// Token: 0x04008FBB RID: 36795
		private const int CLEANUP_TIME_UNBOUNDED = -1;

		// Token: 0x04008FBC RID: 36796
		private static readonly Guid auditRecycleBinKillswitch = new Guid("e3421b51-bbcf-4178-9f03-5f2f50f2a2c3");

		// Token: 0x04008FBD RID: 36797
		private static string auditRecycleBinKillswitchDate = "12/08/2016";

		// Token: 0x04008FBE RID: 36798
		private static string auditRecycleBinKillswitchDesc = "Audit Recycle Bin operations.";

		// Token: 0x04008FBF RID: 36799
		private static readonly Guid disallowRBOpWhenReadOnlyKillSwitch = new Guid("f1631778-2276-4fa3-996f-dddd14b54727");

		// Token: 0x04008FC0 RID: 36800
		private static int[] watchProperties = new int[] { 8, 12, 18, 19 };

		// Token: 0x020015D9 RID: 5593
		private enum SPRecycleBinActionType
		{
			// Token: 0x04008FC2 RID: 36802
			RecycleBinDelete,
			// Token: 0x04008FC3 RID: 36803
			Unknown
		}

		// Token: 0x020015DA RID: 5594
		private interface ISPScopedRecycleBinAccessor
		{
			// Token: 0x1700459D RID: 17821
			// (get) Token: 0x0600E416 RID: 58390
			SqlSession SqlSession { get; }

			// Token: 0x0600E417 RID: 58391
			SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData);

			// Token: 0x0600E418 RID: 58392
			SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount);

			// Token: 0x0600E419 RID: 58393
			void CheckGetRecycleBinItemsPerms();

			// Token: 0x0600E41A RID: 58394
			void CheckManageRecycleBinPerms();

			// Token: 0x0600E41B RID: 58395
			bool CanManageRecycleBinItem(SqlDataReader reader);
		}

		// Token: 0x020015DB RID: 5595
		private class SPAdminScopedRecycleBinAccessor : SPRecycleBinUtility.ISPScopedRecycleBinAccessor
		{
			// Token: 0x0600E41C RID: 58396 RVA: 0x0059C1AD File Offset: 0x0059A3AD
			internal SPAdminScopedRecycleBinAccessor(SPSite site)
			{
				if (site == null)
				{
					throw new ArgumentNullException("site");
				}
				this.m_site = site;
			}

			// Token: 0x1700459E RID: 17822
			// (get) Token: 0x0600E41D RID: 58397 RVA: 0x0059C1CA File Offset: 0x0059A3CA
			public SqlSession SqlSession
			{
				get
				{
					return this.m_site.SqlSession;
				}
			}

			// Token: 0x0600E41E RID: 58398 RVA: 0x0059C1D7 File Offset: 0x0059A3D7
			public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
			{
				return SPStoredProceduresContent.proc_GetAdminRecycleBinItemsByIds(new Guid?(this.m_site.ID), out tvpDeleteTransactionData);
			}

			// Token: 0x0600E41F RID: 58399 RVA: 0x0059C1EF File Offset: 0x0059A3EF
			public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
			{
				return new SPRecycleBinItemCollection(this.m_site, recycleBinData, rowCount, null);
			}

			// Token: 0x0600E420 RID: 58400 RVA: 0x0059C1FF File Offset: 0x0059A3FF
			public void CheckGetRecycleBinItemsPerms()
			{
				this.m_site.Request.CheckPermGetAdminRecycleBinItems(this.m_site.Url);
			}

			// Token: 0x0600E421 RID: 58401 RVA: 0x0059C21C File Offset: 0x0059A41C
			public void CheckManageRecycleBinPerms()
			{
				this.m_site.Request.ManageAdminRecycleBin(this.m_site.Url);
			}

			// Token: 0x0600E422 RID: 58402 RVA: 0x0059C239 File Offset: 0x0059A439
			public bool CanManageRecycleBinItem(SqlDataReader reader)
			{
				return true;
			}

			// Token: 0x04008FC4 RID: 36804
			private SPSite m_site;
		}

		// Token: 0x020015DC RID: 5596
		private class SPUserScopedRecycleBinAccessor : SPRecycleBinUtility.ISPScopedRecycleBinAccessor
		{
			// Token: 0x0600E423 RID: 58403 RVA: 0x0059C23C File Offset: 0x0059A43C
			internal SPUserScopedRecycleBinAccessor(SPWeb web)
			{
				if (web == null)
				{
					throw new ArgumentNullException("web");
				}
				this.m_web = web;
			}

			// Token: 0x1700459F RID: 17823
			// (get) Token: 0x0600E424 RID: 58404 RVA: 0x0059C259 File Offset: 0x0059A459
			public SqlSession SqlSession
			{
				get
				{
					return this.m_web.Site.SqlSession;
				}
			}

			// Token: 0x0600E425 RID: 58405 RVA: 0x0059C26C File Offset: 0x0059A46C
			public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
			{
				return SPStoredProceduresContent.proc_GetRecycleBinItemsByIds(new Guid?(this.m_web.Site.ID), new Guid?(this.m_web.ID), new int?(this.m_web.CurrentUser.ID), out tvpDeleteTransactionData);
			}

			// Token: 0x0600E426 RID: 58406 RVA: 0x0059C2B9 File Offset: 0x0059A4B9
			public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
			{
				return new SPRecycleBinItemCollection(this.m_web, recycleBinData, rowCount, null, true);
			}

			// Token: 0x0600E427 RID: 58407 RVA: 0x0059C2CA File Offset: 0x0059A4CA
			public void CheckGetRecycleBinItemsPerms()
			{
				this.m_web.Request.CheckPermGetRecycleBinItems(this.m_web.Url);
			}

			// Token: 0x0600E428 RID: 58408 RVA: 0x0059C2E7 File Offset: 0x0059A4E7
			public void CheckManageRecycleBinPerms()
			{
				this.m_web.Request.ManageRecycleBin(this.m_web.Url);
			}

			// Token: 0x0600E429 RID: 58409 RVA: 0x0059C304 File Offset: 0x0059A504
			public bool CanManageRecycleBinItem(SqlDataReader reader)
			{
				return true;
			}

			// Token: 0x04008FC5 RID: 36805
			private SPWeb m_web;
		}

		// Token: 0x020015DD RID: 5597
		private class SPUserScopedSecurityCheckedRecycleBinAccessor : SPRecycleBinUtility.ISPScopedRecycleBinAccessor
		{
			// Token: 0x0600E42A RID: 58410 RVA: 0x0059C307 File Offset: 0x0059A507
			internal SPUserScopedSecurityCheckedRecycleBinAccessor(SPWeb web)
			{
				this.m_web = web;
			}

			// Token: 0x170045A0 RID: 17824
			// (get) Token: 0x0600E42B RID: 58411 RVA: 0x0059C316 File Offset: 0x0059A516
			public SqlSession SqlSession
			{
				get
				{
					return this.m_web.Site.SqlSession;
				}
			}

			// Token: 0x0600E42C RID: 58412 RVA: 0x0059C328 File Offset: 0x0059A528
			public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
			{
				return SPStoredProceduresContent.proc_GetRecycleBinItemsByIdsForPermissionsCheck(new Guid?(this.m_web.Site.ID), new Guid?(this.m_web.ID), out tvpDeleteTransactionData);
			}

			// Token: 0x0600E42D RID: 58413 RVA: 0x0059C355 File Offset: 0x0059A555
			public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
			{
				return new SPRecycleBinItemCollection(this.m_web, recycleBinData, rowCount, null, false);
			}

			// Token: 0x0600E42E RID: 58414 RVA: 0x0059C366 File Offset: 0x0059A566
			public void CheckGetRecycleBinItemsPerms()
			{
				this.m_web.Request.CheckPermGetRecycleBinItems(this.m_web.Url);
			}

			// Token: 0x0600E42F RID: 58415 RVA: 0x0059C383 File Offset: 0x0059A583
			public void CheckManageRecycleBinPerms()
			{
				this.m_web.Request.ManageRecycleBin(this.m_web.Url);
			}

			// Token: 0x0600E430 RID: 58416 RVA: 0x0059C3A0 File Offset: 0x0059A5A0
			public bool CanManageRecycleBinItem(SqlDataReader reader)
			{
				return SPRecycleBinUtility.CanOperateOnRecycleBinItem(this.m_web, reader);
			}

			// Token: 0x04008FC6 RID: 36806
			private SPWeb m_web;
		}
	}
}
