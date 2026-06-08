using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Extended.Administration.Common;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Search.Extended.Administration;
using Microsoft.SharePoint.Search.Extended.Administration.Schema;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Extended.Administration.Facade;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal class ManagedPropertyHelper : CentralAdminOMHelperBase
{
	private int _searchState;

	private string _appID = "";

	public int SearchState => _searchState;

	public ManagedPropertyHelper(Guid appId)
		: base(appId)
	{
		_appID = appId.ToString();
		GetSchemaContext();
	}

	public DataView ManagedPropertyList(string filterExpression, int offset, int pageSize, string sortExpression, bool fromPopUp, ref int totalRecords)
	{
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataView dataView = null;
		_searchState = 0;
		AddColumn(dataTable, "title", Type.GetType("System.String"));
		AddColumn(dataTable, "titleEncoded", Type.GetType("System.String"));
		AddColumn(dataTable, "appid", Type.GetType("System.String"));
		AddColumn(dataTable, "type", Type.GetType("System.String"));
		AddColumn(dataTable, "sortable", Type.GetType("System.String"));
		AddColumn(dataTable, "query", Type.GetType("System.String"));
		AddColumn(dataTable, "refiner", Type.GetType("System.String"));
		AddColumn(dataTable, "crawled", Type.GetType("System.String"));
		AddColumn(dataTable, "allowDelete", Type.GetType("System.Boolean"));
		ManagedPropertyCollection allManagedProperties = _schemaContext.Schema.AllManagedProperties;
		foreach (ManagedProperty item in (IEnumerable<ManagedProperty>)allManagedProperties)
		{
			if (fromPopUp)
			{
				if (!item.MappingDisallowed)
				{
					AddRow(dataTable, item.Name, SPHttpUtility.UrlKeyValueEncode(item.Name), SPHttpUtility.UrlKeyValueEncode(_appID), item.Type, item.SortableType, item.Queryable, item.RefinementEnabled, GetMappingstoCrawledProperties(item.GetCrawledPropertyMappings()), item.DeleteDisallowed);
				}
			}
			else
			{
				AddRow(dataTable, item.Name, SPHttpUtility.UrlKeyValueEncode(item.Name), SPHttpUtility.UrlKeyValueEncode(_appID), item.Type, item.SortableType, item.Queryable, item.RefinementEnabled, GetMappingstoCrawledProperties(item.GetCrawledPropertyMappings()), item.DeleteDisallowed);
			}
		}
		try
		{
			DataRow[] array = dataTable.Select(filterExpression, sortExpression);
			totalRecords = array.Length;
			DataTable dataTable2 = dataTable.Clone();
			int num = Math.Min(offset + pageSize, array.Length);
			for (int i = offset; i < num; i++)
			{
				DataRow row = array[i];
				dataTable2.ImportRow(row);
			}
			dataView = new DataView(dataTable2);
			_searchState = 1;
			return dataView;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813930u, ULSCat.msoulscat_SEARCH_Admin, ex, "search filter failed on filter: " + filterExpression);
			_searchState = 2;
			throw;
		}
	}

	private string GetMappingstoCrawledProperties(CrawledPropertyMapping mappings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < ((ICollection<CrawledProperty>)mappings).Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.AppendFormat(", ");
			}
			if (((IList<CrawledProperty>)mappings)[i].IsNameEnum)
			{
				stringBuilder.AppendFormat("<a href=\"EditCrawledProperty.aspx?appid={0}&k={1}&propSet={2}&p={3}&v={4}\">{6}:{7}({5})</a>", SPHttpUtility.UrlKeyValueEncode(_appID), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].CategoryName), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].Propset.ToString()), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].Name), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].VariantType), CrawledPropertiesHelper.VariantTypeToString(((IList<CrawledProperty>)mappings)[i].VariantType), SPHttpUtility.HtmlEncode(((IList<CrawledProperty>)mappings)[i].CategoryName), SPHttpUtility.HtmlEncode(((IList<CrawledProperty>)mappings)[i].Name));
			}
			else
			{
				stringBuilder.AppendFormat("<a href=\"EditCrawledProperty.aspx?appid={0}&k={1}&propSet={2}&p={3}&v={4}\">{6}({5})</a>", SPHttpUtility.UrlKeyValueEncode(_appID), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].CategoryName), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].Propset.ToString()), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].Name), SPHttpUtility.UrlKeyValueEncode(((IList<CrawledProperty>)mappings)[i].VariantType), CrawledPropertiesHelper.VariantTypeToString(((IList<CrawledProperty>)mappings)[i].VariantType), SPHttpUtility.HtmlEncode(((IList<CrawledProperty>)mappings)[i].Name));
			}
		}
		return stringBuilder.ToString();
	}

	private static void AddRow(DataTable vtable, string title, string titleEncoded, string appid, ManagedType propertyType, ManagedPropertySortableType sortable, bool queryable, bool refinementEnabled, string crawled, bool deleteDisallowed)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		DataRow dataRow = vtable.NewRow();
		dataRow["title"] = title;
		dataRow["titleEncoded"] = titleEncoded;
		dataRow["appid"] = appid;
		dataRow["type"] = GetManagedTypeLocalized(propertyType);
		dataRow["sortable"] = GetSortableLocalized(sortable);
		dataRow["query"] = CentralAdminOMHelperBase.GetYesNoLocalized(queryable);
		dataRow["refiner"] = CentralAdminOMHelperBase.GetYesNoLocalized(refinementEnabled);
		dataRow["crawled"] = crawled;
		dataRow["allowDelete"] = !deleteDisallowed;
		vtable.Rows.Add(dataRow);
	}

	private static void AddColumn(DataTable vtable, string vname, Type vtype)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = vtype;
		dataColumn.ColumnName = vname;
		vtable.Columns.Add(dataColumn);
	}

	private static string GetManagedTypeLocalized(ManagedType propertyType)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		string result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Text);
		switch ((int)propertyType)
		{
		case 1:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Text);
			break;
		case 2:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Integer);
			break;
		case 3:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Boolean);
			break;
		case 4:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Float);
			break;
		case 5:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Decimal);
			break;
		case 6:
			result = StringResourceManager.GetString(LocStringId.FSAdmin_ManagedProperty_Type_Datetime);
			break;
		}
		return result;
	}

	private static string GetSortableLocalized(ManagedPropertySortableType sortableType)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected I4, but got Unknown
		string result = SPResource.GetString("No", new object[0]);
		switch ((int)sortableType)
		{
		case 1:
			result = SPResource.GetString("Yes", new object[0]);
			break;
		case 0:
			result = SPResource.GetString("No", new object[0]);
			break;
		}
		return result;
	}

	public object GetManagedProperty(string managedPropertyName)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected I4, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ManagedPropertyCollection allManagedProperties = _schemaContext.Schema.AllManagedProperties;
			ManagedProperty val = allManagedProperties[managedPropertyName];
			if (val == null)
			{
				return null;
			}
			SingleManagedProperty singleManagedProperty = new SingleManagedProperty(managedPropertyName);
			singleManagedProperty.Description = val.Description;
			singleManagedProperty.PropertyType = (int)val.Type;
			singleManagedProperty.IncludeValues = val.MergeCrawledProperties;
			singleManagedProperty.AttachCPList(GetCrawledProperties(val.GetCrawledPropertyMappings()));
			singleManagedProperty.Sortable = (int)val.SortableType == 1;
			singleManagedProperty.Queryable = val.Queryable;
			singleManagedProperty.RefinementEnabled = val.RefinementEnabled;
			singleManagedProperty.RefinementDeep = GetRefinementDeep(val);
			singleManagedProperty.FullTextIndexMapping = GetFullTextIndexMapping(managedPropertyName);
			singleManagedProperty.StemmingEnabled = val.StemmingEnabled;
			singleManagedProperty.ResultType = GetSummaryTypeInt(val.SummaryType);
			singleManagedProperty.MappingDisallowed = val.MappingDisallowed;
			return singleManagedProperty;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813931u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
	}

	private static bool GetRefinementDeep(ManagedProperty objManagedProperty)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (objManagedProperty.RefinementEnabled)
		{
			RefinerConfiguration refinerConfiguration = objManagedProperty.GetRefinerConfiguration();
			return (int)refinerConfiguration.RefinementType == 1;
		}
		return false;
	}

	private static int GetSummaryTypeInt(SummaryType summaryType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected I4, but got Unknown
		int result = 0;
		switch ((int)summaryType)
		{
		case 0:
			result = 0;
			break;
		case 1:
			result = 1;
			break;
		case 2:
			result = 2;
			break;
		}
		return result;
	}

	public ManagedProperty GetSingleManagedProperty(string managedPropertyName)
	{
		if (!_schemaContext.Schema.AllManagedProperties.Contains(managedPropertyName))
		{
			return null;
		}
		return _schemaContext.Schema.AllManagedProperties[managedPropertyName];
	}

	private List<string> GetCrawledProperties(CrawledPropertyMapping mappings)
	{
		List<string> list = new List<string>();
		foreach (CrawledProperty item2 in (IEnumerable<CrawledProperty>)mappings)
		{
			string text = CrawledPropertiesHelper.VariantTypeToString(item2.VariantType);
			string text2 = (item2.IsNameEnum ? (item2.CategoryName + ":" + item2.Name) : item2.Name) + "(" + text + ")";
			string text3 = string.Format(CultureInfo.InvariantCulture, "{0}&k={1}&propSet={2}&p={3}&v={4}", SPHttpUtility.UrlKeyValueEncode(_appID), SPHttpUtility.UrlKeyValueEncode(item2.CategoryName), SPHttpUtility.UrlKeyValueEncode(item2.Propset.ToString()), SPHttpUtility.UrlKeyValueEncode(item2.Name), SPHttpUtility.UrlKeyValueEncode(item2.VariantType));
			string item = string.Format(CultureInfo.InvariantCulture, "{0};{1}", new object[2] { text2, text3 });
			list.Add(item);
		}
		return list;
	}

	public bool SaveManagedProperty(Mode AddNew, string ManagedPropertyName, string ManagedPropertyDesc, string TypeString, bool IncludeValues, List<string> toCPList, bool Sortable, bool Queryable, bool RefinementEnabled, bool RefinementDeep, int FullTextIndexMapping, bool StemmingEnabled, int ResultType)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		try
		{
			ManagedPropertyCollection allManagedProperties = _schemaContext.Schema.AllManagedProperties;
			ManagedProperty val = null;
			ManagedPropertySortableType val2 = (ManagedPropertySortableType)0;
			ManagedType val3 = (ManagedType)Convert.ToInt32(TypeString, CultureInfo.InvariantCulture);
			SummaryType val4 = (SummaryType)ResultType;
			switch (Sortable)
			{
			case true:
				val2 = (ManagedPropertySortableType)1;
				break;
			case false:
				val2 = (ManagedPropertySortableType)0;
				break;
			}
			switch (AddNew)
			{
			case Mode.Add:
				val = allManagedProperties.Create(ManagedPropertyName, ManagedPropertyDesc, val3, Queryable, val2, StemmingEnabled, val4, false, false);
				if (val == null)
				{
					return false;
				}
				break;
			case Mode.Edit:
				val = allManagedProperties[ManagedPropertyName];
				if (val == null)
				{
					return false;
				}
				val.Description = ManagedPropertyDesc;
				val.Queryable = Queryable;
				val.SortableType = val2;
				val.StemmingEnabled = StemmingEnabled;
				break;
			}
			val.MergeCrawledProperties = IncludeValues;
			if (!val.MappingDisallowed)
			{
				SaveCrawledPropertyMappings(_schemaContext, val, toCPList);
			}
			val.RefinementEnabled = RefinementEnabled;
			if (RefinementEnabled)
			{
				val.Update();
				val = allManagedProperties[ManagedPropertyName];
				if (val == null)
				{
					return false;
				}
				RefinerConfiguration refinerConfiguration = val.GetRefinerConfiguration();
				refinerConfiguration.RefinementType = (DeepRefinementType)(RefinementDeep ? 1 : 0);
				val.SetRefinerConfiguration(refinerConfiguration);
			}
			if ((int)val3 == 1)
			{
				SaveFullTextIndexMapping(val, FullTextIndexMapping);
			}
			val.Update();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813932u, ULSCat.msoulscat_SEARCH_Admin, ex, "Update ManageProperty failed");
			throw;
		}
		return true;
	}

	public bool DeleteManagedProperty(string ManagedPropertyName)
	{
		ManagedPropertyCollection allManagedProperties = _schemaContext.Schema.AllManagedProperties;
		ManagedProperty val = allManagedProperties[ManagedPropertyName];
		val.Delete();
		return true;
	}

	internal static List<string> GetAllFullTextIndexMappingsForLevel(FullTextIndex fullTextIndex, FullTextIndexImportanceLevel level)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected I4, but got Unknown
		IEnumerator<ManagedProperty> enumerator = fullTextIndex.GetMappingsForLevel((int)level).GetEnumerator();
		List<string> list = new List<string>();
		while (enumerator.MoveNext())
		{
			list.Add(enumerator.Current.Name);
		}
		return list;
	}

	private FullTextIndex GetDefaultFullTextIndex()
	{
		FullTextIndexCollection allFullTextIndecies = _schemaContext.Schema.AllFullTextIndecies;
		FullTextIndex result = null;
		foreach (FullTextIndex item in (IEnumerable<FullTextIndex>)allFullTextIndecies)
		{
			if (item.isDefault)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	public static Dictionary<string, int> GetResultType()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("Disabled", 1);
		dictionary.Add("Static", 2);
		dictionary.Add("Dynamic", 3);
		return dictionary;
	}

	private static bool SaveCrawledPropertyMappings(SchemaContext objContext, ManagedProperty property, List<string> listCrawledProperties)
	{
		try
		{
			CrawledPropertyMapping crawledPropertyMappings = property.GetCrawledPropertyMappings();
			((ICollection<CrawledProperty>)crawledPropertyMappings).Clear();
			foreach (string listCrawledProperty in listCrawledProperties)
			{
				string input = SPHttpUtility.UrlKeyValueDecode(listCrawledProperty);
				string[] array = Regex.Split(input, "&");
				if (array.Length == 5)
				{
					string text = Regex.Split(array[1], "=")[1];
					Guid guid = new Guid(Regex.Split(array[2], "=")[1]);
					string text2 = Regex.Split(array[3], "=")[1];
					int num = Convert.ToInt32(Regex.Split(array[4], "=")[1], CultureInfo.InvariantCulture);
					((ICollection<CrawledProperty>)crawledPropertyMappings).Add(objContext.Schema.AllCategories[text].GetCrawledProperty(guid, text2, num));
					property.SetCrawledPropertyMappings(crawledPropertyMappings);
					continue;
				}
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684813933u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw;
		}
		return true;
	}

	public bool RemoveMapping(string ManagedPropertyName, string CrawledPropertyName)
	{
		ManagedPropertyCollection allManagedProperties = _schemaContext.Schema.AllManagedProperties;
		ManagedProperty val = allManagedProperties[ManagedPropertyName];
		CrawledPropertyMapping crawledPropertyMappings = val.GetCrawledPropertyMappings();
		for (int i = 0; i < ((ICollection<CrawledProperty>)crawledPropertyMappings).Count; i++)
		{
			if (((IList<CrawledProperty>)crawledPropertyMappings)[i].Name == CrawledPropertyName)
			{
				((ICollection<CrawledProperty>)crawledPropertyMappings).Remove(((IList<CrawledProperty>)crawledPropertyMappings)[i]);
				break;
			}
		}
		return true;
	}

	public void SaveFullTextIndexMapping(ManagedProperty managedProperty, int importanceLevel)
	{
		FullTextIndex defaultFullTextIndex = GetDefaultFullTextIndex();
		FullTextIndexMappingCollection fullTextIndexMappings = managedProperty.GetFullTextIndexMappings();
		IEnumerator<FullTextIndexMapping> enumerator = ((IEnumerable<FullTextIndexMapping>)fullTextIndexMappings).GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (enumerator.Current.ManagedProperty.Name == managedProperty.Name)
			{
				enumerator.Current.Delete();
				break;
			}
		}
		if (importanceLevel > 0)
		{
			fullTextIndexMappings.Create(defaultFullTextIndex, importanceLevel);
		}
	}

	public Dictionary<string, string> GetFullTextIndexMappingTable()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		string empty = string.Empty;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		FullTextIndex defaultFullTextIndex = GetDefaultFullTextIndex();
		for (int i = 1; i <= 7; i++)
		{
			FullTextIndexImportanceLevel level = (FullTextIndexImportanceLevel)i;
			List<string> allFullTextIndexMappingsForLevel = GetAllFullTextIndexMappingsForLevel(defaultFullTextIndex, level);
			empty = string.Empty;
			for (int j = 0; j < allFullTextIndexMappingsForLevel.Count; j++)
			{
				empty += allFullTextIndexMappingsForLevel[j];
				if (allFullTextIndexMappingsForLevel.Count > 1)
				{
					empty = empty + SearchAdminConstants.USERCTX_SEPARATOR + " ";
				}
			}
			dictionary.Add(i.ToString(CultureInfo.InvariantCulture), empty);
		}
		return dictionary;
	}

	private int GetFullTextIndexMapping(string managedPropertyName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		FullTextIndex defaultFullTextIndex = GetDefaultFullTextIndex();
		for (int i = 1; i <= 7; i++)
		{
			FullTextIndexImportanceLevel level = (FullTextIndexImportanceLevel)i;
			List<string> allFullTextIndexMappingsForLevel = GetAllFullTextIndexMappingsForLevel(defaultFullTextIndex, level);
			if (allFullTextIndexMappingsForLevel.Contains(managedPropertyName))
			{
				result = i;
				break;
			}
		}
		return result;
	}
}
