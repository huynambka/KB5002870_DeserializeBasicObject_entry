using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Reporting.ProjectReportingPublic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class WSSDataTransfer : IDisposable
{
	private enum RDSWssChangeType
	{
		Unchanged,
		AddOrUpdate,
		Delete,
		SystemUpdate,
		Restore
	}

	private const string NTAccountColumnName = "ResourceNTAccount";

	private ArrayList m_sqlCommandDescriptionArray;

	private ArrayList m_TransferElementArray;

	private IPlatformContext m_context;

	private ReportingWssDal m_reportingWssDal;

	private WssSyncError m_wssSyncError;

	private DataView _allRDBResources;

	private static readonly Dictionary<string, string> s_ResourceUserClaimsMap_Obsolete = new Dictionary<string, string>
	{
		{ "AssignedToResource", "AssignedToUserClaimsAccount" },
		{ "CreateByResource", "CreateByUserClaimsAccount" },
		{ "ModifiedByResource", "ModifiedByUserClaimsAccount" }
	};

	private static readonly Dictionary<string, string> s_ResourceUserClaimsMap = new Dictionary<string, string>
	{
		{ "AssignedToResource", "AssignedToUserClaimsAccount" },
		{ "CreateByResource", "CreateByUserClaimsAccount" },
		{ "ModifiedByResource", "ModifiedByUserClaimsAccount" },
		{ "Owner", "OwnerUserClaimsAccount" }
	};

	internal static Guid s_WssTransferDateTimeToUTCKillSwitch = new Guid("1ce163ba-a44e-411e-a964-14cd4df97351");

	private bool _disposed;

	private string _disposedMessage;

	private Dictionary<string, string> ResourceUserClaimsMap
	{
		get
		{
			if (!KillSwitch.AddOwnerUserClaimsAccountKillSwitch_IsActivated && AddOwnerUserClaimsAccountDatabaseUpgrade.IsInstalled(m_context.Dal))
			{
				return s_ResourceUserClaimsMap;
			}
			return s_ResourceUserClaimsMap_Obsolete;
		}
	}

	private DataView AllRDBResources
	{
		get
		{
			if (_allRDBResources == null)
			{
				ReportingResourceDataSet reportingAllResourcesData = m_context.Dal.Reporting.ReportingResource.GetReportingAllResourcesData();
				_allRDBResources = new DataView(reportingAllResourcesData.ResourceData, string.Empty, "ResourceNTAccount", DataViewRowState.CurrentRows);
			}
			return _allRDBResources;
		}
	}

	internal ArrayList CommandDescriptionArray
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "WSSDataTransfer", _disposedMessage);
			return m_sqlCommandDescriptionArray;
		}
	}

	internal ArrayList TransferElementArray
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "WSSDataTransfer", _disposedMessage);
			return m_TransferElementArray;
		}
	}

	internal WSSDataTransfer(IPlatformContext context, WssSyncError wssSyncError)
	{
		m_sqlCommandDescriptionArray = new ArrayList();
		m_TransferElementArray = new ArrayList();
		m_context = context;
		m_reportingWssDal = m_context.Dal.Reporting.ReportingWss;
		m_wssSyncError = wssSyncError;
	}

	internal void BuildTransferData(Guid projectUid, SPList splist, WSSListMetadata wssListMetadata, bool forceFullSync, out bool syncWasIncremental, out int syncItemsCount)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected I4, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Expected I4, but got Unknown
		ThrowHelper.ThrowIfDisposed(_disposed, "WSSDataTransfer", _disposedMessage);
		syncItemsCount = 0;
		syncWasIncremental = false;
		SPChangeToken lastQueryChangeToken = wssListMetadata.GetLastQueryChangeToken();
		bool flag = !forceFullSync && lastQueryChangeToken != (SPChangeToken)null;
		if (flag)
		{
			try
			{
				BuildIncrementalTransfer(projectUid, splist, lastQueryChangeToken, wssListMetadata, out syncItemsCount);
				syncWasIncremental = true;
			}
			catch (Exception ex)
			{
				m_context.Error.SendEventWithExceptionTag(1635086195u, ULSCat.msoulscat_PS_ProjectReporting, PSUlsEventID.WSSIncrementalTransferFailed, ULSTraceLevel.High, ((int)splist.BaseTemplate).ToString(), projectUid.ToString(string.Empty, CultureInfo.InvariantCulture), ex);
				m_wssSyncError.ResetErrorLevel((int)splist.BaseTemplate);
				flag = false;
			}
		}
		if (!flag)
		{
			syncWasIncremental = false;
			BuildFullTransfer(projectUid, splist, wssListMetadata, out syncItemsCount);
		}
	}

	private void BuildIncrementalTransfer(Guid projectUid, SPList splist, SPChangeToken previousChangeToken, WSSListMetadata wssListMetadata, out int syncItemsCount)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Invalid comparison between Unknown and I4
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Invalid comparison between Unknown and I4
		SqlCommandDescription insertOrUpdateCommand = AddListItemInsertOrUpdateCommand(wssListMetadata);
		syncItemsCount = 0;
		Hashtable deletedItems = new Hashtable();
		Hashtable sysUpdatedItems = new Hashtable();
		Hashtable restoredItems = new Hashtable();
		string text = BuildSPQueryBasedOnChangeLog(splist, previousChangeToken, deletedItems, sysUpdatedItems, restoredItems);
		if (m_reportingWssDal.DetectFolderElements(projectUid, wssListMetadata, deletedItems))
		{
			throw new ReportException("Cannot apply an incremental transfer. There are deleted folders in the list of SP changes.");
		}
		if (m_reportingWssDal.DetectFolderElements(projectUid, wssListMetadata, restoredItems))
		{
			throw new ReportException("Cannot apply an incremental transfer. There are restored folders in the list of SP changes.");
		}
		if (text != null)
		{
			SPQuery val = new SPQuery();
			val.Query = text;
			val.ViewAttributes = "Scope='RecursiveAll'";
			val.ViewFields = GetViewFields(wssListMetadata);
			int syncItemsCountInternal = 0;
			ContentIterator contentIterator = new ContentIterator();
			contentIterator.ProcessListItems(splist, val, delegate(SPListItem listItem)
			{
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Invalid comparison between Unknown and I4
				syncItemsCountInternal++;
				AddTransferElementForInsertOrUpdate(projectUid, listItem.UniqueId, ((SPItem)listItem).ID, (int)listItem.FileSystemObjectType == 1, listItem.Url, listItem, insertOrUpdateCommand, wssListMetadata);
				if (deletedItems.Contains(listItem.UniqueId))
				{
					deletedItems.Remove(listItem.UniqueId);
				}
				if (sysUpdatedItems.Contains(listItem.UniqueId))
				{
					sysUpdatedItems.Remove(listItem.UniqueId);
				}
				if (restoredItems.Contains(listItem.UniqueId))
				{
					restoredItems.Remove(listItem.UniqueId);
				}
			}, null);
			syncItemsCount = syncItemsCountInternal;
		}
		CleanHashtable(deletedItems, sysUpdatedItems, restoredItems);
		CleanHashtable(sysUpdatedItems, restoredItems, deletedItems);
		CleanHashtable(restoredItems, deletedItems, sysUpdatedItems);
		foreach (Guid key in deletedItems.Keys)
		{
			syncItemsCount++;
			SqlCommandDescription commandDescription = AddListItemDeleteCommand(projectUid, wssListMetadata);
			TransferElement transferElement = AddTransferElement(commandDescription);
			transferElement[0] = key;
		}
		foreach (Guid key2 in sysUpdatedItems.Keys)
		{
			syncItemsCount++;
			SPListItem itemByUniqueId = splist.GetItemByUniqueId(key2);
			AddTransferElementForInsertOrUpdate(projectUid, itemByUniqueId.UniqueId, ((SPItem)itemByUniqueId).ID, (int)itemByUniqueId.FileSystemObjectType == 1, itemByUniqueId.Url, itemByUniqueId, insertOrUpdateCommand, wssListMetadata);
		}
		foreach (Guid key3 in restoredItems.Keys)
		{
			syncItemsCount++;
			SPListItem itemByUniqueId2 = splist.GetItemByUniqueId(key3);
			AddTransferElementForInsertOrUpdate(projectUid, itemByUniqueId2.UniqueId, ((SPItem)itemByUniqueId2).ID, (int)itemByUniqueId2.FileSystemObjectType == 1, itemByUniqueId2.Url, itemByUniqueId2, insertOrUpdateCommand, wssListMetadata);
		}
	}

	private static void CleanHashtable(Hashtable table1, Hashtable table2, Hashtable table3)
	{
		foreach (DictionaryEntry item in table1)
		{
			Guid guid = (Guid)item.Key;
			int num = (int)item.Value;
			if (table2.ContainsKey(guid))
			{
				int num2 = (int)table2[guid];
				if (num > num2)
				{
					table2.Remove(guid);
				}
			}
			if (table3.ContainsKey(guid))
			{
				int num3 = (int)table3[guid];
				if (num > num3)
				{
					table3.Remove(guid);
				}
			}
		}
	}

	private void AddTransferElementForInsertOrUpdate(Guid projectUid, Guid itemUniqueId, int itemId, bool isFolder, string itemUrl, SPListItem listItem, SqlCommandDescription insertOrUpdateCommand, WSSListMetadata wssListMetadata)
	{
		TransferElement transferElement = AddTransferElement(insertOrUpdateCommand);
		transferElement[0] = m_context.Site.ID;
		transferElement[1] = projectUid;
		transferElement[2] = itemUniqueId;
		transferElement[3] = itemId;
		transferElement[4] = isFolder;
		transferElement[5] = itemUrl;
		int num = 6;
		ArrayList fields = wssListMetadata.Fields;
		for (int i = 0; i < fields.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
			if (!wSSFieldMetadata.IsPresentOnSPList)
			{
				continue;
			}
			transferElement[i + num] = GetFieldData(wssListMetadata.ListType, listItem, wSSFieldMetadata.SPInternalName, wSSFieldMetadata.TypeCombination);
			if (ResourceUserClaimsMap.ContainsKey(wSSFieldMetadata.DBColumnName))
			{
				if (transferElement[i + num] != DBNull.Value)
				{
					transferElement[i + num + 1] = ClaimsHelper.ConvertAccountFormat(((SPPrincipal)GetSPUser(listItem, wSSFieldMetadata.SPInternalName)).LoginName);
				}
				else
				{
					transferElement[i + num + 1] = DBNull.Value;
				}
				num++;
			}
		}
	}

	private static string BuildSPQueryBasedOnChangeLog(SPList splist, SPChangeToken previousChangeToken, Hashtable deletedItems, Hashtable sysUpdatedItems, Hashtable restoredItems)
	{
		AnalyzeSPChangeLog(splist, previousChangeToken, deletedItems, sysUpdatedItems, restoredItems, out var minimumChangeTime);
		if (minimumChangeTime == DateTime.MaxValue)
		{
			return null;
		}
		return "<Where><Geq><FieldRef Name='Modified'/><Value Type='DateTime' IncludeTimeValue='TRUE' StorageTZ='TRUE'>" + minimumChangeTime.ToString("yyyy-MM-ddTHH:mm:ss") + "</Value></Geq></Where>";
	}

	private static void AnalyzeSPChangeLog(SPList splist, SPChangeToken previousChangeToken, Hashtable deletedItems, Hashtable sysUpdatedItems, Hashtable restoredItems, out DateTime minimumChangeTime)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		minimumChangeTime = DateTime.MaxValue;
		int num = 0;
		bool flag = true;
		while (flag)
		{
			SPChangeCollection changes = splist.GetChanges(previousChangeToken);
			if (((SPBaseCollection)changes).Count == 0)
			{
				flag = false;
				continue;
			}
			foreach (SPChange item in (SPBaseCollection)changes)
			{
				SPChange val = item;
				previousChangeToken = val.ChangeToken;
				AnalyzeOneSPChange(val, deletedItems, sysUpdatedItems, restoredItems, num++, ref minimumChangeTime);
			}
		}
	}

	private static void AnalyzeOneSPChange(SPChange change, Hashtable deletedItems, Hashtable sysUpdatedItems, Hashtable restoredItems, int nChangeIndex, ref DateTime minimumChangeTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (((object)change).GetType() == typeof(SPChangeList))
		{
			if ((int)change.ChangeType == 7)
			{
				throw new ReportException("Cannot apply an incremental transfer. SP list restore was detected.");
			}
			if ((int)change.ChangeType == 4)
			{
				throw new ReportException("Cannot apply an incremental transfer. SP list rename was detected.");
			}
			if ((int)change.ChangeType == 16)
			{
				throw new ReportException("Cannot apply an incremental transfer. Unhandled SPChangeList.ChangeType, SPChange.Navigation, was detected.");
			}
		}
		if (((object)change).GetType() != typeof(SPChangeItem))
		{
			throw new ReportException($"Cannot apply an incremental transfer. SP list change of type '{((object)change).GetType().FullName}' was detected. Only SP list changes of type SPChangeItem are handled ");
		}
		SPChangeItem val = (SPChangeItem)change;
		switch (GetRDSWssChangeType(val))
		{
		case RDSWssChangeType.AddOrUpdate:
			if (minimumChangeTime > ((SPChange)val).Time)
			{
				minimumChangeTime = ((SPChange)val).Time;
			}
			break;
		case RDSWssChangeType.Delete:
			deletedItems[val.UniqueId] = nChangeIndex;
			break;
		case RDSWssChangeType.SystemUpdate:
			sysUpdatedItems[val.UniqueId] = nChangeIndex;
			break;
		case RDSWssChangeType.Restore:
			restoredItems[val.UniqueId] = nChangeIndex;
			break;
		}
	}

	private void BuildFullTransfer(Guid projectUid, SPList splist, WSSListMetadata wssListMetadata, out int syncItemsCount)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		syncItemsCount = 0;
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListMetadata.RDBTableName);
		SqlCommandDescription commandDescription = AddCommand("Delete all entries in " + wssListMetadata.RDBTableName + " where ProjectUID = '" + projectUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'", "DELETE FROM " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal) + " WHERE ProjectUID = '" + projectUid.ToString(string.Empty, CultureInfo.InvariantCulture) + "'", new ArrayList());
		AddTransferElement(commandDescription);
		SqlCommandDescription insertCommand = AddListItemInsertCommand(wssListMetadata);
		SPQuery val = new SPQuery();
		val.ViewAttributes = "Scope='RecursiveAll'";
		val.ViewFields = GetViewFields(wssListMetadata);
		int syncItemsCountInternal = 0;
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(splist, val, delegate(SPListItem listItem)
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Invalid comparison between Unknown and I4
			syncItemsCountInternal++;
			AddTransferElementForInsertOrUpdate(projectUid, listItem.UniqueId, ((SPItem)listItem).ID, (int)listItem.FileSystemObjectType == 1, listItem.Url, listItem, insertCommand, wssListMetadata);
		}, null);
		syncItemsCount = syncItemsCountInternal;
	}

	private static string GetViewFields(WSSListMetadata wssListMetadata)
	{
		StringBuilder stringBuilder = new StringBuilder("");
		stringBuilder.Append("<FieldRef Name='ID'/>");
		stringBuilder.Append("<FieldRef Name='UniqueId'/>");
		stringBuilder.Append("<FieldRef Name='FileRef'/>");
		stringBuilder.Append("<FieldRef Name='FSObjType'/>");
		ArrayList fields = wssListMetadata.Fields;
		for (int i = 0; i < fields.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
			if (wSSFieldMetadata.IsPresentOnSPList)
			{
				stringBuilder.Append("<FieldRef Name='" + wSSFieldMetadata.SPInternalName + "'/>");
			}
		}
		return stringBuilder.ToString();
	}

	private object GetFieldData(int spListType, SPListItem listItem, string fieldInternalName, SPToSQLTypeCombination typeCombination)
	{
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		switch (typeCombination)
		{
		case SPToSQLTypeCombination.AttachmentsToInt:
			if (listItem.Attachments == null)
			{
				return 0;
			}
			return listItem.Attachments.Count;
		case SPToSQLTypeCombination.BooleanToBit:
		case SPToSQLTypeCombination.CounterToInt:
		case SPToSQLTypeCombination.CurrencyToFloat:
		case SPToSQLTypeCombination.DatetimeToDatetime:
		case SPToSQLTypeCombination.GuidToUniqueidentifier:
		case SPToSQLTypeCombination.IntegerToInt:
		case SPToSQLTypeCombination.NumberToFloat:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj;
		}
		case SPToSQLTypeCombination.CalculatedToFloat:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			string text = obj.ToString();
			int num = text.IndexOf(";#", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				text = text.Substring(num + 2);
			}
			double num2;
			try
			{
				num2 = System.Convert.ToDouble(text);
			}
			catch (FormatException ex)
			{
				m_context.Error.SendTraceTag(1635086196u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Error transfering SP list field. Invalid format when converting the field value. SP list {0}, item UID: {1}, fieldInternalName: {2}, conversion type: {3}. Error {4}.", spListType, listItem.UniqueId, fieldInternalName, typeCombination, ex);
				m_wssSyncError.HasFormatErrors = true;
				return DBNull.Value;
			}
			catch (OverflowException ex2)
			{
				m_context.Error.SendTraceTag(1635086197u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Error transfering SP list field. Overflow error when converting the field value. SP list {0}, item UID: {1}, fieldInternalName: {2}, conversion type: {3}. Error {4}.", spListType, listItem.UniqueId, fieldInternalName, typeCombination, ex2);
				m_wssSyncError.HasFormatErrors = true;
				return DBNull.Value;
			}
			if (double.IsNaN(num2))
			{
				m_context.Error.SendTraceTag(1635086198u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, $"[RDS] Error transfering SP list field. Not a number obtained when converting the field value. SP list {spListType}, item UID: {listItem.UniqueId}, fieldInternalName: {fieldInternalName}, conversion type: {typeCombination}.");
				m_wssSyncError.HasFormatErrors = true;
				return DBNull.Value;
			}
			return num2;
		}
		case SPToSQLTypeCombination.CalculatedToNVarChar:
		case SPToSQLTypeCombination.ChoiceToNVarChar:
		case SPToSQLTypeCombination.LookupToNVarChar:
		case SPToSQLTypeCombination.TextToNVarChar:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			return obj.ToString();
		}
		case SPToSQLTypeCombination.UserToNVarChar:
		{
			SPUser sPUser = GetSPUser(listItem, fieldInternalName);
			if (sPUser == null)
			{
				return DBNull.Value;
			}
			string result = ((SPPrincipal)sPUser).Name;
			if (AllRDBResources != null)
			{
				DataRowView[] array = AllRDBResources.FindRows(((SPPrincipal)sPUser).LoginName);
				if (array.Length == 1)
				{
					ReportingResourceDataSet.ResourceDataRow resourceDataRow = (ReportingResourceDataSet.ResourceDataRow)array[0].Row;
					if (!resourceDataRow.IsResourceNameNull())
					{
						result = resourceDataRow.ResourceName;
					}
				}
				else if (array.Length > 1)
				{
					m_context.Error.SendTraceTag(1650669419u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, $"[RDS] Error transfering SP list field. User field value for 'login name' matched multiple resources in RDB. SP list {spListType}, item UID: {listItem.UniqueId}, conversion type: {typeCombination}, login name: {PIIUtility.FormatForPIIScrub(((SPPrincipal)sPUser).LoginName)}.");
					m_wssSyncError.HasFormatErrors = true;
				}
			}
			return result;
		}
		case SPToSQLTypeCombination.NoteToNVarChar:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			if (!string.IsNullOrEmpty(obj.ToString()))
			{
				return HTMLTagsRemovalUtils.StripHTMLToPlainText(obj.ToString());
			}
			return obj.ToString();
		}
		case SPToSQLTypeCombination.DatetimeToUTC:
		{
			object obj = ((SPItem)listItem)[fieldInternalName];
			if (obj == null)
			{
				return DBNull.Value;
			}
			if (!SPKillSwitch.IsActivated(s_WssTransferDateTimeToUTCKillSwitch, "11/3/2015", "Project_WssTransferDateTimeToUTCKillSwitch"))
			{
				if (listItem.Web != null && listItem.Web.RegionalSettings != null && listItem.Web.RegionalSettings.TimeZone != null)
				{
					return listItem.Web.RegionalSettings.TimeZone.LocalTimeToUTC((DateTime)obj);
				}
				m_context.Error.SendTraceTag(25428500u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.Medium, "Could not get the local time zone settings to transfer dates to UTC. Transferring the value as is.");
				return obj;
			}
			return obj;
		}
		default:
			m_wssSyncError.SetFatalLevel(spListType);
			throw new ReportException("Cannot transfer data from from SP list to RDB for type conversion of " + typeCombination);
		}
	}

	private static SPUser GetSPUser(SPListItem item, string fieldInternalName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		object obj = ((SPItem)item)[fieldInternalName];
		string text = ((obj == null) ? null : System.Convert.ToString(obj, CultureInfo.InvariantCulture));
		if (text == null)
		{
			return null;
		}
		SPFieldUser val = (SPFieldUser)((SPItem)item).Fields.GetFieldByInternalName(fieldInternalName);
		if (val == null)
		{
			throw new ReportException($"Failed to convert field {fieldInternalName} to a SPFieldUser object");
		}
		SPFieldUserValue val2 = (SPFieldUserValue)((SPField)val).GetFieldValue(text);
		if (val2 != null)
		{
			return val2.User;
		}
		return null;
	}

	private static RDSWssChangeType GetRDSWssChangeType(SPChangeItem change)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected I4, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		SPChangeType changeType = ((SPChange)change).ChangeType;
		switch ((int)changeType)
		{
		case 0:
			return RDSWssChangeType.Unchanged;
		case 1:
			return RDSWssChangeType.AddOrUpdate;
		case 11:
			return RDSWssChangeType.Unchanged;
		case 12:
			return RDSWssChangeType.Unchanged;
		case 3:
			return RDSWssChangeType.Delete;
		case 13:
			return RDSWssChangeType.Unchanged;
		case 14:
			return RDSWssChangeType.Unchanged;
		case 5:
			if (change.AfterListId == change.BeforeListId)
			{
				return RDSWssChangeType.Unchanged;
			}
			return RDSWssChangeType.Delete;
		case 6:
			if (change.AfterListId == change.BeforeListId)
			{
				return RDSWssChangeType.Unchanged;
			}
			return RDSWssChangeType.AddOrUpdate;
		case 4:
			return RDSWssChangeType.AddOrUpdate;
		case 7:
			return RDSWssChangeType.Restore;
		case 8:
			return RDSWssChangeType.Unchanged;
		case 9:
			return RDSWssChangeType.Unchanged;
		case 10:
			return RDSWssChangeType.Unchanged;
		case 15:
			return RDSWssChangeType.SystemUpdate;
		case 2:
			return RDSWssChangeType.AddOrUpdate;
		case 17:
			return RDSWssChangeType.Unchanged;
		case 18:
			return RDSWssChangeType.Unchanged;
		case 19:
			return RDSWssChangeType.Unchanged;
		case 20:
			return RDSWssChangeType.Unchanged;
		default:
			throw new ArgumentException("GetRDSWssChangeType called with an invalid changeType: " + ((object)((SPChange)change).ChangeType).ToString());
		}
	}

	private SqlCommandDescription AddCommand(string strCommandDescription, string strCommandString, ArrayList sqlParametersArray)
	{
		SqlCommandDescription sqlCommandDescription = new SqlCommandDescription(strCommandDescription, strCommandString, sqlParametersArray);
		m_sqlCommandDescriptionArray.Add(sqlCommandDescription);
		return sqlCommandDescription;
	}

	private SqlCommandDescription AddListItemInsertOrUpdateCommand(WSSListMetadata wssListMetadata)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListMetadata.RDBTableName);
		string text = "INSERT INTO " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal) + " ( ";
		string text2 = "[SiteId], [ProjectUID], [" + wssListMetadata.FieldUniqueIDColumnName + "], [" + wssListMetadata.FieldIDColumnName + "], [IsFolder], [ItemRelativeUrlPath] ";
		string text3 = "@siteId, @ProjectUID, @FieldUniqueID, @FieldID, @IsFolder, @ItemRelativeUrlPath ";
		string text4 = "UPDATE " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal) + " SET [" + wssListMetadata.FieldIDColumnName + "] = @FieldID, IsFolder = @IsFolder, ItemRelativeUrlPath = @ItemRelativeUrlPath ";
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@ProjectUID", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@FieldUniqueID", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@FieldID", SqlDbType.Int));
		arrayList.Add(new SqlParameter("@IsFolder", SqlDbType.Bit));
		arrayList.Add(new SqlParameter("@ItemRelativeUrlPath", SqlDbType.NVarChar, 1024));
		ArrayList fields = wssListMetadata.Fields;
		for (int i = 0; i < fields.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
			text2 += ", ";
			text3 += ", ";
			text4 += ", ";
			string text5 = "@P" + i;
			text2 = text2 + "[" + wSSFieldMetadata.DBColumnName + "] ";
			text3 = text3 + text5 + " ";
			string text6 = text4;
			text4 = text6 + "[" + wSSFieldMetadata.DBColumnName + "] = " + text5 + " ";
			if (wSSFieldMetadata.SQLType == SqlDbType.NVarChar)
			{
				arrayList.Add(new SqlParameter(text5, wSSFieldMetadata.SQLType, -1));
			}
			else
			{
				arrayList.Add(new SqlParameter(text5, wSSFieldMetadata.SQLType));
			}
			if (ResourceUserClaimsMap.TryGetValue(wSSFieldMetadata.DBColumnName, out var value))
			{
				text2 += ", ";
				text3 += ", ";
				text4 += ", ";
				text5 += value;
				text2 = text2 + "[" + value + "] ";
				text3 = text3 + text5 + " ";
				string text7 = text4;
				text4 = text7 + "[" + value + "] = " + text5 + " ";
				arrayList.Add(new SqlParameter(text5, wSSFieldMetadata.SQLType, -1));
			}
		}
		text += text2;
		text = text + ") VALUES ( " + text3 + ")";
		text4 = text4 + " WHERE ProjectUID = @ProjectUID AND [" + wssListMetadata.FieldUniqueIDColumnName + "] = @FieldUniqueID";
		string text8 = "IF EXISTS (SELECT [ProjectUID] FROM " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal) + " WHERE [ProjectUID] = @ProjectUID AND [" + wssListMetadata.FieldUniqueIDColumnName + "] = @FieldUniqueID) ";
		string strCommandString = text8 + " " + text4 + " ELSE " + text;
		return AddCommand("Insert or update a row in table " + wssListMetadata.RDBTableName, strCommandString, arrayList);
	}

	private SqlCommandDescription AddListItemDeleteCommand(Guid projectUid, WSSListMetadata wssListMetadata)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListMetadata.RDBTableName);
		string tableName = "MSP_TVF_WssListItemAssociation(@siteId)";
		string strCommandString = string.Format(CultureInfo.InvariantCulture, "DELETE FROM {0} WHERE ProjectUID = '{2}' AND [{3}] = @FieldUniqueID\r\n                  DELETE FROM {1} WHERE ProjectUID = '{2}' AND (ListItemUID = @FieldUniqueID OR RelatedItemUID = @FieldUniqueID)", Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal), Utils.SchemaQualifiedRDBTableName(tableName, m_context.Dal), projectUid, wssListMetadata.FieldUniqueIDColumnName);
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new SqlParameter("@FieldUniqueID", SqlDbType.UniqueIdentifier));
		return AddCommand("Delete a row in table " + wssListMetadata.RDBTableName, strCommandString, arrayList);
	}

	private SqlCommandDescription AddListItemInsertCommand(WSSListMetadata wssListMetadata)
	{
		string siteSelectionSqlFunctionCall = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(wssListMetadata.RDBTableName);
		string text = "INSERT INTO " + Utils.SchemaQualifiedRDBTableName(siteSelectionSqlFunctionCall, m_context.Dal) + " ( ";
		string text2 = "[SiteId], [ProjectUID], [" + wssListMetadata.FieldUniqueIDColumnName + "], [" + wssListMetadata.FieldIDColumnName + "], [IsFolder], [ItemRelativeUrlPath] ";
		string text3 = "@siteId, @ProjectUID, @FieldUniqueID, @FieldID, @IsFolder, @ItemRelativeUrlPath ";
		ArrayList arrayList = new ArrayList();
		arrayList.Add(new SqlParameter("@siteId", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@ProjectUID", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@FieldUniqueID", SqlDbType.UniqueIdentifier));
		arrayList.Add(new SqlParameter("@FieldID", SqlDbType.Int));
		arrayList.Add(new SqlParameter("@IsFolder", SqlDbType.Bit));
		arrayList.Add(new SqlParameter("@ItemRelativeUrlPath", SqlDbType.NVarChar, 1024));
		ArrayList fields = wssListMetadata.Fields;
		for (int i = 0; i < fields.Count; i++)
		{
			WSSFieldMetadata wSSFieldMetadata = (WSSFieldMetadata)fields[i];
			text2 += ", ";
			text3 += ", ";
			string text4 = "@P" + i;
			text2 = text2 + "[" + wSSFieldMetadata.DBColumnName + "] ";
			text3 = text3 + text4 + " ";
			if (wSSFieldMetadata.SQLType == SqlDbType.NVarChar)
			{
				arrayList.Add(new SqlParameter(text4, wSSFieldMetadata.SQLType, -1));
			}
			else
			{
				arrayList.Add(new SqlParameter(text4, wSSFieldMetadata.SQLType));
			}
			if (ResourceUserClaimsMap.TryGetValue(wSSFieldMetadata.DBColumnName, out var value))
			{
				text2 += ", ";
				text3 += ", ";
				text4 += value;
				text2 = text2 + "[" + value + "] ";
				text3 = text3 + text4 + " ";
				arrayList.Add(new SqlParameter(text4, wSSFieldMetadata.SQLType, -1));
			}
		}
		text += text2;
		text = text + ") VALUES ( " + text3 + ")";
		return AddCommand("Insert a row in table " + wssListMetadata.RDBTableName, text, arrayList);
	}

	private TransferElement AddTransferElement(SqlCommandDescription commandDescription)
	{
		TransferElement transferElement = new TransferElement(commandDescription);
		m_TransferElementArray.Add(transferElement);
		return transferElement;
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _allRDBResources != null)
			{
				_allRDBResources.Dispose();
				_allRDBResources = null;
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
