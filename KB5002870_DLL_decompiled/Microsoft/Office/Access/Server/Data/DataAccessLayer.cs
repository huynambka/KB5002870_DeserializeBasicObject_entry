using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Access.Server.MossHost;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Data;

internal sealed class DataAccessLayer : IDataAccessLayer
{
	private SPWeb m_web;

	private IMSysAso m_msysAso;

	public CultureInfo DataLocale => new CultureInfo(m_web.GetAccessDataLCID());

	public CultureInfo CollationLocale => new CultureInfo(DataUtilities.CollationLCIDFromWeb(m_web));

	public SPUser WebCurrentUser => m_web.CurrentUser;

	private IMSysAso MSysAso
	{
		get
		{
			if (m_msysAso == null)
			{
				MSysAso mSysAso = new MSysAso(m_web);
				mSysAso.EnsureGuid();
				m_msysAso = mSysAso;
			}
			return m_msysAso;
		}
	}

	internal DataAccessLayer(SPWeb web, IMSysAso msysAso)
	{
		m_web = web;
		m_msysAso = msysAso;
	}

	public DataTable GetData(Guid listId, IEnumerable<string> fields, string restriction)
	{
		//IL_0037: Expected O, but got Unknown
		//IL_0250: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Invalid comparison between Unknown and I4
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.DAL, DataAccessMethod.GetData);
		DataTable dataTable = null;
		ULS.PerfmonIncrement(PCID.As14DalActiveGetDataRequests, 1L);
		ULS.PerfmonEvent(PCID.As14DalGetDataPerSecond);
		try
		{
			SPList val = null;
			try
			{
				val = m_web.Lists[listId];
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				requestMonitoredScope.SetErrorDetails((Exception)(object)ex2);
				ULS.PerfmonEvent(PCID.As14DalInvalidListRequestsPerSecond);
				ULS.SendTraceTag(1633772389u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "DataAccessLayer.GetData: Cannot get list with GUID {{{0}}}. Exception: {1}", listId, ex2);
				throw new AccessArgumentException(new ArgumentException("Invalid listId"));
			}
			uint maxItemsPerThrottledOperation = m_web.Site.WebApplication.MaxItemsPerThrottledOperation;
			dataTable = new DataTable(val.Title);
			dataTable.Locale = CollationLocale;
			dataTable.MinimumCapacity = (int)(maxItemsPerThrottledOperation * 2);
			List<SPField> list = new List<SPField>();
			foreach (string field in fields)
			{
				SPField item = val.Fields[field];
				list.Add(item);
			}
			CamlBuilder camlBuilder = new CamlBuilder(list.Count);
			foreach (SPField item2 in list)
			{
				SPFieldLookup val2 = (SPFieldLookup)(object)((item2 is SPFieldLookup) ? item2 : null);
				if ((int)item2.Type == 7 && !val2.AllowMultipleValues)
				{
					camlBuilder.WriteLookupFieldRef(item2.InternalName);
				}
				else
				{
					camlBuilder.WriteFieldRef(item2.InternalName);
				}
				Type type = (((int)item2.Type != 7 || !val2.AllowMultipleValues) ? DataUtilities.GetTypeFromSPFieldType(item2.Type) : typeof(string));
				DataColumn dataColumn = dataTable.Columns.Add(item2.Title, type);
				dataColumn.Caption = item2.Title;
			}
			SPQuery val3 = new SPQuery();
			val3.ViewFields = camlBuilder.ToString();
			SPListItemCollectionPosition val4 = null;
			val3.Query = restriction;
			val3.IncludeMandatoryColumns = false;
			val3.RowLimit = maxItemsPerThrottledOperation;
			val3.ListItemCollectionPosition = null;
			SPListGetDataTableOptions val5 = (SPListGetDataTableOptions)7;
			long ticks = DateTime.Now.Ticks;
			do
			{
				val3.ListItemCollectionPosition = val4;
				long ticks2 = DateTime.Now.Ticks;
				try
				{
					val.AppendDataTable(val3, val5, dataTable, ref val4);
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					requestMonitoredScope.SetErrorDetails((Exception)(object)ex4);
					if (ex4 is SPQueryThrottledException)
					{
						ULS.SendTraceTag(1702179891u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "DataAccessLayer.GetData: Query throttled.  queryRowLimit was {0}.", maxItemsPerThrottledOperation);
					}
					ULS.PerfmonEvent(PCID.As14DalGetDataQueryFailuresPerSecond);
					ULS.SendTraceTag(1635346546u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "DataAccessLayer.GetData: Exception while fetching chunk.  Query was: '{0}'.  Stack trace: {1}", val3.Query ?? "[null]", ex4);
					throw new QueryException(AccessServerMessageId.QueryException_FailedFetchListData);
				}
				PerfmonUtilities.SetDurationMilliseconds(PCID.As14DalGetDataChunksAverageDuration, PCID.As14DalGetDataChunksAverageDurationBase, ticks2);
				ULS.PerfmonEvent(PCID.As14DalGetDataChunksPerSecond);
			}
			while (val4 != null);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DalGetDataAverageDuration, PCID.As14DalGetDataAverageDurationBase, ticks);
			ULS.SendTraceTag(1852535659u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.GetData: Retrieved {0} rows from list '{1}'.", dataTable.Rows.Count, val.Title);
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14DalActiveGetDataRequests, -1L);
		}
		return dataTable;
	}

	public int Update(string listName, IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		//IL_0377: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Invalid comparison between Unknown and I4
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.DAL, DataAccessMethod.Update);
		if (keys.Count != 1)
		{
			throw new AccessArgumentException(new ArgumentException("Keys dictionary must contain exactly one entry."));
		}
		int num = 0;
		ULS.PerfmonIncrement(PCID.As14DalActiveUpdateRequests, 1L);
		ULS.PerfmonEvent(PCID.As14DalUpdatesPerSecond);
		try
		{
			IMSysAsoItem iMSysAsoItem = MSysAso.FindItem(listName, AccessServerObjectType.Entity);
			if (iMSysAsoItem == null)
			{
				return 0;
			}
			SPList val = iMSysAsoItem.EnsureList(m_web);
			if (val == null)
			{
				ULS.PerfmonEvent(PCID.As14DalInvalidListRequestsPerSecond);
				ULS.SendTraceTag(1633772657u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.GetSchema: Invalid source '{0}' to get schema", listName);
				return 0;
			}
			long ticks = DateTime.Now.Ticks;
			IEnumerator enumerator = keys.Keys.GetEnumerator();
			enumerator.MoveNext();
			int num2 = (int)enumerator.Current;
			SPListItem itemById;
			try
			{
				itemById = val.GetItemById(num2);
			}
			catch (ArgumentException ex)
			{
				requestMonitoredScope.SetErrorDetails(ex);
				ULS.SendTraceTag(1937272161u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Update: No item with ID '{0}' in list '{1}', Exception {2}.", num2, listName, ex);
				ULS.PerfmonEvent(PCID.As14DalUpdateConflictsPerSecond);
				throw new UpdateConflictException(deleted: true);
			}
			foreach (SPField item in (SPBaseCollection)((SPItem)itemById).Fields)
			{
				SPField val2 = item;
				string internalName = val2.InternalName;
				if (values.Contains(internalName))
				{
					object obj = NormalizeValue(oldValues[internalName]);
					object obj2 = values[internalName];
					object obj3 = ((SPItem)itemById)[internalName];
					bool flag = false;
					if ((int)val2.Type == 7)
					{
						if (((SPFieldLookup)val2).AllowMultipleValues)
						{
							SPFieldLookupValueCollection val3 = (SPFieldLookupValueCollection)obj3;
							List<int> list = null;
							if (obj != null)
							{
								list = ParseMultiValuedLookupIds(obj.ToString());
							}
							if ((list == null && ((List<SPFieldLookupValue>)(object)val3).Count > 0) || (list != null && list.Count != ((List<SPFieldLookupValue>)(object)val3).Count))
							{
								flag = true;
							}
							else
							{
								for (int i = 0; i < ((List<SPFieldLookupValue>)(object)val3).Count; i++)
								{
									if (list.IndexOf(((List<SPFieldLookupValue>)(object)val3)[i].LookupId) == -1)
									{
										flag = true;
										break;
									}
								}
							}
							if (!flag && obj2 != null)
							{
								obj2 = MakeFieldLookupValueCollection((string)obj2);
							}
						}
						else
						{
							if (obj3 is string text)
							{
								int num3 = text.IndexOf(";#", StringComparison.Ordinal);
								if (num3 > 0)
								{
									obj3 = int.Parse(text.Substring(0, num3), CultureInfo.InvariantCulture);
								}
							}
							obj3 = NormalizeValue(obj3);
							flag = !object.Equals(obj, obj3);
						}
					}
					else
					{
						obj3 = NormalizeValue(obj3);
						flag = !object.Equals(obj, obj3);
					}
					if (flag)
					{
						ULS.SendTraceTag(1852535660u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Update: Conflict encountered while updating field '{0}': oldValue='{1}', curValue='{2}'.", internalName, (obj != null) ? obj.ToString() : "[null]", (obj3 != null) ? obj3.ToString() : "[null]");
						ULS.PerfmonEvent(PCID.As14DalUpdateConflictsPerSecond);
						throw new UpdateConflictException(deleted: false);
					}
					((SPItem)itemById)[internalName] = obj2;
				}
				else
				{
					SPFieldMultiLineText val4 = (SPFieldMultiLineText)(object)((val2 is SPFieldMultiLineText) ? val2 : null);
					if (val4 != null && val4.AppendOnly)
					{
						((SPItem)itemById)[internalName] = ((SPItem)itemById)[internalName];
					}
				}
			}
			try
			{
				((SPItem)itemById).Update();
				num = 1;
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				requestMonitoredScope.SetErrorDetails((Exception)(object)ex3);
				DataMacrosHelper.ThrowExceptionFromContextIfPresent(listName, "Update");
				if (DataUtilities.IsVersionConflictException(ex3))
				{
					ULS.SendTraceTag(1718969905u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Update: change conflict detected on list '{0}' when trying to commit the changes to SharePoint.", listName);
					throw new UpdateConflictException(deleted: false);
				}
				ULS.SendTraceTag(1633772658u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Update: Error committing changes to list '{0}'.  Error message '{1}', stack trace: {2}", listName, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
				throw;
			}
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DalUpdateAverageDuration, PCID.As14DalUpdateAverageDurationBase, ticks);
			ULS.SendTraceTag(1903649144u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Update: Updated {0} row(s) in list '{1}'.", num, listName);
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14DalActiveUpdateRequests, -1L);
		}
		ULS.SendTraceTag(1852535663u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Update: Updated {0} row(s) in list '{1}'.", num, listName);
		return num;
	}

	public int Insert(string listName, IDictionary values, out int newKey)
	{
		//IL_018a: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Invalid comparison between Unknown and I4
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.DAL, DataAccessMethod.Insert);
		ULS.PerfmonIncrement(PCID.As14DalActiveInsertRequests, 1L);
		ULS.PerfmonEvent(PCID.As14DalInsertsPerSecond);
		newKey = -1;
		try
		{
			IMSysAsoItem iMSysAsoItem = MSysAso.FindItem(listName, AccessServerObjectType.Entity);
			if (iMSysAsoItem == null)
			{
				return 0;
			}
			SPList val = iMSysAsoItem.EnsureList(m_web);
			if (val == null)
			{
				ULS.PerfmonEvent(PCID.As14DalInvalidListRequestsPerSecond);
				ULS.SendTraceTag(1635347048u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.GetSchema: Invalid source '{0}' to get schema", listName);
				return 0;
			}
			if (val.ItemCount >= ServerSettings.GetApplication(m_web.Site).RecordsInTableMax)
			{
				ULS.PerfmonEvent(PCID.As14DalFailedInsertsPerSecond);
				ULS.SendTraceTag(1667985972u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Insert: MaxRecordsInTable exceeded for list '{0}'.", listName);
				throw new EntityThrottleException(listName);
			}
			long ticks = DateTime.Now.Ticks;
			SPListItem val2 = val.AddItem();
			foreach (DictionaryEntry value in values)
			{
				string text = (string)value.Key;
				SPField fieldByInternalName = ((SPItem)val2).Fields.GetFieldByInternalName(text);
				object obj = value.Value;
				if ((int)fieldByInternalName.Type == 7 && ((SPFieldLookup)fieldByInternalName).AllowMultipleValues && obj != null)
				{
					obj = MakeFieldLookupValueCollection((string)obj);
				}
				((SPItem)val2)[text] = obj;
			}
			try
			{
				((SPItem)val2).Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				requestMonitoredScope.SetErrorDetails((Exception)(object)ex2);
				ULS.PerfmonEvent(PCID.As14DalFailedInsertsPerSecond);
				DataMacrosHelper.ThrowExceptionFromContextIfPresent(listName, "Insert");
				ULS.SendTraceTag(1635347050u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Insert: Error adding new item to list '{0}'.  Stack trace: {1}", listName, ex2);
				throw;
			}
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DalInsertAverageDuration, PCID.As14DalInsertAverageDurationBase, ticks);
			newKey = (int)((SPItem)val2)["ID"];
			ULS.SendTraceTag(1903649385u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Insert: Inserted new row in list '{0}'.", listName);
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14DalActiveInsertRequests, -1L);
		}
		ULS.SendTraceTag(1852535665u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Insert: Inserted new row in list '{0}'.", listName);
		return 1;
	}

	public int Delete(string listName, IDictionary keys)
	{
		//IL_012b: Expected O, but got Unknown
		using RequestMonitoredScope requestMonitoredScope = new RequestMonitoredScope(AccessServicesSubsystem.DAL, DataAccessMethod.Delete);
		if (keys.Count != 1)
		{
			throw new AccessArgumentException(new ArgumentException("Keys dictionary must contain exactly one entry."));
		}
		int num = 0;
		ULS.PerfmonIncrement(PCID.As14DalActiveDeleteRequests, 1L);
		ULS.PerfmonEvent(PCID.As14DalDeletesPerSecond);
		try
		{
			IMSysAsoItem iMSysAsoItem = MSysAso.FindItem(listName, AccessServerObjectType.Entity);
			if (iMSysAsoItem == null)
			{
				return 0;
			}
			SPList val = iMSysAsoItem.EnsureList(m_web);
			if (val == null)
			{
				ULS.PerfmonEvent(PCID.As14DalInvalidListRequestsPerSecond);
				ULS.SendTraceTag(1635347051u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.GetSchema: Invalid source '{0}' to get schema", listName);
				return 0;
			}
			long ticks = DateTime.Now.Ticks;
			IEnumerator enumerator = keys.Keys.GetEnumerator();
			enumerator.MoveNext();
			int num2 = (int)enumerator.Current;
			SPListItem itemById;
			try
			{
				itemById = val.GetItemById(num2);
			}
			catch (ArgumentException errorDetails)
			{
				requestMonitoredScope.SetErrorDetails(errorDetails);
				ULS.SendTraceTag(1635347053u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Delete: No item with ID '{0}' in list '{1}'.", num2, listName);
				throw new ArgumentException("Could not find the specified list item.");
			}
			try
			{
				itemById.Recycle();
				num = 1;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				requestMonitoredScope.SetErrorDetails((Exception)(object)ex2);
				ULS.PerfmonEvent(PCID.As14DalFailedDeletesPerSecond);
				DataMacrosHelper.ThrowExceptionFromContextIfPresent(listName, "Delete");
				ULS.SendTraceTag(1635347313u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "DataAccessLayer.Delete: Error deleting item from list '{0}'.  Stack trace: ", listName, ex2);
				throw;
			}
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14DalDeleteAverageDuration, PCID.As14DalDeleteAverageDurationBase, ticks);
			ULS.SendTraceTag(1903649386u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Delete: Deleted {0} row(s) in list '{1}'.", num, listName);
		}
		finally
		{
			ULS.PerfmonIncrement(PCID.As14DalActiveDeleteRequests, -1L);
		}
		ULS.SendTraceTag(1852535666u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "DataAccessLayer.Delete: Deleted {0} row(s) in list '{1}'.", num, listName);
		return num;
	}

	private static List<int> ParseMultiValuedLookupIds(string lookupIdString)
	{
		string[] array = SplitLookupIds(lookupIdString);
		List<int> list = new List<int>(array.Length);
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(int.Parse(array[i], CultureInfo.InvariantCulture));
		}
		return list;
	}

	private static SPFieldLookupValueCollection MakeFieldLookupValueCollection(string lookupIdString)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		string[] array = SplitLookupIds(lookupIdString);
		SPFieldLookupValueCollection val = new SPFieldLookupValueCollection();
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i], CultureInfo.InvariantCulture);
			if (!dictionary.TryGetValue(num, out var _))
			{
				((List<SPFieldLookupValue>)(object)val).Add(new SPFieldLookupValue(num, ""));
				dictionary.Add(num, value: true);
			}
		}
		return val;
	}

	private static string[] SplitLookupIds(string lookupIdString)
	{
		string[] separator = new string[1] { ";#" };
		return lookupIdString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
	}

	private static object NormalizeValue(object value)
	{
		if (value is string text)
		{
			if (text.Length == 0)
			{
				return null;
			}
			return text.Replace("\r\n", "\n");
		}
		return value;
	}
}
