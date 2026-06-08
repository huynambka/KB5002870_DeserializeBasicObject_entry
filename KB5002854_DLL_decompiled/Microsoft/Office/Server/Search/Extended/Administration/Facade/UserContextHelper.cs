using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Keywords;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class UserContextHelper : AdminOMHelperBase
{
	private DataTable _userContextListTable;

	private int _totalRecords;

	private DataTable _userPropertyTable;

	internal DataTable UserContextListTable => _userContextListTable;

	internal DataTable UserPropertyTable
	{
		get
		{
			return _userPropertyTable;
		}
		set
		{
			_userPropertyTable = value;
			CreateUserContextListSchema();
		}
	}

	internal int TotalRecords => _totalRecords;

	internal UserContextHelper()
	{
		_userContextListTable = new DataTable();
		_userContextListTable.Locale = CultureInfo.InvariantCulture;
	}

	internal UserContextHelper(string siteID)
		: base(siteID)
	{
		try
		{
			_userContextListTable = new DataTable();
			_userContextListTable.Locale = CultureInfo.InvariantCulture;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813946u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	internal UserContextHelper(string SiteID, SPServiceContext ServiceContext)
		: base(SiteID, ServiceContext)
	{
		_userContextListTable = new DataTable();
		_userContextListTable.Locale = CultureInfo.InvariantCulture;
	}

	internal DataTable GetContextNames(string searchValue, int offset, int pageSize, string sortExpression)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN));
		dataTable.Columns.Add(new DataColumn(SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_URL_COLUMN));
		ContextSortField val = (ContextSortField)0;
		SortDirection sortDirection = SortDirection.Ascending;
		SortDirection val2 = (SortDirection)0;
		if (sortDirection == SortDirection.Descending)
		{
			val2 = (SortDirection)1;
		}
		if (!string.IsNullOrEmpty(sortExpression) && string.Compare(sortExpression, SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME, StringComparison.OrdinalIgnoreCase) == 0)
		{
			val = (ContextSortField)0;
		}
		ContextCollection val3 = (string.IsNullOrEmpty(searchValue) ? _searchSettingsGroup.Contexts : _searchSettingsGroup.GetContexts(searchValue));
		_totalRecords = ((ICollection<Context>)val3).Count;
		IEnumerator<Context> enumerator = val3.GetEnumerator(val, val2, offset, pageSize);
		ULS.SendTraceTag(1684814128u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Begin Fetching user list for {0}.", new object[1] { "<PII searchValue>" }));
		while (enumerator.MoveNext())
		{
			Context current = enumerator.Current;
			DataRow dataRow = dataTable.NewRow();
			dataRow[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN] = ((Describable)current).Name;
			dataRow[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_URL_COLUMN] = SPHttpUtility.UrlKeyValueEncode(((Describable)current).Name);
			dataTable.Rows.Add(dataRow);
		}
		ULS.SendTraceTag(1684814129u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Fetching user list for {0}.", new object[1] { "<PII searchValue>" }));
		DataTable dataTable2 = new DataTable();
		dataTable2.Locale = CultureInfo.InvariantCulture;
		dataTable2.Columns.AddRange(new DataColumn[2]
		{
			new DataColumn("Text", typeof(string)),
			new DataColumn("Value", typeof(string))
		});
		ULS.SendTraceTag(1684814130u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Begin copying user context names to datatable"));
		foreach (DataRow row in dataTable.Rows)
		{
			DataRow dataRow3 = dataTable2.NewRow();
			object value = (dataRow3["Value"] = row[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN]);
			dataRow3["Text"] = value;
			dataTable2.Rows.Add(dataRow3);
			ULS.SendTraceTag(1684814131u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Copied user context name {0} ", new object[1] { "<PII dr[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN])>" }));
		}
		ULS.SendTraceTag(1684814132u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End copying user context names to datatable"));
		return dataTable2;
	}

	internal Dictionary<string, string> GetUserContext(string ctxName)
	{
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Invalid comparison between Unknown and I4
		_lastError = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (string.IsNullOrEmpty(ctxName))
		{
			ULS.SendTraceTag(1684814133u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "User Context name is null or empty.");
			_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSADMIN_User_Context_Does_Not_Exist_Or_Deleted_Error), new object[1] { ctxName });
			_numericErrorCode = SearchAdminConstants.INVALID_OR_DELETED_USER_CONTEXT_ERROR_CODE;
			return dictionary;
		}
		ContextCollection contexts = _searchSettingsGroup.Contexts;
		if (!contexts.ContainsContext(ctxName))
		{
			_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSAdmin_UserContext_NoUserContext), new object[1] { ctxName });
			_numericErrorCode = SearchAdminConstants.INVALID_OR_DELETED_USER_CONTEXT_ERROR_CODE;
			ULS.SendTraceTag(1684814134u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Requested User Context {0} is not found.", new object[1] { "<PII ctxName>" }));
			return dictionary;
		}
		Context val = contexts[ctxName];
		dictionary[SearchAdminConstants.USER_CONTEXT_NAME] = ((Describable)val).Name;
		if (val.ContextExpression == null)
		{
			return dictionary;
		}
		try
		{
			IEnumerator<ContextExpression> enumerator = ((IEnumerable<ContextExpression>)val.ContextExpression).GetEnumerator();
			while (enumerator.MoveNext())
			{
				ContextExpression current = enumerator.Current;
				KeyValueAtomicContextExpression val2 = (KeyValueAtomicContextExpression)(object)((current is KeyValueAtomicContextExpression) ? current : null);
				if (val2 != null)
				{
					if (_userPropertyTable == null)
					{
						continue;
					}
					foreach (DataRow row in _userPropertyTable.Rows)
					{
						if (string.Compare(val2.Key, row["Name"].ToString(), StringComparison.OrdinalIgnoreCase) == 0)
						{
							dictionary[row["Name"].ToString()] = val2.Value;
							break;
						}
					}
					continue;
				}
				AggregateContextExpression val3 = (AggregateContextExpression)(object)((current is AggregateContextExpression) ? current : null);
				if (val3 == null || (int)current.Type != 2)
				{
					continue;
				}
				foreach (ContextExpression item in (IEnumerable<ContextExpression>)val3)
				{
					KeyValueAtomicContextExpression val4 = (KeyValueAtomicContextExpression)(object)((item is KeyValueAtomicContextExpression) ? item : null);
					foreach (DataRow row2 in _userPropertyTable.Rows)
					{
						if (string.Compare(val4.Key, row2["Name"].ToString(), StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (dictionary.ContainsKey(row2["Name"].ToString()))
							{
								Dictionary<string, string> dictionary2;
								string key;
								(dictionary2 = dictionary)[key = row2["Name"].ToString()] = dictionary2[key] + ", " + val4.Value;
							}
							else
							{
								dictionary[row2["Name"].ToString()] = ", " + val4.Value;
							}
							dictionary[row2["Name"].ToString()] = dictionary[row2["Name"].ToString()].TrimStart(',').Trim();
							break;
						}
					}
				}
			}
		}
		catch (NullReferenceException ex)
		{
			ULS.SendExceptionTag(1684814136u, ULSCat.msoulscat_SEARCH_Admin, ex, string.Format(CultureInfo.InvariantCulture, "Failed to parse user context expression for user context '{0}'", new object[1] { "<PII userContext.Name>" }));
			_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSAdmin_UserContext_ContextExpression_Parse_Failure), new object[1] { ((Describable)val).Name });
		}
		ULS.SendTraceTag(1684814135u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Fetched user context data for {0}.", new object[1] { "<PII userContext.Name>" }));
		return dictionary;
	}

	internal bool SaveUserContext(Mode mode, Dictionary<string, string> userContextDict)
	{
		_lastError = string.Empty;
		_numericErrorCode = 0;
		bool result = true;
		string text = (string.IsNullOrEmpty(userContextDict[SearchAdminConstants.USER_CONTEXT_KEY]) ? userContextDict[SearchAdminConstants.USER_CONTEXT_NAME] : userContextDict[SearchAdminConstants.USER_CONTEXT_KEY]);
		string strA = (string.IsNullOrEmpty(userContextDict[SearchAdminConstants.USER_CONTEXT_KEY]) ? string.Empty : userContextDict[SearchAdminConstants.USER_CONTEXT_KEY]);
		string text2 = userContextDict[SearchAdminConstants.USER_CONTEXT_NAME];
		ContextCollection contexts = _searchSettingsGroup.Contexts;
		try
		{
			Context val;
			if (mode == Mode.Add)
			{
				if (contexts.ContainsContext(text))
				{
					_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSADMIN_Duplicate_User_Context_Error), new object[1] { text });
					_numericErrorCode = SearchAdminConstants.DUP_USER_CONTEXT_ERROR_CODE;
					return false;
				}
				val = contexts.AddContext(text);
			}
			else
			{
				if (!contexts.ContainsContext(text))
				{
					_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSADMIN_User_Context_Does_Not_Exist_Or_Deleted_Error), new object[1] { text });
					_numericErrorCode = SearchAdminConstants.INVALID_OR_DELETED_USER_CONTEXT_ERROR_CODE;
					return false;
				}
				if (string.Compare(strA, text2, StringComparison.OrdinalIgnoreCase) != 0 && contexts.ContainsContext(text2))
				{
					_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSADMIN_Duplicate_User_Context_Error), new object[1] { text2 });
					_numericErrorCode = SearchAdminConstants.DUP_USER_CONTEXT_ERROR_CODE;
					return false;
				}
				val = contexts.GetContext(text);
				((Describable)val).Name = userContextDict[SearchAdminConstants.USER_CONTEXT_NAME];
				if (val.ContextExpression != null)
				{
					((ICollection<ContextExpression>)val.ContextExpression).Clear();
				}
			}
			if (_userPropertyTable != null)
			{
				AggregateContextExpression val2 = val.AddAndExpression();
				foreach (DataRow row in _userPropertyTable.Rows)
				{
					string[] array = Regex.Split(userContextDict[row["Name"].ToString()], ",");
					bool flag = false;
					if (array.Length > 1)
					{
						string[] array2 = array;
						foreach (string value in array2)
						{
							if (!string.IsNullOrEmpty(value))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							continue;
						}
						AggregateContextExpression val3 = val2.AddOrExpression();
						string[] array3 = array;
						foreach (string text3 in array3)
						{
							if (!string.IsNullOrEmpty(text3.Trim()))
							{
								val3.AddMatchExpression(row["Name"].ToString(), text3.Trim());
							}
						}
					}
					else if (!string.IsNullOrEmpty(array[0].Trim()))
					{
						val2.AddMatchExpression(row["Name"].ToString(), array[0].Trim());
					}
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1702375539u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed to save user context <PII contextName>");
			_lastError = StringResourceManager.GetString(LocStringId.FSADMIN_Save_User_Context_Error);
			throw;
		}
		return result;
	}

	internal bool DeleteData(string userContextName)
	{
		bool result = false;
		try
		{
			ContextCollection contexts = _searchSettingsGroup.Contexts;
			if (!contexts.ContainsContext(userContextName))
			{
				_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSADMIN_User_Context_Does_Not_Exist_Or_Deleted_Error), new object[1] { userContextName });
				return result;
			}
			Context val = contexts[userContextName];
			if (val.SearchSettings.Count > 0)
			{
				foreach (SearchSetting searchSetting in val.SearchSettings)
				{
					searchSetting.DetachContext(val);
				}
			}
			contexts.RemoveContext(userContextName);
			return true;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684814137u, ULSCat.msoulscat_SEARCH_Admin, ex, "Failed to delete user context <PII userContextName>");
			_lastError = StringResourceManager.GetString(LocStringId.FSADMIN_Delete_User_Context_Error);
			throw;
		}
	}

	internal DataTable GetContextList(string searchValue, int offset, int pageSize, string sortExpression, SortDirection sortDirection)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Invalid comparison between Unknown and I4
		_lastError = string.Empty;
		DataTable dataTable = _userContextListTable.Clone();
		ContextSortField val = (ContextSortField)0;
		SortDirection val2 = (SortDirection)0;
		if (sortDirection == SortDirection.Descending)
		{
			val2 = (SortDirection)1;
		}
		if (!string.IsNullOrEmpty(sortExpression) && string.Compare(sortExpression, SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME, StringComparison.OrdinalIgnoreCase) == 0)
		{
			val = (ContextSortField)0;
		}
		ContextCollection val3 = (string.IsNullOrEmpty(searchValue) ? _searchSettingsGroup.Contexts : _searchSettingsGroup.GetContexts(searchValue));
		_totalRecords = ((ICollection<Context>)val3).Count;
		IEnumerator<Context> enumerator = val3.GetEnumerator(val, val2, offset, pageSize);
		ULS.SendTraceTag(1684814177u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Begin Fetching user list for {0}.", new object[1] { "<PII searchValue>" }));
		while (enumerator.MoveNext())
		{
			Context current = enumerator.Current;
			DataRow dataRow = dataTable.NewRow();
			dataRow[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN] = ((Describable)current).Name;
			dataRow[SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_URL_COLUMN] = SPHttpUtility.UrlKeyValueEncode(((Describable)current).Name);
			ULS.SendTraceTag(1684814178u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Fetched user context {0}.", new object[1] { "<PII ctx.Name>" }));
			if (current.ContextExpression == null)
			{
				continue;
			}
			IEnumerator<ContextExpression> enumerator2 = ((IEnumerable<ContextExpression>)current.ContextExpression).GetEnumerator();
			ULS.SendTraceTag(1684814179u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Begin Fetching dynamic context properties for {0}.", new object[1] { "<PII searchValue>" }));
			try
			{
				while (enumerator2.MoveNext())
				{
					ContextExpression current2 = enumerator2.Current;
					KeyValueAtomicContextExpression val4 = (KeyValueAtomicContextExpression)(object)((current2 is KeyValueAtomicContextExpression) ? current2 : null);
					if (val4 != null)
					{
						if (_userPropertyTable == null)
						{
							continue;
						}
						foreach (DataRow row in _userPropertyTable.Rows)
						{
							if (string.Compare(val4.Key, row["Name"].ToString(), StringComparison.OrdinalIgnoreCase) == 0 && dataTable.Columns.Contains(row["Name"].ToString()))
							{
								dataRow[row["Name"].ToString()] = val4.Value;
								ULS.SendTraceTag(1684814180u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Fetched user context expression {0}.", new object[1] { "<PII keyValueExpression.Value>" }));
								break;
							}
						}
						continue;
					}
					AggregateContextExpression val5 = (AggregateContextExpression)(object)((current2 is AggregateContextExpression) ? current2 : null);
					if (val5 == null || (int)current2.Type != 2 || _userPropertyTable == null)
					{
						continue;
					}
					foreach (ContextExpression item in (IEnumerable<ContextExpression>)val5)
					{
						KeyValueAtomicContextExpression val6 = (KeyValueAtomicContextExpression)(object)((item is KeyValueAtomicContextExpression) ? item : null);
						foreach (DataRow row2 in _userPropertyTable.Rows)
						{
							if (string.Compare(val6.Key, row2["Name"].ToString(), StringComparison.OrdinalIgnoreCase) == 0 && dataTable.Columns.Contains(row2["Name"].ToString()))
							{
								if (dataRow[row2["Name"].ToString()] != null)
								{
									DataRow dataRow4;
									string columnName;
									(dataRow4 = dataRow)[columnName = row2["Name"].ToString()] = string.Concat(dataRow4[columnName], ", ", val6.Value);
								}
								else
								{
									dataRow[row2["Name"].ToString()] = ", " + val6.Value;
								}
								dataRow[row2["Name"].ToString()] = dataRow[row2["Name"].ToString()].ToString().TrimStart(',').Trim();
								break;
							}
						}
					}
				}
			}
			catch (NullReferenceException ex)
			{
				ULS.SendExceptionTag(1702375540u, ULSCat.msoulscat_SEARCH_Admin, ex, string.Format(CultureInfo.InvariantCulture, "Failed to parse user context expression for user context '{0}'", new object[1] { "<PII  ctx.Name>" }));
				_lastError = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.FSAdmin_UserContext_ContextExpression_Parse_Failure), new object[1] { ((Describable)current).Name });
			}
			ULS.SendTraceTag(1684814181u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Fetching dynamic context properties for {0}.", new object[1] { "<PII searchValue>" }));
			dataTable.Rows.Add(dataRow);
		}
		ULS.SendTraceTag(1684814182u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "End Fetching user list for {0}.", new object[1] { "<PII searchValue>" }));
		return dataTable;
	}

	private void CreateUserContextListSchema()
	{
		_userContextListTable.Columns.Add(SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_COLUMN, typeof(string));
		_userContextListTable.Columns.Add(SearchAdminConstants.USER_CONTEXT_DISPLAY_NAME_URL_COLUMN, typeof(string));
		if (_userPropertyTable == null)
		{
			return;
		}
		foreach (DataRow row in _userPropertyTable.Rows)
		{
			_userContextListTable.Columns.Add(row["Name"].ToString(), typeof(string));
		}
	}
}
