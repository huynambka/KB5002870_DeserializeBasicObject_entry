using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

internal class SingleDataSource : IDataSourceConsumer
{
	protected const string separatorStr = "_x0020_Separator_";

	protected const string separatorColumn = " Separator_";

	public static readonly string ListResultRoot = "Rows";

	public static readonly string GenericResultRoot = "NewDataSet";

	protected IDataSource _dataSource;

	protected bool _originalData;

	protected DataView _dataView;

	private SPList _splist;

	private XPathNavigator _dataNavigator;

	private HttpContext _httpContext = HttpContext.Current;

	protected string _connectionString;

	internal int _fieldIndex;

	internal string _viewStyleId;

	internal string _baseViewId;

	internal string _templateType;

	internal string _rowLimit;

	internal string _aggregateString;

	internal List<Pair> _aggregateList;

	internal string _groupName;

	internal string _groupName2;

	internal SchemaFieldInfo _groupInfo;

	internal SchemaFieldInfo _groupInfo2;

	internal BaseXsltListWebPart _xslLvwp;

	internal VirtualAttributeMode _resourceMode;

	internal string _localizeString;

	internal string _localizeResource;

	internal SchemaFieldInfo _fieldInfo;

	protected ArrayList _fieldArray;

	internal Pair indexDispEx;

	private int[] indexArray;

	private static string[] attributeNameArray = new string[13]
	{
		"File_x0020_Type.url", "File_x0020_Type.progid", "", "HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon", "HTML_x0020_File_x0020_Type", "serverurl.progid", "CheckoutUser.id", "", "", "IsCheckedoutToLocal",
		"PermMask", "IconOverlay.mapico", "IconOverlay.mapoly"
	};

	internal Dictionary<string, string> localizedStrings = new Dictionary<string, string>();

	internal static string[] exceptionFieldArray = new string[5] { "Created_x0020_Date", "File_x0020_Type", "PermMask", "FSObjType", "FileLeafRef" };

	public override bool ShowSampleData
	{
		get
		{
			return false;
		}
		set
		{
			if (_dataSource is ISampleData sampleData)
			{
				sampleData.ShowSampleData = value;
			}
		}
	}

	public SingleDataSource(IDataSource dataSource)
	{
		_dataSource = dataSource;
	}

	public SingleDataSource(IDataSource dataSource, bool originalData)
	{
		_dataSource = dataSource;
		_originalData = originalData;
	}

	public SingleDataSource(IDataSource dataSource, HttpContext context)
	{
		_dataSource = dataSource;
		_httpContext = context;
	}

	internal int[] GetIndexArray(OrderedDictionary attributeNames)
	{
		if (indexArray == null)
		{
			indexArray = new int[attributeNameArray.Length];
			for (int i = 0; i < attributeNameArray.Length; i++)
			{
				SchemaFieldInfo schemaFieldInfo = null;
				if (!string.IsNullOrEmpty(attributeNameArray[i]))
				{
					schemaFieldInfo = (SchemaFieldInfo)attributeNames[attributeNameArray[i]];
				}
				indexArray[i] = schemaFieldInfo?.schemaIndex ?? (-1);
			}
		}
		return indexArray;
	}

	public static XPathNavigator GetXPathNavigator(IDataSource datasource, bool originalData)
	{
		SingleDataSource singleDataSource = new SingleDataSource(datasource, originalData);
		return singleDataSource.GetXPathNavigator();
	}

	public static XPathNavigator GetXPathNavigator(IDataSource datasource)
	{
		return GetXPathNavigator(datasource, originalData: false);
	}

	public static XmlDocument GetXMLDom(IDataSource datasource, ResultContentType eQueryType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		SingleDataSource singleDataSource = new SingleDataSource(datasource);
		return singleDataSource.GetXMLDom(eQueryType);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	public static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	public static extern bool CloseHandle(IntPtr handle);

	public override XPathNavigator GetXPathNavigator()
	{
		if (_dataNavigator != null)
		{
			return _dataNavigator;
		}
		if (_dataSource is AggregateDataSource)
		{
			AggregateDataSourceView view = (_dataSource as AggregateDataSource).GetView();
			return view.AggregateNavigator;
		}
		if (!ProcessSSO(out var domainName, out var userName, out var password))
		{
			return GetXPathNavigatorInternal();
		}
		XPathNavigator xPathNavigator = null;
		try
		{
			WindowsImpersonationContext windowsImpersonationContext = null;
			IntPtr phToken = IntPtr.Zero;
			try
			{
				if (!LogonUser(userName, domainName, password, 8, 0, ref phToken))
				{
					Marshal.GetLastWin32Error();
					IDataSourceConsumer.ThrowGenericException();
				}
				WindowsIdentity windowsIdentity = new WindowsIdentity(phToken);
				windowsImpersonationContext = windowsIdentity.Impersonate();
				return GetXPathNavigatorInternal();
			}
			finally
			{
				windowsImpersonationContext?.Undo();
				if (phToken != IntPtr.Zero)
				{
					CloseHandle(phToken);
				}
				if (_dataSource is SqlDataSource sqlDataSource && _connectionString != null)
				{
					sqlDataSource.ConnectionString = _connectionString;
				}
			}
		}
		catch
		{
			throw;
		}
	}

	protected XPathNavigator GetXPathNavigatorInternal()
	{
		if (_dataSource is IHierarchicalDataSource ds)
		{
			return DataFormWebPart.GetHierarchicalXPathNavigator(ds);
		}
		IDataSource dataSource = _dataSource;
		if (dataSource != null)
		{
			DataSourceView view = dataSource.GetView("");
			DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
			if (view is IXPathNavigator iXPathNavigator)
			{
				return iXPathNavigator.GetXPathNavigator(dataSourceSelectArguments);
			}
			if (!(_dataSource is SPDataSource))
			{
				base.ResultRoot = GenericResultRoot;
			}
			SPList sPList = null;
			SPListItem listItem = null;
			SPListItemCollection listItems = null;
			string[] fieldList = null;
			SPDataSourceView sPDataSourceView = view as SPDataSourceView;
			if (sPDataSourceView != null && sPDataSourceView.DataSourceMode == SPDataSourceMode.List)
			{
				sPList = sPDataSourceView.List;
			}
			else if (sPDataSourceView != null && _xslLvwp != null)
			{
				sPList = _xslLvwp.SPList;
			}
			if (sPList != null && sPDataSourceView != null)
			{
				XsltListViewWebPart xsltListViewWebPart = _xslLvwp as XsltListViewWebPart;
				if (xsltListViewWebPart == null || (xsltListViewWebPart != null && !xsltListViewWebPart.HasClientDataSource))
				{
					sPDataSourceView.ExecuteSelect(dataSourceSelectArguments, _aggregateString, wantReturn: false, _xslLvwp, out listItem, out listItems, out fieldList);
				}
				bool flag = xsltListViewWebPart?.InGridFullRender ?? false;
				if (listItem == null && !flag && listItems != null && (listItems.HasExternalDataSource || listItems.Count > 0))
				{
					listItem = listItems[0];
				}
				XsltListFormWebPart xsltListFormWebPart = ((sPDataSourceView.dfwp != null) ? (sPDataSourceView.dfwp as XsltListFormWebPart) : null);
				if (xsltListFormWebPart != null && xsltListFormWebPart.PageType == PAGETYPE.PAGE_NEWFORM)
				{
					listItem = null;
				}
				OrderedDictionary schema;
				if (listItem != null)
				{
					bool includeHidden = sPDataSourceView.IncludeHidden;
					bool useInternalName = sPDataSourceView.UseInternalName;
					PropertyDescriptorCollection descriptors = new PropertyDescriptorCollection(null);
					schema = GenerateAugmentedSchema(listItem, fieldList, includeHidden, useInternalName, descriptors);
				}
				else
				{
					schema = new OrderedDictionary();
				}
				_dataNavigator = SPListNavigator.GetSPListNavigatorInstance(sPList, listItems, this, schema);
			}
			else
			{
				view.Select(dataSourceSelectArguments, OnDataSelected);
			}
			return _dataNavigator;
		}
		return null;
	}

	private bool ProcessSSO(out string domainName, out string userName, out string password)
	{
		domainName = (userName = (password = string.Empty));
		try
		{
			if (_dataSource is ISSOProcessorProvider)
			{
				ISSOProcessorProvider iSSOProcessorProvider = (ISSOProcessorProvider)_dataSource;
				return iSSOProcessorProvider.ProcessSSO(ref domainName, ref userName, ref password);
			}
		}
		catch (NeedSsoCredentialsException)
		{
			throw;
		}
		catch (NeedHybridSsoCredentialsException)
		{
			throw;
		}
		catch
		{
		}
		return false;
	}

	public void OnDataSelected(IEnumerable data)
	{
		if (data == null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<dsQueryResponse><Rows/></dsQueryResponse>");
			_dataNavigator = xmlDocument.CreateNavigator();
			return;
		}
		_dataView = data as DataView;
		if (_dataView == null)
		{
			PagedDataSource pagedDataSource = new PagedDataSource();
			pagedDataSource.DataSource = data;
			ArrayList schema = DataFormWebPart.GetSchema(pagedDataSource);
			TabularListNavigator tabularListNavigator = new TabularListNavigator(data, schema, base.ResultRoot, base.ResultRow);
			if (!string.IsNullOrEmpty(_viewStyleId))
			{
				tabularListNavigator._viewStyleId = _viewStyleId;
			}
			if (!string.IsNullOrEmpty(_baseViewId))
			{
				tabularListNavigator._baseViewId = _baseViewId;
			}
			if (!string.IsNullOrEmpty(_templateType))
			{
				tabularListNavigator._templateType = _templateType;
			}
			if (!string.IsNullOrEmpty(_rowLimit))
			{
				tabularListNavigator._rowLimit = _rowLimit;
			}
			if (!string.IsNullOrEmpty(_groupName))
			{
				tabularListNavigator._groupName = _groupName;
			}
			if (!string.IsNullOrEmpty(_groupName2))
			{
				tabularListNavigator._groupName2 = _groupName2;
			}
			_dataNavigator = tabularListNavigator;
		}
		else
		{
			_dataNavigator = new DataTableNavigator(_dataView, base.ResultRoot, _originalData);
		}
	}

	protected virtual string ReadOutSchema(XmlTextReader sr)
	{
		return sr.ReadOuterXml();
	}

	private XmlDocument GetDataXMLDom()
	{
		XmlDocument xmlDocument = new XmlDocument();
		XmlReader reader = XmlReader.Create(GetXMLMemoryStream());
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	private void MorphDataTable(DataTable dataTable)
	{
		dataTable.TableName = base.ResultRow;
		for (int i = 0; i < dataTable.Columns.Count; i++)
		{
			DataColumn dataColumn = dataTable.Columns[i];
			dataColumn.ColumnMapping = MappingType.Attribute;
		}
	}

	private string GetDataTableXMLString(DataTable schemaTable, bool schema)
	{
		if (schemaTable == null)
		{
			return string.Empty;
		}
		MorphDataTable(schemaTable);
		MemoryStream memoryStream = new MemoryStream();
		StreamWriter streamWriter = new StreamWriter(memoryStream);
		XmlTextReader xmlTextReader = null;
		if (schema)
		{
			schemaTable.WriteXmlSchema(streamWriter);
		}
		else
		{
			schemaTable.WriteXml(streamWriter);
		}
		streamWriter.Flush();
		memoryStream.Position = 0L;
		xmlTextReader = new XmlTextReader(memoryStream);
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.MoveToContent();
		string result = ReadOutSchema(xmlTextReader);
		streamWriter.Close();
		return result;
	}

	private string GetSchemaXMLString(Guid guid, string webURL, SPWeb web, ArrayList schemaList)
	{
		if (guid == Guid.Empty || web == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<udc:ConnectionInfo xmlns:udc=\"http://schemas.microsoft.com/data/udc\" Purpose=\"Query\" UDCVersion=\"1.0\" SOAPVersion=\"1.0\">");
		stringBuilder.Append("<udcs:Location xmlns:udcs=\"http://schemas.microsoft.com/data/udc/soap\">STSDataAdapter</udcs:Location>");
		stringBuilder.Append("<udcs:SOAPAction xmlns:udcs=\"http://schemas.microsoft.com/data/udc/soap\">");
		stringBuilder.Append("http://schemas.microsoft.com/sharepoint/dsp/queryRequest</udcs:SOAPAction>");
		stringBuilder.Append("<soap:Body xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">");
		stringBuilder.Append("<dsp:queryRequest xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\">");
		stringBuilder.Append("<dsp:dsQuery resultContent=\"schemaOnly\" columnMapping=\"attribute\" resultRoot=\"Rows\" resultRow=\"Row\" select=\"/list[@id='");
		stringBuilder.Append(guid.ToString());
		stringBuilder.Append("']\"><dsp:Query><dsp:Fields>");
		if (schemaList.Count == 0)
		{
			stringBuilder.Append("<dsp:AllFields/>");
		}
		else
		{
			for (int i = 0; i < schemaList.Count; i++)
			{
				stringBuilder.Append("<dsp:Field Name=\"");
				stringBuilder.Append(((SchemaFieldInfo)schemaList[i]).fieldName);
				stringBuilder.Append("\"/>");
			}
		}
		stringBuilder.Append("</dsp:Fields></dsp:Query></dsp:dsQuery></dsp:queryRequest></soap:Body>");
		stringBuilder.Append("<soap:Header xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\">");
		stringBuilder.Append("<dsp:request xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\" document=\"content\" method=\"query\"/>");
		if (webURL != null && webURL.Length > 0)
		{
			stringBuilder.Append("<dsp:dataRoot xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\"><dsp:root>");
			if (webURL.ToLower(Thread.CurrentThread.CurrentCulture) == SPDataSourceView.siteCollectionSymbol)
			{
				stringBuilder.Append(web.Site.RootWeb.Url);
			}
			else
			{
				stringBuilder.Append(webURL);
			}
			stringBuilder.Append("</dsp:root></dsp:dataRoot>");
		}
		stringBuilder.Append("<dsp:versions xmlns:dsp=\"http://schemas.microsoft.com/sharepoint/dsp\">");
		stringBuilder.Append("<dsp:version>1.0</dsp:version></dsp:versions></soap:Header></udc:ConnectionInfo>");
		try
		{
			string text = DataViewWebPart.DSPGetData(stringBuilder.ToString(), web, null);
			int num = text.IndexOf('>');
			int num2 = text.LastIndexOf('<');
			return text.Substring(num + 1, num2 - num - 1);
		}
		catch
		{
		}
		return string.Empty;
	}

	protected string GetRealName(string name)
	{
		if (IsSeparatorName(name))
		{
			return name.Substring("_x0020_Separator_".Length);
		}
		return name;
	}

	protected bool IsSeparatorName(string name)
	{
		if (name != null)
		{
			int num = name.IndexOf("_x0020_Separator_");
			if (num == 0 || num == 1)
			{
				return true;
			}
		}
		return false;
	}

	protected virtual bool IsAggregateColumn(string columnName)
	{
		return false;
	}

	protected int RowCount(DataRowCollection rows)
	{
		int num = 0;
		foreach (DataRow row in rows)
		{
			string columnName = (string)row["ColumnName"];
			if (!IsAggregateColumn(columnName))
			{
				num++;
			}
		}
		return num;
	}

	protected void RetrieveDataTable(ref DataTable tbl, ref DataTable schemaTable)
	{
		if (!(_dataSource is SqlDataSource))
		{
			return;
		}
		try
		{
			SqlDataSource sqlDataSource = _dataSource as SqlDataSource;
			string text = SPStringUtility.DecodeFriendly(sqlDataSource.SelectCommand);
			XmlDocument out_doc = null;
			if (SqlMethods.SqlQueryToXml(text, out out_doc))
			{
				SqlMethods.RemoveWhere(out_doc);
				SqlMethods.RemoveOrderBy(out_doc);
				if (SqlMethods.XmlToSqlQuery(out_doc, out var out_result))
				{
					text = out_result;
				}
			}
			string connectionString = sqlDataSource.ConnectionString;
			connectionString = connectionString.ToLower(CultureInfo.InvariantCulture);
			connectionString = connectionString.Trim();
			connectionString = ((connectionString.IndexOf("provider") != -1) ? sqlDataSource.ConnectionString : (sqlDataSource.ConnectionString + ";Provider=SQLOLEDB;"));
			OleDbConnection oleDbConnection = new OleDbConnection(connectionString);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader(CommandBehavior.SchemaOnly | CommandBehavior.KeyInfo);
			tbl = oleDbDataReader.GetSchemaTable();
			oleDbDataReader.Close();
			DbProviderFactory factory = DbProviderFactories.GetFactory("System.Data.OleDb");
			schemaTable = new DataTable();
			schemaTable.Locale = CultureInfo.InvariantCulture;
			DbDataAdapter dbDataAdapter = factory.CreateDataAdapter();
			DbCommand dbCommand = factory.CreateCommand();
			dbCommand.Connection = oleDbConnection;
			dbCommand.CommandText = text;
			dbDataAdapter.SelectCommand = dbCommand;
			dbDataAdapter.FillSchema(schemaTable, SchemaType.Source);
			oleDbConnection.Close();
		}
		catch (Exception)
		{
		}
	}

	protected void ReconcileSchema(ref XmlNode domNode, DataTable tbl)
	{
		if (!(_dataSource is SqlDataSource) || tbl == null)
		{
			return;
		}
		try
		{
			XmlNodeList xmlNodeList = domNode.SelectNodes(".//*[local-name()='attribute']");
			if (xmlNodeList.Count != RowCount(tbl.Rows))
			{
				return;
			}
			int num = 0;
			foreach (DataRow row in tbl.Rows)
			{
				if (num >= xmlNodeList.Count)
				{
					break;
				}
				XmlElement xmlElement = (XmlElement)xmlNodeList[num];
				string attribute = xmlElement.GetAttribute("name");
				string text = (string)row["BaseColumnName"];
				string columnName = (string)row["ColumnName"];
				if (!IsAggregateColumn(columnName))
				{
					if (attribute != text)
					{
						xmlElement.SetAttribute("displayName", text);
					}
					xmlElement.SetAttribute("tableName", (string)row["BaseTableName"]);
					num++;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private OrderedDictionary GenerateAugmentedSchema(SPListItem listItem, string[] fieldList, bool includeHidden, bool useInternalName, PropertyDescriptorCollection descriptors)
	{
		SPFieldCollection fields = listItem.Fields;
		if (fieldList == null)
		{
			foreach (SPField item in fields)
			{
				if (!includeHidden && SPDataSourceView.IsFieldExcluded(item))
				{
					bool flag = false;
					for (int i = 0; i < exceptionFieldArray.Length; i++)
					{
						if (exceptionFieldArray[i] == item.InternalName)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
				}
				if (item is SPFieldLookup && item.ReadOnlyField && !((SPFieldLookup)item).IsDependentLookup)
				{
					((SPFieldLookup)item).HasPrefix = false;
				}
				string text = (useInternalName ? item.InternalName : item.Title);
				SPDataSourceViewPropertyDescriptor value = new SPDataSourceViewPropertyDescriptor(text, SPDataSourceViewResultItem.GetListItemFieldType(fields, listItem, text));
				descriptors.Add(value);
			}
		}
		else
		{
			for (int j = 0; j < fieldList.Length; j++)
			{
				SPField fieldByInternalName = fields.GetFieldByInternalName(fieldList[j]);
				if (fieldByInternalName is SPFieldLookup && fieldByInternalName.ReadOnlyField && !((SPFieldLookup)fieldByInternalName).IsDependentLookup)
				{
					((SPFieldLookup)fieldByInternalName).HasPrefix = false;
				}
				string text2 = (useInternalName ? fieldByInternalName.InternalName : fieldByInternalName.Title);
				SPDataSourceViewPropertyDescriptor value2 = new SPDataSourceViewPropertyDescriptor(text2, SPDataSourceViewResultItem.GetListItemFieldType(fields, listItem, text2));
				descriptors.Add(value2);
			}
		}
		bool bUseServerDataFormat = _dataSource is SPDataSource sPDataSource && sPDataSource.UseServerDataFormat;
		return DataFormWebPart.GetSchema(fields, listItem, descriptors, _aggregateList, ref _groupName, ref _groupName2, ref _groupInfo, ref _groupInfo2, _xslLvwp, bUseServerDataFormat, listItem.ParentList, listItem.HasExternalDataSource);
	}

	internal XmlDocument GetXMLDom(ResultContentType eQueryType, SPList list)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_splist = list;
		return GetXMLDom(eQueryType);
	}

	public override XmlDocument GetXMLDom(ResultContentType eQueryType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (_dataSource == null)
		{
			throw new Exception();
		}
		if (!ProcessSSO(out var domainName, out var userName, out var password))
		{
			return GetXMLDomInternal(eQueryType);
		}
		XmlDocument xmlDocument = null;
		try
		{
			WindowsImpersonationContext windowsImpersonationContext = null;
			IntPtr phToken = IntPtr.Zero;
			try
			{
				if (!LogonUser(userName, domainName, password, 8, 0, ref phToken))
				{
					Marshal.GetLastWin32Error();
					IDataSourceConsumer.ThrowGenericException();
				}
				WindowsIdentity windowsIdentity = new WindowsIdentity(phToken);
				windowsImpersonationContext = windowsIdentity.Impersonate();
				return GetXMLDomInternal(eQueryType);
			}
			finally
			{
				windowsImpersonationContext?.Undo();
				if (phToken != IntPtr.Zero)
				{
					CloseHandle(phToken);
				}
				if (_dataSource is SqlDataSource sqlDataSource && _connectionString != null)
				{
					sqlDataSource.ConnectionString = _connectionString;
				}
			}
		}
		catch
		{
			throw;
		}
	}

	protected XmlDocument GetXMLDomInternal(ResultContentType eQueryType)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Invalid comparison between Unknown and I4
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Invalid comparison between Unknown and I4
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Invalid comparison between Unknown and I4
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Invalid comparison between Unknown and I4
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Invalid comparison between Unknown and I4
		//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Invalid comparison between Unknown and I4
		if (!(_dataSource is SPDataSource))
		{
			base.ResultRoot = GenericResultRoot;
		}
		if (_dataSource is SqlDataSource)
		{
			SqlDataSource sqlDataSource = _dataSource as SqlDataSource;
			sqlDataSource.DataSourceMode = SqlDataSourceMode.DataSet;
			DataSourceSelectArguments arguments = new DataSourceSelectArguments();
			sqlDataSource.SelectCommand = SPStringUtility.DecodeFriendly(sqlDataSource.SelectCommand);
			IEnumerable enumerable = sqlDataSource.Select(arguments);
			if (enumerable is DataView)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<");
				stringBuilder.Append("dsQueryResponse");
				stringBuilder.Append(">\n");
				DataTable tbl = null;
				DataTable schemaTable = null;
				RetrieveDataTable(ref tbl, ref schemaTable);
				if ((int)eQueryType != 2)
				{
					stringBuilder.Append(GetDataTableXMLString(schemaTable, schema: true));
				}
				stringBuilder.Append("</");
				stringBuilder.Append("dsQueryResponse");
				stringBuilder.Append(">\n");
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(stringBuilder.ToString());
				XmlNode domNode = xmlDocument.DocumentElement;
				ReconcileSchema(ref domNode, tbl);
				if ((int)eQueryType != 1)
				{
					XmlDocument dataXMLDom = GetDataXMLDom();
					foreach (XmlNode childNode in dataXMLDom.DocumentElement.ChildNodes)
					{
						XmlNode newChild = xmlDocument.ImportNode(childNode, deep: true);
						domNode.AppendChild(newChild);
					}
				}
				return xmlDocument;
			}
		}
		else if (_dataSource is AggregateDataSource)
		{
			(_dataSource as AggregateDataSource).IsSynchronous = string.Empty;
			HierarchicalDataSourceView hierarchicalView = (_dataSource as IHierarchicalDataSource).GetHierarchicalView(string.Empty);
			if (hierarchicalView is AggregateDataSourceView)
			{
				return (hierarchicalView as AggregateDataSourceView).GetAggregateXmlDocument(eQueryType);
			}
		}
		else
		{
			if (_dataSource is SPDataSource && _httpContext != null)
			{
				SPWeb sPWeb = null;
				string text = null;
				SPDataSource sPDataSource = _dataSource as SPDataSource;
				if (_xslLvwp != null && _xslLvwp.SPList != null)
				{
					sPWeb = _xslLvwp.SPList.ParentWeb;
					SPWeb contextWeb = SPControl.GetContextWeb(_httpContext);
					if (contextWeb != null && sPWeb.ID != contextWeb.ID)
					{
						text = sPWeb.Url;
					}
				}
				else
				{
					sPWeb = SPControl.GetContextWeb(_httpContext);
				}
				if (sPWeb == null)
				{
					return null;
				}
				if (text == null)
				{
					text = sPDataSource.WebURL;
				}
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("<");
				stringBuilder2.Append("dsQueryResponse");
				stringBuilder2.Append(">\n");
				bool flag = false;
				if ((int)eQueryType != 2 && sPDataSource.ListGuid != Guid.Empty && (sPDataSource.DataSourceMode == SPDataSourceMode.List || sPDataSource.DataSourceMode == SPDataSourceMode.ListItem))
				{
					stringBuilder2.Append(GetSchemaXMLString(sPDataSource.ListGuid, text, sPWeb, new ArrayList()));
					flag = true;
				}
				stringBuilder2.Append("</");
				stringBuilder2.Append("dsQueryResponse");
				stringBuilder2.Append(">\n");
				XmlDocument xmlDocument2 = new XmlDocument();
				xmlDocument2.LoadXml(stringBuilder2.ToString());
				XmlNode documentElement = xmlDocument2.DocumentElement;
				if (flag && _splist != null)
				{
					XmlNode xmlNode = null;
					foreach (SPField field in _splist.Fields)
					{
						if (!(field is SPFieldLookup { isProjectedField: not false }))
						{
							continue;
						}
						if (xmlNode == null)
						{
							XmlNode xmlNode2 = documentElement.SelectSingleNode("//*[local-name()='element' and @name='Row']");
							if (xmlNode2 != null)
							{
								xmlNode = xmlNode2.FirstChild;
								if (xmlNode != null && xmlNode.LocalName != "complexType")
								{
									xmlNode = null;
								}
							}
						}
						if (xmlNode != null)
						{
							XmlNode xmlNode3 = xmlDocument2.CreateElement(xmlNode.Prefix, "attribute", xmlNode.NamespaceURI);
							XmlAttribute xmlAttribute = xmlDocument2.CreateAttribute("name");
							xmlAttribute.Value = field.InternalName;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute);
							XmlAttribute xmlAttribute2 = xmlDocument2.CreateAttribute("type");
							xmlAttribute2.Value = "x:string";
							xmlNode3.Attributes.SetNamedItem(xmlAttribute2);
							XmlAttribute xmlAttribute3 = xmlDocument2.CreateAttribute("d", "displayName", "http://schemas.microsoft.com/sharepoint/dsp");
							xmlAttribute3.Value = field.Title;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute3);
							XmlAttribute xmlAttribute4 = xmlDocument2.CreateAttribute("d", "filterSupport", "http://schemas.microsoft.com/sharepoint/dsp");
							xmlAttribute4.Value = "IsNull;IsNotNull;Eq;Neq;Lt;Gt;Leq;Geq;";
							xmlNode3.Attributes.SetNamedItem(xmlAttribute4);
							xmlNode.AppendChild(xmlNode3);
						}
					}
				}
				if ((int)eQueryType != 1)
				{
					XmlDocument dataXMLDom2 = GetDataXMLDom();
					foreach (XmlNode childNode2 in dataXMLDom2.DocumentElement.ChildNodes)
					{
						XmlNode newChild2 = xmlDocument2.ImportNode(childNode2, deep: true);
						documentElement.AppendChild(newChild2);
					}
					foreach (XmlNode attribute in dataXMLDom2.DocumentElement.Attributes)
					{
						XmlNode namedItem = xmlDocument2.ImportNode(attribute, deep: true);
						documentElement.Attributes.SetNamedItem(namedItem);
					}
				}
				return xmlDocument2;
			}
			if (_dataSource is SPWorkflowDataSource)
			{
				if (_dataSource.GetView(string.Empty) is SPWorkflowDataSourceView sPWorkflowDataSourceView)
				{
					DataSourceSelectArguments arguments2 = new DataSourceSelectArguments();
					sPWorkflowDataSourceView.Select(arguments2, OnDataSelected);
					XmlDocument xmlDocument3 = new XmlDocument();
					StringBuilder stringBuilder3 = new StringBuilder();
					stringBuilder3.Append("<");
					stringBuilder3.Append("dsQueryResponse");
					stringBuilder3.Append(">\n");
					stringBuilder3.Append(_dataNavigator.InnerXml);
					if ((int)eQueryType != 2)
					{
						stringBuilder3.Append(sPWorkflowDataSourceView.GetSchema());
					}
					stringBuilder3.Append("</");
					stringBuilder3.Append("dsQueryResponse");
					stringBuilder3.Append(">\n");
					xmlDocument3.LoadXml(stringBuilder3.ToString());
					return xmlDocument3;
				}
			}
			else
			{
				if (_dataSource is IHierarchicalDataSource)
				{
					return DataFormWebPart.GetHierarchicalDocument((IHierarchicalDataSource)_dataSource);
				}
				DataSourceView view = _dataSource.GetView(string.Empty);
				if (view != null)
				{
					DataSourceSelectArguments arguments3 = new DataSourceSelectArguments();
					view.Select(arguments3, OnDataSelected);
					if (_dataView != null)
					{
						StringBuilder stringBuilder4 = new StringBuilder();
						stringBuilder4.Append("<");
						stringBuilder4.Append("dsQueryResponse");
						stringBuilder4.Append(">\n");
						if ((int)eQueryType != 2)
						{
							stringBuilder4.Append(GetDataTableXMLString(_dataView.Table, schema: true));
						}
						stringBuilder4.Append("</");
						stringBuilder4.Append("dsQueryResponse");
						stringBuilder4.Append(">\n");
						if (_xslLvwp != null && _xslLvwp.SPList.DataSource != null)
						{
							stringBuilder4.Replace(GenericResultRoot, ListResultRoot);
						}
						XmlDocument xmlDocument4 = new XmlDocument();
						xmlDocument4.LoadXml(stringBuilder4.ToString());
						XmlNode documentElement2 = xmlDocument4.DocumentElement;
						if ((int)eQueryType != 1)
						{
							XmlDocument dataXMLDom3 = GetDataXMLDom();
							foreach (XmlNode childNode3 in dataXMLDom3.DocumentElement.ChildNodes)
							{
								XmlNode newChild3 = xmlDocument4.ImportNode(childNode3, deep: true);
								documentElement2.AppendChild(newChild3);
							}
						}
						return xmlDocument4;
					}
					return GetDataXMLDom();
				}
			}
		}
		return null;
	}
}
