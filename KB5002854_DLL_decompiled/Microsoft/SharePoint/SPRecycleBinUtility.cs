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

namespace Microsoft.SharePoint;

internal static class SPRecycleBinUtility
{
	private enum SPRecycleBinActionType
	{
		RecycleBinDelete,
		Unknown
	}

	private interface ISPScopedRecycleBinAccessor
	{
		SqlSession SqlSession { get; }

		SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData);

		SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount);

		void CheckGetRecycleBinItemsPerms();

		void CheckManageRecycleBinPerms();

		bool CanManageRecycleBinItem(SqlDataReader reader);
	}

	private class SPAdminScopedRecycleBinAccessor : ISPScopedRecycleBinAccessor
	{
		private SPSite m_site;

		public SqlSession SqlSession => m_site.SqlSession;

		internal SPAdminScopedRecycleBinAccessor(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			m_site = site;
		}

		public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
		{
			return SPStoredProceduresContent.proc_GetAdminRecycleBinItemsByIds(m_site.ID, out tvpDeleteTransactionData);
		}

		public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
		{
			return new SPRecycleBinItemCollection(m_site, recycleBinData, rowCount, null);
		}

		public void CheckGetRecycleBinItemsPerms()
		{
			m_site.Request.CheckPermGetAdminRecycleBinItems(m_site.Url);
		}

		public void CheckManageRecycleBinPerms()
		{
			m_site.Request.ManageAdminRecycleBin(m_site.Url);
		}

		public bool CanManageRecycleBinItem(SqlDataReader reader)
		{
			return true;
		}
	}

	private class SPUserScopedRecycleBinAccessor : ISPScopedRecycleBinAccessor
	{
		private SPWeb m_web;

		public SqlSession SqlSession => m_web.Site.SqlSession;

		internal SPUserScopedRecycleBinAccessor(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			m_web = web;
		}

		public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
		{
			return SPStoredProceduresContent.proc_GetRecycleBinItemsByIds(m_web.Site.ID, m_web.ID, m_web.CurrentUser.ID, out tvpDeleteTransactionData);
		}

		public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
		{
			return new SPRecycleBinItemCollection(m_web, recycleBinData, rowCount, null, showOnlyMyItems: true);
		}

		public void CheckGetRecycleBinItemsPerms()
		{
			m_web.Request.CheckPermGetRecycleBinItems(m_web.Url);
		}

		public void CheckManageRecycleBinPerms()
		{
			m_web.Request.ManageRecycleBin(m_web.Url);
		}

		public bool CanManageRecycleBinItem(SqlDataReader reader)
		{
			return true;
		}
	}

	private class SPUserScopedSecurityCheckedRecycleBinAccessor : ISPScopedRecycleBinAccessor
	{
		private SPWeb m_web;

		public SqlSession SqlSession => m_web.Site.SqlSession;

		internal SPUserScopedSecurityCheckedRecycleBinAccessor(SPWeb web)
		{
			m_web = web;
		}

		public SPSqlCommand GetRecycleBinItemsByIdsCommand(out SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData)
		{
			return SPStoredProceduresContent.proc_GetRecycleBinItemsByIdsForPermissionsCheck(m_web.Site.ID, m_web.ID, out tvpDeleteTransactionData);
		}

		public SPRecycleBinItemCollection CreateRecycleBinItemCollection(object[,] recycleBinData, int rowCount)
		{
			return new SPRecycleBinItemCollection(m_web, recycleBinData, rowCount, null, showOnlyMyItems: false);
		}

		public void CheckGetRecycleBinItemsPerms()
		{
			m_web.Request.CheckPermGetRecycleBinItems(m_web.Url);
		}

		public void CheckManageRecycleBinPerms()
		{
			m_web.Request.ManageRecycleBin(m_web.Url);
		}

		public bool CanManageRecycleBinItem(SqlDataReader reader)
		{
			return CanOperateOnRecycleBinItem(m_web, reader);
		}
	}

	public const int ERROR_DISK_FULL = 112;

	public const int ERROR_NOT_FOUND = 1168;

	private const int CLEANUP_TIME_UNBOUNDED = -1;

	private static readonly Guid auditRecycleBinKillswitch = new Guid("e3421b51-bbcf-4178-9f03-5f2f50f2a2c3");

	private static string auditRecycleBinKillswitchDate = "12/08/2016";

	private static string auditRecycleBinKillswitchDesc = "Audit Recycle Bin operations.";

	private static readonly Guid disallowRBOpWhenReadOnlyKillSwitch = new Guid("f1631778-2276-4fa3-996f-dddd14b54727");

	private static int[] watchProperties = new int[4] { 8, 12, 18, 19 };

	internal static bool IsAuditRecycleBinKillswitchActive => SPKillSwitch.IsActivated(auditRecycleBinKillswitch, auditRecycleBinKillswitchDate, auditRecycleBinKillswitchDesc);

	internal static bool IsDisallowRBOpWhenReadOnlyKillSwitchActive => SPKillSwitch.IsActivated(disallowRBOpWhenReadOnlyKillSwitch, "4/3/2018", "SNAP_DisallowRecycleBinOperationWhenReadOnly");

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
		return DeleteSingle(site, web, id, showOnlyMyItems: true);
	}

	internal static int DeleteSingle(SPSite site, SPWeb web, Guid id, bool showOnlyMyItems)
	{
		if (site != null || web != null)
		{
			Guid guid = site?.ID ?? web.Site.ID;
			ULS.SendTraceTag(18212769u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin delete operation. ID: {0} SiteId: {1}", id.ToString("B"), guid.ToString("B"));
		}
		SPSqlCommand sPSqlCommand = null;
		SqlParameter DocId;
		SqlParameter LeafName;
		SqlParameter DirName;
		SqlParameter ItemType;
		SqlParameter BinId;
		if (!SPFarm.CheckFlag((ServerDebugFlags)25062) && site.ContentDatabase.SupportsDeleteRecycleBinItemV2)
		{
			Guid? siteId = site.ID;
			Guid? webId = web?.ID ?? Guid.Empty;
			int? userId = ((web != null && showOnlyMyItems) ? web.CurrentUser.ID : 0);
			int? thresholdRowCount = GetEffectiveRBThresholdRowCount(site);
			byte[] deleteTransactionId = id.ToByteArray();
			bool? checkForRecycleBin3Enabled = true;
			sPSqlCommand = SPStoredProceduresContent.proc_MoveRecycleBinItemToThirdStage(siteId, webId, userId, thresholdRowCount, deleteTransactionId, out DocId, out LeafName, out DirName, out ItemType, out BinId, checkForRecycleBin3Enabled);
			if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				sPSqlCommand.Parameters.RemoveAt("@DocId");
				sPSqlCommand.Parameters.RemoveAt("@LeafName");
				sPSqlCommand.Parameters.RemoveAt("@DirName");
				sPSqlCommand.Parameters.RemoveAt("@ItemType");
				sPSqlCommand.Parameters.RemoveAt("@BinId");
			}
		}
		else
		{
			sPSqlCommand = SPStoredProceduresContent.proc_DeleteRecycleBinItem(site.ID, web?.ID ?? Guid.Empty, (web != null && showOnlyMyItems) ? web.CurrentUser.ID : 0, web?.CurrentSiteAppPrincipalId ?? 0, GetEffectiveRBThresholdRowCount(site), id.ToByteArray(), out DocId, out LeafName, out DirName, out ItemType, out BinId);
			if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				sPSqlCommand.Parameters.RemoveAt("@DocId");
				sPSqlCommand.Parameters.RemoveAt("@LeafName");
				sPSqlCommand.Parameters.RemoveAt("@DirName");
				sPSqlCommand.Parameters.RemoveAt("@ItemType");
				sPSqlCommand.Parameters.RemoveAt("@BinId");
			}
		}
		using (sPSqlCommand)
		{
			sPSqlCommand.CommandTimeout = 1000;
			SqlSession sqlSession = site.SqlSession;
			sqlSession.ExecuteNonQuery(sPSqlCommand);
			if (!IsAuditRecycleBinKillswitchActive && site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				WriteAuditRecycleBinOperation(web, site, DocId, LeafName, ItemType, BinId, DirName, showOnlyMyItems, SPRecycleBinActionType.RecycleBinDelete);
			}
			return sPSqlCommand.ReturnValue;
		}
	}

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
				SPRecycleBinItemCollection recycleBinItemsByIds = GetRecycleBinItemsByIds(site, web, ids, showOnlyMyItems: true);
				if (!ignoreNotFound && recycleBinItemsByIds.Count != ids.Length)
				{
					IEnumerable<Guid> source = ids.Except(recycleBinItemsByIds.GetItemIds());
					returnValue = 1168;
					failedItem = source.First();
					return;
				}
			}
		}
		DeleteMultiple(site, web, ids, ignoreNotFound, out returnValue, out failedItem, showOnlyMyItems);
	}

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
			returnValue = DeleteSingle(site, web, ids[0], showOnlyMyItems);
			if (ignoreNotFound && returnValue == 1168)
			{
				returnValue = 0;
			}
			else if (returnValue != 0)
			{
				failedItem = ids[0];
			}
			return;
		}
		int result;
		int num = Math.DivRem(ids.Length, 10, out result);
		if (result > 0)
		{
			num++;
		}
		for (int i = 0; i < num; i++)
		{
			DeleteHelper(site, web, ids, i * 10, i * 10 + 10, ignoreNotFound, out returnValue, out failedItem, showOnlyMyItems);
			if (returnValue != 0)
			{
				break;
			}
		}
	}

	private static void DeleteHelper(SPSite site, SPWeb web, Guid[] ids, int startIndex, int endIndex, bool ignoreNotFound, out int returnValue, out Guid failedItem, bool showOnlyMyItems)
	{
		SPSqlCommand sPSqlCommand = null;
		sPSqlCommand = ((SPFarm.CheckFlag((ServerDebugFlags)25062) || !site.ContentDatabase.SupportsDeleteRecycleBinItemV2) ? SPStoredProceduresContent.proc_DeleteRecycleBinItemTVP(site.ID, web?.ID ?? Guid.Empty, (web != null && showOnlyMyItems) ? web.CurrentUser.ID : 0, web?.CurrentSiteAppPrincipalId ?? 0, GetEffectiveRBThresholdRowCount(site), ignoreNotFound, out var DeleteTransactionData, out var FailedDeleteTransactionId) : SPStoredProceduresContent.proc_MoveRecycleBinItemTVPToThirdStage(site.ID, web?.ID ?? Guid.Empty, (web != null && showOnlyMyItems) ? web.CurrentUser.ID : 0, GetEffectiveRBThresholdRowCount(site), ignoreNotFound, out DeleteTransactionData, out FailedDeleteTransactionId));
		using (sPSqlCommand)
		{
			sPSqlCommand.CommandTimeout = 1000;
			for (int i = startIndex; i < ids.Length && i < endIndex; i++)
			{
				if (!(ids[i] == Guid.Empty))
				{
					if (site != null || web != null)
					{
						Guid guid = site?.ID ?? web.Site.ID;
						ULS.SendTraceTag(18212770u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Attempting a recycle bin delete operation. ID: {0} SiteId: {1}", ids[i].ToString("B"), guid.ToString("B"));
					}
					DeleteTransactionData.Add(ids[i].ToByteArray());
				}
			}
			SqlSession sqlSession = site.SqlSession;
			if (IsAuditRecycleBinKillswitchActive || !site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			else if (site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
				while (sqlDataReader.Read())
				{
					AuditRecycleBinOperation(web, site, sqlDataReader.GetGuid(0), sqlDataReader.GetString(1), rbType: (SPRecycleBinItemState)sqlDataReader.GetByte(4), itemType: (SPRecycleBinItemType)sqlDataReader.GetByte(3), folderName: sqlDataReader.GetString(2), showOnlyMyItems: showOnlyMyItems, actionType: SPRecycleBinActionType.RecycleBinDelete);
				}
			}
			else
			{
				sqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			returnValue = sPSqlCommand.ReturnValue;
			if (returnValue == 0)
			{
				failedItem = Guid.Empty;
			}
			else
			{
				failedItem = (Guid)FailedDeleteTransactionId.Value;
			}
		}
	}

	private static int AttemptToMoveToSecondStage(SPSite site, SPWeb web, Guid id, out long spaceRequired, bool showOnlyMyItems = true)
	{
		if (!IsDisallowRBOpWhenReadOnlyKillSwitchActive && site.ReadOnly)
		{
			throw new SPException(SPResource.GetString("SiteStatusBarMessageReadOnly"));
		}
		SqlParameter SpaceRequired;
		SqlParameter DiskUsedBefore;
		SqlParameter DiskUsedAfter;
		SqlParameter MaxSSDiskSpace;
		SqlParameter DocId;
		SqlParameter LeafName;
		SqlParameter DirName;
		SqlParameter ItemType;
		SqlParameter BinId;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_MoveRecycleBinItemToSecondStage(site.ID, web?.ID ?? Guid.Empty, (web != null && showOnlyMyItems) ? web.CurrentUser.ID : 0, web?.CurrentSiteAppPrincipalId ?? 0, GetEffectiveRBThresholdRowCount(site), id.ToByteArray(), site.WebApplication.SecondStageRecycleBinQuota, out SpaceRequired, out DiskUsedBefore, out DiskUsedAfter, out MaxSSDiskSpace, out DocId, out LeafName, out DirName, out ItemType, out BinId);
		if (!site.ContentDatabase.SupportsAuditRecycleBinDelete)
		{
			sPSqlCommand.Parameters.RemoveAt("@DocId");
			sPSqlCommand.Parameters.RemoveAt("@LeafName");
			sPSqlCommand.Parameters.RemoveAt("@ItemType");
			sPSqlCommand.Parameters.RemoveAt("@DirName");
			sPSqlCommand.Parameters.RemoveAt("@BinId");
		}
		SqlSession sqlSession = site.SqlSession;
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue == 112)
		{
			spaceRequired = (long)SpaceRequired.Value;
		}
		else
		{
			spaceRequired = 0L;
			double num = Convert.ToDouble(DiskUsedBefore.Value, CultureInfo.InvariantCulture);
			double num2 = Convert.ToDouble(DiskUsedAfter.Value, CultureInfo.InvariantCulture);
			double num3 = Convert.ToDouble(MaxSSDiskSpace.Value, CultureInfo.InvariantCulture);
			if (num2 > 0.0 && num3 > 0.0 && num / num3 < 0.9 && num2 / num3 > 0.9)
			{
				ULSEvent.eventWSSSecondStageRecycleFull.Send(site.Url);
			}
			if (!IsAuditRecycleBinKillswitchActive && site.ContentDatabase.SupportsAuditRecycleBinDelete)
			{
				WriteAuditRecycleBinOperation(web, site, DocId, LeafName, ItemType, BinId, DirName, showOnlyMyItems, SPRecycleBinActionType.RecycleBinDelete);
			}
		}
		return sPSqlCommand.ReturnValue;
	}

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
		long spaceRequired;
		switch (AttemptToMoveToSecondStage(site, web, id, out spaceRequired))
		{
		case 112:
			FreeSecondStageQuota(site, spaceRequired);
			AttemptToMoveToSecondStage(site, web, id, out spaceRequired);
			return true;
		case 1168:
			return false;
		default:
			throw new SPException(SPResource.GetString("UnknownRecycleBinError"));
		case 0:
			return true;
		}
	}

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
		bool result = true;
		if (SPUtility.ShouldSecurityTrimRecycleBin(web) && !showOnlyMyItems && !skipSecurityCheck)
		{
			dictionary = CanManageRecycleBinItemByIds(web, ids);
			if (dictionary.Count != ids.Length)
			{
				ULS.SendTraceTag(22913304u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin operation MoveToSecondStage error: canMoveToSecondStage.Count ({0}) != ids.Length ({1})", dictionary.Count, ids.Length);
			}
		}
		for (int i = 0; i < ids.Length; i++)
		{
			if (dictionary == null || dictionary[ids[i]])
			{
				long spaceRequired;
				switch (AttemptToMoveToSecondStage(site, web, ids[i], out spaceRequired, showOnlyMyItems))
				{
				case 112:
					FreeSecondStageQuota(site, spaceRequired);
					AttemptToMoveToSecondStage(site, web, ids[i], out spaceRequired, showOnlyMyItems);
					break;
				case 1168:
					ULS.SendTraceTag(19738632u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Item not found in RecycleBin when attempting a move to second stage operation. ID: {0}", ids[i].ToString("B"));
					result = false;
					break;
				default:
					throw new SPException(SPResource.GetString("UnknownRecycleBinError"));
				case 0:
					break;
				}
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private static void FreeSecondStageQuota(SPSite site, long quota)
	{
		List<Guid> list = new List<Guid>();
		using (SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnumRecycleBinToFreeSecondStageQuota(site.ID))
		{
			SqlSession sqlSession = site.SqlSession;
			long num = 0L;
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand);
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
		DeleteMultiple(site, null, list.ToArray(), ignoreNotFound: true, out var _, out var _, showOnlyMyItems: true);
	}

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
				SPList sPList = lastItemWeb.Lists[containerId];
				if (!sPList.DoesUserHavePermissions(SPBasePermissions.ViewListItems))
				{
					return;
				}
				bool flag = true;
				foreach (Guid invalidFieldId in errorData.InvalidFieldIds)
				{
					SPField sPField = sPList.Fields[invalidFieldId];
					if (!flag)
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(sPField.Title);
					flag = false;
				}
				listTitle = sPList.Title;
				invalidFields = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1664250218u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Exception thrown while accessing fields list. Details: " + ex.Message);
				listTitle = null;
				invalidFields = null;
			}
		}
	}

	internal static SPRecycleBinItemCollection GetRecycleBinItemsByIds(SPSite site, SPWeb web, Guid[] ids, bool showOnlyMyItems)
	{
		ISPScopedRecycleBinAccessor scopedRecycleBinAccessor = GetScopedRecycleBinAccessor(site, web, showOnlyMyItems);
		scopedRecycleBinAccessor.CheckGetRecycleBinItemsPerms();
		try
		{
			int num = 0;
			int num2 = 29;
			object[,] array = null;
			SPStoredProceduresContent.tvpDeleteTransactionData tvpDeleteTransactionData;
			using SPSqlCommand sPSqlCommand = scopedRecycleBinAccessor.GetRecycleBinItemsByIdsCommand(out tvpDeleteTransactionData);
			if (tvpDeleteTransactionData == null)
			{
				throw new InvalidOperationException("Unable to fetch tvpDeleteTransactionData");
			}
			foreach (Guid guid in ids)
			{
				tvpDeleteTransactionData.Add(guid.ToByteArray());
			}
			SqlSession sqlSession = scopedRecycleBinAccessor.SqlSession;
			using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection))
			{
				List<object[]> list = new List<object[]>();
				while (sqlDataReader.Read())
				{
					if (scopedRecycleBinAccessor.CanManageRecycleBinItem(sqlDataReader))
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
						array2[12] = (byte)((!sqlDataReader.IsDBNull(12)) ? sqlDataReader.GetByte(12) : 0);
						array2[13] = (byte)((!sqlDataReader.IsDBNull(13)) ? sqlDataReader.GetByte(13) : 0);
						array2[14] = (byte)((!sqlDataReader.IsDBNull(14)) ? sqlDataReader.GetByte(14) : 0);
						array2[15] = null;
						array2[16] = null;
						array2[17] = ((!sqlDataReader.IsDBNull(17)) ? sqlDataReader.GetGuid(17).ToByteArray() : null);
						_ = sqlDataReader.FieldCount;
						list.Add(array2);
						num++;
					}
					else
					{
						ULS.SendTraceTag(19957335u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetRecycleBinItemsByIds Permission Denied");
					}
				}
				array = new object[num2, num];
				int num3 = 0;
				foreach (object[] item in list)
				{
					for (int j = 0; j < num2; j++)
					{
						array[j, num3] = item[j];
					}
					num3++;
				}
			}
			return scopedRecycleBinAccessor.CreateRecycleBinItemCollection(array, num);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8943433u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "{0}", ex.ToString());
			throw;
		}
	}

	internal static void ThrowAppropriateRestoreException(SPRecycleBinRestoreErrorData errorData)
	{
		SPRecycleBinItemType sPRecycleBinItemType = errorData.ItemType;
		int exceptionCode = errorData.ExceptionCode;
		string exceptionMessage = errorData.ExceptionMessage;
		string text = null;
		string itemTitle = errorData.ItemTitle;
		string itemDirName = errorData.ItemDirName;
		string itemLeafName = errorData.ItemLeafName;
		switch (exceptionCode)
		{
		case -2147022917:
		{
			string text6 = null;
			if (sPRecycleBinItemType == SPRecycleBinItemType.CascadeParent)
			{
				sPRecycleBinItemType = errorData.CascadeParent.OriginalItemType;
			}
			switch (sPRecycleBinItemType)
			{
			case SPRecycleBinItemType.File:
				text6 = "RecycleBinFileMissingContainerError";
				break;
			case SPRecycleBinItemType.Folder:
				text6 = "RecycleBinFolderMissingContainerError";
				break;
			case SPRecycleBinItemType.FileVersion:
				text6 = "RecycleBinFileVersionMissingContainerError";
				break;
			case SPRecycleBinItemType.ListItem:
				text6 = "RecycleBinListItemMissingContainerError";
				break;
			case SPRecycleBinItemType.Attachment:
				text6 = "RecycleBinAttachmentMissingContainerError";
				break;
			case SPRecycleBinItemType.Web:
				text6 = "RecycleBinWebMissingContainerError";
				break;
			}
			if (text6 != null)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
				text = SPResource.GetString(text6, string.IsNullOrEmpty(itemTitle) ? SPRecycleBinItem.GetTitleAlternative(itemLeafName) : itemTitle, itemTitle);
				if (errorData.IsCascadeRestoreOperation)
				{
					text = SPResource.GetString("RecycleBinCascadeRestoreError", string.IsNullOrEmpty(errorData.CascadeParent.Title) ? SPRecycleBinItem.GetTitleAlternative(errorData.CascadeParent.LeafName) : errorData.CascadeParent.Title, text);
				}
				throw new SPException(text, exceptionCode);
			}
			break;
		}
		case -2147024713:
		{
			string text7 = null;
			switch (sPRecycleBinItemType)
			{
			case SPRecycleBinItemType.List:
				text7 = "RecycleBinListNameConflictError";
				break;
			case SPRecycleBinItemType.App:
				text7 = "RecycleBinAppRestoreConflict";
				break;
			}
			if (text7 != null)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORENAMECONFLICTS);
				throw new SPException(SPResource.GetString(text7, itemTitle, itemDirName), exceptionCode);
			}
			break;
		}
		case -2147024816:
		{
			string text2 = null;
			string text3 = itemTitle;
			string text4 = itemDirName;
			switch (sPRecycleBinItemType)
			{
			case SPRecycleBinItemType.File:
				text2 = "RecycleBinFileNameConflictError";
				break;
			case SPRecycleBinItemType.Folder:
				text2 = "RecycleBinFolderNameConflictError";
				break;
			case SPRecycleBinItemType.List:
				try
				{
					string text5 = SPUtility.StoreUrlComponentsToServerUrl(itemDirName, itemLeafName);
					text4 = text5;
					SPWeb lastItemWeb = errorData.LastItemWeb;
					SPList list = lastItemWeb.GetList(text5);
					if (list != null)
					{
						text3 = list.Title;
					}
				}
				catch (Exception)
				{
				}
				text2 = "RecycleBinListFolderNameConflictError";
				break;
			}
			if (text2 != null)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTORENAMECONFLICTS);
				text = SPResource.GetString(text2, text3, text4);
				if (errorData.IsCascadeRestoreOperation)
				{
					text = SPResource.GetString("RecycleBinCascadeRestoreError", errorData.CascadeParent.Title, text);
				}
				throw new SPException(text, exceptionCode);
			}
			break;
		}
		}
		SQM.DpIncrementOne(SQMDP.DATAID_RECYCLERESTOREOTHERCONFLICTS);
		switch (exceptionCode)
		{
		case -2130575168:
		{
			string text9 = null;
			string name2 = null;
			switch (sPRecycleBinItemType)
			{
			case SPRecycleBinItemType.ListItem:
				text9 = "RecycleBinItemDuplicateFieldError";
				name2 = "RecycleBinItemDuplicateFieldErrorGeneric";
				break;
			case SPRecycleBinItemType.File:
				text9 = "RecycleBinFileDuplicateFieldError";
				name2 = "RecycleBinFileDuplicateFieldErrorGeneric";
				break;
			case SPRecycleBinItemType.Folder:
				text9 = "RecycleBinFolderDuplicateFieldError";
				name2 = "RecycleBinFolderDuplicateFieldErrorGeneric";
				break;
			}
			if (text9 != null)
			{
				string listTitle2 = null;
				string invalidFields2 = null;
				GetErrorFieldsInfo(errorData, out listTitle2, out invalidFields2);
				text = ((listTitle2 != null && invalidFields2 != null) ? SPResource.GetString(text9, itemTitle, invalidFields2, listTitle2) : SPResource.GetString(name2, itemTitle));
				if (errorData.IsCascadeRestoreOperation)
				{
					text = SPResource.GetString("RecycleBinCascadeRestoreError", string.IsNullOrEmpty(errorData.CascadeParent.Title) ? SPRecycleBinItem.GetTitleAlternative(errorData.CascadeParent.LeafName) : errorData.CascadeParent.Title, text);
				}
				throw new SPException(text, exceptionCode);
			}
			break;
		}
		case -2130575156:
		{
			string text8 = null;
			string name = null;
			switch (sPRecycleBinItemType)
			{
			case SPRecycleBinItemType.ListItem:
				text8 = "RecycleBinItemInvalidLookupParentError";
				name = "RecycleBinItemInvalidLookupParentErrorGeneric";
				break;
			case SPRecycleBinItemType.File:
				text8 = "RecycleBinFileInvalidLookupParentError";
				name = "RecycleBinFileInvalidLookupParentErrorGeneric";
				break;
			case SPRecycleBinItemType.Folder:
				text8 = "RecycleBinFolderInvalidLookupParentError";
				name = "RecycleBinFolderInvalidLookupParentErrorGeneric";
				break;
			}
			if (text8 != null)
			{
				string listTitle = null;
				string invalidFields = null;
				GetErrorFieldsInfo(errorData, out listTitle, out invalidFields);
				text = ((listTitle != null && invalidFields != null) ? SPResource.GetString(text8, itemTitle, invalidFields, listTitle) : SPResource.GetString(name, itemTitle));
				if (errorData.IsCascadeRestoreOperation)
				{
					text = SPResource.GetString("RecycleBinCascadeRestoreError", errorData.CascadeParent.Title, text);
				}
				throw new SPException(text, exceptionCode);
			}
			break;
		}
		}
		string strMessage = ((exceptionCode == -2130575223) ? exceptionMessage : ((exceptionCode != -2147024816 || sPRecycleBinItemType != SPRecycleBinItemType.ListItem) ? SPResource.GetString("GenericRecycleBinRestoreError", itemTitle) : SPResource.GetString("RecycleBinSurveyItemExists")));
		throw new SPException(strMessage, exceptionCode);
	}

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
		Guid id = Guid.Empty;
		string title = null;
		object searchValue = null;
		if (query.ItemCollectionPosition != SPRecycleBinItemCollectionPosition.FirstPage)
		{
			string[] array = query.ItemCollectionPosition.PagingInfo.Split(new char[2] { '=', '&' }, 1204);
			int num = array.Length;
			for (int i = 0; i < num - 1; i++)
			{
				string text = array[i];
				string text2 = SPHttpUtility.UrlKeyValueDecode(array[i + 1]);
				switch (text)
				{
				case "id":
					id = new Guid(text2);
					break;
				case "title":
					title = text2;
					break;
				case "searchValue":
					searchValue = orderBy switch
					{
						SPRecycleBinOrderBy.DeletedDate => DateTime.Parse(text2, CultureInfo.InvariantCulture), 
						SPRecycleBinOrderBy.Size => Convert.ToInt32(text2, CultureInfo.InvariantCulture), 
						_ => text2, 
					};
					break;
				}
			}
			if (id == Guid.Empty || title == null)
			{
				throw new ArgumentOutOfRangeException("searchPosition");
			}
		}
		object pvarItems;
		uint pdwNumberOfItems;
		object[,] array2;
		if (site != null)
		{
			site.Request.GetAdminRecycleBinItemsForUI(site.Url, query.ItemState == SPRecycleBinItemState.SecondStageRecycleBin, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage, searchValue, title, id, (uint)(rowLimit + 1), out pvarItems, out pdwNumberOfItems);
			array2 = (object[,])pvarItems;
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
					web.Request.GetRecycleBinItemsForUI(web.Url, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage && flag, searchValue, title, id, (uint)(num3 + 1), !query.ShowOnlyMyItems, out pvarItems, out pdwNumberOfItems);
					int num4 = RecycleBinItemsSecurityTrim(web, pvarItems, pdwNumberOfItems, rowLimit + 1, list);
					if (list.Count > rowLimit || pdwNumberOfItems < rowLimit)
					{
						break;
					}
					num2++;
					GetPagingParameters(orderBy, num4 - 1, (object[,])pvarItems, out id, out title, out var _, out searchValue);
					flag = false;
				}
				while (num2 < 5 && list.Count <= rowLimit);
				ULS.SendTraceTag(19523419u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Items in Trimmed: {0}, Row limit: {1}, SQL Iterations: {2}", list.Count, rowLimit, num2);
				pdwNumberOfItems = (uint)list.Count;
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
				web.Request.GetRecycleBinItemsForUI(web.Url, (uint)query.OrderBy, query.IsAscending, query.ItemCollectionPosition == SPRecycleBinItemCollectionPosition.FirstPage, searchValue, title, id, (uint)(rowLimit + 1), bShouldSecurityTrim: false, out pvarItems, out pdwNumberOfItems);
				array2 = (object[,])pvarItems;
			}
		}
		if (pdwNumberOfItems <= rowLimit)
		{
			if (site != null)
			{
				return new SPRecycleBinItemCollection(site, array2, (int)pdwNumberOfItems, null);
			}
			return new SPRecycleBinItemCollection(web, array2, (int)pdwNumberOfItems, null, query.ShowOnlyMyItems);
		}
		string text3 = null;
		text3 = orderBy switch
		{
			SPRecycleBinOrderBy.Min => null, 
			SPRecycleBinOrderBy.DirName => (string)array2[1, rowLimit], 
			SPRecycleBinOrderBy.Author => (string)array2[4, rowLimit], 
			SPRecycleBinOrderBy.DeletedDate => SPUtility.CreateDateTimeFromSqlString((string)array2[6, rowLimit]).ToString(CultureInfo.InvariantCulture), 
			SPRecycleBinOrderBy.Size => array2[7, rowLimit].ToString(), 
			SPRecycleBinOrderBy.DeletedBy => (string)array2[9, rowLimit], 
			_ => throw new ArgumentOutOfRangeException("query.OrderBy"), 
		};
		title = (string)array2[0, rowLimit];
		id = new Guid((byte[])array2[11, rowLimit]);
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append("&title=");
		stringBuilder.Append(SPEncode.UrlEncode(title));
		stringBuilder.Append("&searchValue=");
		stringBuilder.Append(SPEncode.UrlEncode(text3));
		SPRecycleBinItemCollectionPosition itemCollectionPosition = new SPRecycleBinItemCollectionPosition(stringBuilder.ToString());
		if (site != null)
		{
			return new SPRecycleBinItemCollection(site, array2, rowLimit, itemCollectionPosition);
		}
		return new SPRecycleBinItemCollection(web, array2, rowLimit, itemCollectionPosition, query.ShowOnlyMyItems);
	}

	private static void GetPagingParameters(SPRecycleBinOrderBy orderBy, int rowLimit, object[,] items, out Guid id, out string title, out string searchValueString, out object searchValue)
	{
		searchValue = null;
		switch (orderBy)
		{
		case SPRecycleBinOrderBy.Min:
			searchValueString = null;
			break;
		case SPRecycleBinOrderBy.DirName:
			searchValueString = (string)items[1, rowLimit];
			break;
		case SPRecycleBinOrderBy.Author:
			searchValueString = (string)items[4, rowLimit];
			break;
		case SPRecycleBinOrderBy.DeletedDate:
			searchValue = SPUtility.CreateDateTimeFromSqlString((string)items[6, rowLimit]).ToString(CultureInfo.InvariantCulture);
			searchValueString = (string)searchValue;
			break;
		case SPRecycleBinOrderBy.Size:
			searchValue = Convert.ToInt32(items[7, rowLimit], CultureInfo.InvariantCulture);
			searchValueString = items[7, rowLimit].ToString();
			break;
		case SPRecycleBinOrderBy.DeletedBy:
			searchValueString = (string)items[9, rowLimit];
			break;
		default:
			throw new ArgumentOutOfRangeException("orderBy");
		}
		if (orderBy != SPRecycleBinOrderBy.DeletedDate && orderBy != SPRecycleBinOrderBy.Size)
		{
			searchValue = searchValueString;
		}
		title = (string)items[0, rowLimit];
		id = new Guid((byte[])items[11, rowLimit]);
	}

	private static int RecycleBinItemsSecurityTrim(SPWeb web, object o, uint itemCount, int rowLimit, List<object[]> list)
	{
		if (web == null || itemCount == 0 || o == null || list == null)
		{
			return 0;
		}
		object[,] array = (object[,])o;
		if (array.GetLength(0) < 29)
		{
			throw new ArgumentException("o does not have the necessary columns");
		}
		int num = 0;
		for (int i = 0; i < itemCount; i++)
		{
			if (list.Count >= rowLimit)
			{
				break;
			}
			if (IsValidRecycleBinItem(web, array, i))
			{
				object[] array2 = new object[29];
				for (int j = 0; j < 29; j++)
				{
					array2[j] = array[j, i];
				}
				list.Add(array2);
			}
			num++;
		}
		return num;
	}

	private static bool IsValidRecycleBinItem(SPWeb web, object[,] items, int colNumber)
	{
		List<int> list = new List<int>();
		int[] array = watchProperties;
		foreach (int num in array)
		{
			if (items[num, colNumber] == null)
			{
				list.Add(num);
			}
		}
		Guid guid = ((items[11, colNumber] == null) ? Guid.Empty : new Guid((byte[])items[11, colNumber]));
		if (list.Count != 0)
		{
			SPRecycleBinItemType? sPRecycleBinItemType = (SPRecycleBinItemType?)(byte?)items[12, colNumber];
			if (!sPRecycleBinItemType.HasValue || sPRecycleBinItemType != SPRecycleBinItemType.List)
			{
				ULS.SendTraceTag(23863878u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin Item ID ({0}) in site ({1}) retrieval error - trimming properties missing: {2}", guid, web.Site.ID, string.Join(";", list));
			}
			if (items[8, colNumber] != null)
			{
				return (int)items[8, colNumber] == web.CurrentUser.ID;
			}
			return false;
		}
		return SPSecurity.CanOperateOnRecycleBinObject(web, (byte[])items[18, colNumber], (SPRecycleBinItemType?)(byte?)items[12, colNumber], (SPListPropertyFlags?)(long?)items[23, colNumber], (SPFileLevel?)(byte?)items[19, colNumber], (SPReadSecurity?)(int?)items[24, colNumber], (SPWriteSecurity?)(int?)items[25, colNumber], (int?)items[8, colNumber], (int?)items[3, colNumber], (int?)items[27, colNumber], (bool?)items[26, colNumber], (long?)items[28, colNumber], SPBasePermissions.EmptyMask);
	}

	internal static Dictionary<Guid, bool> CanManageRecycleBinItemByIds(SPWeb web, Guid[] ids)
	{
		Dictionary<Guid, bool> dictionary = new Dictionary<Guid, bool>(ids.Length);
		SPStoredProceduresContent.tvpDeleteTransactionData DeleteTransactionIds;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetRecycleBinItemsByIdsForPermissionsCheck(web.Site.ID, web.ID, out DeleteTransactionIds);
		foreach (Guid guid in ids)
		{
			DeleteTransactionIds.Add(guid.ToByteArray());
		}
		SqlSession sqlSession = web.Site.SqlSession;
		using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sPSqlCommand, CommandBehavior.CloseConnection);
		Guid empty = Guid.Empty;
		byte[] array = new byte[16];
		while (sqlDataReader.Read())
		{
			sqlDataReader.GetBytes(11, 0L, array, 0, 16);
			empty = new Guid(array);
			if (dictionary.ContainsKey(empty))
			{
				ULS.SendTraceTag(22157384u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CanManageRecycleBinItemByIds duplicate rows for DeleteTransactionId: [{0}], site: [{1}]", empty, web.Site.ID);
			}
			dictionary[empty] = CanOperateOnRecycleBinItem(web, sqlDataReader);
		}
		if (ids.Length != dictionary.Count)
		{
			ULS.SendTraceTag(22157385u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CanManageRecycleBinItemByIds ids.Length != canManage.Count");
		}
		return dictionary;
	}

	internal static bool CanOperateOnRecycleBinItem(SPWeb web, SqlDataReader reader)
	{
		List<int> list = new List<int>();
		int[] array = watchProperties;
		foreach (int num in array)
		{
			if (reader.IsDBNull(num))
			{
				list.Add(num);
			}
		}
		Guid guid = Guid.Empty;
		if (!reader.IsDBNull(11))
		{
			long bytes = reader.GetBytes(11, 0L, null, 0, 0);
			byte[] array2 = new byte[bytes];
			reader.GetBytes(18, 0L, array2, 0, (int)bytes);
			guid = new Guid(array2);
		}
		if (list.Count != 0)
		{
			SPRecycleBinItemType? sPRecycleBinItemType = (reader.IsDBNull(12) ? ((SPRecycleBinItemType?)null) : new SPRecycleBinItemType?((SPRecycleBinItemType)reader.GetByte(12)));
			if (!sPRecycleBinItemType.HasValue || sPRecycleBinItemType != SPRecycleBinItemType.List)
			{
				ULS.SendTraceTag(23863879u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Recycle Bin Item ID ({0}) in site ({1}) operation error - trimming properties missing: {2}", guid, web.Site.ID, string.Join(";", list));
			}
			if (!reader.IsDBNull(8))
			{
				return reader.GetInt32(8) == web.CurrentUser.ID;
			}
			return false;
		}
		long bytes2 = reader.GetBytes(18, 0L, null, 0, 0);
		byte[] array3 = new byte[bytes2];
		reader.GetBytes(18, 0L, array3, 0, (int)bytes2);
		return SPSecurity.CanOperateOnRecycleBinObject(web, array3, reader.IsDBNull(12) ? ((SPRecycleBinItemType?)null) : new SPRecycleBinItemType?((SPRecycleBinItemType)reader.GetByte(12)), reader.IsDBNull(23) ? ((SPListPropertyFlags?)null) : new SPListPropertyFlags?((SPListPropertyFlags)reader.GetInt64(23)), reader.IsDBNull(19) ? ((SPFileLevel?)null) : new SPFileLevel?((SPFileLevel)reader.GetByte(19)), reader.IsDBNull(24) ? ((SPReadSecurity?)null) : new SPReadSecurity?((SPReadSecurity)reader.GetInt32(24)), reader.IsDBNull(25) ? ((SPWriteSecurity?)null) : new SPWriteSecurity?((SPWriteSecurity)reader.GetInt32(25)), reader.IsDBNull(8) ? ((int?)null) : new int?(reader.GetInt32(8)), reader.IsDBNull(3) ? ((int?)null) : new int?(reader.GetInt32(3)), reader.IsDBNull(27) ? ((int?)null) : new int?(reader.GetInt32(27)), reader.IsDBNull(26) ? ((bool?)null) : new bool?(reader.GetBoolean(26)), (reader.FieldCount <= 28 || reader.IsDBNull(28)) ? ((long?)null) : new long?(reader.GetInt64(28)), SPBasePermissions.EmptyMask);
	}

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

	private static Exception GetDeleteRecycleBinItemFailedException(int errorCode)
	{
		if (errorCode == 1168 || errorCode == -2147024893)
		{
			return new FileNotFoundException();
		}
		return new SPException(SPResource.GetString("UnknownRecycleBinError"), errorCode);
	}

	private static ISPScopedRecycleBinAccessor GetScopedRecycleBinAccessor(SPSite site, SPWeb web, bool showOnlyMyItems)
	{
		if (web != null)
		{
			if (SPUtility.ShouldSecurityTrimRecycleBin(web) && !showOnlyMyItems)
			{
				return new SPUserScopedSecurityCheckedRecycleBinAccessor(web);
			}
			return new SPUserScopedRecycleBinAccessor(web);
		}
		if (site != null)
		{
			return new SPAdminScopedRecycleBinAccessor(site);
		}
		throw new InvalidOperationException("both site and web cannot be null");
	}

	private static void WriteAuditRecycleBinOperation(SPWeb web, SPSite site, SqlParameter docIdParameter, SqlParameter itemNameParameter, SqlParameter itemTypeParameter, SqlParameter binIdParameter, SqlParameter folderNameParameter, bool showOnlyMyItems, SPRecycleBinActionType actionType)
	{
		Guid guid = ((docIdParameter.Value == DBNull.Value) ? Guid.Empty : ((Guid)docIdParameter.Value));
		SPRecycleBinItemType sPRecycleBinItemType = (SPRecycleBinItemType)((itemTypeParameter.Value != DBNull.Value) ? ((byte)itemTypeParameter.Value) : 0);
		SPRecycleBinItemState sPRecycleBinItemState = (SPRecycleBinItemState)((binIdParameter.Value != DBNull.Value) ? ((byte)binIdParameter.Value) : 0);
		if (guid != Guid.Empty && sPRecycleBinItemType != SPRecycleBinItemType.Invalid && sPRecycleBinItemState != SPRecycleBinItemState.InvalidStage)
		{
			Guid documentId = guid;
			string itemName = itemNameParameter.Value.ToString();
			SPRecycleBinItemState rbType = sPRecycleBinItemState;
			AuditRecycleBinOperation(web, site, documentId, itemName, sPRecycleBinItemType, rbType, folderNameParameter.Value.ToString(), showOnlyMyItems, actionType);
		}
		else
		{
			ULS.SendTraceTag(20992655u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.WriteAuditRecycleBinOperation cannot audit operation because of an unsupported property. DocumentId should be non-empty. RecycleBin Type  should NOT be 'InvalidState'. RecycleBin ItemType should not be 'Invalid'. Actual values: DocumentId [{0}] RecycleBin Type [{1}] RecycleBin ItemType [{2}].", guid, sPRecycleBinItemState.ToString(), sPRecycleBinItemType.ToString());
		}
	}

	private static bool GetAuditOperationType(SPRecycleBinActionType actionType, SPRecycleBinItemState rbType, SPRecycleBinItemType itemType, out SharePointAuditOperation auditOperation)
	{
		bool result = false;
		auditOperation = SharePointAuditOperation.FileDeletedFirstStageRecycleBin;
		if (actionType == SPRecycleBinActionType.RecycleBinDelete)
		{
			switch (itemType)
			{
			case SPRecycleBinItemType.File:
				switch (rbType)
				{
				case SPRecycleBinItemState.FirstStageRecycleBin:
					auditOperation = SharePointAuditOperation.FileDeletedFirstStageRecycleBin;
					result = true;
					break;
				case SPRecycleBinItemState.SecondStageRecycleBin:
					auditOperation = SharePointAuditOperation.FileDeletedSecondStageRecycleBin;
					result = true;
					break;
				}
				break;
			case SPRecycleBinItemType.Folder:
				switch (rbType)
				{
				case SPRecycleBinItemState.FirstStageRecycleBin:
					auditOperation = SharePointAuditOperation.FolderDeletedFirstStageRecycleBin;
					result = true;
					break;
				case SPRecycleBinItemState.SecondStageRecycleBin:
					auditOperation = SharePointAuditOperation.FolderDeletedSecondStageRecycleBin;
					result = true;
					break;
				}
				break;
			}
		}
		return result;
	}

	private static void AuditRecycleBinOperation(SPWeb web, SPSite site, Guid documentId, string itemName, SPRecycleBinItemType itemType, SPRecycleBinItemState rbType, string folderName, bool showOnlyMyItems, SPRecycleBinActionType actionType)
	{
		if (IsAuditRecycleBinKillswitchActive)
		{
			return;
		}
		if (web != null || site != null)
		{
			if (GetAuditOperationType(actionType, rbType, itemType, out var auditOperation))
			{
				SPWeb sPWeb = ((web == null) ? site.RootWeb : web);
				SPFile.WriteFileActivityLog(sPWeb, documentId, Guid.Empty, itemName, (itemType != SPRecycleBinItemType.File) ? SPFileSystemObjectType.Folder : SPFileSystemObjectType.File, string.Empty, folderName, sPWeb.WebTemplateId, (sPWeb.CurrentUser == null) ? string.Empty : sPWeb.CurrentUser.Name, string.Empty, string.Empty, auditOperation, default(Guid), default(Guid), default(Guid), null, null, null, 0L);
				return;
			}
			ULS.SendTraceTag(20992656u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.AuditRecycleBinOperation encountered unsupported Item type. DocumentId [{0}] Item Type [{1}] Action Type [{2}] RecycleBinId [{3}]", documentId.ToString(), itemType.ToString(), actionType.ToString(), rbType.ToString());
		}
		else
		{
			ULS.SendTraceTag(20992657u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPRecycleBinUtility.AuditRecycleBinOperation cannot perform auditing because SPWeb and SPSite objects are invalid. DocumentId [{0}] Item Type [{1}] Action Type [{2}] RecycleBinId [{3}]", documentId.ToString(), itemType.ToString(), actionType.ToString(), rbType.ToString());
		}
	}
}
