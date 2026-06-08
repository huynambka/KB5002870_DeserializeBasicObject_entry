using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class SPListNavigator : XPathNavigator
{
	private enum Depth
	{
		Root,
		DSQResponse,
		RDR,
		RDV,
		Attributes
	}

	private enum VirtualAttribute
	{
		ViewStyleID,
		BaseViewID,
		TemplateType,
		RowLimit
	}

	private class SPListAggregator
	{
		protected int count;

		protected SPListItemCollection listItems;

		public virtual double result => count;

		public virtual DateTime dateResult => DateTime.Now;

		public virtual void Aggregate(object val)
		{
			count++;
		}

		public virtual string FormatResult()
		{
			if (count > 0)
			{
				return Convert.ToString(result, Thread.CurrentThread.CurrentCulture);
			}
			return string.Empty;
		}

		public static string FormatDouble(double val)
		{
			return Convert.ToString(val, Thread.CurrentThread.CurrentCulture);
		}

		public static bool CompareTypes(string aggType1, string aggType2)
		{
			return string.Compare(aggType1, aggType2, StringComparison.OrdinalIgnoreCase) == 0;
		}

		public static SPListAggregator Create(string aggType, bool isDate, SPListItemCollection listitems)
		{
			if (isDate)
			{
				if (CompareTypes(aggType, "MIN"))
				{
					SPListMinDateAggregator sPListMinDateAggregator = new SPListMinDateAggregator();
					sPListMinDateAggregator.listItems = listitems;
					return sPListMinDateAggregator;
				}
				if (CompareTypes(aggType, "MAX"))
				{
					SPListMaxDateAggregator sPListMaxDateAggregator = new SPListMaxDateAggregator();
					sPListMaxDateAggregator.listItems = listitems;
					return sPListMaxDateAggregator;
				}
			}
			else
			{
				if (CompareTypes(aggType, "SUM"))
				{
					SPListSumAggregator sPListSumAggregator = new SPListSumAggregator();
					sPListSumAggregator.listItems = listitems;
					return sPListSumAggregator;
				}
				if (CompareTypes(aggType, "AVG"))
				{
					SPListAvgAggregator sPListAvgAggregator = new SPListAvgAggregator();
					sPListAvgAggregator.listItems = listitems;
					return sPListAvgAggregator;
				}
				if (CompareTypes(aggType, "MIN"))
				{
					SPListMinAggregator sPListMinAggregator = new SPListMinAggregator();
					sPListMinAggregator.listItems = listitems;
					return sPListMinAggregator;
				}
				if (CompareTypes(aggType, "MAX"))
				{
					SPListMaxAggregator sPListMaxAggregator = new SPListMaxAggregator();
					sPListMaxAggregator.listItems = listitems;
					return sPListMaxAggregator;
				}
				if (CompareTypes(aggType, "VAR"))
				{
					SPListVarianceAggregator sPListVarianceAggregator = new SPListVarianceAggregator();
					sPListVarianceAggregator.listItems = listitems;
					return sPListVarianceAggregator;
				}
				if (CompareTypes(aggType, "STDEV"))
				{
					SPListStdevAggregator sPListStdevAggregator = new SPListStdevAggregator();
					sPListStdevAggregator.listItems = listitems;
					return sPListStdevAggregator;
				}
			}
			return new SPListCountAggregator();
		}
	}

	private class SPListCountAggregator : SPListAggregator
	{
		public override string FormatResult()
		{
			return SPListAggregator.FormatDouble(count);
		}
	}

	private class SPListSumAggregator : SPListAggregator
	{
		protected double sum;

		public override double result => sum;

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			sum += Convert.ToDouble(val, CultureInfo.InvariantCulture);
		}

		public override string FormatResult()
		{
			return SPListAggregator.FormatDouble(result);
		}
	}

	private class SPListAvgAggregator : SPListSumAggregator
	{
		public override double result => sum / (double)count;

		public override string FormatResult()
		{
			if (count > 0)
			{
				return base.FormatResult();
			}
			return string.Empty;
		}
	}

	private class SPListVarianceAggregator : SPListAggregator
	{
		private double mean;

		private double variance;

		public override double result
		{
			get
			{
				if (count <= 1)
				{
					return 0.0;
				}
				return variance / (double)(count - 1);
			}
		}

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
			double num2 = num - mean;
			mean += num2 / (double)count;
			variance += num2 * (num - mean);
		}
	}

	private class SPListStdevAggregator : SPListVarianceAggregator
	{
		public override double result => Math.Sqrt(base.result);
	}

	private class SPListMinAggregator : SPListAggregator
	{
		private double min = double.MaxValue;

		public override double result => min;

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
			if (num < min)
			{
				min = num;
			}
		}
	}

	private class SPListMaxAggregator : SPListAggregator
	{
		private double max = double.MinValue;

		public override double result => max;

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			double num = Convert.ToDouble(val, CultureInfo.InvariantCulture);
			if (num > max)
			{
				max = num;
			}
		}
	}

	private class SPListMinDateAggregator : SPListAggregator
	{
		private DateTime min = DateTime.MaxValue;

		private string value = string.Empty;

		public override DateTime dateResult => min;

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			object dateTimeFromObject = SPFieldDateTime.GetDateTimeFromObject(listItems.List.Fields.Web, SPDateFormat.DateTime, val, bToUtc: false);
			if (dateTimeFromObject != null)
			{
				DateTime dateTime = (DateTime)dateTimeFromObject;
				if (dateTime < min)
				{
					min = dateTime;
					value = SPFieldDateTime.GetFieldValueAsHtml(dateTime, listItems.List.Fields.Web, SPDateFormat.DateTime).Trim();
				}
			}
		}

		public override string FormatResult()
		{
			return value;
		}
	}

	private class SPListMaxDateAggregator : SPListAggregator
	{
		private DateTime max = DateTime.MinValue;

		private string value = string.Empty;

		public override DateTime dateResult => max;

		public override void Aggregate(object val)
		{
			base.Aggregate(val);
			object dateTimeFromObject = SPFieldDateTime.GetDateTimeFromObject(listItems.List.Fields.Web, SPDateFormat.DateTime, val, bToUtc: false);
			if (dateTimeFromObject != null)
			{
				DateTime dateTime = (DateTime)dateTimeFromObject;
				if (dateTime > max)
				{
					max = dateTime;
					value = SPFieldDateTime.GetFieldValueAsHtml(dateTime, listItems.List.Fields.Web, SPDateFormat.DateTime).Trim();
				}
			}
		}

		public override string FormatResult()
		{
			return value;
		}
	}

	private const string _rdrName = "Rows";

	private const string _rdvName = "Row";

	private const int _virtualAttributeCount = 4;

	private const string _viewStyleIdName = "ViewStyleID";

	private const string _baseViewIdName = "BaseViewID";

	private const string _templateTypeName = "TemplateType";

	private const string _rowLimitName = "RowLimit";

	private const string PROGID = "progid";

	private const string HANDLERURL = "url";

	public const string GROUP = "group";

	public const string GROUP2 = "group2";

	private const int DefaultItemOpen_Index = 2;

	private const int CurrentUserID_Index = 7;

	private const int ForceCheckOut_Index = 8;

	private const string SeparatorString = "','";

	internal const string WSSRESOURCE = "wss";

	internal const string QUERYSTRINGVALUE = "querystring";

	internal const string PARAMETERVALUE = "parameter";

	internal const string LISTPERMISSIONVALUE = "listpermission";

	internal const string RESOURCEDOT = "resource.";

	internal const string VALUEDOT = "value.";

	internal const string FILTERDOT = "filter.";

	private Depth _depth;

	public int _rowIndex;

	private OrderedDictionary _attributeNames;

	private int _attrIndex;

	private bool _atVirtualAttribute;

	private NameTable _nameTable;

	internal SingleDataSource _dsManager;

	public int _groupIndex;

	public int _groupIndex2;

	private SPList _splist;

	private int _rowCount = -1;

	public SPListItemCollection _listItems;

	private int _stubFileIndex = -1;

	internal static readonly int WSSRESOURCELENGTH = "wss".Length;

	internal static readonly int QUERYSTRINGVALUELENGTH = "querystring".Length;

	internal static readonly int PARAMETERVALUELENGTH = "parameter".Length;

	internal static readonly int LISTPERMISSIONVALUELENGTH = "listpermission".Length;

	internal static readonly int RESOURCEDOTLENGTH = "resource.".Length;

	internal static readonly int VALUEDOTLENGTH = "value.".Length;

	internal static readonly int FILTERDOTLENGTH = "filter.".Length;

	internal OrderedDictionary AttributeNames => _attributeNames;

	public SPListItemCollection ListItems => _listItems;

	public int RowCount
	{
		get
		{
			if (_rowCount == -1 && ListItems != null)
			{
				_rowCount = ListItems.Count;
			}
			return _rowCount;
		}
	}

	public override XPathNodeType NodeType
	{
		get
		{
			switch (_depth)
			{
			case Depth.Root:
				return XPathNodeType.Root;
			case Depth.DSQResponse:
				if (_atVirtualAttribute)
				{
					return XPathNodeType.Attribute;
				}
				return XPathNodeType.Element;
			case Depth.RDR:
				return XPathNodeType.Element;
			case Depth.RDV:
				return XPathNodeType.Element;
			case Depth.Attributes:
				return XPathNodeType.Attribute;
			default:
				return XPathNodeType.All;
			}
		}
	}

	public override string LocalName => Name;

	public override string Name
	{
		get
		{
			switch (_depth)
			{
			case Depth.Root:
				return "/";
			case Depth.DSQResponse:
				if (_atVirtualAttribute)
				{
					return GetVirtualAttributeName();
				}
				return "dsQueryResponse";
			case Depth.RDR:
				return "Rows";
			case Depth.RDV:
				return "Row";
			case Depth.Attributes:
				return ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName;
			default:
				return string.Empty;
			}
		}
	}

	public override string NamespaceURI => string.Empty;

	public override string Prefix => "";

	public override string BaseURI => string.Empty;

	public override bool IsEmptyElement => _depth == Depth.RDV;

	public override string Value
	{
		get
		{
			if (_depth == Depth.Attributes)
			{
				return PropertyValue;
			}
			if (_depth == Depth.RDR && _dsManager != null)
			{
				switch (_dsManager._resourceMode)
				{
				case VirtualAttributeMode.Resource:
					return GetLocalizeString(_dsManager._localizeResource, _dsManager._localizeString);
				case VirtualAttributeMode.Value:
					return GetParameterVariable(_dsManager._localizeResource, _dsManager._localizeString);
				case VirtualAttributeMode.Filter:
					return GetFilterRender();
				}
			}
			if (_depth == Depth.DSQResponse && _atVirtualAttribute)
			{
				return GetVirtualAttributeValue();
			}
			return string.Empty;
		}
	}

	private string PropertyValue
	{
		get
		{
			SchemaFieldInfo schemaFieldInfo = ((_dsManager._fieldInfo == null || _dsManager._fieldInfo.schemaIndex != _attrIndex) ? ((SchemaFieldInfo)_attributeNames[_attrIndex]) : _dsManager._fieldInfo);
			string text = null;
			try
			{
				text = schemaFieldInfo.fieldRenderer.RenderField(schemaFieldInfo, this);
			}
			catch
			{
				if (schemaFieldInfo.fieldIndex >= 0)
				{
					object rowValue = GetRowValue(schemaFieldInfo);
					text = ((rowValue is string text2) ? text2 : Convert.ToString(rowValue, CultureInfo.InvariantCulture));
				}
				ULS.SendTraceTag(963474997u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Failed to render Field {0}, use default value instead", schemaFieldInfo.fieldName);
			}
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}
	}

	public override string OuterXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<");
			stringBuilder.Append("dsQueryResponse");
			stringBuilder.Append(">\n");
			stringBuilder.Append(InnerXml);
			stringBuilder.Append("</");
			stringBuilder.Append("dsQueryResponse");
			stringBuilder.Append(">\n");
			return stringBuilder.ToString();
		}
	}

	public override string InnerXml
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\t<");
			stringBuilder.Append("Rows");
			stringBuilder.Append(">\n");
			for (int i = 0; i < RowCount; i++)
			{
				stringBuilder.Append("\t\t<");
				stringBuilder.Append("Row");
				for (int j = 0; j < _attributeNames.Count; j++)
				{
					stringBuilder.Append(" ");
					stringBuilder.Append(((SchemaFieldInfo)_attributeNames[j]).fieldName);
					stringBuilder.Append("=\"");
					try
					{
						object rowValue = GetRowValue(((SchemaFieldInfo)_attributeNames[j]).fieldName, i);
						if (rowValue != null)
						{
							stringBuilder.Append(Convert.ToString(rowValue, CultureInfo.InvariantCulture));
						}
					}
					catch (ArgumentException)
					{
					}
					catch (IndexOutOfRangeException)
					{
					}
					stringBuilder.Append("\"");
				}
				stringBuilder.Append(" />\n");
			}
			stringBuilder.Append("\t</");
			stringBuilder.Append("Rows");
			stringBuilder.Append(">\n");
			return stringBuilder.ToString();
		}
	}

	public override XmlNameTable NameTable
	{
		get
		{
			if (_nameTable == null)
			{
				_nameTable = new NameTable();
				_nameTable.Add(string.Empty);
				_nameTable.Add("/");
				_nameTable.Add("dsQueryResponse");
				_nameTable.Add("ViewStyleID");
				_nameTable.Add("BaseViewID");
				_nameTable.Add("TemplateType");
				_nameTable.Add("RowLimit");
				_nameTable.Add("Rows");
				_nameTable.Add("Row");
				if (_listItems != null && _attributeNames != null)
				{
					for (int i = 0; i < _attributeNames.Count; i++)
					{
						_nameTable.Add(((SchemaFieldInfo)_attributeNames[i]).fieldName);
					}
				}
			}
			return _nameTable;
		}
	}

	public static SPListNavigator GetSPListNavigatorInstance(SPList list, SPListItemCollection listItems, SingleDataSource singledatasource, OrderedDictionary schema)
	{
		SPListNavigator sPListNavigator = new SPListNavigator(list, listItems, schema);
		sPListNavigator._dsManager = singledatasource;
		return sPListNavigator;
	}

	public SPListNavigator(SPList list, SPListItemCollection listItems, OrderedDictionary attributes)
	{
		_splist = list;
		_depth = Depth.Root;
		_groupIndex = 1;
		_groupIndex2 = 1;
		_attributeNames = attributes;
		_listItems = listItems;
	}

	public SPListNavigator(SPListNavigator nav)
	{
		if (nav != null)
		{
			_splist = nav._splist;
			_depth = nav._depth;
			_attrIndex = nav._attrIndex;
			_dsManager = nav._dsManager;
			_atVirtualAttribute = nav._atVirtualAttribute;
			_rowIndex = nav._rowIndex;
			_attributeNames = nav._attributeNames;
			_nameTable = nav._nameTable;
			_groupIndex = nav._groupIndex;
			_groupIndex2 = nav._groupIndex2;
			_listItems = nav._listItems;
			_rowCount = nav._rowCount;
		}
	}

	public override XPathNavigator Clone()
	{
		return new SPListNavigator(this);
	}

	public object GetRowValue(SchemaFieldInfo fieldInfo)
	{
		return GetRowValue(fieldInfo, _rowIndex);
	}

	public object GetRowValue(SchemaFieldInfo fieldInfo, int row)
	{
		if (fieldInfo.fieldIndex == -1)
		{
			return GetRowValue(fieldInfo.realFieldName, row);
		}
		return GetRowValue(fieldInfo.fieldIndex, row, fieldInfo.virtualField == VirtualFieldType.Aggregate);
	}

	public object GetRowValue(string fieldName)
	{
		return GetRowValue(fieldName, _rowIndex);
	}

	public object GetRowValue(string fieldName, int row)
	{
		return GetRowValue(GetColumnNumber(fieldName), row);
	}

	public object GetRowValue(int fieldIndex)
	{
		return GetRowValue(fieldIndex, _rowIndex);
	}

	public object GetRowValue(int fieldIndex, int rowIndex, bool isAggregateField = false)
	{
		if (isAggregateField && _splist.filteredItemsForHierarchy != null)
		{
			return _splist.filteredItemsForHierarchy.ReadRawValue(fieldIndex, 0);
		}
		return ListItems.ReadRawValue(fieldIndex, rowIndex);
	}

	public bool HasColumn(string fieldName)
	{
		return ListItems.HasColumn(fieldName);
	}

	internal SPField GetField(string groupName)
	{
		return ListItems.GetFieldObjectForColumnName(groupName, bThrowException: false);
	}

	internal int GetColumnNumber(string groupName)
	{
		return ListItems.GetColumnNumber(groupName, bThrowException: false);
	}

	private string GetFilterRender()
	{
		if (_dsManager._xslLvwp == null || _dsManager._xslLvwp.view == null || _dsManager._xslLvwp.SPList == null)
		{
			return string.Empty;
		}
		XmlNodeList xmlNodeList = _dsManager._xslLvwp.ListViewXmlDom.SelectNodes("ViewFields/FieldRef[not(@Explicit='TRUE')]");
		if (_dsManager._fieldIndex < 0 || _dsManager._fieldIndex > xmlNodeList.Count || xmlNodeList[_dsManager._fieldIndex].Attributes["Name"] == null)
		{
			return string.Empty;
		}
		string value = xmlNodeList[_dsManager._fieldIndex].Attributes["Name"].Value;
		_dsManager._fieldIndex++;
		SPView view = _dsManager._xslLvwp.view;
		return RenderFilter(value, view, _dsManager._xslLvwp);
	}

	internal static string RenderFilter(string fieldName, SPView view, BaseXsltListWebPart xlv)
	{
		string originalString = SPAlternateUrl.ContextUri.OriginalString;
		SPWeb web = xlv.Web;
		web.Request.SetVar(originalString, "Filter", "1");
		SPQuery sPQuery = new SPQuery();
		if (!string.IsNullOrEmpty(xlv.RootFolder))
		{
			web.Request.SetVar(web.Url, "RootFolder", xlv.RootFolder);
		}
		sPQuery.ViewXml = view.PropertiesXml.Substring(0, view.PropertiesXml.Length - 2) + "><Query>" + view.Query + "</Query><ViewFields><FieldRef Name='" + SPHttpUtility.HtmlEncode(fieldName) + "'/></ViewFields><RowLimit>1</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty></View>";
		web.Request.SetVar(web.Url, "Filter", "1");
		web.Request.SetVar(web.Url, "FilterOnly", "1");
		if (xlv.Page != null && xlv.Page.Request != null)
		{
			NameValueCollection queryString = xlv.Page.Request.QueryString;
			string[] allKeys = queryString.AllKeys;
			for (int i = 0; i < allKeys.Length; i++)
			{
				if (!string.IsNullOrEmpty(allKeys[i]))
				{
					string[] values = queryString.GetValues(allKeys[i]);
					if (allKeys[i].StartsWith("Filter", StringComparison.Ordinal) && allKeys[i] != "Filter")
					{
						web.Request.SetVar(web.Url, allKeys[i], values[0]);
					}
				}
			}
		}
		return xlv.SPList.RenderAsHtml(sPQuery);
	}

	private string GetParameterVariable(string resourceString, string localizeString)
	{
		string text = string.Empty;
		if (_dsManager != null && _dsManager._xslLvwp != null)
		{
			if (string.Compare(resourceString, 0, "querystring", 0, QUERYSTRINGVALUELENGTH, StringComparison.Ordinal) == 0)
			{
				text = SPHttpUtility.HtmlEncode(SPRequestParameterUtility.GetValue<string>(_dsManager._xslLvwp.Page.Request, localizeString));
			}
			else if (string.Compare(resourceString, 0, "parameter", 0, PARAMETERVALUELENGTH, StringComparison.Ordinal) == 0)
			{
				if (_dsManager._xslLvwp.Page != null && _dsManager._xslLvwp.Page.Request != null)
				{
					text = (string)_dsManager._xslLvwp.ParameterValues.Collection[localizeString];
				}
			}
			else if (string.Compare(resourceString, 0, "listpermission", 0, LISTPERMISSIONVALUELENGTH, StringComparison.Ordinal) == 0)
			{
				SPBasePermissions sPBasePermissions = SPUtility.ParsePermissions(localizeString.Replace("_", ","));
				if (sPBasePermissions != SPBasePermissions.EmptyMask && (_dsManager._xslLvwp.SPList.EffectiveBasePermissionsForUI & sPBasePermissions) == sPBasePermissions)
				{
					text = "1";
				}
			}
		}
		if (text != null)
		{
			return text;
		}
		return string.Empty;
	}

	private string GetLocalizeString(string resourceString, string localizeString)
	{
		string text = null;
		string key = resourceString + " " + localizeString;
		if (!_dsManager.localizedStrings.ContainsKey(key))
		{
			text = ((!localizeString.EndsWith(".web", StringComparison.OrdinalIgnoreCase)) ? ((string)HttpContext.GetGlobalResourceObject(resourceString, localizeString, CultureInfo.CurrentUICulture)) : ((string)HttpContext.GetGlobalResourceObject(resourceString, localizeString.Remove(localizeString.Length - 4), _dsManager._xslLvwp.Web.UICulture)));
			if (text == null)
			{
				return string.Empty;
			}
			_dsManager.localizedStrings[key] = text;
		}
		else
		{
			text = _dsManager.localizedStrings[key];
		}
		return text;
	}

	private PageImpressionListItem GetO14ModePageImpressionItem(BaseXsltListWebPart lvwp)
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			try
			{
				PageImpressionListItem pageImpressionListItem = null;
				PageImpressionManager current = PageImpressionManager.GetCurrent(lvwp.Page);
				if (current != null)
				{
					PageImpressionList pageImpressionList = current.ListLookup(lvwp.UniqueID, lvwp.ListId);
					if (pageImpressionList == null && lvwp is XsltListViewWebPart xsltListViewWebPart)
					{
						pageImpressionList = xsltListViewWebPart.AddPageImpressionList();
					}
					if (pageImpressionList != null)
					{
						pageImpressionListItem = pageImpressionList.AddListItem();
						int num = PageImpressionManager.o14ListItemFields.Length;
						for (int i = 0; i < num; i++)
						{
							int columnNumber = GetColumnNumber(PageImpressionManager.o14ListItemFields[i]);
							if (columnNumber >= 0)
							{
								object rowValue = GetRowValue(columnNumber);
								string fieldValue = string.Empty;
								if (rowValue != null)
								{
									fieldValue = Convert.ToString(rowValue, CultureInfo.InvariantCulture);
								}
								pageImpressionListItem.AddField(PageImpressionManager.o14ListItemFields[i], fieldValue);
							}
						}
					}
				}
				return pageImpressionListItem;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3287254u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "PageImpression: Error while trying to fill in page impression in 14.5 mode. Exception: {1}", ex);
			}
		}
		return null;
	}

	public string GetDispEx()
	{
		if (_dsManager == null)
		{
			return string.Empty;
		}
		BaseXsltListWebPart xslLvwp = _dsManager._xslLvwp;
		if (xslLvwp == null)
		{
			return string.Empty;
		}
		if (_dsManager.indexDispEx != null && (int)_dsManager.indexDispEx.First == _rowIndex)
		{
			return (string)_dsManager.indexDispEx.Second;
		}
		PageImpressionListItem o14ModePageImpressionItem = GetO14ModePageImpressionItem(xslLvwp);
		int[] indexArray = _dsManager.GetIndexArray(_attributeNames);
		StringBuilder stringBuilder = new StringBuilder();
		if (o14ModePageImpressionItem != null)
		{
			stringBuilder.Append("RecordClick('Navigation','");
			stringBuilder.Append(o14ModePageImpressionItem.GetItemClickData());
			stringBuilder.Append("');");
		}
		stringBuilder.Append("return DispEx(this,event,'TRUE','FALSE','");
		for (int i = 0; i < indexArray.Length; i++)
		{
			switch (i)
			{
			case 2:
				stringBuilder.Append((xslLvwp.SPList.DefaultItemOpen == DefaultItemOpen.Browser) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				break;
			case 7:
				if (xslLvwp.Web.CurrentUser != null)
				{
					stringBuilder.Append(xslLvwp.Web.CurrentUser.ID);
				}
				break;
			case 8:
				stringBuilder.Append(xslLvwp.SPList.ForceCheckout ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				break;
			default:
				_attrIndex = indexArray[i];
				if (_attrIndex >= 0)
				{
					stringBuilder.Append(SPEncode.ScriptEncode(PropertyValue));
				}
				break;
			}
			if (i == indexArray.Length - 1)
			{
				stringBuilder.Append("')");
			}
			else
			{
				stringBuilder.Append("','");
			}
		}
		string text = stringBuilder.ToString();
		_dsManager.indexDispEx = new Pair(_rowIndex, text);
		return text;
	}

	public string RenderUser(SchemaFieldInfo fieldInfo, SPField field)
	{
		return ((SPFieldUser)field).GetUserFieldValueAsHtml(ListItems, _rowIndex, fieldInfo.fieldIndex);
	}

	public string IsNewItem(SchemaFieldInfo fieldInfo)
	{
		object rowValue = GetRowValue(fieldInfo);
		string text = rowValue as string;
		if (text != null)
		{
			text = Convert.ToString(GetRowValue(fieldInfo), CultureInfo.InvariantCulture);
		}
		if (fieldInfo.fieldName == "Created_x0020_Date.ifnew")
		{
			if (string.IsNullOrEmpty(text) || text[0] != '1')
			{
				return string.Empty;
			}
			return BaseXsltListWebPart.XslOneString;
		}
		return string.Empty;
	}

	public bool IsNewGroup(SPField field, SchemaFieldInfo fieldInfo)
	{
		return IsNewGroup(field.InternalName, fieldInfo);
	}

	internal bool IsStubFile()
	{
		if (_stubFileIndex < 0)
		{
			_stubFileIndex = GetColumnNumber("_StubFile");
		}
		if (_stubFileIndex >= 0)
		{
			return GetRowValue(_stubFileIndex) as string == "1";
		}
		return false;
	}

	public bool IsNewGroup(string fieldName, SchemaFieldInfo fieldInfo)
	{
		if (_rowIndex == _dsManager._xslLvwp._pageFirstRow)
		{
			return true;
		}
		string text = null;
		string text2 = null;
		if (fieldInfo != null)
		{
			text = Convert.ToString(GetRowValue(fieldInfo.fieldIndex, _rowIndex), CultureInfo.InvariantCulture);
			text2 = Convert.ToString(GetRowValue(fieldInfo.fieldIndex, _rowIndex - 1), CultureInfo.InvariantCulture);
			if (fieldInfo.fieldType == typeof(DateTime) && string.IsNullOrEmpty(fieldInfo.realFieldName))
			{
				return fieldInfo.spField.Compare(text, text2, SPDateFormat.DateOnly, false) != 0;
			}
		}
		else
		{
			text = Convert.ToString(GetRowValue(fieldName, _rowIndex), CultureInfo.InvariantCulture);
			text2 = Convert.ToString(GetRowValue(fieldName, _rowIndex - 1), CultureInfo.InvariantCulture);
		}
		CultureInfo collationCultureInfo = _dsManager._xslLvwp.Web.RegionalSettings.CollationCultureInfo;
		return collationCultureInfo.CompareInfo.Compare(text, text2, CompareOptions.IgnoreCase) != 0;
	}

	internal bool IsRowNewGroup(SchemaFieldInfo groupInfo, string groupName)
	{
		if (string.IsNullOrEmpty(groupName))
		{
			return false;
		}
		return IsNewGroup(groupName, groupInfo);
	}

	public string GetAggregateValue(SPField field, int fieldIndex, string fieldName, string groupName1, string aggType, int groupLevel, bool grouping)
	{
		if (field == null || string.IsNullOrEmpty(fieldName))
		{
			return string.Empty;
		}
		SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)_attributeNames[fieldName];
		Type type = ((schemaFieldInfo == null) ? typeof(object) : schemaFieldInfo.fieldType);
		Type type2 = typeof(object);
		if (!string.IsNullOrEmpty(groupName1))
		{
			schemaFieldInfo = (SchemaFieldInfo)_attributeNames[groupName1];
			type2 = ((schemaFieldInfo == null) ? typeof(object) : schemaFieldInfo.fieldType);
		}
		string text = null;
		switch (groupLevel)
		{
		case 1:
			text = _dsManager._groupName;
			break;
		case 2:
			text = _dsManager._groupName2;
			break;
		}
		object objItemValue = null;
		object objItemValue2 = null;
		int num = -1;
		int num2 = -1;
		if (!string.IsNullOrEmpty(text) && groupLevel > 0)
		{
			num = GetColumnNumber(text);
			objItemValue = ((num >= 0) ? GetRowValue(num) : GetRowValue(text, _rowIndex));
		}
		if (groupLevel > 1 && !string.IsNullOrEmpty(groupName1))
		{
			num2 = GetColumnNumber(groupName1);
			objItemValue2 = ((num2 >= 0) ? GetRowValue(num2) : GetRowValue(groupName1, _rowIndex));
		}
		bool isDate = type == typeof(DateTime);
		bool isDate2 = type2 == typeof(DateTime);
		SPListAggregator sPListAggregator = SPListAggregator.Create(aggType, isDate, _listItems);
		for (int i = ((groupLevel > 0) ? _rowIndex : 0); i < RowCount && !DoGroupAggregate(groupLevel, num, text, fieldName, fieldIndex, isDate, isDate2, i, grouping, objItemValue, objItemValue2, groupName1, num2, field, sPListAggregator); i++)
		{
		}
		if (groupLevel > 0)
		{
			int num3 = _rowIndex - 1;
			while (num3 >= 0 && !DoGroupAggregate(groupLevel, num, text, fieldName, fieldIndex, isDate, isDate2, num3, grouping, objItemValue, objItemValue2, groupName1, num2, field, sPListAggregator))
			{
				num3--;
			}
		}
		return sPListAggregator.FormatResult();
	}

	private bool DoGroupAggregate(int groupLevel, int groupIndex, string groupName, string fieldName, int fieldIndex, bool isDate, bool isDate1, int i, bool grouping, object objItemValue, object objItemValue1, string groupName1, int groupIndex1, SPField field, SPListAggregator agg)
	{
		if (groupLevel > 0)
		{
			object obj = ((groupIndex >= 0) ? GetRowValue(groupIndex, i) : GetRowValue(groupName, i));
			if (!IsSameObject(_dsManager._xslLvwp.Web, isDate, obj, objItemValue))
			{
				return true;
			}
		}
		if (groupLevel > 1 && !string.IsNullOrEmpty(groupName1))
		{
			object obj2 = ((groupIndex1 >= 0) ? GetRowValue(groupIndex1, i) : GetRowValue(groupName1, i));
			if (!IsSameObject(_dsManager._xslLvwp.Web, isDate1, obj2, objItemValue1))
			{
				return true;
			}
		}
		object obj3 = ((fieldIndex < 0 || groupIndex < 0) ? GetRowValue(fieldName, i) : GetRowValue(fieldIndex, i));
		if (fieldIndex < 0 || grouping || SPListItem.FieldHasValue(field, obj3))
		{
			agg.Aggregate(obj3);
		}
		return false;
	}

	private static bool IsSameObject(SPWeb web, bool fIsDate, object obj1, object obj2)
	{
		if (obj1 == null && obj2 == null)
		{
			return true;
		}
		if (obj1 != null && obj2 != null && fIsDate)
		{
			DateTime dateTime = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, obj1, bToUtc: false);
			DateTime dateTime2 = (DateTime)SPFieldDateTime.GetDateTimeFromObject(web, SPDateFormat.DateTime, obj2, bToUtc: false);
			return dateTime.Date.CompareTo(dateTime2.Date) == 0;
		}
		CultureInfo collationCultureInfo = web.RegionalSettings.CollationCultureInfo;
		if (obj1 != null && obj2 != null && collationCultureInfo.CompareInfo.Compare(obj1.ToString(), obj2.ToString(), CompareOptions.IgnoreCase) == 0)
		{
			return true;
		}
		return false;
	}

	public override string GetAttribute(string localName, string namespaceURI)
	{
		if (_depth == Depth.RDV && RowCount > 0)
		{
			object rowValue = GetRowValue(localName);
			if (rowValue == null)
			{
				return string.Empty;
			}
			return Convert.ToString(rowValue, CultureInfo.InvariantCulture);
		}
		if (_depth == Depth.DSQResponse && !_atVirtualAttribute && string.IsNullOrEmpty(namespaceURI))
		{
			return GetVirtualAttribute(localName);
		}
		return string.Empty;
	}

	public override bool MoveToFirstAttribute()
	{
		if (!_atVirtualAttribute && _depth == Depth.DSQResponse)
		{
			_atVirtualAttribute = true;
			_attrIndex = 0;
			return true;
		}
		if (_depth != Depth.RDV)
		{
			return false;
		}
		if (_attributeNames.Count == 0)
		{
			return false;
		}
		_depth = Depth.Attributes;
		_attrIndex = 0;
		return true;
	}

	public override bool MoveToNextAttribute()
	{
		if (_atVirtualAttribute)
		{
			if (_attrIndex < 3)
			{
				_attrIndex++;
				return true;
			}
			return false;
		}
		if (_depth != Depth.Attributes)
		{
			return false;
		}
		if (_attributeNames.Count - 1 > _attrIndex)
		{
			int attrIndex = _attrIndex;
			_attrIndex++;
			if (_attrIndex <= attrIndex || _attrIndex <= 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
	{
		return false;
	}

	public override bool MoveToNext()
	{
		if (_depth == Depth.DSQResponse && _atVirtualAttribute)
		{
			return false;
		}
		if (_depth != Depth.RDV || RowCount == 0)
		{
			return false;
		}
		if (RowCount > _rowIndex + 1)
		{
			_rowIndex++;
			if (_dsManager._groupInfo != null)
			{
				if (IsRowNewGroup(_dsManager._groupInfo, _dsManager._groupName))
				{
					_groupIndex++;
					_groupIndex2 = 1;
				}
				else if (IsRowNewGroup(_dsManager._groupInfo2, _dsManager._groupName2))
				{
					_groupIndex2++;
				}
			}
			return true;
		}
		return false;
	}

	public override bool MoveToPrevious()
	{
		if (_depth == Depth.DSQResponse && _atVirtualAttribute)
		{
			return false;
		}
		if (_depth != Depth.RDV || _rowIndex < 1)
		{
			return false;
		}
		_groupIndex = 1;
		_groupIndex2 = 1;
		_rowIndex--;
		return true;
	}

	public override bool MoveToFirstChild()
	{
		if (_depth == Depth.Root)
		{
			_depth++;
			return true;
		}
		if (_depth == Depth.DSQResponse)
		{
			if (_atVirtualAttribute)
			{
				return false;
			}
			_depth++;
			return true;
		}
		if (_depth == Depth.RDR)
		{
			if (RowCount == 0)
			{
				return false;
			}
			_depth = Depth.RDV;
			_rowIndex = 0;
			_groupIndex = 1;
			_groupIndex2 = 1;
			return true;
		}
		if (_depth == Depth.RDV)
		{
			return false;
		}
		return false;
	}

	public override bool MoveToParent()
	{
		if (_depth == Depth.Root)
		{
			return false;
		}
		if (_depth == Depth.DSQResponse && _atVirtualAttribute)
		{
			_atVirtualAttribute = false;
			return true;
		}
		_depth--;
		_attrIndex = 0;
		return true;
	}

	public override bool MoveTo(XPathNavigator targetNavigator)
	{
		if (targetNavigator is SPListNavigator sPListNavigator)
		{
			_depth = sPListNavigator._depth;
			_attrIndex = sPListNavigator._attrIndex;
			_atVirtualAttribute = sPListNavigator._atVirtualAttribute;
			_rowIndex = sPListNavigator._rowIndex;
			_groupIndex = sPListNavigator._groupIndex;
			_groupIndex2 = sPListNavigator._groupIndex2;
			_attributeNames = sPListNavigator._attributeNames;
			return true;
		}
		return false;
	}

	public override bool MoveToAttribute(string localName, string namespaceURI)
	{
		if (_depth == Depth.RDV)
		{
			SchemaFieldInfo schemaFieldInfo = (SchemaFieldInfo)_attributeNames[localName];
			if (schemaFieldInfo != null)
			{
				_dsManager._fieldInfo = schemaFieldInfo;
				_depth = Depth.Attributes;
				_attrIndex = schemaFieldInfo.schemaIndex;
				return true;
			}
			return false;
		}
		if (_depth == Depth.RDR)
		{
			_dsManager._resourceMode = VirtualAttributeMode.None;
			if (string.Compare(localName, 0, "resource.", 0, RESOURCEDOTLENGTH, StringComparison.Ordinal) == 0)
			{
				string text = localName.Substring(RESOURCEDOTLENGTH);
				int num = text.IndexOf('.');
				if (num <= 0)
				{
					return false;
				}
				_dsManager._localizeString = text.Substring(num + 1);
				_dsManager._localizeResource = text.Substring(0, num);
				_dsManager._resourceMode = VirtualAttributeMode.Resource;
			}
			else if (string.Compare(localName, 0, "value.", 0, VALUEDOTLENGTH, StringComparison.Ordinal) == 0)
			{
				string text2 = localName.Substring(VALUEDOTLENGTH);
				int num2 = text2.IndexOf('.');
				if (num2 <= 0)
				{
					return false;
				}
				_dsManager._localizeString = text2.Substring(num2 + 1);
				_dsManager._localizeResource = text2.Substring(0, num2);
				_dsManager._resourceMode = VirtualAttributeMode.Value;
			}
			else if (string.Compare(localName, 0, "filter.", 0, FILTERDOTLENGTH, StringComparison.Ordinal) == 0)
			{
				_dsManager._resourceMode = VirtualAttributeMode.Filter;
			}
			else
			{
				_dsManager._localizeString = localName;
				_dsManager._localizeResource = "wss";
				_dsManager._resourceMode = VirtualAttributeMode.Resource;
			}
			return true;
		}
		if (_depth == Depth.DSQResponse)
		{
			if (_atVirtualAttribute)
			{
				return false;
			}
			return MoveToVirtualAttribute(localName);
		}
		return base.MoveToAttribute(localName, namespaceURI);
	}

	public override bool MoveToId(string theId)
	{
		return false;
	}

	public override void MoveToRoot()
	{
		_depth = Depth.Root;
		_rowIndex = 0;
		_groupIndex = 1;
		_groupIndex2 = 1;
		_attrIndex = 0;
		_atVirtualAttribute = false;
	}

	public override bool IsSamePosition(XPathNavigator targetNavigator)
	{
		if (!(targetNavigator is SPListNavigator sPListNavigator))
		{
			return false;
		}
		if (sPListNavigator._depth == _depth)
		{
			if (sPListNavigator._depth < Depth.RDV && sPListNavigator._atVirtualAttribute == _atVirtualAttribute && sPListNavigator._attrIndex == _attrIndex)
			{
				return true;
			}
			if (sPListNavigator._rowIndex == _rowIndex)
			{
				if (sPListNavigator._depth == Depth.RDV)
				{
					return true;
				}
				if (((SchemaFieldInfo)sPListNavigator._attributeNames[sPListNavigator._attrIndex]).fieldName == ((SchemaFieldInfo)_attributeNames[_attrIndex]).fieldName)
				{
					return true;
				}
			}
		}
		return false;
	}

	private string GetVirtualAttributeValue()
	{
		if (_attrIndex == 0)
		{
			if (string.IsNullOrEmpty(_dsManager._viewStyleId))
			{
				return string.Empty;
			}
			return _dsManager._viewStyleId;
		}
		if (_attrIndex == 1)
		{
			if (string.IsNullOrEmpty(_dsManager._baseViewId))
			{
				return string.Empty;
			}
			return _dsManager._baseViewId;
		}
		if (_attrIndex == 2)
		{
			if (string.IsNullOrEmpty(_dsManager._templateType))
			{
				return string.Empty;
			}
			return _dsManager._templateType;
		}
		if (_attrIndex == 3)
		{
			if (string.IsNullOrEmpty(_dsManager._rowLimit))
			{
				return string.Empty;
			}
			return _dsManager._rowLimit;
		}
		return string.Empty;
	}

	private string GetVirtualAttributeName()
	{
		if (_attrIndex == 0)
		{
			return "ViewStyleID";
		}
		if (_attrIndex == 1)
		{
			return "BaseViewID";
		}
		if (_attrIndex == 2)
		{
			return "TemplateType";
		}
		if (_attrIndex == 3)
		{
			return "RowLimit";
		}
		return string.Empty;
	}

	private string GetVirtualAttribute(string localName)
	{
		if (string.Equals(localName, "ViewStyleID"))
		{
			if (string.IsNullOrEmpty(_dsManager._viewStyleId))
			{
				return string.Empty;
			}
			return _dsManager._viewStyleId;
		}
		if (string.Equals(localName, "BaseViewID"))
		{
			if (string.IsNullOrEmpty(_dsManager._baseViewId))
			{
				return string.Empty;
			}
			return _dsManager._baseViewId;
		}
		if (string.Equals(localName, "TemplateType"))
		{
			if (string.IsNullOrEmpty(_dsManager._templateType))
			{
				return string.Empty;
			}
			return _dsManager._templateType;
		}
		if (string.Equals(localName, "RowLimit"))
		{
			if (string.IsNullOrEmpty(_dsManager._rowLimit))
			{
				return string.Empty;
			}
			return _dsManager._rowLimit;
		}
		return string.Empty;
	}

	private bool MoveToVirtualAttribute(string localName)
	{
		if (string.Equals(localName, "ViewStyleID"))
		{
			_atVirtualAttribute = true;
			_attrIndex = 0;
			return true;
		}
		if (string.Equals(localName, "BaseViewID"))
		{
			_atVirtualAttribute = true;
			_attrIndex = 1;
			return true;
		}
		if (string.Equals(localName, "TemplateType"))
		{
			_atVirtualAttribute = true;
			_attrIndex = 2;
			return true;
		}
		if (string.Equals(localName, "RowLimit"))
		{
			_atVirtualAttribute = true;
			_attrIndex = 3;
			return true;
		}
		return false;
	}
}
