using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.SharedClient;

namespace Microsoft.Office.Access.Services.UI;

internal class DataBoundFormXmlParser : FormXmlParser
{
	internal const string SingleSortingExpression = "<Order Name=\"{0}\" Direction=\"{1}\" />";

	internal const string SortAsc = "Ascending";

	internal const string SortDesc = "Descending";

	private const string recordSourceAttribute = "data-moa-recordsource";

	private const string groupSourceAttribute = "data-moa-groupsource";

	private const string sortFieldAttribute = "data-moa-sortfield";

	private const string sortOrderAttribute = "data-moa-sortorder";

	private const string pageSizeAttribute = "data-moa-pagesize";

	public const string controlSourceAttribute = "data-moa-controlsource";

	public const string controlCaptionAttribute = "data-moa-datasheetcaption";

	private const string listPrimaryAttribute = "data-moa-primary";

	private const string listSecondaryAttribute = "data-moa-secondary";

	private const string groupByAttribute = "data-moa-groupby";

	private const string groupByFieldAlias = "GroupFieldAlias";

	private const string formatAttribute = "data-moa-format";

	private const string decimalPlacesAttribute = "data-moa-decimalplaces";

	private const string currencyAttribute = "data-moa-currency";

	private const string relatedFieldAttribute = "data-moa-relateditemsrelatedfield";

	private const string relatedDataSourceAttribute = "data-moa-relateditemsdatasource";

	private const string relatedDisplayFieldPrefixAttribute = "data-moa-relateditemsfield";

	public const string rowSourceAttribute = "data-moa-rowsourcefortablequery";

	public const string boundFieldAttribute = "data-moa-rowsourceboundfield";

	public const string displayFieldAttribute = "data-moa-rowsourcedisplayfield";

	public const string primaryDisplayFieldAttribute = "data-moa-primaryrowsourcedisplayfield";

	private const int relatedDisplayFieldSuffixMin = 1;

	private const int relatedDisplayFieldSuffixMax = 4;

	private const string appForOfficeControlType = "access.appforoffice";

	private const string appForOfficeControlId = "data-moa-agaveid";

	internal static string sortingExpression;

	private IDictionary<string, FieldSchema> m_baseSchema;

	private IDictionary<string, FieldSchema> m_schema;

	private string m_recordSource;

	private string m_groupRecordSource;

	private List<SourceInfo> m_objectSchemaStoreRequests = new List<SourceInfo>();

	private IDictionary<string, IDictionary<string, FieldSchema>> m_fieldSchemaDictionary = new Dictionary<string, IDictionary<string, FieldSchema>>();

	private IEnumerable<XElement> appForOfficeElements;

	internal static string SortingExpression
	{
		get
		{
			if (sortingExpression == null)
			{
				sortingExpression = "<Ordering xmlns=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\" >{0}</Ordering>";
			}
			return sortingExpression;
		}
	}

	protected IDictionary<string, FieldSchema> BaseSchema
	{
		get
		{
			if (m_baseSchema == null)
			{
				if (m_groupRecordSource == null)
				{
					return ObjectSchemaStore.GetFieldSchema(m_recordSource);
				}
				m_baseSchema = GetFieldSchema(m_groupRecordSource ?? m_recordSource);
			}
			return m_baseSchema;
		}
	}

	internal IDictionary<string, FieldSchema> Schema
	{
		get
		{
			if (m_schema == null)
			{
				m_schema = GetFieldSchema();
			}
			return m_schema;
		}
	}

	internal AccessObjectSchemaStore ObjectSchemaStore { get; set; }

	internal int FormAppForOfficeControlCount
	{
		get
		{
			FindAppForOfficeElements();
			return appForOfficeElements.Count();
		}
	}

	internal IEnumerable<string> AppForOfficeIds
	{
		get
		{
			List<string> appForOfficeIds = new List<string>();
			FindAppForOfficeElements();
			foreach (XElement appForOfficeElement in appForOfficeElements)
			{
				XAttribute xAttribute = appForOfficeElement.Attribute("data-moa-agaveid");
				appForOfficeIds.Add(xAttribute.Value);
			}
			foreach (string item in appForOfficeIds)
			{
				yield return item;
			}
		}
	}

	private void FindAppForOfficeElements()
	{
		if (appForOfficeElements == null)
		{
			appForOfficeElements = from node in base.FormRoot.Descendants(GetElementXName("div"))
				where node.Attribute("data-moa-type") != null && "access.appforoffice" == node.Attribute("data-moa-type").Value
				select node;
		}
	}

	private IDictionary<string, FieldSchema> GetFieldSchema()
	{
		return ObjectSchemaStore.GetFieldSchema(m_recordSource);
	}

	private IDictionary<string, FieldSchema> GetFieldSchema(string source)
	{
		return ObjectSchemaStore.GetFieldSchema(source);
	}

	internal DataBoundFormXmlParser(XElement root)
		: base(root)
	{
	}

	internal string GetRecordSource()
	{
		m_recordSource = GetAttributeValue("data-moa-groupsource");
		if (string.IsNullOrEmpty(m_recordSource))
		{
			m_recordSource = GetAttributeValue("data-moa-recordsource");
		}
		else
		{
			m_groupRecordSource = GetAttributeValue("data-moa-recordsource");
		}
		return m_recordSource;
	}

	internal string GetSortField()
	{
		string text = GetAttributeValue("data-moa-sortfield");
		if (string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(GetAttributeValue("data-moa-groupby")))
		{
			text = "GroupFieldAlias";
		}
		return text;
	}

	internal bool IsSortAscending()
	{
		string attributeValue = GetAttributeValue("data-moa-sortorder");
		return !attributeValue.Equals("descending", StringComparison.OrdinalIgnoreCase);
	}

	internal int GetPageSize()
	{
		int result = 1;
		string attributeValue = GetAttributeValue("data-moa-pagesize");
		if (!string.IsNullOrEmpty(attributeValue))
		{
			result = int.Parse(attributeValue, CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static string GetLookupFieldName(string name, string source, string boundField, string displayField)
	{
		return name + ":" + source + ":" + boundField + ":" + displayField;
	}

	internal List<string> GetAllFields()
	{
		List<string> list = new List<string>();
		foreach (FieldSchema value in Schema.Values)
		{
			if (value != null)
			{
				list.Add(value.ColumnName);
			}
		}
		return list;
	}

	internal List<string> GetLookups()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (FormAppForOfficeControlCount > 0)
		{
			foreach (KeyValuePair<string, FieldSchema> item in BaseSchema)
			{
				FieldSchema value = item.Value;
				if (value != null)
				{
					list2.Add(value.ColumnName);
				}
			}
		}
		else
		{
			IEnumerable<XElement> enumerable = from node in base.FormRoot.Descendants(GetElementXName("div"))
				where node.Attribute("data-moa-controlsource") != null || node.Attribute("data-moa-primary") != null || node.Attribute("data-moa-secondary") != null || null != node.Attribute("data-moa-groupby")
				select node;
			foreach (XElement item2 in enumerable)
			{
				if (item2.Attribute("data-moa-controlsource") != null && !list2.Contains(item2.Attribute("data-moa-controlsource").Value))
				{
					list2.Add(item2.Attribute("data-moa-controlsource").Value);
				}
				if (item2.Attribute("data-moa-primary") != null && !list2.Contains(item2.Attribute("data-moa-primary").Value))
				{
					list2.Add(item2.Attribute("data-moa-primary").Value);
				}
				if (item2.Attribute("data-moa-secondary") != null && !list2.Contains(item2.Attribute("data-moa-secondary").Value))
				{
					list2.Add(item2.Attribute("data-moa-secondary").Value);
				}
				if (item2.Attribute("data-moa-groupby") != null && !list2.Contains(item2.Attribute("data-moa-groupby").Value))
				{
					list2.Add(item2.Attribute("data-moa-groupby").Value);
				}
			}
		}
		foreach (string item3 in list2)
		{
			if (string.IsNullOrEmpty(item3) || !BaseSchema.ContainsKey(item3))
			{
				continue;
			}
			FieldSchema fieldSchema = BaseSchema[item3];
			if (fieldSchema != null && fieldSchema.IsTableQueryLookup)
			{
				string lookupFieldName = GetLookupFieldName((m_groupRecordSource == null) ? fieldSchema.ColumnName : "GroupFieldAlias", fieldSchema.LookupSource, fieldSchema.LookupBoundField, fieldSchema.LookupDisplayField ?? fieldSchema.LookupBoundField);
				if (!list.Contains(lookupFieldName))
				{
					list.Add(lookupFieldName);
					m_objectSchemaStoreRequests.Add(new SourceInfo
					{
						SourceName = fieldSchema.LookupSource,
						EvaluateDefaultValues = false
					});
				}
			}
		}
		return list;
	}

	internal FormatInfo[][] GetFormatInfos()
	{
		FormatInfo[][] array = new FormatInfo[Schema.Values.Count][];
		Dictionary<string, List<FormatInfo>> dictionary = new Dictionary<string, List<FormatInfo>>();
		foreach (FieldSchema value3 in Schema.Values)
		{
			List<FormatInfo> value = new List<FormatInfo>();
			dictionary.Add(value3.ColumnName, value);
		}
		foreach (XElement controlSourceElement in GetControlSourceElements())
		{
			string value2 = controlSourceElement.Attribute("data-moa-controlsource").Value;
			if (!string.IsNullOrEmpty(value2) && dictionary.ContainsKey(value2))
			{
				List<FormatInfo> formatInfos = dictionary[value2];
				ProcessFormatInfoForControl(controlSourceElement, formatInfos);
			}
		}
		int num = 0;
		foreach (FieldSchema value4 in Schema.Values)
		{
			array[num] = dictionary[value4.ColumnName].ToArray();
			num++;
		}
		return array;
	}

	internal IEnumerable<XElement> GetControlSourceElements()
	{
		return from node in base.FormRoot.Descendants(GetElementXName("div"))
			where null != node.Attribute("data-moa-controlsource")
			select node;
	}

	private static void ProcessFormatInfoForControl(XElement controlElement, List<FormatInfo> formatInfos)
	{
		string text = ((controlElement.Attribute("data-moa-format") != null) ? controlElement.Attribute("data-moa-format").Value : null);
		string text2 = ((controlElement.Attribute("data-moa-currency") != null) ? controlElement.Attribute("data-moa-currency").Value : null);
		string text3 = ((controlElement.Attribute("data-moa-decimalplaces") != null) ? controlElement.Attribute("data-moa-decimalplaces").Value : null);
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
		{
			return;
		}
		if (!int.TryParse(text3, out var result))
		{
			result = -1;
		}
		FormatInfo formatInfo = new FormatInfo(text, text2, result);
		bool flag = true;
		foreach (FormatInfo formatInfo2 in formatInfos)
		{
			if (formatInfo2.ValueEquals(formatInfo))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			formatInfos.Add(formatInfo);
		}
	}

	internal FieldSchema[] GetRelatedFieldInfos()
	{
		List<FieldSchema> list = new List<FieldSchema>();
		IEnumerable<XElement> enumerable = from node in base.FormRoot.Descendants(GetElementXName("div"))
			where node.Attribute("data-moa-relateditemsrelatedfield") != null && null != node.Attribute("data-moa-relateditemsdatasource")
			select node;
		foreach (XElement item in enumerable)
		{
			string value = item.Attribute("data-moa-relateditemsrelatedfield").Value;
			string value2 = item.Attribute("data-moa-relateditemsdatasource").Value;
			if (!string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value))
			{
				m_objectSchemaStoreRequests.Add(new SourceInfo
				{
					SourceName = value2,
					EvaluateDefaultValues = false
				});
			}
		}
		m_fieldSchemaDictionary = ObjectSchemaStore.GetMultipleFieldSchemas(m_objectSchemaStoreRequests);
		foreach (XElement item2 in enumerable)
		{
			string value3 = item2.Attribute("data-moa-relateditemsrelatedfield").Value;
			string value4 = item2.Attribute("data-moa-relateditemsdatasource").Value;
			if (string.IsNullOrEmpty(value4) || string.IsNullOrEmpty(value3))
			{
				continue;
			}
			FieldSchema fieldSchema = m_fieldSchemaDictionary[value4][value3];
			if (fieldSchema != null)
			{
				fieldSchema.DataSource = value4;
				list.Add(fieldSchema);
			}
			for (int num = 1; num <= 4; num++)
			{
				XAttribute xAttribute = item2.Attribute("data-moa-relateditemsfield" + num.ToString(CultureInfo.InvariantCulture));
				if (xAttribute == null)
				{
					continue;
				}
				string value5 = xAttribute.Value;
				if (!string.IsNullOrEmpty(value5))
				{
					FieldSchema fieldSchema2 = m_fieldSchemaDictionary[value4][value5];
					if (fieldSchema2 != null)
					{
						fieldSchema2.DataSource = value4;
						list.Add(fieldSchema2);
					}
				}
			}
		}
		return list.ToArray();
	}

	internal string GetFormDefinitionWithoutFormNode()
	{
		if (base.FormRoot != null)
		{
			return string.Concat(base.FormRoot.Nodes());
		}
		return null;
	}

	internal static string ExtractFormRecordSource(DataBoundFormXmlParser viewParser, out string sortField, out bool sortOrderAsc)
	{
		sortField = null;
		sortOrderAsc = false;
		if (viewParser == null)
		{
			return null;
		}
		try
		{
			sortField = viewParser.GetSortField();
			sortOrderAsc = viewParser.IsSortAscending();
			return viewParser.GetRecordSource();
		}
		catch (ArgumentException)
		{
		}
		return null;
	}
}
