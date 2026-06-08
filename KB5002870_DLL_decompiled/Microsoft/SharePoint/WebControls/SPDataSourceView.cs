using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDataSourceView : DataSourceView
{
	private enum SearchAttempt
	{
		None,
		Upscoped,
		RecursiveView,
		RespectView,
		ForceNoResults
	}

	private class InlineSearchState
	{
		internal SearchAttempt SearchAttempt;

		internal bool DoneSearching;

		internal string RawIDs;

		internal List<string> SearchIDs;

		internal List<string> PagedSearchIDs;

		internal string FirstID;

		internal string LastID;

		internal SPViewScope NewScope;

		internal bool MoreItemsAvailable;

		internal bool ShouldUpscope;

		internal InlineSearchState()
		{
		}
	}

	private string selectCommand;

	private string insertCommand;

	private string deleteCommand;

	private string updateCommand;

	private ParameterCollection deleteParameters;

	private ParameterCollection insertParameters;

	private ParameterCollection selectParameters;

	private ParameterCollection updateParameters;

	private SPList curList;

	private SPWeb curWeb;

	private SPListItem curListItem;

	private SPListItemCollection curListItems;

	private SPContext curItemContext;

	internal DataFormWebPart dfwp;

	internal static readonly string siteCollectionSymbol = "{sitecollectionroot}";

	internal static readonly string AutoHostedBillingResourceBarControlId = "AutohostedLicensingListHeaderControl";

	internal static readonly string searchControlId = "ListSearchInputBox";

	internal static readonly string whereClause = "WHERE";

	private static int DebugDelay = 0;

	private IDataSource dataSourceOwner;

	private SPDataSourceMode dataSourceMode;

	private Dictionary<string, string> selectParametersDictionary;

	private Dictionary<string, string> updateParametersDictionary;

	private Dictionary<string, string> insertParametersDictionary;

	private Dictionary<string, string> deleteParametersDictionary;

	private int _listItemId = -1;

	private bool useInternalName;

	private bool useServerDataFormat;

	private PropertyDescriptorCollection propertyDescriptorCache;

	private bool includeHidden;

	private bool recurrenceRowset;

	private SPViewScope scope;

	private bool includeRootFolder;

	private int? meetingInstanceId;

	private DelegateControl searchAdapter;

	private int totalNumberOfRows;

	private Hashtable previousSelectResults = new Hashtable();

	private bool bWebFromList;

	protected IDataSource DataSourceOwner => dataSourceOwner;

	public SPDataSourceMode DataSourceMode
	{
		get
		{
			return dataSourceMode;
		}
		set
		{
			dataSourceMode = value;
		}
	}

	internal bool DataViewRender { get; set; }

	public string SelectCommand
	{
		get
		{
			return selectCommand;
		}
		set
		{
			selectCommand = value;
		}
	}

	public string UpdateCommand
	{
		get
		{
			return updateCommand;
		}
		set
		{
			updateCommand = value;
		}
	}

	public string InsertCommand
	{
		get
		{
			return insertCommand;
		}
		set
		{
			insertCommand = value;
		}
	}

	public string DeleteCommand
	{
		get
		{
			return deleteCommand;
		}
		set
		{
			deleteCommand = value;
		}
	}

	public ParameterCollection SelectParameters
	{
		get
		{
			if (selectParameters == null)
			{
				selectParameters = new ParameterCollection();
			}
			return selectParameters;
		}
	}

	[DefaultValue(null)]
	public ParameterCollection UpdateParameters
	{
		get
		{
			if (updateParameters == null)
			{
				updateParameters = new ParameterCollection();
			}
			return updateParameters;
		}
	}

	[DefaultValue(null)]
	public ParameterCollection DeleteParameters
	{
		get
		{
			if (deleteParameters == null)
			{
				deleteParameters = new ParameterCollection();
			}
			return deleteParameters;
		}
	}

	[DefaultValue(null)]
	public ParameterCollection InsertParameters
	{
		get
		{
			if (insertParameters == null)
			{
				insertParameters = new ParameterCollection();
			}
			return insertParameters;
		}
	}

	public Dictionary<string, string> SelectParametersDictionary
	{
		get
		{
			if (selectParametersDictionary == null)
			{
				selectParametersDictionary = CreateParameterDictionary(SelectParameters);
			}
			return selectParametersDictionary;
		}
	}

	public Dictionary<string, string> UpdateParametersDictionary
	{
		get
		{
			if (updateParametersDictionary == null)
			{
				updateParametersDictionary = CreateParameterDictionary(UpdateParameters);
			}
			return updateParametersDictionary;
		}
	}

	public Dictionary<string, string> InsertParametersDictionary
	{
		get
		{
			if (insertParametersDictionary == null)
			{
				insertParametersDictionary = CreateParameterDictionary(InsertParameters);
			}
			return insertParametersDictionary;
		}
	}

	public Dictionary<string, string> DeleteParametersDictionary
	{
		get
		{
			if (deleteParametersDictionary == null)
			{
				deleteParametersDictionary = CreateParameterDictionary(DeleteParameters);
			}
			return deleteParametersDictionary;
		}
	}

	public override bool CanDelete
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanInsert
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanSort
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanPage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanRetrieveTotalRowCount
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public override bool CanUpdate
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public Guid ListGuid
	{
		get
		{
			Guid result = Guid.Empty;
			if (curList != null)
			{
				return curList.ID;
			}
			selectParametersDictionary = null;
			SPWeb createdWeb = null;
			if (GetListAndListItemFromParameters(SelectParametersDictionary, out createdWeb, out var list, out var _, bDefaultToContext: false) && list != null)
			{
				result = list.ID;
			}
			createdWeb?.Close();
			return result;
		}
	}

	internal int ListItemCount => totalNumberOfRows;

	internal SPListItem ListItem
	{
		get
		{
			selectParametersDictionary = null;
			SPWeb createdWeb = null;
			if (GetListAndListItemFromParameters(SelectParametersDictionary, out createdWeb, out var list, out var listItem, bDefaultToContext: true) && listItem != null)
			{
				curListItem = listItem;
				return listItem;
			}
			listItem = null;
			SPQuery sPQuery = new SPQuery();
			string formattedViewFields = "";
			string formattedQuery = "";
			string formattedMethod = "";
			string formattedList = "";
			string formattedWeb = "";
			string joins = string.Empty;
			string projectedFields = string.Empty;
			uint nRowLimit = 0u;
			string[] fieldList = null;
			SortedList<string, object> queryParameters = new SortedList<string, object>();
			DataSourceSelectArguments selectArguments = new DataSourceSelectArguments();
			GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out formattedMethod, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out joins, out projectedFields, queryParameters, selectArguments, null);
			sPQuery.RowLimit = 1u;
			sPQuery.Query = formattedQuery;
			sPQuery.Method = formattedMethod;
			SPListItemCollection items = list.GetItems(sPQuery);
			if (list.HasExternalDataSource || items.Count > 0)
			{
				listItem = (SPListItem)items.ItemAtIndex(0);
			}
			_listItemId = listItem?.ID ?? 0;
			createdWeb?.Close();
			curListItem = listItem;
			return listItem;
		}
	}

	internal SPListItemCollection ListItems
	{
		get
		{
			return curListItems;
		}
		set
		{
			curListItems = value;
		}
	}

	internal SPContext ItemContext
	{
		set
		{
			curItemContext = value;
			if (curListItem == null && curItemContext.ListItem != null)
			{
				curListItem = curItemContext.ListItem;
			}
		}
	}

	internal int ListItemID
	{
		get
		{
			if (_listItemId == -1)
			{
				if (DataSourceMode != SPDataSourceMode.ListItem)
				{
					_listItemId = 0;
				}
				else
				{
					selectParametersDictionary = null;
					SPWeb createdWeb = null;
					if (GetListAndListItemFromParameters(SelectParametersDictionary, out createdWeb, out var list, out var listItem, bDefaultToContext: true) && listItem != null)
					{
						_listItemId = listItem.ID;
					}
					else
					{
						listItem = null;
						SPQuery sPQuery = new SPQuery();
						sPQuery.RowLimit = 1u;
						SPListItemCollection items = list.GetItems(sPQuery);
						if (!list.HasExternalDataSource && items.Count > 0)
						{
							listItem = items[0];
						}
						_listItemId = listItem?.ID ?? 0;
					}
					createdWeb?.Close();
				}
			}
			return _listItemId;
		}
	}

	public string WebURL
	{
		get
		{
			selectParametersDictionary = null;
			GetContextInfoFromParameter(SelectParametersDictionary, out var _, out var webUrl, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
			return webUrl;
		}
	}

	public SPWeb Web
	{
		get
		{
			selectParametersDictionary = null;
			GetContextInfoFromParameter(SelectParametersDictionary, out var webId, out var webUrl, out var _, out var _, out var _, out var _, out var _, out var _, out var _);
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (curWeb != null && (context == null || curWeb != context.Web))
			{
				curWeb.Close();
			}
			curWeb = GetWeb(context, webId, webUrl);
			return curWeb;
		}
	}

	[DefaultValue(false)]
	public bool UseInternalName
	{
		get
		{
			return useInternalName;
		}
		set
		{
			useInternalName = value;
		}
	}

	[DefaultValue(false)]
	public bool UseServerDataFormat
	{
		get
		{
			return useServerDataFormat;
		}
		set
		{
			useServerDataFormat = value;
		}
	}

	internal bool IsResultItemSchemaHomogeneous
	{
		get
		{
			if (DataSourceMode == SPDataSourceMode.List || DataSourceMode == SPDataSourceMode.ListItem || DataSourceMode == SPDataSourceMode.ListOfLists || DataSourceMode == SPDataSourceMode.Webs)
			{
				return true;
			}
			return false;
		}
	}

	internal PropertyDescriptorCollection PropertyDescriptorCache
	{
		get
		{
			return propertyDescriptorCache;
		}
		set
		{
			if (!IsResultItemSchemaHomogeneous)
			{
				throw new InvalidOperationException(SPResource.GetString("CannotCacheSchemaWhenHeterogeneous"));
			}
			propertyDescriptorCache = value;
		}
	}

	[DefaultValue(false)]
	public bool IncludeHidden
	{
		get
		{
			return includeHidden;
		}
		set
		{
			includeHidden = value;
		}
	}

	[DefaultValue(false)]
	public bool RecurrenceRowset
	{
		get
		{
			return recurrenceRowset;
		}
		set
		{
			recurrenceRowset = value;
		}
	}

	[DefaultValue(SPViewScope.Default)]
	public SPViewScope Scope
	{
		get
		{
			return scope;
		}
		set
		{
			scope = value;
		}
	}

	[DefaultValue(false)]
	public bool IncludeRootFolder
	{
		get
		{
			return includeRootFolder;
		}
		set
		{
			includeRootFolder = value;
		}
	}

	public SPList List
	{
		get
		{
			if (curList == null && HttpContext.Current != null)
			{
				SPContext context = SPContext.GetContext(HttpContext.Current);
				GetContextInfoFromParameter(SelectParametersDictionary, out var webId, out var webUrl, out var listId, out var listName, out var _, out var _, out var _, out var _, out var _);
				if (curWeb != null && (context == null || curWeb != context.Web))
				{
					curWeb.Close();
				}
				curWeb = GetWeb(context, webId, webUrl);
				curList = GetList(context, curWeb, listId, listName);
			}
			return curList;
		}
		set
		{
			curList = value;
		}
	}

	internal int? MeetingInstanceId
	{
		get
		{
			return meetingInstanceId;
		}
		set
		{
			meetingInstanceId = value;
		}
	}

	internal DelegateControl SearchAdapter
	{
		get
		{
			return searchAdapter;
		}
		set
		{
			searchAdapter = value;
		}
	}

	internal void ResetListItemID()
	{
		_listItemId = -1;
		curListItem = null;
	}

	public SPDataSourceView(IDataSource dataSourceOwner, string viewName)
		: base(dataSourceOwner, viewName)
	{
		this.dataSourceOwner = dataSourceOwner;
	}

	public IEnumerable Select(DataSourceSelectArguments arguments)
	{
		return ExecuteSelect(arguments);
	}

	private static string ReadInnerXmlHelper(string element)
	{
		string text = null;
		using StringReader input = new StringReader(element);
		using XmlTextReader xmlTextReader = new XmlTextReader(input);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.Read();
		return xmlTextReader.ReadInnerXml();
	}

	private static string InsertIntoClause(string fullQuery, string newClause)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!string.IsNullOrWhiteSpace(fullQuery))
		{
			string s = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", new object[2] { "A12CEDD8-0048-4D87-B5B9-959E7794DB60", fullQuery });
			using StringReader input = new StringReader(s);
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.Read();
			xmlTextReader.Read();
			bool flag2 = false;
			while (!flag2)
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && string.Equals(whereClause, xmlTextReader.LocalName, StringComparison.OrdinalIgnoreCase))
				{
					string localName = xmlTextReader.LocalName;
					string text = string.Format(CultureInfo.InvariantCulture, "</{0}", new object[1] { localName });
					bool isEmptyElement = xmlTextReader.IsEmptyElement;
					string text2 = xmlTextReader.ReadOuterXml();
					if (!isEmptyElement)
					{
						string text3 = ReadInnerXmlHelper(text2);
						string text4 = text2.Substring(0, text2.LastIndexOf(text, StringComparison.OrdinalIgnoreCase));
						int num = text4.Length - text3.Length;
						stringBuilder.Append(text2.Substring(0, num));
						stringBuilder.Append("<And>");
						stringBuilder.Append(text3);
						stringBuilder.Append(newClause);
						stringBuilder.Append("</And>");
						stringBuilder.Append(text2.Substring(num + text3.Length));
					}
					else
					{
						int num2 = text2.LastIndexOf(text, StringComparison.OrdinalIgnoreCase);
						if (num2 != -1)
						{
							stringBuilder.AppendFormat("{0}{1}{2}", stringBuilder.Append(text2.Substring(0, num2)), newClause, text2.Substring(num2));
						}
						else
						{
							num2 = text2.LastIndexOf("/>", StringComparison.OrdinalIgnoreCase);
							stringBuilder.AppendFormat("{0}>{1}{2}", stringBuilder.Append(text2.Substring(0, num2)), newClause, text);
						}
					}
					flag = true;
				}
				else
				{
					stringBuilder.Append(xmlTextReader.ReadOuterXml());
				}
				if (xmlTextReader.LocalName == "A12CEDD8-0048-4D87-B5B9-959E7794DB60" || xmlTextReader.EOF)
				{
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			stringBuilder.AppendFormat("<Where>{0}</Where>", newClause);
		}
		return stringBuilder.ToString();
	}

	private void GetSearchIDs(ref InlineSearchState iss)
	{
		DelegateControl delegateControl = new DelegateControl();
		delegateControl.ControlId = searchControlId;
		delegateControl.CreateChildControlsInternal();
		delegateControl.CallFormSaveForChildren(this);
		if (SelectParametersDictionary.TryGetValue(SPInlineSearch.SearchIDsParameter, out var value))
		{
			iss.RawIDs = value;
		}
		else
		{
			iss.RawIDs = null;
		}
	}

	private SPViewScope ModifyScope(SPQuery query, ref InlineSearchState iss)
	{
		SPViewScope result = Scope;
		string rawIDs = iss.RawIDs;
		if (!string.IsNullOrWhiteSpace(rawIDs))
		{
			if (iss.ShouldUpscope)
			{
				iss.SearchAttempt = SearchAttempt.Upscoped;
			}
			bool flag = string.Equals(rawIDs, SPInlineSearch.NoResults, StringComparison.OrdinalIgnoreCase);
			if (iss.SearchAttempt == SearchAttempt.None)
			{
				iss.SearchAttempt = SearchAttempt.RecursiveView;
			}
			if (!flag && (iss.SearchAttempt == SearchAttempt.Upscoped || iss.SearchAttempt == SearchAttempt.RecursiveView))
			{
				result = SPViewScope.RecursiveAll;
				if (iss.SearchAttempt == SearchAttempt.Upscoped)
				{
					query.Folder = null;
				}
			}
		}
		return result;
	}

	private SPViewScope ModifyScopeForInlineSearch(SPQuery query, ref InlineSearchState iss)
	{
		SPViewScope result = Scope;
		try
		{
			if (iss.SearchAttempt != SearchAttempt.ForceNoResults)
			{
				result = ModifyScope(query, ref iss);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(889243u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Error when updating query for search: " + ex.ToString());
		}
		return result;
	}

	private static bool FieldSkippedForMultFilter(SPField field)
	{
		Guid guid = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
		Guid guid2 = new Guid("333B1BC2-0532-4872-96F1-BBBDEAD35A56");
		if ((field.TypeAsString == "TaxonomyFieldType" || field.TypeAsString == "TaxonomyFieldTypeMulti") && field.Id != guid)
		{
			return field.Id != guid2;
		}
		return false;
	}

	internal static XmlElement ModifyQueryForMultipleFilters(SPList list, string query, Dictionary<string, FilterOperation> fos)
	{
		return ModifyQueryForMultipleFilters(list, query, fos, allowMultipleValueFilterForTaxonomyFields: false);
	}

	internal static XmlElement ModifyQueryForMultipleFilters(SPList list, string query, Dictionary<string, FilterOperation> fos, bool allowMultipleValueFilterForTaxonomyFields)
	{
		bool flag = false;
		int num = 0;
		foreach (string key in fos.Keys)
		{
			SPField field = list.Fields.GetField(key);
			if (allowMultipleValueFilterForTaxonomyFields || !FieldSkippedForMultFilter(field))
			{
				num++;
				FilterOperation filterOperation = fos[key];
				if (filterOperation.IsMultipleFilter)
				{
					flag = true;
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(query)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlDocument.NameTable);
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNode xmlNode = documentElement.SelectSingleNode("Query", nsmgr);
		if (xmlNode == null)
		{
			xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "", "Query", "");
			xmlNode = documentElement.AppendChild(xmlNode);
		}
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("Where", nsmgr);
		if (xmlNode2 == null)
		{
			xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Where", "");
			xmlNode2 = xmlNode.AppendChild(xmlNode2);
		}
		bool flag2 = num > 1;
		XmlNode firstChild = xmlNode2.FirstChild;
		if (firstChild != null)
		{
			XmlNode newChild = firstChild;
			firstChild = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
			newChild = firstChild.AppendChild(newChild);
			flag2 = true;
		}
		else
		{
			firstChild = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
		}
		foreach (string key2 in fos.Keys)
		{
			FilterOperation filterOperation2 = fos[key2];
			string valueString = filterOperation2.FilterValue;
			string fieldType = (filterOperation2.IsFieldLookupId ? "Integer" : null);
			bool isMultipleFilter = filterOperation2.IsMultipleFilter;
			SPField field2 = list.Fields.GetField(key2);
			if (!allowMultipleValueFilterForTaxonomyFields && FieldSkippedForMultFilter(field2))
			{
				continue;
			}
			string text = key2;
			if (!list.HasExternalDataSource)
			{
				text = ((field2.DisplayNameSrcField == null) ? key2 : field2.DisplayNameSrcField);
			}
			DataFormWebPart.GetValueStringAndFieldType(list, text, filterOperation2, ref valueString, ref fieldType, isMultipleFilter);
			if (firstChild.ChildNodes.Count == 2)
			{
				XmlNode newChild2 = firstChild;
				firstChild = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
				newChild2 = firstChild.AppendChild(newChild2);
			}
			XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Or", "");
			if (!isMultipleFilter)
			{
				xmlNode3 = firstChild;
			}
			List<string> list2 = SPFieldMultiColumnValue.ParseMultiColumnValue(valueString, SPGlobal.DelimiterType.Internal, bIncludeEmpty: true);
			if (list2.Count == 0 && string.IsNullOrEmpty(valueString))
			{
				list2.Add(valueString);
			}
			foreach (string item in list2)
			{
				if (xmlNode3.ChildNodes.Count == 2)
				{
					XmlNode newChild3 = xmlNode3;
					xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Or", "");
					newChild3 = xmlNode3.AppendChild(newChild3);
				}
				if (string.IsNullOrEmpty(item))
				{
					XmlNode newChild4 = xmlDocument.CreateNode(XmlNodeType.Element, "", "IsNull", "");
					newChild4 = xmlNode3.AppendChild(newChild4);
					XmlNode newChild5 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
					newChild5 = newChild4.AppendChild(newChild5);
					XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
					xmlAttribute.Value = text;
					newChild5.Attributes.SetNamedItem(xmlAttribute);
					continue;
				}
				XmlNode newChild6 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Eq", "");
				newChild6 = xmlNode3.AppendChild(newChild6);
				XmlNode newChild7 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
				newChild7 = newChild6.AppendChild(newChild7);
				XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Name");
				xmlAttribute2.Value = text;
				newChild7.Attributes.SetNamedItem(xmlAttribute2);
				XmlNode newChild8 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Value", "");
				newChild8 = newChild6.AppendChild(newChild8);
				xmlAttribute2 = xmlDocument.CreateAttribute("Type");
				xmlAttribute2.Value = fieldType;
				newChild8.Attributes.SetNamedItem(xmlAttribute2);
				XmlNode newChild9 = xmlDocument.CreateTextNode(item);
				newChild9 = newChild8.AppendChild(newChild9);
			}
			if (isMultipleFilter && !flag2)
			{
				firstChild = xmlNode3;
			}
			else if (isMultipleFilter && flag2)
			{
				xmlNode3 = firstChild.AppendChild(xmlNode3);
				flag2 = true;
			}
		}
		firstChild = xmlNode2.AppendChild(firstChild);
		return documentElement;
	}

	private void ModifyQueryForInlineSearch(SPQuery query, ref InlineSearchState iss)
	{
		iss.FirstID = null;
		iss.LastID = null;
		iss.MoreItemsAvailable = false;
		iss.PagedSearchIDs = null;
		iss.SearchIDs = null;
		bool flag = false;
		if (iss.SearchAttempt == SearchAttempt.None)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		ULS.SendTraceTag(7968608u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SearchQuery return RawIDs is " + iss.RawIDs);
		if (iss.SearchAttempt == SearchAttempt.ForceNoResults || string.CompareOrdinal(iss.RawIDs, SPInlineSearch.NoResults) == 0)
		{
			stringBuilder.Append("<Eq><FieldRef Name=\"ID\" /><Value Type=\"Counter\">-1</Value></Eq>");
		}
		else if (!string.IsNullOrEmpty(iss.RawIDs))
		{
			iss.SearchIDs = new List<string>(iss.RawIDs.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries));
			if (iss.SearchIDs.Count > 0)
			{
				int num = 0;
				int num2 = iss.SearchIDs.Count - 1;
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					flag = SPRequestParameterUtility.HasParameter(current.Request, "PagedPrev");
				}
				if (iss.SearchAttempt == SearchAttempt.Upscoped)
				{
					SPListItemCollectionPosition listItemCollectionPosition = query.ListItemCollectionPosition;
					if (listItemCollectionPosition != null)
					{
						ListDictionary pagingDict = listItemCollectionPosition.PagingDict;
						if (pagingDict != null && pagingDict.Contains("p_ID"))
						{
							string text = pagingDict["p_ID"] as string;
							if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "0", StringComparison.Ordinal))
							{
								int num3 = 0;
								foreach (string searchID in iss.SearchIDs)
								{
									if (string.Equals(searchID, text, StringComparison.Ordinal))
									{
										num = num3 + ((!flag) ? 1 : 0);
										break;
									}
									num3++;
								}
								if (num > iss.SearchIDs.Count)
								{
									num = 0;
								}
							}
						}
					}
					if (!flag)
					{
						num2 = (int)Math.Min(num + query.RowLimit - 1, iss.SearchIDs.Count - 1);
					}
					else
					{
						num2 = Math.Max(num - 1, 0);
						num = (int)Math.Max(0L, num2 - query.RowLimit + 1);
					}
					if (num2 < num)
					{
						num2 = ((num == int.MaxValue) ? num : (num + 1));
					}
				}
				int num4 = -1;
				int num5 = -1;
				stringBuilder.Append("<In><FieldRef Name=\"ID\" /><Values>");
				iss.PagedSearchIDs = new List<string>(num2 - num + 1);
				for (int i = num; i <= num2; i++)
				{
					string text2 = iss.SearchIDs[i];
					if (int.TryParse(text2, out var result))
					{
						stringBuilder.AppendFormat("<Value Type=\"Counter\">{0}</Value>", text2);
						if (result < num4 || num4 == -1)
						{
							num4 = result;
						}
						if (result > num5 || num5 == -1)
						{
							num5 = result;
						}
						iss.PagedSearchIDs.Add(text2);
					}
					else
					{
						result = 0;
					}
				}
				stringBuilder.Append("</Values></In>");
				if (iss.SearchAttempt == SearchAttempt.Upscoped)
				{
					string text3 = null;
					if (!flag && num4 != -1)
					{
						iss.MoreItemsAvailable = num2 != iss.SearchIDs.Count - 1;
						text3 = "Paged=TRUE&p_ID=" + (num4 - 1).ToString(CultureInfo.InvariantCulture);
					}
					else if (flag && num5 != -1)
					{
						iss.MoreItemsAvailable = num != iss.SearchIDs.Count - 1;
						text3 = "Paged=TRUE&p_SortBehavior=0&p_ID=" + (num5 + 1).ToString(CultureInfo.InvariantCulture);
					}
					if (text3 != null)
					{
						query.ListItemCollectionPosition = new SPListItemCollectionPosition(text3);
					}
					iss.FirstID = iss.SearchIDs[num];
					iss.LastID = iss.SearchIDs[num2];
				}
			}
		}
		string text4 = stringBuilder.ToString();
		string query2 = query.Query;
		string text5 = query2;
		if (!string.IsNullOrEmpty(text4))
		{
			text5 = InsertIntoClause(query2, text4);
		}
		if (text5 != query2)
		{
			ULS.SendTraceTag(7968609u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Updating List Query For List search. New Query is " + text5);
			query.Query = text5;
		}
	}

	internal IEnumerable ExecuteSelect(DataSourceSelectArguments selectArguments, string aggregateString, bool wantReturn, BaseXsltListWebPart webpart, out SPListItem listItem, out SPListItemCollection listItems, out string[] fieldList)
	{
		listItem = null;
		listItems = null;
		fieldList = null;
		InlineSearchState iss = new InlineSearchState();
		iss.SearchAttempt = SearchAttempt.None;
		string value = "";
		SPContext context = SPContext.GetContext(HttpContext.Current);
		SPList sPList = null;
		SPWeb sPWeb = null;
		selectParametersDictionary = null;
		GetContextInfoFromParameter(SelectParametersDictionary, out var webId, out var webUrl, out var listId, out var listName, out var listItemGuid, out var listItemId, out var folderId, out var rootFolder, out var queryParameters);
		try
		{
			if (DataSourceMode == SPDataSourceMode.List)
			{
				sPWeb = GetWeb(context, webId, webUrl);
				if (curList == null)
				{
					curList = GetList(context, sPWeb, listId, listName);
				}
				sPList = curList;
				SPFolder sPFolder = null;
				if (folderId != Guid.Empty)
				{
					sPFolder = sPList.Folders[folderId].Folder;
				}
				else if (!SPResourcePath.IsNullOrEmpty(rootFolder))
				{
					sPFolder = new SPFolder(sPWeb, rootFolder, bServerRel: true, Guid.Empty);
				}
				if (sPFolder != null && sPFolder.ParentWeb != null && !string.IsNullOrEmpty(sPFolder.ParentWeb.Url))
				{
					value = SPUrlUtility.CombineUrl(sPFolder.ParentWeb.Url, sPFolder.Url);
					selectParametersDictionary.Add(SPInlineSearch.FolderUrl, value);
				}
			}
		}
		catch (Exception)
		{
		}
		GetSearchIDs(ref iss);
		if (SelectParametersDictionary.TryGetValue(SPInlineSearch.IsUpscoped, out var value2))
		{
			iss.ShouldUpscope = string.Equals("true", value2, StringComparison.OrdinalIgnoreCase);
		}
		XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
		bool flag = xsltListViewWebPart?.ShouldRenderAsParentHierarchy ?? false;
		HierarchyIntrinsicFields hierarchyIntrinsicFields = xsltListViewWebPart?._hierarchyFields;
		if (flag && SelectParametersDictionary.ContainsKey(SPInlineSearch.SearchIDsParameter))
		{
			flag = false;
			xsltListViewWebPart.OverrideShouldRenderAsParentHierarchy(val: false);
		}
		EventArgs arguments = new EventArgs();
		((SPDataSource)DataSourceOwner).OnSelecting(arguments);
		propertyDescriptorCache = null;
		Parameter pageParam = null;
		Parameter prevPageParam = null;
		Parameter rowCountParam = null;
		string currentPage = null;
		uint num = 0u;
		if (selectArguments.StartRowIndex == 0 && selectArguments.MaximumRows == 0 && DataSourceMode == SPDataSourceMode.List)
		{
			GetPagingInfoFromSelectParameter(out var startRow, out var maxRows, out currentPage, out pageParam, out prevPageParam, out rowCountParam);
			if (pageParam != null && currentPage != null)
			{
				int? num2 = null;
				if (HttpContext.Current != null && HttpContext.Current.Request != null)
				{
					num2 = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "FirstRow");
				}
				if (!flag && num2.HasValue && num2.Value > 0)
				{
					startRow = 0;
					maxRows = int.MaxValue;
				}
				else
				{
					startRow = ((startRow > 0) ? (startRow - 1) : 0);
				}
				selectArguments.StartRowIndex = startRow;
				selectArguments.MaximumRows = maxRows;
			}
			else if (maxRows > 0)
			{
				num = Convert.ToUInt32(maxRows);
			}
		}
		if (flag)
		{
			selectArguments.StartRowIndex = 0;
			selectArguments.MaximumRows = int.MaxValue;
		}
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append(selectArguments.MaximumRows.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append('_');
		stringBuilder.Append(selectArguments.RetrieveTotalRowCount.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(selectArguments.SortExpression))
		{
			stringBuilder.Append(selectArguments.SortExpression);
		}
		stringBuilder.Append('_');
		stringBuilder.Append(selectArguments.StartRowIndex.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append('_');
		stringBuilder.Append(selectArguments.TotalRowCount.ToString(CultureInfo.InvariantCulture));
		selectParametersDictionary = null;
		GetContextInfoFromParameter(SelectParametersDictionary, out webId, out webUrl, out listId, out listName, out listItemGuid, out listItemId, out folderId, out rootFolder, out queryParameters);
		if (!string.IsNullOrEmpty(value))
		{
			selectParametersDictionary.Add(SPInlineSearch.FolderUrl, value);
		}
		stringBuilder.Append('_');
		stringBuilder.Append(webId.ToString());
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(webUrl))
		{
			stringBuilder.Append(webUrl);
		}
		stringBuilder.Append('_');
		stringBuilder.Append(listId.ToString());
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(listName))
		{
			stringBuilder.Append(listName);
		}
		stringBuilder.Append('_');
		stringBuilder.Append(listItemGuid.ToString());
		stringBuilder.Append('_');
		stringBuilder.Append(listItemId);
		stringBuilder.Append('_');
		stringBuilder.Append(folderId.ToString());
		stringBuilder.Append('_');
		if (!string.IsNullOrEmpty(SelectCommand))
		{
			stringBuilder.Append(SelectCommand);
		}
		stringBuilder.Append('_');
		foreach (KeyValuePair<string, object> item in queryParameters)
		{
			if (item.Value != null)
			{
				stringBuilder.Append('_');
				stringBuilder.Append(item.Value.ToString());
			}
		}
		string text = stringBuilder.ToString();
		string key = text + "_TotalRowCount";
		string key2 = text + "_PageParam";
		if (previousSelectResults[text] != null && wantReturn)
		{
			IEnumerable result = (IEnumerable)previousSelectResults[text];
			if (selectArguments.RetrieveTotalRowCount)
			{
				selectArguments.TotalRowCount = (int)previousSelectResults[key];
			}
			if (pageParam != null)
			{
				pageParam.DefaultValue = (string)previousSelectResults[key2];
			}
			return result;
		}
		IEnumerable enumerable = null;
		try
		{
			sPWeb = GetWeb(context, webId, webUrl);
			totalNumberOfRows = 0;
			string formattedViewFields = "";
			string formattedQuery = "";
			string formattedMethod = "";
			string formattedList = "";
			string formattedWeb = "";
			string joins = string.Empty;
			string projectedFields = string.Empty;
			uint nRowLimit = 0u;
			bool flag2 = xsltListViewWebPart?.InGridFullRender ?? false;
			bool flag3 = false;
			if (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC)
			{
				flag3 = true;
			}
			switch (DataSourceMode)
			{
			case SPDataSourceMode.List:
				iss.DoneSearching = false;
				while (!iss.DoneSearching)
				{
					if (DebugDelay != 0)
					{
						Thread.Sleep(DebugDelay);
					}
					iss.DoneSearching = true;
					iss.SearchIDs = null;
					iss.PagedSearchIDs = null;
					try
					{
						SPQuery sPQuery = new SPQuery();
						if (!wantReturn && sPWeb != null && sPWeb.Exists)
						{
							sPQuery.ViewFieldsOnly = true;
							if (flag2)
							{
								sPQuery.DatesInUtc = true;
								sPQuery.HasViewFields = true;
							}
							else
							{
								sPQuery.RenderForDataView = true;
								if (flag3)
								{
									sPQuery.DatesInUtc = true;
								}
								sPQuery.UseServerDataFormat = UseServerDataFormat;
							}
						}
						GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out formattedMethod, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out joins, out projectedFields, queryParameters, selectArguments, webpart);
						if (curList == null)
						{
							curList = GetList(context, sPWeb, listId, listName);
						}
						sPList = curList;
						sPQuery.Query = formattedQuery;
						sPQuery.Method = formattedMethod;
						sPQuery.ExpandUserField = true;
						if (!string.IsNullOrEmpty(formattedViewFields))
						{
							sPQuery.ViewFields = formattedViewFields;
						}
						if (!string.IsNullOrEmpty(aggregateString))
						{
							sPQuery.Aggregate = aggregateString;
						}
						if (folderId != Guid.Empty)
						{
							sPQuery.Folder = sPList.Folders[folderId].Folder;
						}
						else if (!SPResourcePath.IsNullOrEmpty(rootFolder))
						{
							sPQuery.Folder = new SPFolder(sPWeb, rootFolder, bServerRel: true, Guid.Empty);
						}
						if (MeetingInstanceId.HasValue)
						{
							sPQuery.MeetingInstanceId = MeetingInstanceId.Value;
						}
						if (!string.IsNullOrEmpty(joins))
						{
							sPQuery.Joins = joins;
						}
						if (!string.IsNullOrEmpty(projectedFields))
						{
							sPQuery.ProjectedFields = projectedFields;
						}
						iss.NewScope = ModifyScopeForInlineSearch(sPQuery, ref iss);
						if (iss.NewScope != SPViewScope.Default)
						{
							sPQuery.ViewAttributes = "Scope=\"" + iss.NewScope.ToString() + "\"";
						}
						bool flag4 = false;
						if (IncludeRootFolder)
						{
							if (List != null && List.BaseTemplate == SPListTemplateType.DiscussionBoard && !SPResourcePath.IsNullOrEmpty(rootFolder))
							{
								flag4 = true;
								RemoveOverrideFromQuery(sPQuery);
							}
							else
							{
								sPQuery.ViewAttributes += " IncludeRootFolder=\"TRUE\"";
							}
						}
						if (RecurrenceRowset)
						{
							sPQuery.ExpandRecurrence = true;
						}
						if (!string.IsNullOrEmpty(formattedViewFields))
						{
							sPQuery.ViewFields = formattedViewFields;
						}
						if (pageParam != null && currentPage != null)
						{
							sPQuery.RowLimit = Convert.ToUInt32(selectArguments.MaximumRows);
							SPListItemCollectionPosition listItemCollectionPosition = new SPListItemCollectionPosition(currentPage);
							sPQuery.ListItemCollectionPosition = listItemCollectionPosition;
						}
						else if (nRowLimit != 0)
						{
							sPQuery.RowLimit = nRowLimit;
						}
						else if (num != 0)
						{
							sPQuery.RowLimit = num;
						}
						if (webpart != null && webpart.RenderListDataParameters != null)
						{
							if (!string.IsNullOrWhiteSpace(webpart.RenderListDataParameters.Paging))
							{
								sPQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(webpart.RenderListDataParameters.Paging);
							}
							if (!string.IsNullOrWhiteSpace(webpart.RenderListDataParameters.FolderServerRelativeUrl))
							{
								sPQuery.Folder = sPList.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(webpart.RenderListDataParameters.FolderServerRelativeUrl));
							}
						}
						if (webpart != null && webpart.RenderListDataParameters != null && (webpart.RenderListDataParameters.RenderOptions & SPRenderListDataOptions.DisableAutoHyperlink) == SPRenderListDataOptions.DisableAutoHyperlink)
						{
							sPQuery.AutoHyperlink = false;
						}
						else
						{
							sPQuery.AutoHyperlink = true;
						}
						if (queryParameters.ContainsKey("ItemIdQuery"))
						{
							sPQuery.ItemIdQuery = true;
						}
						iss.FirstID = null;
						iss.LastID = null;
						iss.MoreItemsAvailable = false;
						if (webpart != null)
						{
							XmlElement xmlElement = null;
							xmlElement = ModifyQueryForMultipleFilters(sPList, "<View><Query>" + sPQuery.Query + "</Query></View>", webpart.FilterOperations, webpart.RenderListDataParameters != null && webpart.RenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields);
							if (xmlElement != null)
							{
								sPQuery.Query = xmlElement.FirstChild.InnerXml;
							}
							if (xsltListViewWebPart != null)
							{
								if (xsltListViewWebPart.IsModernUI)
								{
									sPQuery.AllowIncrementalResults = true;
								}
								sPQuery.EnableDynamicFieldIndexing = !flag;
							}
						}
						ModifyQueryForInlineSearch(sPQuery, ref iss);
						if (flag)
						{
							QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(sPQuery.ViewFields);
							if (!string.IsNullOrEmpty(sPQuery.Query))
							{
								XDocument xDocument = XDocument.Parse("<Query>" + sPQuery.Query + "</Query>");
								queryViewFieldsHandler.ViewFieldNames.AddRange(from xattr in xDocument.Descendants("OrderBy").Descendants("FieldRef").Attributes("Name")
									select xattr.Value);
								xDocument.Descendants("Where").Remove();
								bool flag5 = xsltListViewWebPart.FilterOperations.Values.Any((FilterOperation filterOperation) => filterOperation.IsFieldLookupId);
								if (xsltListViewWebPart == null || (xsltListViewWebPart.ConnectionFilters.Count == 0 && !flag5))
								{
									sPQuery.Query = xDocument.ToString();
								}
							}
							queryViewFieldsHandler.ViewFieldNames.AddRange(new string[3] { "ID", hierarchyIntrinsicFields.ParentID, hierarchyIntrinsicFields.Order });
							sPQuery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
							sPQuery.RowLimit = 2147483647u;
							sPWeb.Request.SetVar(SPAlternateUrl.ContextUri.ToString(), "IgnoreQString", "True");
						}
						listItems = sPList.GetItems(sPQuery);
						List.queryForHierarchy = sPQuery;
						if (pageParam != null && currentPage != null)
						{
							if (wantReturn)
							{
								enumerable = ConvertToIEnumerableWrappers(listItems, fieldList);
							}
							else
							{
								nRowLimit = (uint)listItems.Count;
							}
							if (iss.SearchAttempt == SearchAttempt.Upscoped && listItems != null && iss.PagedSearchIDs != null)
							{
								listItems.RequestedSearchIDs = iss.PagedSearchIDs;
								listItems.UpdateListItemPosition(iss.FirstID, iss.MoreItemsAvailable ? iss.LastID : null);
							}
							if (listItems.ListItemCollectionPosition != null)
							{
								pageParam.DefaultValue = listItems.ListItemCollectionPosition.PagingInfo;
							}
							else
							{
								pageParam.DefaultValue = string.Empty;
							}
							previousSelectResults[key2] = pageParam.DefaultValue;
							if (prevPageParam != null)
							{
								if (listItems.PreviousPage != null)
								{
									prevPageParam.DefaultValue = listItems.PreviousPage.PagingInfo;
								}
								else
								{
									prevPageParam.DefaultValue = string.Empty;
								}
							}
							if (rowCountParam != null)
							{
								rowCountParam.DefaultValue = listItems.RowCount;
							}
						}
						else
						{
							if (wantReturn)
							{
								enumerable = ConvertToIEnumerableWrappers(listItems, selectArguments.StartRowIndex, selectArguments.MaximumRows, fieldList);
							}
							if (selectArguments.RetrieveTotalRowCount)
							{
								totalNumberOfRows = listItems.Count;
							}
						}
						if (flag4)
						{
							SPQuery sPQuery2 = new SPQuery(sPQuery);
							string query = sPQuery.Query;
							sPQuery2.Query = DataFormWebPart.UpdateRootFolderQuery(query, rootFolder);
							sPQuery2.Folder = null;
							sPQuery2.ListItemCollectionPosition = null;
							sPQuery2.RowLimit = 1u;
							sPQuery2.QueryOpt = SPQuery.SPQueryOpt.FileRef;
							listItems = new SPListItemCollection(sPList.GetItems(sPQuery2), listItems);
						}
						ListItems = listItems;
					}
					catch (SPQueryThrottledException)
					{
						if (SPRequestModule.IsCsomRestRequest(HttpContext.Current) && webpart.HasGroupBy)
						{
							HttpResponse response = HttpContext.Current.Response;
							response.AddHeader("SPGroupThrottle", "1");
						}
						switch (iss.SearchAttempt)
						{
						case SearchAttempt.None:
							throw;
						case SearchAttempt.Upscoped:
						case SearchAttempt.RespectView:
							iss.SearchAttempt = SearchAttempt.ForceNoResults;
							iss.DoneSearching = false;
							break;
						case SearchAttempt.RecursiveView:
							iss.SearchAttempt = SearchAttempt.RespectView;
							iss.DoneSearching = false;
							break;
						default:
							throw;
						}
					}
				}
				break;
			case SPDataSourceMode.ListItem:
				listItem = null;
				try
				{
					if (curList == null)
					{
						curList = GetList(context, sPWeb, listId, listName);
					}
					sPList = curList;
					if (listItemGuid != Guid.Empty)
					{
						listItem = sPList.GetItemByUniqueId(listItemGuid);
					}
					else if (!string.IsNullOrEmpty(listItemId) && listItemId != 0.ToString(CultureInfo.InvariantCulture))
					{
						try
						{
							if (sPList.HasExternalDataSource)
							{
								if (context.ListItem != null && context.ListItem.ParentList.ID == sPList.ID && (string)context.ListItem["BdcIdentity"] == listItemId)
								{
									listItem = context.ListItem;
								}
								else
								{
									SPListItemCollection items = List.GetItems(SPQuery.TrivialQueryExternalList);
									listItem = sPList.DataSource.GetListItemByBdcIdentity(items, listItemId);
								}
							}
							else
							{
								if (!int.TryParse(listItemId, NumberStyles.Number, CultureInfo.InvariantCulture, out var result2))
								{
									result2 = 0;
								}
								if (result2 > 0)
								{
									listItem = sPList.GetItemById(result2.ToString(CultureInfo.InvariantCulture), result2, null, cacheRowsetAndId: false, null, bDatesInUtc: false, true, DataViewRender);
								}
							}
						}
						catch (ArgumentException)
						{
						}
					}
					else if ((string.IsNullOrEmpty(listItemId) || listItemId == 0.ToString(CultureInfo.InvariantCulture)) && context.ListItem != null && sPList.ID == context.ListItem.ParentList.ID && ((context.ListItem.HasExternalDataSource && context.ListItem["BdcIdentity"] != null) || context.ListItem.ID != 0 || context.FormContext.FormMode == SPControlMode.New))
					{
						listItem = context.ListItem;
					}
					else if (dfwp != null && dfwp.PageType == PAGETYPE.PAGE_NEWFORM)
					{
						listItem = sPList.AddItem();
					}
					if (listItem == null)
					{
						GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out formattedMethod, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out joins, out projectedFields, queryParameters, selectArguments, webpart);
						SPQuery sPQuery3 = new SPQuery();
						sPQuery3.Query = formattedQuery;
						sPQuery3.Method = formattedMethod;
						sPQuery3.ExpandUserField = true;
						sPQuery3.Joins = joins;
						sPQuery3.ProjectedFields = projectedFields;
						sPQuery3.RowLimit = 1u;
						if (!string.IsNullOrEmpty(formattedViewFields))
						{
							sPQuery3.ViewFields = formattedViewFields;
						}
						SPListItemCollection items2 = sPList.GetItems(sPQuery3);
						if (sPList.HasExternalDataSource || items2.Count > 0)
						{
							listItem = (SPListItem)items2.ItemAtIndex(0);
						}
					}
				}
				catch (Exception innerException)
				{
					listItem = null;
					throw new InvalidOperationException(SPResource.GetString("FailedToBindToListItem"), innerException);
				}
				enumerable = ConvertToIEnumerableWrappers(listItem);
				if (listItem != null)
				{
					listItems = listItem.ListItems;
				}
				break;
			case SPDataSourceMode.ListOfLists:
			{
				SPListCollection lists = sPWeb.Lists;
				enumerable = ConvertToIEnumerableWrappers(lists, selectArguments.StartRowIndex, selectArguments.MaximumRows);
				totalNumberOfRows = lists.Count;
				break;
			}
			case SPDataSourceMode.Webs:
			{
				SPWebCollection subwebsForCurrentUser = sPWeb.GetSubwebsForCurrentUser();
				enumerable = ConvertToIEnumerableWrappers(subwebsForCurrentUser, selectArguments.StartRowIndex, selectArguments.MaximumRows);
				totalNumberOfRows = subwebsForCurrentUser.Count;
				break;
			}
			case SPDataSourceMode.CrossList:
			{
				SPSiteDataQuery sPSiteDataQuery = new SPSiteDataQuery();
				GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out formattedMethod, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out joins, out projectedFields, queryParameters, selectArguments, webpart);
				if (!string.IsNullOrEmpty(formattedQuery))
				{
					sPSiteDataQuery.Query = formattedQuery;
				}
				if (!string.IsNullOrEmpty(formattedList))
				{
					sPSiteDataQuery.Lists = formattedList;
				}
				if (!string.IsNullOrEmpty(formattedWeb))
				{
					sPSiteDataQuery.Webs = formattedWeb;
				}
				if (!string.IsNullOrEmpty(formattedViewFields))
				{
					sPSiteDataQuery.ViewFields = formattedViewFields;
				}
				if (nRowLimit != 0)
				{
					sPSiteDataQuery.RowLimit = nRowLimit;
				}
				enumerable = sPWeb.GetSiteData(sPSiteDataQuery).DefaultView;
				break;
			}
			}
			if (selectArguments.RetrieveTotalRowCount)
			{
				selectArguments.TotalRowCount = totalNumberOfRows;
				previousSelectResults[key] = totalNumberOfRows;
			}
			previousSelectResults[text] = enumerable;
			return enumerable;
		}
		finally
		{
			if (!bWebFromList && sPWeb != null && sPWeb != context.Web)
			{
				sPWeb.Close();
			}
			if (curWeb != null && curWeb != context.Web)
			{
				curWeb.Close();
				curWeb = null;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override IEnumerable ExecuteSelect(DataSourceSelectArguments selectArguments)
	{
		SPListItem listItem = null;
		SPListItemCollection listItems = null;
		string[] fieldList = null;
		return ExecuteSelect(selectArguments, null, wantReturn: true, null, out listItem, out listItems, out fieldList);
	}

	protected bool GetQueryAndFieldStringFromSelectCommand(out string formattedQuery, out string formattedViewFields, out string formattedList, out string formattedWeb, out string[] fieldList, out uint nRowLimit, SortedList<string, object> queryParameters, DataSourceSelectArguments selectArguments)
	{
		string formattedMethod;
		string joins;
		string projectedFields;
		return GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out formattedMethod, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out joins, out projectedFields, queryParameters, selectArguments, null);
	}

	private bool GetQueryAndFieldStringFromSelectCommand(out string formattedQuery, out string formattedMethod, out string formattedViewFields, out string formattedList, out string formattedWeb, out string[] fieldList, out uint nRowLimit, out string joins, out string projectedFields, SortedList<string, object> queryParameters, DataSourceSelectArguments selectArguments, BaseXsltListWebPart webpart)
	{
		formattedMethod = string.Empty;
		formattedViewFields = string.Empty;
		formattedQuery = string.Empty;
		formattedList = string.Empty;
		formattedWeb = string.Empty;
		joins = string.Empty;
		projectedFields = string.Empty;
		nRowLimit = 0u;
		fieldList = null;
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		string text = ReplaceCAMLParametersWithValues(queryParameters, SelectCommand, webpart);
		string text2 = GenerateOrderBy(selectArguments, currentCulture);
		if (!string.IsNullOrEmpty(text))
		{
			string text3 = text.ToLower(currentCulture);
			formattedQuery = GenerateFormattedQuery(text2, text, text3);
			formattedMethod = GenerateFormattedMethod(text);
			IncludeHidden = GenerateFormattedView(text, text3, out formattedViewFields, out fieldList);
			formattedList = GenerateFormattedList(text, text3);
			formattedWeb = GenerateFormattedWeb(text, text3);
			nRowLimit = GenerateRowLimit(text, text3);
			joins = GenerateFormattedValues(text, text3, "joins", inner: true);
			projectedFields = GenerateFormattedValues(text, text3, "projectedfields", inner: true);
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			formattedQuery += "<OrderBy>";
			formattedQuery += text2;
			formattedQuery += "</OrderBy>";
		}
		return true;
	}

	internal static string GenerateOrderBy(DataSourceSelectArguments selectArguments, CultureInfo cultureToUse)
	{
		string text = selectArguments.SortExpression.Trim();
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(text))
		{
			string str = text;
			bool flag = true;
			string text2 = " DESC";
			if (text.Length > text2.Length && text.Substring(text.Length - text2.Length).ToUpper(cultureToUse) == " DESC")
			{
				flag = false;
				str = text.Substring(0, text.Length - text2.Length);
			}
			stringBuilder.Append("<FieldRef Name=\"");
			stringBuilder.Append(SPEncode.HtmlEncode(str));
			stringBuilder.Append("\" Ascending=\"");
			stringBuilder.Append(flag.ToString().ToUpper(cultureToUse));
			stringBuilder.Append("\"></FieldRef>");
		}
		return stringBuilder.ToString();
	}

	internal static uint GenerateRowLimit(string formattedView, string formattedViewLower)
	{
		uint result = 0u;
		string text = "<rowlimit>";
		string value = "</rowlimit>";
		int num = formattedViewLower.IndexOf(text);
		int num2 = formattedViewLower.IndexOf(value);
		if (num >= 0 && num2 > num)
		{
			result = Convert.ToUInt32(formattedView.Substring(num + text.Length, num2 - num - text.Length), CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static string GenerateFormattedWeb(string formattedView, string formattedViewLower)
	{
		return GenerateFormattedValues(formattedView, formattedViewLower, "webs");
	}

	internal static string GenerateFormattedList(string formattedView, string formattedViewLower)
	{
		return GenerateFormattedValues(formattedView, formattedViewLower, "lists");
	}

	internal static string GenerateFormattedValues(string formattedValue, string formattedValueLower, string lookupString)
	{
		return GenerateFormattedValues(formattedValue, formattedValueLower, lookupString, inner: false);
	}

	internal static string GenerateFormattedValues(string formattedValue, string formattedValueLower, string lookupString, bool inner)
	{
		string text = "<" + lookupString;
		string text2 = "</" + lookupString + ">";
		int num = formattedValueLower.IndexOf(text);
		int num2 = formattedValueLower.IndexOf(text2);
		if (num >= 0 && num2 > num)
		{
			if (inner)
			{
				return formattedValue.Substring(num + text.Length + 1, num2 - num - text.Length - 1);
			}
			return formattedValue.Substring(num, num2 - num + text2.Length);
		}
		return string.Empty;
	}

	internal static string GenerateFormattedQuery(string orderByClauseWithoutOuterElements, string formattedView, string formattedViewLower)
	{
		string empty = string.Empty;
		string text = "<query>";
		string value = "</query>";
		int num = formattedViewLower.IndexOf(text);
		int num2 = formattedViewLower.IndexOf(value);
		if (num >= 0 && num2 > num)
		{
			empty = formattedView.Substring(num + text.Length, num2 - num - text.Length);
			if (string.IsNullOrEmpty(orderByClauseWithoutOuterElements))
			{
				return empty;
			}
			int num3 = empty.IndexOf("</OrderBy>", StringComparison.InvariantCultureIgnoreCase);
			StringBuilder stringBuilder;
			if (num3 < 0)
			{
				stringBuilder = new StringBuilder(empty);
				stringBuilder.Append("<OrderBy>");
				stringBuilder.Append(orderByClauseWithoutOuterElements);
				stringBuilder.Append("</OrderBy>");
			}
			else
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append(empty.Substring(0, num3));
				stringBuilder.Append(orderByClauseWithoutOuterElements);
				stringBuilder.Append(empty.Substring(num3));
			}
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	internal static string GenerateFormattedMethod(string formattedView)
	{
		string text = "<Method";
		string text2 = "</Method>";
		int num = formattedView.IndexOf(text, StringComparison.Ordinal);
		if (num >= 0)
		{
			int num2 = formattedView.IndexOf(text2, num + text.Length, StringComparison.Ordinal);
			if (num2 >= 0)
			{
				return formattedView.Substring(num, num2 - num + text2.Length);
			}
			string text3 = "/>";
			int num3 = formattedView.IndexOf(text3, num + text.Length, StringComparison.Ordinal);
			if (num3 >= 0)
			{
				return formattedView.Substring(num, num3 - num + text3.Length);
			}
		}
		return string.Empty;
	}

	internal static bool GenerateFormattedView(string formattedView, string formattedViewLower, out string formattedViewFields, out string[] fieldList)
	{
		bool result = false;
		formattedViewFields = string.Empty;
		fieldList = null;
		string text = "<viewfields>";
		string value = "</viewfields>";
		int num = formattedViewLower.IndexOf(text);
		int num2 = formattedViewLower.IndexOf(value);
		if (num >= 0 && num2 > num)
		{
			formattedViewFields = formattedView.Substring(num + text.Length, num2 - num - text.Length);
			string text2 = "<viewfields>";
			text2 += formattedViewFields;
			text2 += "</viewfields>";
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
			fieldList = new string[childNodes.Count];
			for (int i = 0; i < childNodes.Count; i++)
			{
				fieldList[i] = ((XmlElement)childNodes[i]).GetAttribute("Name");
			}
			result = true;
		}
		return result;
	}

	internal static string ReplaceCAMLParametersWithValues(SortedList<string, object> queryParameters, string query, DataFormWebPart webpart)
	{
		if (string.IsNullOrEmpty(query))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(query.Trim());
		foreach (KeyValuePair<string, object> queryParameter in queryParameters)
		{
			stringBuilder.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { queryParameter.Key }), (queryParameter.Value != null) ? queryParameter.Value.ToString() : string.Empty);
		}
		if (webpart != null)
		{
			if (webpart.SPList != null && webpart.SPList.HasExternalDataSource)
			{
				stringBuilder.Replace("<Today/>", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
				stringBuilder.Replace("<Today />", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
				string newValue = string.Empty;
				if (webpart.ParameterValues.Collection.ContainsKey("UserID"))
				{
					newValue = webpart.ParameterValues.Collection["UserID"].ToString();
				}
				else if (SPUtilityInternal.IsUserAuthenticated)
				{
					newValue = ((webpart.Web.CurrentUser == null) ? string.Empty : webpart.Web.CurrentUser.Name);
				}
				stringBuilder.Replace("<UserID/>", newValue);
			}
			foreach (DictionaryEntry item in webpart.ParameterValues.Collection)
			{
				stringBuilder.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[1] { item.Key }), (item.Value != null) ? item.Value.ToString() : string.Empty);
			}
		}
		return stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override int ExecuteDelete(IDictionary keys, IDictionary values)
	{
		if (!CanDelete)
		{
			throw new NotSupportedException();
		}
		SPWeb createdWeb = null;
		SPList list;
		SPListItem listItem;
		bool listAndListItemFromParameters = GetListAndListItemFromParameters(DeleteParametersDictionary, out createdWeb, out list, out listItem, bDefaultToContext: false);
		using (createdWeb)
		{
			if (!listAndListItemFromParameters)
			{
				return 0;
			}
			if (list == null)
			{
				return 0;
			}
			if (listItem == null)
			{
				int num = -1;
				{
					IDictionaryEnumerator dictionaryEnumerator = keys.GetEnumerator();
					try
					{
						if (dictionaryEnumerator.MoveNext())
						{
							num = Convert.ToInt32(((DictionaryEntry)dictionaryEnumerator.Current).Value, CultureInfo.InvariantCulture);
						}
					}
					finally
					{
						IDisposable disposable = dictionaryEnumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				if (num < 0)
				{
					return 0;
				}
				listItem = list.GetItemById(num);
			}
			if (listItem == null)
			{
				return 0;
			}
			listItem.Recycle();
			previousSelectResults.Clear();
			OnDataSourceViewChanged(EventArgs.Empty);
		}
		return 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override int ExecuteInsert(IDictionary values)
	{
		if (!CanInsert)
		{
			throw new NotSupportedException();
		}
		SPWeb createdWeb = null;
		if (!GetListAndListItemFromParameters(InsertParametersDictionary, out createdWeb, out var list, out var _, bDefaultToContext: false))
		{
			createdWeb?.Close();
			return 0;
		}
		SPListItem sPListItem = ((curItemContext == null) ? list.AddItem() : ((SPListItem)curItemContext.Item));
		CanonicalizeInput(values);
		foreach (DictionaryEntry value in values)
		{
			if (curItemContext == null || !curItemContext.SetFields.Contains(value.Key.ToString()))
			{
				sPListItem[value.Key.ToString()] = value.Value;
			}
		}
		sPListItem.Update();
		previousSelectResults.Clear();
		createdWeb?.Close();
		OnDataSourceViewChanged(EventArgs.Empty);
		if (curItemContext != null)
		{
			SaveButton.HandleNonFatalError(curItemContext);
		}
		return 1;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
	{
		if (!CanUpdate)
		{
			throw new NotSupportedException();
		}
		SPWeb createdWeb = null;
		SPList list;
		SPListItem listItem;
		bool listAndListItemFromParameters = GetListAndListItemFromParameters(UpdateParametersDictionary, out createdWeb, out list, out listItem, bDefaultToContext: false);
		using (createdWeb)
		{
			if (!listAndListItemFromParameters)
			{
				return 0;
			}
			if (list == null)
			{
				return 0;
			}
			if (listItem == null)
			{
				int num = -1;
				{
					IDictionaryEnumerator dictionaryEnumerator = keys.GetEnumerator();
					try
					{
						if (dictionaryEnumerator.MoveNext())
						{
							num = Convert.ToInt32(((DictionaryEntry)dictionaryEnumerator.Current).Value, CultureInfo.InvariantCulture);
						}
					}
					finally
					{
						IDisposable disposable = dictionaryEnumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				if (num < 0)
				{
					return 0;
				}
				listItem = list.GetItemById(num);
			}
			if (listItem == null)
			{
				return 0;
			}
			CanonicalizeInput(values);
			foreach (DictionaryEntry value in values)
			{
				object obj = listItem[value.Key.ToString()];
				object obj2 = oldValues[value.Key.ToString()];
				if (obj != null && string.IsNullOrEmpty(obj.ToString()))
				{
					obj = null;
				}
				if (obj2 != null && string.IsNullOrEmpty(obj2.ToString()))
				{
					obj2 = null;
				}
				listItem[value.Key.ToString()] = value.Value;
			}
			listItem.Update();
			if (curItemContext != null && curItemContext.FormContext.UploadMode && SPUtility.IsCheckedOut(listItem))
			{
				listItem.File.CheckIn(string.Empty);
			}
			previousSelectResults.Clear();
			OnDataSourceViewChanged(EventArgs.Empty);
			if (curItemContext != null)
			{
				SaveButton.HandleNonFatalError(curItemContext);
			}
		}
		return 1;
	}

	private void CanonicalizeInput(IDictionary values)
	{
		List<object> list = new List<object>();
		foreach (DictionaryEntry value in values)
		{
			if (value.Key.ToString() == "ID" || value.Key.ToString() == "ContentType" || value.Key.ToString() == "Attachments")
			{
				list.Add(value.Key);
			}
		}
		foreach (object item in list)
		{
			values.Remove(item);
		}
	}

	private SPWeb GetWeb(SPContext context, Guid webId, string webUrl)
	{
		SPWeb sPWeb = null;
		try
		{
			if (curList != null)
			{
				bWebFromList = true;
				return curList.Lists.Web;
			}
			if (webId != Guid.Empty && webId != context.Web.ID)
			{
				return context.Site.OpenWeb(webId);
			}
			if (!string.IsNullOrEmpty(webUrl) && webUrl != context.Web.Url)
			{
				if (webUrl.ToLower(Thread.CurrentThread.CurrentCulture) == siteCollectionSymbol)
				{
					return context.Site.RootWeb;
				}
				return context.Site.OpenWeb(webUrl);
			}
			return context.Web;
		}
		catch (Exception innerException)
		{
			sPWeb = null;
			throw new InvalidOperationException(SPResource.GetString("FailedToBindToWeb"), innerException);
		}
	}

	private SPList GetList(SPContext context, SPWeb web, Guid listId, string listName)
	{
		SPList sPList = null;
		try
		{
			if (!(listId != Guid.Empty))
			{
				sPList = (string.IsNullOrEmpty(listName) ? context.List : web.Lists[listName]);
			}
			else
			{
				if (context != null && context.ListId == listId)
				{
					sPList = context.List;
				}
				if (sPList == null)
				{
					sPList = web.Lists[listId];
				}
			}
		}
		catch (Exception innerException)
		{
			sPList = null;
			throw new InvalidOperationException(SPResource.GetString("FailedToBindToList"), innerException);
		}
		return sPList;
	}

	private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, int firstRow, int rowCount)
	{
		return ConvertToIEnumerableWrappers(items, firstRow, rowCount, null);
	}

	private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, string[] fieldList)
	{
		int count = items.Count;
		SPDataSourceViewResultItem[] array = new SPDataSourceViewResultItem[count];
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			array[num++] = new SPDataSourceViewResultItem(this, items.ItemAtIndex(i), fieldList, UseInternalName, IncludeHidden);
		}
		return array;
	}

	private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, int firstRow, int rowCount, string[] fieldList)
	{
		int count = items.Count;
		if (firstRow < 0)
		{
			firstRow = 0;
		}
		if (rowCount <= 0)
		{
			rowCount = count;
		}
		int num = firstRow + rowCount - 1;
		if (num >= count)
		{
			num = count - 1;
			rowCount = num - firstRow + 1;
		}
		SPDataSourceViewResultItem[] array = new SPDataSourceViewResultItem[rowCount];
		int num2 = 0;
		for (int i = firstRow; i <= num; i++)
		{
			array[num2++] = new SPDataSourceViewResultItem(this, items.ItemAtIndex(i), fieldList, UseInternalName, IncludeHidden);
		}
		return array;
	}

	private IEnumerable ConvertToIEnumerableWrappers(SPListItem listItem)
	{
		if (listItem == null)
		{
			return new SPDataSourceViewResultItem[0];
		}
		SPContentTypeCollection contentTypes = listItem.ParentList.ContentTypes;
		SPContentType sPContentType = null;
		object obj = null;
		if (!curList.HasExternalDataSource)
		{
			obj = listItem["ContentTypeId"];
		}
		if (obj == null)
		{
			sPContentType = contentTypes[0];
		}
		else
		{
			SPContentTypeId id = (SPContentTypeId)obj;
			sPContentType = contentTypes[id];
			if (sPContentType == null)
			{
				sPContentType = contentTypes[0];
			}
		}
		string[] array = null;
		if (sPContentType != null)
		{
			array = new string[sPContentType.Fields.Count];
			for (int i = 0; i < sPContentType.Fields.Count; i++)
			{
				if (IncludeHidden || !IsFieldExcluded(sPContentType.Fields[i]))
				{
					array[i] = (UseInternalName ? sPContentType.Fields[i].InternalName : sPContentType.Fields[i].Title);
				}
			}
		}
		if (Array.IndexOf(array, "ID") == -1 && curList != null && !curList.HasExternalDataSource)
		{
			string[] array2 = new string[array.Length + 1];
			array2[0] = "ID";
			array.CopyTo(array2, 1);
			array = array2;
		}
		return new SPDataSourceViewResultItem[1]
		{
			new SPDataSourceViewResultItem(this, listItem, array, UseInternalName, IncludeHidden)
		};
	}

	private static bool IsFieldExcluded(string fieldName)
	{
		string[] array = new string[5] { "Last_x0020_Modified", "Created_x0020_Date", "UniqueId", "ScopeId", "ProgId" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (text == fieldName)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsFieldExcluded(SPField field, bool bCheckDesignTime)
	{
		if (bCheckDesignTime && SPContext.Current != null && !SPContext.Current.IsDesignTime)
		{
			return false;
		}
		if (field.Fields.List.HasExternalDataSource)
		{
			return field.InternalName.StartsWith("bdilid_", StringComparison.Ordinal);
		}
		if (!field.Hidden || ((field.Type == SPFieldType.Lookup || field.Type == SPFieldType.File) && !IsFieldExcluded(field.InternalName)))
		{
			if (field.Type == SPFieldType.Computed)
			{
				return field.FieldReferences == null;
			}
			return false;
		}
		return true;
	}

	internal static bool IsFieldExcluded(SPField field)
	{
		return IsFieldExcluded(field, bCheckDesignTime: true);
	}

	private bool GetListAndListItemFromParameters(Dictionary<string, string> parametersDictionary, out SPWeb createdWeb, out SPList list, out SPListItem listItem, bool bDefaultToContext)
	{
		listItem = null;
		createdWeb = null;
		listItem = null;
		GetContextInfoFromParameter(parametersDictionary, out var webId, out var webUrl, out var listId, out var listName, out var listItemGuid, out var listItemId, out var _, out var _, out var _);
		SPContext context = SPContext.GetContext(HttpContext.Current);
		if (curList != null)
		{
			list = curList;
		}
		else
		{
			SPWeb web = GetWeb(context, webId, webUrl);
			list = GetList(context, web, listId, listName);
			if (web != null && web != context.Web)
			{
				createdWeb = web;
			}
		}
		if (curListItem != null)
		{
			listItem = curListItem;
		}
		else
		{
			try
			{
				if (listItemGuid != Guid.Empty)
				{
					listItem = list.GetItemByUniqueId(listItemGuid);
				}
				else if (!string.IsNullOrEmpty(listItemId) && listItemId != 0.ToString(CultureInfo.InvariantCulture))
				{
					if (list.HasExternalDataSource)
					{
						if (context.ListItem != null && context.ListItem.ParentList.ID == list.ID && (string)context.ListItem["BdcIdentity"] == listItemId)
						{
							listItem = context.ListItem;
						}
						else
						{
							SPListItemCollection items = List.GetItems(SPQuery.TrivialQueryExternalList);
							listItem = list.DataSource.GetListItemByBdcIdentity(items, listItemId);
						}
					}
					else
					{
						if (!int.TryParse(listItemId, NumberStyles.Number, CultureInfo.InvariantCulture, out var result))
						{
							result = 0;
						}
						if (result > 0)
						{
							listItem = list.GetItemById(result);
						}
					}
				}
				else if (bDefaultToContext && (string.IsNullOrEmpty(listItemId) || listItemId == 0.ToString(CultureInfo.InvariantCulture)))
				{
					listItem = context.ListItem;
				}
			}
			catch (ArgumentException)
			{
			}
		}
		return true;
	}

	private void GetContextInfoFromParameter(Dictionary<string, string> parametersDictionary, out Guid webId, out string webUrl, out Guid listId, out string listName, out Guid listItemGuid, out string listItemId, out Guid folderId, out SPResourcePath rootFolder, out SortedList<string, object> queryParameters)
	{
		webId = Guid.Empty;
		webUrl = null;
		listId = Guid.Empty;
		listName = null;
		listItemGuid = Guid.Empty;
		listItemId = null;
		folderId = Guid.Empty;
		rootFolder = null;
		queryParameters = new SortedList<string, object>();
		if (parametersDictionary.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in parametersDictionary)
		{
			string text = item.Key.ToString().ToLower(CultureInfo.InvariantCulture);
			string text2 = string.Empty;
			if (item.Value != null)
			{
				text2 = item.Value.ToString();
			}
			switch (text)
			{
			case "webid":
				try
				{
					if (!string.IsNullOrEmpty(text2))
					{
						if (text2.ToLowerInvariant() == "rootweb")
						{
							webId = SPContext.Current.Site.RootWeb.ID;
						}
						else
						{
							webId = new Guid(text2);
						}
					}
				}
				catch (FormatException)
				{
					webId = Guid.Empty;
				}
				break;
			case "weburl":
				if (string.IsNullOrEmpty(item.Value.ToString()))
				{
					webUrl = string.Empty;
				}
				else
				{
					webUrl = item.Value.ToString();
				}
				break;
			case "rootfolder":
				if (item.Value != null)
				{
					rootFolder = SPResourcePath.FromNonCanonicalDecodedUrl(item.Value.ToString());
				}
				break;
			case "listid":
				try
				{
					if (!string.IsNullOrEmpty(text2))
					{
						listId = new Guid(text2);
					}
				}
				catch (FormatException)
				{
					listId = Guid.Empty;
				}
				break;
			case "listname":
				listName = item.Value.ToString();
				break;
			case "listitemguid":
				try
				{
					if (!string.IsNullOrEmpty(text2))
					{
						listItemGuid = new Guid(text2);
					}
				}
				catch (FormatException)
				{
					listItemGuid = Guid.Empty;
				}
				break;
			case "listitemid":
			{
				int num = text2.IndexOf('.');
				if (num > 0)
				{
					text2 = text2.Substring(0, num);
				}
				listItemId = 0.ToString(CultureInfo.InvariantCulture);
				if (!string.IsNullOrEmpty(text2))
				{
					listItemId = text2;
				}
				break;
			}
			case "folderid":
				try
				{
					if (!string.IsNullOrEmpty(text2))
					{
						folderId = new Guid(text2);
					}
				}
				catch (FormatException)
				{
					folderId = Guid.Empty;
				}
				break;
			default:
				queryParameters.Add(item.Key, item.Value);
				break;
			}
		}
	}

	private void GetPagingInfoFromSelectParameter(out int startRow, out int maxRows, out string currentPage, out Parameter pageParam, out Parameter prevPageParam, out Parameter rowCountParam)
	{
		startRow = (maxRows = 0);
		currentPage = null;
		pageParam = null;
		prevPageParam = null;
		rowCountParam = null;
		foreach (Parameter selectParameter in SelectParameters)
		{
			string text = selectParameter.Name.ToLower(CultureInfo.InvariantCulture);
			string defaultValue = selectParameter.DefaultValue;
			switch (text)
			{
			case "startrowindex":
				try
				{
					if (!string.IsNullOrEmpty(defaultValue))
					{
						startRow = int.Parse(defaultValue, CultureInfo.InvariantCulture);
					}
				}
				catch (OverflowException)
				{
					startRow = 0;
				}
				catch (FormatException)
				{
					startRow = 0;
				}
				break;
			case "maximumrows":
				try
				{
					if (!string.IsNullOrEmpty(defaultValue))
					{
						maxRows = int.Parse(defaultValue, CultureInfo.InvariantCulture);
					}
				}
				catch (OverflowException)
				{
					maxRows = 0;
				}
				catch (FormatException)
				{
					maxRows = 0;
				}
				break;
			case "nextpagedata":
				pageParam = selectParameter;
				currentPage = defaultValue;
				if (currentPage == null)
				{
					currentPage = string.Empty;
				}
				break;
			case "prevpagedata":
				prevPageParam = selectParameter;
				break;
			case "dvt_rowcount":
				rowCountParam = selectParameter;
				break;
			}
		}
	}

	private static void RemoveOverrideFromQuery(SPQuery query)
	{
		int num = query.Query.IndexOf(" Override", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return;
		}
		int num2 = query.Query.IndexOf('"', num);
		if (num2 != -1 && num2 + 1 < query.Query.Length)
		{
			num2 = query.Query.IndexOf('"', num2 + 1);
			if (num2 != -1)
			{
				query.Query = query.Query.Remove(num, num2 - num + 1);
			}
		}
	}

	private Dictionary<string, string> CreateParameterDictionary(ParameterCollection parameters)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		IOrderedDictionary values = parameters.GetValues(HttpContext.Current, (DataSourceControl)dataSourceOwner);
		foreach (DictionaryEntry item in values)
		{
			dictionary.Add(item.Key.ToString(), (item.Value == null) ? null : item.Value.ToString());
		}
		return dictionary;
	}
}
