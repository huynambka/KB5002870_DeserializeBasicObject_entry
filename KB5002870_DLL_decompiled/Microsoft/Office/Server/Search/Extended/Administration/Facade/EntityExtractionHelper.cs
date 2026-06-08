using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Search.Extended.Administration.Common;
using Microsoft.SharePoint.Search.Extended.Administration.Linguistics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class EntityExtractionHelper : CentralAdminOMHelperBase
{
	private int _totalRecords;

	internal string DATA_COLUMN1_NAME = "COLUMN1";

	internal string DATA_COLUMN2_NAME = "COLUMN2";

	internal string DATA_COLUMN3_NAME = "COLUMN3";

	internal string DATA_COLUMN4_NAME = "COLUMN4";

	internal bool IsEntityExtracctorConextValid => _entityExtractorContext != null;

	internal int TotalRecords => _totalRecords;

	internal EntityExtractionHelper(Guid appId)
		: base(appId)
	{
		_entityExtractorContext = GetEntityExtracorContext();
	}

	internal DataTable GetExtractorDataTable(Language language)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN1_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN2_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN3_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN4_NAME, Type.GetType("System.String")));
		try
		{
			foreach (TermEntityExtractor item in (IEnumerable<TermEntityExtractor>)_entityExtractorContext.TermEntityExtractors)
			{
				if (((object)item.Language).Equals((object)language))
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow[DATA_COLUMN1_NAME] = ((EntityExtractor<TermCollection>)(object)item).Name;
					dataRow[DATA_COLUMN2_NAME] = SPHttpUtility.UrlKeyValueEncode(((EntityExtractor<TermCollection>)(object)item).Name);
					dataRow[DATA_COLUMN3_NAME] = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)item).Inclusions).Count.ToString(CultureInfo.InvariantCulture);
					dataRow[DATA_COLUMN4_NAME] = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)item).Exclusions).Count.ToString(CultureInfo.InvariantCulture);
					dataTable.Rows.Add(dataRow);
				}
			}
			return dataTable;
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			ULS.SendExceptionTag(1684813683u, ULSCat.msoulscat_SEARCH_Admin, ex, "No TermEntityExtractors found, exception thrown");
			throw;
		}
	}

	internal DataTable GetExtractorDataTable()
	{
		return GetExtractorDataTable((Language)0);
	}

	private DataTable GetFilteredTable(DataTable dt, string searchValue, int offset, int pageSize, string sortExpression, string sortDirection)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable = dt.Clone();
		int num = 0;
		string text = "";
		string filterExpression = DATA_COLUMN1_NAME + " LIKE '%" + searchValue + "%'";
		if (string.IsNullOrEmpty(searchValue))
		{
			filterExpression = DATA_COLUMN1_NAME + " LIKE '%'";
		}
		DataRow[] array = dt.Select(filterExpression, sortExpression + " " + sortDirection.ToUpper(CultureInfo.InvariantCulture));
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			text = dataRow[DATA_COLUMN1_NAME].ToString();
			if (string.IsNullOrEmpty(searchValue) || text.Contains(searchValue))
			{
				if (num >= offset && dataTable.Rows.Count < pageSize)
				{
					dataTable.ImportRow(dataRow);
				}
				num++;
			}
		}
		_totalRecords = num;
		return dataTable;
	}

	internal DataTable GetExtractorTable(string searchValue, int offset, int pageSize, string sortExpression, string sortDirection)
	{
		DataTable extractorDataTable = GetExtractorDataTable((Language)0);
		return GetFilteredTable(extractorDataTable, searchValue, offset, pageSize, sortExpression, sortDirection);
	}

	internal DataTable GetExtractorExcludeList(string extractorName, string searchValue, int offset, int pageSize, string sortExpression, string sortDirection)
	{
		DataTable extractorExcludeDataTable = GetExtractorExcludeDataTable(extractorName, (Language)0);
		return GetFilteredTable(extractorExcludeDataTable, searchValue, offset, pageSize, sortExpression, sortDirection);
	}

	internal DataTable GetExtractorIncludeList(string extractorName, string searchValue, int offset, int pageSize, string sortExpression, string sortDirection)
	{
		DataTable extractorIncludeDataTable = GetExtractorIncludeDataTable(extractorName, (Language)0);
		return GetFilteredTable(extractorIncludeDataTable, searchValue, offset, pageSize, sortExpression, sortDirection);
	}

	private DataTable GetExtractorExcludeDataTable(string extractorName, Language language)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN1_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN2_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN3_NAME, Type.GetType("System.String")));
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		if (extractor != null)
		{
			foreach (string item in (IEnumerable<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[DATA_COLUMN1_NAME] = item;
				dataRow[DATA_COLUMN2_NAME] = SPHttpUtility.UrlKeyValueEncode(extractorName);
				dataRow[DATA_COLUMN3_NAME] = SPHttpUtility.UrlKeyValueEncode(item);
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	internal DataTable GetExtractorExcludeDataTable(string extractorName)
	{
		return GetExtractorExcludeDataTable(extractorName, (Language)0);
	}

	private DataTable GetExtractorIncludeDataTable(string extractorName, Language language)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN1_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN2_NAME, Type.GetType("System.String")));
		dataTable.Columns.Add(new DataColumn(DATA_COLUMN3_NAME, Type.GetType("System.String")));
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		if (extractor != null)
		{
			foreach (string item in (IEnumerable<string>)((EntityExtractor<TermCollection>)(object)extractor).Inclusions)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[DATA_COLUMN1_NAME] = item;
				dataRow[DATA_COLUMN2_NAME] = SPHttpUtility.UrlKeyValueEncode(extractorName);
				dataRow[DATA_COLUMN3_NAME] = SPHttpUtility.UrlKeyValueEncode(item);
				dataTable.Rows.Add(dataRow);
			}
		}
		return dataTable;
	}

	internal DataTable GetExtractorIncludeDataTable(string extractorName)
	{
		return GetExtractorIncludeDataTable(extractorName, (Language)0);
	}

	internal bool IncludeEntityExists(string extractorName, string entity, Language language)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		foreach (string item in (IEnumerable<string>)((EntityExtractor<TermCollection>)(object)extractor).Inclusions)
		{
			if (item.Equals(entity))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal bool ExcludeEntityExists(string extractorName, string entity, Language language)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		foreach (string item in (IEnumerable<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions)
		{
			if (item.Equals(entity))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal bool ExtractorExisits(string extractorName, Language language)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetExtractor(extractorName, language) != null;
	}

	internal void AddExcludeEntity(string extractorName, string entity, Language language)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions).Add(entity);
	}

	internal void AddExcludeEntity(string extractorName, string entity)
	{
		AddExcludeEntity(extractorName, entity, (Language)0);
	}

	internal bool RemoveExcludeEntity(string extractorName, string entity, Language language)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		if (extractor != null)
		{
			result = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions).Remove(entity);
		}
		return result;
	}

	internal bool RemoveExcludeEntity(string extractorName, string entity)
	{
		return RemoveExcludeEntity(extractorName, entity, (Language)0);
	}

	internal bool ModifyExcludeEntity(string extractorName, string entityName, string newEntityName, Language language)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		bool result = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions).Remove(entityName);
		((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Exclusions).Add(newEntityName);
		return result;
	}

	internal void AddIncludeEntity(string extractorName, string entity, Language language)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		((ICollection<string>)((EntityExtractor<TermCollection>)(object)GetExtractor(extractorName, language))?.Inclusions).Add(entity);
	}

	internal void AddIncludeEntity(string extractorName, string entity)
	{
		AddIncludeEntity(extractorName, entity, (Language)0);
	}

	internal bool RemoveIncludeEntity(string extractorName, string entity, Language language)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		if (extractor != null)
		{
			result = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Inclusions).Remove(entity);
		}
		return result;
	}

	internal bool RemoveIncludeEntity(string extractorName, string entity)
	{
		return RemoveIncludeEntity(extractorName, entity);
	}

	internal bool ModifyIncludeEntity(string extractorName, string entityName, string newEntityName, Language language)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		TermEntityExtractor extractor = GetExtractor(extractorName, language);
		flag = ((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Inclusions).Remove(entityName);
		((ICollection<string>)((EntityExtractor<TermCollection>)(object)extractor).Inclusions).Add(newEntityName);
		return flag;
	}

	private TermEntityExtractor GetExtractor(string extractorName, Language language)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			foreach (TermEntityExtractor item in (IEnumerable<TermEntityExtractor>)_entityExtractorContext.TermEntityExtractors)
			{
				if (((EntityExtractor<TermCollection>)(object)item).Name.Equals(extractorName) && ((object)item.Language).Equals((object)language))
				{
					return item;
				}
			}
		}
		catch (Exception ex)
		{
			if (ex is AdminException)
			{
				throw;
			}
			_lastError = ex.Message;
			ULS.SendExceptionTag(1684813684u, ULSCat.msoulscat_SEARCH_Admin, ex, "No TermEntityExtractor found, exception thrown");
			throw;
		}
		return null;
	}
}
