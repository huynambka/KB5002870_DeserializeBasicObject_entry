using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.InfoPath.Server.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal class DataAdapterListDataProvider : DataAdapter, IListItemDataProvider
{
	internal sealed class SolutionToListFieldMapping
	{
		private ListField _first;

		private SPField _second;

		internal ListField SoutionFieldInfo => _first;

		internal SPField SharePointFieldInfo
		{
			get
			{
				return _second;
			}
			set
			{
				_second = value;
			}
		}

		internal SolutionToListFieldMapping(ListField first, SPField second)
		{
			_first = first;
			_second = second;
		}
	}

	private delegate void SimpleTryBlockExecutor();

	private class XmlResult
	{
		internal XmlReader Reader { get; set; }

		internal Dictionary<string, int> IdToVersionMap { get; set; }

		internal XmlResult()
		{
			IdToVersionMap = new Dictionary<string, int>();
		}
	}

	private class ConnectorAndFieldInfo
	{
		private ItemFieldConnector _connector;

		private ListField _fieldInfo;

		internal ItemFieldConnector Connector => _connector;

		internal ListField FieldInfo => _fieldInfo;

		internal ConnectorAndFieldInfo(ItemFieldConnector connector, ListField fieldInfo)
		{
			_fieldInfo = fieldInfo;
			_connector = connector;
		}
	}

	protected enum TrackingStatus
	{
		New,
		Modified,
		Deleted
	}

	internal class SPListItemResultListItemIterator : DataAdapterSharepointListQuery.ResultListItemIterator
	{
		private enum Position
		{
			BeforeItem,
			AtItem,
			AfterItem
		}

		private DataAdapterSharepointListQuery.ResultListItem _item;

		private Position _position;

		internal override DataAdapterSharepointListQuery.ResultListItem Current
		{
			get
			{
				if (_position != Position.AtItem)
				{
					return null;
				}
				return _item;
			}
		}

		internal SPListItemResultListItemIterator(DataAdapterSharepointListQuery.ResultListItem item)
		{
			if (item != null)
			{
				_position = Position.BeforeItem;
				_item = item;
			}
			else
			{
				_position = Position.AfterItem;
			}
		}

		internal override bool MoveNext()
		{
			switch (_position)
			{
			case Position.BeforeItem:
				_position = Position.AtItem;
				return true;
			default:
				_position = Position.AfterItem;
				return false;
			}
		}
	}

	internal const string ItemFieldsNamespaceAuxPrefix = "d";

	internal const string ItemFieldsNamespaceAux = "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields";

	internal const string ItemFieldsNamespaceMainPrefix = "my";

	internal const string ItemFieldsNamespaceMain = "http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields";

	internal const string DataFieldsPrefix = "dfs";

	internal const string DataFieldsNamespaceUri = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

	internal const string DataFieldsNodeName = "dataFields";

	internal const string QueryFieldsPrefix = "q";

	internal const string QueryFieldsNamespaceUri = "http://schemas.microsoft.com/office/infopath/2009/WSSList/queryFields";

	internal const string DataFieldsXml = "<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields></dfs:dataFields></dfs:myFields>";

	internal const string DataAndQueryFieldsXml = "<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\" xmlns:q=\"http://schemas.microsoft.com/office/infopath/2009/WSSList/queryFields\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><dfs:queryFields><q:SharePointListItem_RW></q:SharePointListItem_RW></dfs:queryFields><dfs:dataFields></dfs:dataFields></dfs:myFields>";

	internal const string XpathSchemaChoices = "//*[local-name()='CHOICES']";

	internal const string XpathSchemaChoice = "*[local-name()='CHOICE']";

	internal const string NodeNameChoice = "SharePointListChoice_RW";

	internal const string AttributeDisplayNameChoice = "DisplayName";

	internal const string XpathItem = "*[local-name()='SharePointListItem_RW']";

	internal const string XpathFirstItem = "//*[local-name()='SharePointListItem_RW']";

	internal const string XpathId = "*[local-name()='ID']";

	internal const string XpathTitle = "*[local-name()='Title']";

	internal const string XpathQueryId = "//*[local-name()='queryFields']/*[local-name()='SharePointListItem_RW']/*[local-name()='ID']";

	internal const string XpathListItemId = "//*[local-name()='dataFields']/*[local-name()='SharePointListItem_RW']/*[local-name()='ID']";

	internal const string NodeNameItem = "SharePointListItem_RW";

	internal const string FormatXpathAuxItemById = "/dfs:myFields/dfs:dataFields/d:SharePointListItem_RW[d:ID='{0}']";

	internal const string NodeNameItemId = "ID";

	internal const string NodeNameAttachments = "Attachments";

	internal const string XpathAttachmentsNode = "*[local-name()='Attachments']";

	internal const string NodeNameAttachItem = "attachmentURL";

	internal const string FieldNameAttachments = "Attachments";

	internal const string FieldNameId = "ID";

	internal const string NodeNameAppendOnlyValue = "Value";

	internal const string NodeNameAppendOnlyHistory = "History";

	internal const string NodeNameAppendOnlyHistoryName = "Name";

	internal const string NodeNameAppendOnlyHistoryDateTime = "DateTime";

	internal const string NodeNameAppendOnlyHistoryValue = "HistoryValue";

	internal const string FieldTypeCalculated = "Calculated";

	internal const string FieldNameVersion = "owshiddenversion";

	internal const string SoapNodeNameEnvelope = "Envelope";

	internal const string SoapNodeNameBody = "Body";

	internal const string TrackingEventListenterXpath = "/dfs:myFields/dfs:dataFields";

	internal const string TrackingNamespacePrefix = "xdado";

	internal const string TrackingNamespace = "http://schemas.microsoft.com/office/infopath/2003/adomapping";

	internal const string TrackingRootNodeName = "trackingData";

	internal const string TrackingItemNodeName = "diffItem";

	internal const string TrackingAttachmentNodeName = "diffAttachItem";

	internal const string TrackingStatusAttributeName = "Status";

	internal const string TrackingIdAttributeName = "ID";

	internal const string TrackingDataModifiedAttributeName = "dataModified";

	internal const string TrackingStatusDirty = "Dirty";

	internal const string TrackingStatusDelete = "Delete";

	internal const string TrackingItemByIdXpathFormat = "*[local-name()='diffItem' and @ID='{0}']";

	internal const string TrackingAttachmentByIdXpathFormat = "*[local-name()='diffAttachItem' and @ID='{0}']";

	internal const string TrackingRootXpath = "/*[local-name()='myFields']/*[local-name()='trackingData']";

	internal const string TrackingItemNodeXpath = "*[local-name() = 'diffItem']";

	internal const string TrackingAttachmentNodeXpath = "*[local-name() = 'diffAttachItem']";

	internal const int ItemIdInvalid = 0;

	internal static XmlNamespaceManager AdapterNamespaceManager = CreateDefaultNamespaceManager();

	private static List<string> SupportedQueryFieldTypes = new List<string>(new string[10] { "Counter", "Text", "Number", "Currency", "User", "Lookup", "DateTime", "Boolean", "Choice", "Integer" });

	private string _name;

	private string _siteUrl;

	private Guid _listGuid;

	private string _relativeListUrl;

	private string _infopathGroup;

	private string _dataObjectName;

	private bool _queryOnLoad;

	private bool _queryAllowed;

	private bool _queryOneItemOnly;

	private bool _queryThisFormOnly;

	private ListContentTypeVersion _listVersion;

	private string _choicesDataObjectName;

	private string _sortBy;

	private bool _sortAscending;

	private SPContentTypeId _contentTypeId;

	private List<ListField> _listFields;

	private ParsedXPath _match;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	internal override string UdcType => "SharePointList";

	internal string DataObjectName => _dataObjectName;

	internal string SiteUrl => _siteUrl;

	internal List<ListField> ListFields => _listFields;

	internal ListContentTypeVersion ContentTypeVersion => _listVersion;

	internal SPContentTypeId ContentTypeId => _contentTypeId;

	internal Guid ListId
	{
		get
		{
			return _listGuid;
		}
		set
		{
			_listGuid = value;
		}
	}

	internal DataAdapterListDataProvider()
	{
		_listFields = new List<ListField>();
	}

	internal DataAdapterListDataProvider(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		_solution = solution;
		Deserialize(reader);
		if (_match != null)
		{
			((XmlEvent)_solution.DataObjects[string.Empty].InternalXmlEventsManagerAfter[_match.Token]).Changed += new XmlChangedEventHandler(DataAdapterListDataProvider_Changed);
		}
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.Write(_siteUrl);
		writer.Write(_listGuid.ToString());
		writer.Write(_relativeListUrl);
		writer.Write(_infopathGroup);
		writer.WriteObjectList(_listFields);
		writer.Write(_queryOnLoad);
		writer.WriteStringOrNull(_dataObjectName);
		writer.Write(_queryAllowed);
		writer.Write(_queryOneItemOnly);
		writer.Write(_queryThisFormOnly);
		writer.Write(((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref _contentTypeId)/*cast due to .constrained prefix*/).ToString());
		_listVersion.Serialize(writer);
		writer.WriteStringOrNull(_choicesDataObjectName);
		writer.WriteStringOrNull(_sortBy);
		writer.Write(_sortAscending);
		ParsedXPath.SerializationHelper.Serialize(writer, _match);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		_name = reader.ReadString();
		_siteUrl = reader.ReadString();
		string g = reader.ReadString();
		_listGuid = new Guid(g);
		_relativeListUrl = reader.ReadString();
		_infopathGroup = reader.ReadString();
		reader.ReadObjectList(_listFields, delegate(EnhancedBinaryReader innerReader, out ListField item)
		{
			item = new ListField(reader);
		});
		_queryOnLoad = reader.ReadBoolean();
		_dataObjectName = reader.ReadStringOrNull();
		_queryAllowed = reader.ReadBoolean();
		_queryOneItemOnly = reader.ReadBoolean();
		_queryThisFormOnly = reader.ReadBoolean();
		string text = reader.ReadString();
		_contentTypeId = new SPContentTypeId(text);
		_listVersion = new ListContentTypeVersion(reader);
		_choicesDataObjectName = reader.ReadStringOrNull();
		_sortBy = reader.ReadStringOrNull();
		_sortAscending = reader.ReadBoolean();
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(_solution.XPathManager);
		_match = serializationHelper.Deserialize(reader);
		BaseDeserialize(reader);
		if (!string.IsNullOrEmpty(_dataObjectName) && _solution.DataObjects.TryGetValue(_dataObjectName, out var value))
		{
			XmlDocument seedDocument = CreateSeedForSecondaryDataSource();
			value.CreateSeedDocument(seedDocument);
		}
	}

	private XmlDocument CreateSeedForSecondaryDataSource()
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.PreserveWhitespace = true;
		safeXmlDocument.SafeLoadXml("<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\" xmlns:q=\"http://schemas.microsoft.com/office/infopath/2009/WSSList/queryFields\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><dfs:queryFields><q:SharePointListItem_RW></q:SharePointListItem_RW></dfs:queryFields><dfs:dataFields></dfs:dataFields></dfs:myFields>");
		XmlNode xmlNode = safeXmlDocument.SelectSingleNode("//*[local-name()='SharePointListItem_RW']");
		foreach (ListField listField in _listFields)
		{
			if (SupportedQueryFieldTypes.Contains(listField.FieldType))
			{
				XmlElement xmlElement = safeXmlDocument.CreateElement("q", listField.FieldInternalName, "http://schemas.microsoft.com/office/infopath/2009/WSSList/queryFields");
				xmlElement.SetAttribute("xsi:nil", "true");
				xmlNode.AppendChild(xmlElement);
			}
		}
		return safeXmlDocument;
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		_solution = solution;
		if (string.IsNullOrEmpty(_name))
		{
			_name = dataAdapterNode.GetAttribute("name", string.Empty);
		}
		_siteUrl = dataAdapterNode.GetAttribute("siteURL", string.Empty);
		string attribute = dataAdapterNode.GetAttribute("sharePointListID", string.Empty);
		if (!string.IsNullOrEmpty(attribute))
		{
			_listGuid = new Guid(attribute);
		}
		_relativeListUrl = dataAdapterNode.GetAttribute("relativeListUrl", string.Empty);
		_infopathGroup = dataAdapterNode.GetAttribute("infopathGroup", string.Empty);
		_queryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_queryOneItemOnly = dataAdapterNode.GetAttribute("queryOneItemOnly", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_choicesDataObjectName = dataAdapterNode.GetAttribute("sharePointListChoices", string.Empty);
		string attribute2 = dataAdapterNode.GetAttribute("contentTypeID", string.Empty);
		if (string.IsNullOrEmpty(attribute2))
		{
			_contentTypeId = SPContentTypeId.Empty;
		}
		else
		{
			_contentTypeId = new SPContentTypeId(attribute2);
		}
		_sortBy = dataAdapterNode.GetAttribute("sortBy", string.Empty);
		_sortAscending = dataAdapterNode.GetAttribute("sortAscending", string.Empty).Equals("yes", StringComparison.Ordinal);
		XPathNodeIterator xPathNodeIterator = dataAdapterNode.Select("xsf:field", solutionNamespaceManager);
		foreach (XPathNavigator item2 in xPathNodeIterator)
		{
			string attribute3 = item2.GetAttribute("internalName", string.Empty);
			string attribute4 = item2.GetAttribute("hiddenFieldName", string.Empty);
			bool boolValue = GetBoolValue(item2, "required");
			bool boolValue2 = GetBoolValue(item2, "appendOnly");
			string attribute5 = item2.GetAttribute("auxDomName", string.Empty);
			string attribute6 = item2.GetAttribute("showFieldName", string.Empty);
			string attribute7 = item2.GetAttribute("type", string.Empty);
			ListField item = new ListField(attribute3, attribute4, attribute7, boolValue, boolValue2, attribute5, attribute6);
			_listFields.Add(item);
		}
		string attribute8 = dataAdapterNode.GetAttribute("version", string.Empty);
		_listVersion = new ListContentTypeVersion(attribute8);
		DataAdapterSharepointListQuery.GetSecondaryDataSourceInfo(dataAdapterNode, solutionNamespaceManager, ref _dataObjectName, ref _name, ref _queryOnLoad);
		if (Kind == DataAdapterKind.Query && string.IsNullOrEmpty(DataObjectName))
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
			xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			_match = _solution.XPathManager.CreateXPath("/dfs:myFields/dfs:dataFields", xmlNamespaceManager, ConverterLogId.ConverterXPathParsingFailedGenericXsf, ConverterLogLocation.Manifest(dataAdapterNode));
		}
		if (!string.IsNullOrEmpty(_dataObjectName) && _solution.DataObjects.TryGetValue(_dataObjectName, out var value))
		{
			XmlDocument seedDocument = CreateSeedForSecondaryDataSource();
			value.CreateSeedDocument(seedDocument);
		}
		ReadDclInformation(serverConfigNode, "xsf2:sharepointListAdapterRWExtension", solutionNamespaceManager);
		_queryThisFormOnly = false;
		XPathNavigator xPathNavigator2 = dataAdapterNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterRWExtension[@ref = {0}]/@queryThisFormOnly", new object[1] { XPathPrintVisitor.EscapeQuotesForXPath(_name) }), solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			_queryThisFormOnly = xPathNavigator2.Value.Equals("yes", StringComparison.Ordinal);
		}
	}

	private static bool GetBoolValue(XPathNavigator fieldNode, string attributeName)
	{
		string attribute = fieldNode.GetAttribute(attributeName, string.Empty);
		return !string.IsNullOrEmpty(attribute) && string.Equals(attribute, "yes", StringComparison.OrdinalIgnoreCase);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProvider(this, document);
	}

	internal unsafe ListProviderQueryInformation Execute(string siteUrl, Guid listId, SPContentTypeId contentTypeId, Document document, Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProvider documentAdapter, bool useDcl, XPathNavigator queryFields, XPathNavigator resultFields, bool isListItemEditing, bool discoveryOnly, out long auxDomSize)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		using (new AllowAccessDeniedException(allowAccessDenied: true))
		{
			bool needRegenerateChoice = false;
			Dictionary<string, SolutionToListFieldMapping> existingFields = null;
			bool isMainDataSourceQuery = string.IsNullOrEmpty(DataObjectName);
			bool isContentTypeSetThroughOM = contentTypeId != SPContentTypeId.Empty;
			_ = _queryOneItemOnly;
			auxDomSize = 0L;
			if (!isContentTypeSetThroughOM)
			{
				contentTypeId = ContentTypeId;
			}
			ListProviderQueryInformation queryInformation;
			if (isListItemEditing && isMainDataSourceQuery)
			{
				try
				{
					queryInformation = LocalListItemQuery(contentTypeId, document, resultFields, ref needRegenerateChoice, ref existingFields, out auxDomSize);
				}
				catch (SchemaValidationException ex)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium))
					{
						ULS.SendTraceTag(1831942256u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "DataAdapterListDataProvider.Execute - Failed LocalListItemQuery. contentTypeId = {0}. {1}", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), ex.ErrorMessage);
					}
					throw;
				}
			}
			else
			{
				queryInformation = new ListProviderQueryInformation();
				bool isUrlSetThroughOM = true;
				if (string.IsNullOrEmpty(siteUrl))
				{
					siteUrl = SiteUrl;
					isUrlSetThroughOM = false;
				}
				string mappedSiteUrl = DataAdapterUtil.GetDomainSafeUrl(this, document, siteUrl, useDcl);
				bool flag = DataAdapterSharepointListQuery.IsUriLocal(CreateUriForDataConnection(document, mappedSiteUrl, UriKind.Absolute));
				using DataAdapterCredentials dataAdapterCredentials = documentAdapter.GetUdcCredentials(flag);
				PartialTrustExecutorHelper.DataConnectionSettingsSupported(this, dataAdapterCredentials, flag, InfoPathResourceManager.Ids.UserCodeSharePointListImpersonationNotSupported, InfoPathResourceManager.Ids.UserCodeSharePointListNonLocalNotSupported);
				if (flag)
				{
					List<SolutionToListFieldMapping> namesOfRemovedFields = null;
					long localAuxDomSize = 0L;
					DataAdapterUtil.Impersonate(new DataAdapterInformation(Name, Kind), dataAdapterCredentials.UserName, dataAdapterCredentials.Password, delegate(bool impersonatedIdentity)
					{
						//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
						//IL_007a: Unknown result type (might be due to invalid IL or missing references)
						//IL_008b: Unknown result type (might be due to invalid IL or missing references)
						//IL_0090: Unknown result type (might be due to invalid IL or missing references)
						//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
						//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
						//IL_0117: Unknown result type (might be due to invalid IL or missing references)
						//IL_0203: Unknown result type (might be due to invalid IL or missing references)
						//IL_0289: Unknown result type (might be due to invalid IL or missing references)
						using WebHolder webHolder = new WebHolder();
						SPList list = GetList(webHolder, impersonatedIdentity, document, mappedSiteUrl, isUrlSetThroughOM, listId);
						queryInformation.Remote = false;
						if (!isContentTypeSetThroughOM)
						{
							contentTypeId = AdjustContentTypeId(contentTypeId, document, list);
						}
						queryInformation.ListId = list.ID;
						queryInformation.AbsoluteWebUrl = list.ParentWeb.Url;
						queryInformation.ContentTypeId = contentTypeId;
						if (!discoveryOnly && contentTypeId != SPContentTypeId.Empty)
						{
							CheckSchema(list, contentTypeId, out needRegenerateChoice, out existingFields);
							if (existingFields != null)
							{
								namesOfRemovedFields = CollectRemovedFieldsNames(existingFields);
							}
						}
						DataAdapterSharepointListQuery.ResultListItemIterator resultListItemIterator = null;
						if (_queryThisFormOnly)
						{
							if (!document.New)
							{
								SPFile file = list.ParentWeb.GetFile(document.XmlLocation);
								SPListItem item = file.Item;
								queryInformation.Remote = false;
								queryInformation.ListId = item.ParentList.ID;
								queryInformation.AbsoluteWebUrl = item.ParentList.ParentWeb.Url;
								queryInformation.ContentTypeId = SPContentTypeId.Empty;
								if (!discoveryOnly)
								{
									resultListItemIterator = new SPListItemResultListItemIterator(new DataAdapterSharepointListQuery.SPListResultListItem(item));
								}
							}
						}
						else if (!discoveryOnly)
						{
							uint rowLimit = (_queryOneItemOnly ? 1u : uint.MaxValue);
							SPQuery val = CreateQueryFilter(queryFields, namesOfRemovedFields, document, isMainDataSourceQuery, contentTypeId, rowLimit);
							SPListItemCollection items = list.GetItems(val);
							resultListItemIterator = new DataAdapterSharepointListQuery.SPListResultListItemIterator(items);
						}
						if (!discoveryOnly && resultListItemIterator != null)
						{
							ItemFieldConnector.Context context = new ItemFieldConnector.Context(list.Fields, document);
							XmlResult scratchDom = PopulateXmlForMultipleItems(context, resultListItemIterator, existingFields, out localAuxDomSize);
							TraceSchemaValidationException("DataAdapterListDataProvider.Execute - Failed CommitResultFields.", delegate
							{
								CommitResultFields(document, resultFields, scratchDom);
							});
						}
					});
					auxDomSize = localAuxDomSize;
				}
				else
				{
					if (listId == Guid.Empty)
					{
						listId = _listGuid;
					}
					queryInformation.Remote = true;
					queryInformation.ListId = listId;
					queryInformation.AbsoluteWebUrl = siteUrl;
					queryInformation.ContentTypeId = SPContentTypeId.Empty;
					if (discoveryOnly)
					{
						auxDomSize = 0L;
					}
					else
					{
						List<DataAdapterSharepointListQuery.IListFieldInfo> fields = new List<DataAdapterSharepointListQuery.IListFieldInfo>();
						_listFields.ForEach(delegate(ListField item)
						{
							fields.Add(item);
						});
						siteUrl = UrlUtils.EnsureTrailingSlash(siteUrl);
						long localAuxDomSize2 = 0L;
						string soapMessage = BuildSoapMessage(queryFields, document, listId);
						DataAdapterSharepointListQuery.ExecuteNonLocalQuery(this, siteUrl, dataAdapterCredentials, soapMessage, delegate(DataAdapterSharepointListQuery.ResultListItemIterator listItemsResult)
						{
							localAuxDomSize2 = 0L;
							XmlResult scratchDom = PopulateXmlForMultipleItems(new ItemFieldConnector.Context(document), listItemsResult, null, out localAuxDomSize2);
							TraceSchemaValidationException("DataAdapterListDataProvider.Execute - Failed CommitResultFields.", delegate
							{
								CommitResultFields(document, resultFields, scratchDom);
							});
						});
						auxDomSize = localAuxDomSize2;
					}
				}
			}
			if (!discoveryOnly && isMainDataSourceQuery)
			{
				if (needRegenerateChoice && existingFields != null)
				{
					RegenrateChoiceXml(document, existingFields);
				}
				RemoveTrackingInformation(resultFields);
			}
			return queryInformation;
		}
	}

	private static void TraceSchemaValidationException(string message, SimpleTryBlockExecutor proc)
	{
		if (!ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium))
		{
			proc();
			return;
		}
		try
		{
			proc();
		}
		catch (SchemaValidationException ex)
		{
			ULS.SendTraceTag(1831942260u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Schema Validation Failed. {0} {1}", message, ex.ErrorMessage);
			throw;
		}
	}

	private SPContentTypeId AdjustContentTypeId(SPContentTypeId contentTypeId, Document document, SPList parentList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (contentTypeId != SPContentTypeId.Empty)
		{
			SPContentType contentTypeFromList = GetContentTypeFromList(parentList, contentTypeId);
			if (contentTypeFromList == null)
			{
				ULS.SendTraceTag(1831942261u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Expected content type matching id {0} not found on list {1} for dataAdapter:{2} in XSN:{3}. Reporting DataAdapterException for No Content Type.", contentTypeId, (parentList != null) ? parentList.Title : "NULL", string.IsNullOrEmpty(Name) ? "Main adapter" : Name, document.HostInformation.AbsoluteSolutionLocation);
				DataAdapterException ex = CreateNoContentTypeException();
				throw ex;
			}
			contentTypeId = contentTypeFromList.Id;
		}
		return contentTypeId;
	}

	private static Guid GetMainListAdapterListId(Document document)
	{
		if (!document.Solution.Information.IsListItemForm)
		{
			return Guid.Empty;
		}
		DataAdapterListDataProvider dataAdapterListDataProvider = document.Solution.DataAdapters.MainQueryAdapter as DataAdapterListDataProvider;
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProvider dataAdapterListDataProvider2 = document.DataAdapters[dataAdapterListDataProvider.Name] as Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterListDataProvider;
		Guid result = dataAdapterListDataProvider2.QueriedListId;
		if (result.Equals(Guid.Empty))
		{
			result = ((!dataAdapterListDataProvider2.ListId.Equals(Guid.Empty)) ? dataAdapterListDataProvider2.ListId : dataAdapterListDataProvider.ListId);
		}
		return result;
	}

	private static int GetCurrentListItemId(Document document)
	{
		if (document.Solution.Information.IsListItemForm)
		{
			XPathNodeIterator xPathNodeIterator = document.MainXml.CreateNavigator().Select("//*[local-name()='dataFields']/*[local-name()='SharePointListItem_RW']/*[local-name()='ID']");
			if (xPathNodeIterator != null && xPathNodeIterator.MoveNext())
			{
				XPathNavigator current = xPathNodeIterator.Current;
				if (current != null && !string.IsNullOrEmpty(current.Value) && !xPathNodeIterator.MoveNext())
				{
					if (!int.TryParse(current.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
					{
						return 0;
					}
					return result;
				}
			}
		}
		return 0;
	}

	string IListItemDataProvider.UrlEncodedListId(Document document)
	{
		if (document.Solution.Information.IsListItemForm)
		{
			return HttpEncodingUtility.UrlPathEncode(GetMainListAdapterListId(document).ToString("D", CultureInfo.InvariantCulture));
		}
		return string.Empty;
	}

	SPContext IListItemDataProvider.GetCurrentListItemContext(Document document)
	{
		if (document.HostInformation.IsListItemPage)
		{
			return SPContext.Current;
		}
		if (document.Solution.Information.IsListItemForm)
		{
			Guid mainListAdapterListId = GetMainListAdapterListId(document);
			if (mainListAdapterListId != Guid.Empty)
			{
				SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
				int currentListItemId = GetCurrentListItemId(document);
				SPContext context;
				if (currentListItemId != 0)
				{
					context = SPContext.GetContext(HttpContext.Current, currentListItemId, mainListAdapterListId, val);
				}
				else
				{
					context = SPContext.GetContext(HttpContext.Current, (string)null, mainListAdapterListId, val);
					if (context != null)
					{
						context.ItemId = 0;
					}
				}
				return context;
			}
		}
		return null;
	}

	string IListItemDataProvider.GetListItemQueryParameterString(Document document)
	{
		if (document.Solution.Information.IsListItemForm)
		{
			int num = 0;
			Guid mainListAdapterListId = GetMainListAdapterListId(document);
			num = GetCurrentListItemId(document);
			string text = mainListAdapterListId.ToString("D", CultureInfo.InvariantCulture);
			if (num <= 0)
			{
				return text;
			}
			return text + "&ID=" + num;
		}
		return string.Empty;
	}

	private ListProviderQueryInformation LocalListItemQuery(SPContentTypeId contentTypeId, Document document, XPathNavigator resultFields, ref bool needRegenerateChoice, ref Dictionary<string, SolutionToListFieldMapping> existingFields, out long auxDomSize)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		SPListItem val = null;
		SPList list = SPContext.Current.List;
		if (contentTypeId != SPContentTypeId.Empty)
		{
			contentTypeId = AdjustContentTypeId(contentTypeId, document, list);
			CheckSchema(list, contentTypeId, out needRegenerateChoice, out existingFields);
			val = GetCurrentListItem();
			if (val == null)
			{
				flag = true;
			}
			SPListItemVersion listItemVersion = SPContext.Current.ListItemVersion;
			bool flag2 = listItemVersion == null || listItemVersion.IsCurrentVersion;
			if (!document.HostInformation.ReadOnlyRendering && (!document.HostInformation.IsListItemPage || !document.HostInformation.ListIsDisplayPage))
			{
				bool flag3 = ((!flag) ? ((SPSecurableObject)val).DoesUserHavePermissions((SPBasePermissions)4) : list.DoesUserHavePermissions((SPBasePermissions)2, true));
				if (!flag2 || !flag3)
				{
					SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
				}
			}
			if (!IsContentTypeExpected(val, contentTypeId))
			{
				ReportUnexpectedContentType(val.ContentType);
			}
			if (flag)
			{
				CreateNewItem(document, list, resultFields, existingFields, out auxDomSize);
			}
			else
			{
				PopulateXmlForSingleItem(val, flag2 ? null : listItemVersion, resultFields, existingFields, document, out auxDomSize);
			}
			ListProviderQueryInformation listProviderQueryInformation = new ListProviderQueryInformation();
			listProviderQueryInformation.Remote = false;
			listProviderQueryInformation.ListId = list.ID;
			listProviderQueryInformation.AbsoluteWebUrl = list.ParentWeb.Url;
			listProviderQueryInformation.ContentTypeId = contentTypeId;
			return listProviderQueryInformation;
		}
		DataAdapterException ex = CreateNoContentTypeException();
		throw ex;
	}

	private unsafe SPQuery CreateQueryFilter(XPathNavigator queryFields, List<SolutionToListFieldMapping> namesOfRemovedFields, Document document, bool isMainQuery, SPContentTypeId contentTypeId, uint rowLimit)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		XPathNavigator xPathNavigator = null;
		List<SharePointQueryCreator.QueryComponent> list = new List<SharePointQueryCreator.QueryComponent>();
		List<SharePointQueryCreator.QueryComponent> list2 = new List<SharePointQueryCreator.QueryComponent>();
		if (isMainQuery && contentTypeId != SPContentTypeId.Empty)
		{
			list.Add(SharePointQueryCreator.QueryComponent.FieldEquals("ContentTypeId", ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString(), "String"));
		}
		if (_queryThisFormOnly)
		{
			string fileName = Path.GetFileName(document.XmlLocation);
			list.Add(SharePointQueryCreator.QueryComponent.FieldEquals("FileLeafRef", fileName, "Text", SharePointQueryCreator.QueryComponent.FieldFlags.None));
		}
		else if (queryFields != null)
		{
			xPathNavigator = queryFields.SelectSingleNode("*[local-name()='SharePointListItem_RW']");
		}
		if (xPathNavigator != null)
		{
			foreach (ListField fieldInfo in ListFields)
			{
				if (fieldInfo.CanUseInQuery() && (namesOfRemovedFields == null || !namesOfRemovedFields.Exists((SolutionToListFieldMapping info) => fieldInfo.FieldInternalName.Equals(info.SoutionFieldInfo.FieldInternalName, StringComparison.Ordinal))))
				{
					XPathNavigator nodeByField = fieldInfo.GetNodeByField(xPathNavigator);
					if (nodeByField != null && !string.IsNullOrEmpty(nodeByField.Value))
					{
						list.Add(SharePointQueryCreator.QueryComponent.FieldEquals(fieldInfo.FieldInternalName, nodeByField.Value, fieldInfo.FieldType, SharePointQueryCreator.QueryComponent.FieldFlags.UseLookupById));
					}
				}
			}
		}
		SPQuery val;
		if (list.Count > 0)
		{
			val = new SPQuery();
			val.Query = SharePointQueryCreator.BuildQuery(list);
		}
		else
		{
			val = SharePointQueryCreator.CreateQueryAll(rowLimit);
		}
		if (!string.IsNullOrEmpty(DataObjectName))
		{
			DataAdapterListDataProvider dataAdapterListDataProvider = base.Solution.DataAdapters.MainQueryAdapter as DataAdapterListDataProvider;
			ListField listField = null;
			if (dataAdapterListDataProvider != null)
			{
				listField = dataAdapterListDataProvider.ListFields.Find((ListField field) => field.AuxDomName.Equals(Name, StringComparison.Ordinal) && !string.IsNullOrEmpty(field.ShowFieldName));
				if (listField != null)
				{
					SPQuery obj = val;
					obj.Query += SharePointQueryCreator.CreateOrderBy(listField.ShowFieldName, ascending: true);
				}
			}
			if (listField == null && !string.IsNullOrEmpty(_sortBy))
			{
				SPQuery obj2 = val;
				obj2.Query += SharePointQueryCreator.CreateOrderBy(_sortBy, _sortAscending);
			}
		}
		foreach (ListField listField2 in ListFields)
		{
			list2.Add(SharePointQueryCreator.QueryComponent.FieldRef(listField2.FieldInternalName));
		}
		val.ViewFields = SharePointQueryCreator.BuildViewFields(list2);
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		if (rowLimit != 0)
		{
			val.RowLimit = rowLimit;
		}
		else
		{
			val.RowLimit = 200u;
		}
		return val;
	}

	private DataAdapterException CreateNoContentTypeException()
	{
		return new DataAdapterException(this, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, InfoPathResourceManager.Ids.DataAdapterListItemPublishSchemaMismatch);
	}

	private static void ReportUnexpectedContentType(SPContentType sPContentType)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942266u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Unexpected content type {0} of an item detected.", sPContentType.Id);
		}
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
	}

	private void CreateNewItem(Document document, SPList list, XPathNavigator resultFields, Dictionary<string, SolutionToListFieldMapping> existingFields, out long auxDomSize)
	{
		if (document.New && !document.Dirty)
		{
			auxDomSize = 0L;
			if (existingFields == null)
			{
				return;
			}
			List<SolutionToListFieldMapping> list2 = CollectRemovedFieldsNames(existingFields);
			if (list2.Count == 0)
			{
				return;
			}
			XPathNavigator parentNode = resultFields.SelectSingleNode("*[local-name()='SharePointListItem_RW']");
			{
				foreach (SolutionToListFieldMapping item in list2)
				{
					XPathNavigator nodeByField = item.SoutionFieldInfo.GetNodeByField(parentNode);
					nodeByField.DeleteSelf();
				}
				return;
			}
		}
		SPListItem listItem = list.AddItem();
		PopulateXmlForSingleItem(listItem, null, resultFields, existingFields, document, out auxDomSize);
	}

	private static List<SolutionToListFieldMapping> CollectRemovedFieldsNames(Dictionary<string, SolutionToListFieldMapping> existingFields)
	{
		List<SolutionToListFieldMapping> list = new List<SolutionToListFieldMapping>();
		foreach (SolutionToListFieldMapping value in existingFields.Values)
		{
			if (value.SharePointFieldInfo == null)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private void PopulateXmlForSingleItem(SPListItem listItem, SPListItemVersion currentVersion, XPathNavigator resultFields, Dictionary<string, SolutionToListFieldMapping> existingFields, Document document, out long auxDomSize)
	{
		DataAdapterSharepointListQuery.ResultListItem item = ((currentVersion == null) ? ((DataAdapterSharepointListQuery.SPListResultListItemBase)new DataAdapterSharepointListQuery.SPListResultListItem(listItem)) : ((DataAdapterSharepointListQuery.SPListResultListItemBase)new DataAdapterSharepointListQuery.SPListResultVersionItem(currentVersion)));
		SPListItemResultListItemIterator listItems = new SPListItemResultListItemIterator(item);
		ItemFieldConnector.Context context = new ItemFieldConnector.Context(listItem.ParentList.Fields, document);
		XmlResult results = PopulateXmlForMultipleItems(context, listItems, existingFields, out auxDomSize);
		CommitResultFields(document, resultFields, results);
	}

	private static void PopulateMetadata(XPathNavigator resultFields, Dictionary<string, int> idToVersionMap)
	{
		XPathNodeIterator xPathNodeIterator = resultFields.Select("*[local-name()='SharePointListItem_RW']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			PopulateVersionMetadata(idToVersionMap, item);
			XPathNavigator xPathNavigator2 = item.SelectSingleNode("*[local-name()='Attachments']");
			if (xPathNavigator2 == null)
			{
				continue;
			}
			XPathNodeIterator xPathNodeIterator2 = xPathNavigator2.Select("attachmentURL");
			foreach (XPathNavigator item2 in xPathNodeIterator2)
			{
				InfoPathNodeMetadata metadata = GetMetadata(item2);
				metadata.SPFileAttachmentIsServerUrl = true;
				metadata.SPFileAttachmentSessionStateKey = null;
			}
		}
	}

	private static void PopulateVersionMetadata(Dictionary<string, int> idToVersionMap, XPathNavigator itemNode)
	{
		InfoPathNodeMetadata metadata = GetMetadata(itemNode);
		XPathNavigator xPathNavigator = itemNode.SelectSingleNode("*[local-name()='ID']");
		string value = xPathNavigator.Value;
		int value2 = 0;
		if (idToVersionMap.TryGetValue(value, out value2))
		{
			int itemId = int.Parse(value, CultureInfo.InvariantCulture);
			metadata.SetListItemVersion(itemId, value2);
		}
		else
		{
			metadata.SetListItemVersion(0, 0);
		}
	}

	internal static InfoPathNodeMetadata GetMetadata(XPathNavigator itemNode)
	{
		InfoPathNodeMetadata infoPathNodeMetadata = ((!(itemNode is IInfoPathNodeMetadata infoPathNodeMetadata2)) ? null : infoPathNodeMetadata2.Metadata);
		if (infoPathNodeMetadata == null)
		{
			ULS.SendTraceTag(1831942452u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.High, "Metadata not found for node. Failing with excpetion. Node name={0}", itemNode.Value);
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return infoPathNodeMetadata;
	}

	private void CommitResultFields(Document document, XPathNavigator resultFields, XmlResult results)
	{
		XmlReader reader = results.Reader;
		if (resultFields.NodeType == System.Xml.XPath.XPathNodeType.Element && resultFields.LocalName == "dataFields" && resultFields.NamespaceURI == "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution")
		{
			using (document.BlockOnInitCalculations())
			{
				resultFields.ReplaceSelf(reader);
			}
		}
		else
		{
			XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			xmlDocument.Load(reader);
			XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
			if (!xPathNavigator.MoveToChild(System.Xml.XPath.XPathNodeType.Element))
			{
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			WebServiceHelper.ReplaceChildren(xPathNavigator, resultFields, document);
		}
		if (string.IsNullOrEmpty(DataObjectName))
		{
			PopulateMetadata(resultFields, results.IdToVersionMap);
		}
	}

	private XmlResult PopulateXmlForMultipleItems(ItemFieldConnector.Context context, DataAdapterSharepointListQuery.ResultListItemIterator listItems, Dictionary<string, SolutionToListFieldMapping> existingFields, out long auxDomSize)
	{
		//IL_01a7: Expected O, but got Unknown
		XmlResult xmlResult = new XmlResult();
		List<ConnectorAndFieldInfo> list = new List<ConnectorAndFieldInfo>();
		ListField listField = null;
		foreach (ListField listField2 in _listFields)
		{
			if (existingFields != null && existingFields[listField2.FieldInternalName].SharePointFieldInfo == null)
			{
				continue;
			}
			ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField2);
			if (context.Fields == null || fieldConnector.IsFieldTypeExpected(context.Fields, listField2))
			{
				if (string.Equals(listField2.FieldInternalName, "ID", StringComparison.OrdinalIgnoreCase))
				{
					listField = listField2;
				}
				list.Add(new ConnectorAndFieldInfo(fieldConnector, listField2));
			}
		}
		string text = (string.IsNullOrEmpty(DataObjectName) ? "my" : "d");
		string text2 = (string.IsNullOrEmpty(DataObjectName) ? "http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields" : "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		using MemoryStream memoryStream = new MemoryStream();
		using DataAdapterCheckSizeStream dataAdapterCheckSizeStream = new DataAdapterCheckSizeStream(memoryStream, this);
		using (XmlWriter xmlWriter = XmlWriter.Create(dataAdapterCheckSizeStream))
		{
			xmlWriter.WriteStartElement("dfs", "dataFields", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
			try
			{
				while (listItems.MoveNext())
				{
					DataAdapterSharepointListQuery.ResultListItem current2 = listItems.Current;
					xmlWriter.WriteStartElement(text, "SharePointListItem_RW", text2);
					foreach (ConnectorAndFieldInfo item in list)
					{
						item.Connector.WritePropertyFromItem(context, current2, xmlWriter, item.FieldInfo, text, text2);
					}
					xmlWriter.WriteEndElement();
					if (string.IsNullOrEmpty(DataObjectName) && listField != null)
					{
						xmlResult.IdToVersionMap.Add(current2.GetValue(listField).ToString(), current2.ItemVersion());
					}
				}
			}
			catch (SPQueryThrottledException ex)
			{
				SPQueryThrottledException ex2 = ex;
				DataAdapterException ex3 = new DataAdapterException(new DataAdapterInformation(Name, Kind), DataAdapterExceptionType.Internal, (Exception)(object)ex2, ((Exception)(object)ex2).Message);
				throw ex3;
			}
			xmlWriter.WriteEndElement();
		}
		dataAdapterCheckSizeStream.Flush();
		memoryStream.Flush();
		auxDomSize = memoryStream.Length;
		xmlResult.Reader = XmlReader.Create(new MemoryStream(memoryStream.GetBuffer(), 0, (int)memoryStream.Length, writable: false));
		return xmlResult;
	}

	private void RegenrateChoiceXml(Document document, Dictionary<string, SolutionToListFieldMapping> existingFields)
	{
		if (existingFields == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		Microsoft.Office.InfoPath.Server.DocumentLifetime.DataObject dataObject = document.DataObjects[_choicesDataObjectName];
		XPathNavigator xPathNavigator = dataObject.Xml.CreateNavigator();
		foreach (ListField listField in _listFields)
		{
			if (existingFields[listField.FieldInternalName].SharePointFieldInfo == null)
			{
				continue;
			}
			ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(listField);
			if (fieldConnector.IsChoice())
			{
				string xpath = string.Format(CultureInfo.InvariantCulture, "/*/*[local-name()='{0}']", new object[1] { listField.FieldInternalName });
				XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath);
				if (xPathNavigator2 == null)
				{
					ULS.ShipAssertTag(1831942457u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "Field list/XSD/XML mismatch - solution is invalid...");
				}
				else
				{
					ReplaceChoices(xPathNavigator2, existingFields[listField.FieldInternalName].SharePointFieldInfo);
				}
			}
		}
	}

	private static void ReplaceChoices(XPathNavigator choicesNode, SPField sPField)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(sPField.SchemaXml);
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode("//*[local-name()='CHOICES']");
		SafeXmlDocument safeXmlDocument2 = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument2.SafeLoadXml("<root/>");
		XPathNavigator xPathNavigator2 = safeXmlDocument2.CreateNavigator();
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Root);
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		using (XmlWriter xmlWriter = xPathNavigator2.AppendChild())
		{
			xmlWriter.WriteStartElement(sPField.InternalName);
			XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("*[local-name()='CHOICE']");
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				xmlWriter.WriteStartElement("SharePointListChoice_RW");
				xmlWriter.WriteStartAttribute("DisplayName");
				xmlWriter.WriteString(item.Value);
				xmlWriter.WriteEndAttribute();
				xmlWriter.WriteString(item.Value);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
		}
		xPathNavigator2 = safeXmlDocument2.CreateNavigator();
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		xPathNavigator2.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
		choicesNode.ReplaceSelf(xPathNavigator2);
	}

	private static bool IsContentTypeExpected(SPListItem listItem, SPContentTypeId contentTypeId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (!(contentTypeId == SPContentTypeId.Empty) && listItem != null && listItem.ContentType != null)
		{
			SPContentTypeId id = listItem.ContentType.Id;
			return ((SPContentTypeId)(ref id)).Parent == ((SPContentTypeId)(ref contentTypeId)).Parent;
		}
		return true;
	}

	private static SPContentType GetContentTypeFromList(SPList list, SPContentTypeId contentTypeId)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (list != null || contentTypeId != SPContentTypeId.Empty)
		{
			foreach (SPContentType item in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val = item;
				SPContentTypeId id = val.Id;
				if (((SPContentTypeId)(ref id)).Parent == ((SPContentTypeId)(ref contentTypeId)).Parent)
				{
					return val;
				}
			}
		}
		return null;
	}

	internal void CheckSchema(SPList list, SPContentTypeId contentTypeId, out bool needRegenerateChoice, out Dictionary<string, SolutionToListFieldMapping> existingFields)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		needRegenerateChoice = false;
		existingFields = null;
		if (contentTypeId == SPContentTypeId.Empty)
		{
			return;
		}
		SPContentType contentTypeFromList = GetContentTypeFromList(list, contentTypeId);
		if (contentTypeFromList.ParentList.ID != ListId)
		{
			return;
		}
		ListContentTypeVersion obj = new ListContentTypeVersion(contentTypeFromList);
		if (ContentTypeVersion.Equals(obj))
		{
			return;
		}
		List<SPField> list4 = new List<SPField>();
		Dictionary<string, SolutionToListFieldMapping> dictionary = new Dictionary<string, SolutionToListFieldMapping>(StringComparer.OrdinalIgnoreCase);
		foreach (ListField listField in _listFields)
		{
			SPField second = null;
			if ((listField.Attributes & ListField.FieldAttribute.Automatic) == ListField.FieldAttribute.Automatic)
			{
				second = contentTypeFromList.ParentList.Fields.GetFieldByInternalName(listField.FieldInternalName);
			}
			dictionary[listField.FieldInternalName] = new SolutionToListFieldMapping(listField, second);
		}
		foreach (SPField item in (SPBaseCollection)contentTypeFromList.Fields)
		{
			SPField val = item;
			SolutionToListFieldMapping value;
			bool flag = dictionary.TryGetValue(val.InternalName, out value);
			if (!val.Hidden || flag)
			{
				if (!flag)
				{
					list4.Add(val);
				}
				else
				{
					value.SharePointFieldInfo = val;
				}
			}
		}
		foreach (SolutionToListFieldMapping value2 in dictionary.Values)
		{
			if (value2.SharePointFieldInfo == null)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831942499u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field {0} is not present in the content type: {1}", value2.SoutionFieldInfo.FieldInternalName, contentTypeFromList.Id);
				}
				continue;
			}
			ItemFieldConnector fieldConnector = ItemFieldConnector.GetFieldConnector(value2.SoutionFieldInfo);
			if (!fieldConnector.IsCompatible(value2.SoutionFieldInfo, value2.SharePointFieldInfo))
			{
				list2.Add(value2.SharePointFieldInfo.Title);
			}
			if (fieldConnector.IsChoice())
			{
				needRegenerateChoice = true;
			}
		}
		foreach (SPField item2 in list4)
		{
			if (item2.Required)
			{
				list3.Add(item2.Title);
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831942500u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Field {0} is not known to solution", item2.InternalName);
			}
		}
		if (list2.Count + list3.Count > 0)
		{
			ReportSchemaCheckFatalError(list2, list3);
		}
		existingFields = dictionary;
	}

	private static void ReportSchemaCheckFatalError(List<string> fieldsChanged, List<string> fieldsAdded)
	{
		string errorMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemSchemaCheckErrorMessage);
		StringBuilder stringBuilder = new StringBuilder();
		if (fieldsAdded.Count > 0)
		{
			stringBuilder.AppendLine(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemSchemaCheckErrorDetailsFieldsAdded));
			foreach (string item in fieldsAdded)
			{
				stringBuilder.AppendLine(item);
			}
		}
		if (fieldsChanged.Count > 0)
		{
			if (fieldsAdded.Count > 0)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.AppendLine(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterListItemSchemaCheckErrorDetailsFieldsChanged));
			foreach (string item2 in fieldsChanged)
			{
				stringBuilder.AppendLine(item2);
			}
		}
		throw new InfoPathFailureNoRetryException(errorMessage, stringBuilder.ToString());
	}

	protected static SPListItem GetCurrentListItem()
	{
		SPContext current = SPContext.Current;
		return (current.ItemId != 0) ? current.ListItem : null;
	}

	protected static SPListItem GetSingleListItem(SPList list, int itemId)
	{
		return list.GetItemById(itemId);
	}

	private SPList GetRelativeList(WebHolder webHolder, bool impersonatedIdentity, Document document)
	{
		SPList result = null;
		if (!string.IsNullOrEmpty(_relativeListUrl))
		{
			string absoluteUrl = UrlUtils.GetAbsoluteUrl(document.HostInformation.AbsoluteSolutionLocation, _relativeListUrl);
			if (!string.IsNullOrEmpty(absoluteUrl))
			{
				webHolder.Query(absoluteUrl, impersonatedIdentity);
				SPWeb web = webHolder.Web;
				try
				{
					Uri uri = new Uri(absoluteUrl);
					result = web.GetList(uri.AbsolutePath);
				}
				catch (UriFormatException)
				{
				}
				catch (FileNotFoundException)
				{
				}
			}
		}
		return result;
	}

	protected SPList GetList(WebHolder webHolder, bool impersonatedIdentity, Document document, string siteUrl, bool isUrlSetThroughOM, Guid listId)
	{
		//IL_0068: Expected O, but got Unknown
		SPList val = null;
		try
		{
			if (!IsSolutionMoved(document) || listId != Guid.Empty || isUrlSetThroughOM)
			{
				webHolder.Query(siteUrl, impersonatedIdentity);
				if (listId == Guid.Empty)
				{
					listId = _listGuid;
				}
				val = webHolder.Web.Lists[listId];
			}
			else
			{
				val = GetRelativeList(webHolder, impersonatedIdentity, document);
			}
		}
		catch (UnauthorizedAccessException exception)
		{
			throw CreateAccessDeniedException(exception);
		}
		catch (SPException ex)
		{
			SPException innerException = ex;
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, (Exception)(object)innerException, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
			ex2.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSPListNotFound);
			throw ex2;
		}
		if (val == null)
		{
			throw CreateAccessDeniedException(null);
		}
		return val;
	}

	private static bool IsSolutionMoved(Document document)
	{
		string absoluteSolutionLocation = document.HostInformation.AbsoluteSolutionLocation;
		string baseUrl = document.Solution.Information.BaseUrl;
		if (document.Solution.Information.SolutionId.Model == SolutionDeploymentModel.Admin)
		{
			return true;
		}
		return !UrlIsSameFileOrSamePath(absoluteSolutionLocation, baseUrl);
	}

	private static bool UrlIsSameFileOrSamePath(string absoluteFileUrl, string baseFileOrFolderUrl)
	{
		bool result = false;
		if (!baseFileOrFolderUrl.EndsWith("/", StringComparison.Ordinal))
		{
			result = absoluteFileUrl.Equals(baseFileOrFolderUrl, StringComparison.OrdinalIgnoreCase);
		}
		else if (absoluteFileUrl.StartsWith(baseFileOrFolderUrl, StringComparison.OrdinalIgnoreCase) && absoluteFileUrl.IndexOf('/', baseFileOrFolderUrl.Length) == -1)
		{
			result = true;
		}
		return result;
	}

	private Exception CreateAccessDeniedException(Exception exception)
	{
		DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, exception, InfoPathResourceManager.Ids.DataAdapterListDoesNotExist, ULSEvent.eventIpfsDataAdapterQueryFailure);
		ex.SafeUserMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataConnectionSPListAccessDenied);
		return ex;
	}

	private void DataAdapterListDataProvider_Changed(object sender, XmlEventArgs xmlEventArgs)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Invalid comparison between Unknown and I4
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		XPathNavigator internalDataFieldsNode = XPathNavigatorHost.UnWrap(xmlEventArgs.Site);
		XPathNavigator xPathNavigator = XPathNavigatorHost.UnWrap((XPathNavigator)sender);
		if ((int)xmlEventArgs.Operation == 2)
		{
			if (xPathNavigator.LocalName.Equals("SharePointListItem_RW", StringComparison.Ordinal) && xPathNavigator.NamespaceURI.Equals("http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields", StringComparison.Ordinal))
			{
				InfoPathNodeMetadata metadata = GetMetadata(xPathNavigator);
				if (metadata.TryGetListItemVersion(out var itemId, out var _))
				{
					MarkItemDeleted(internalDataFieldsNode, itemId);
				}
				return;
			}
			XPathNavigator changedNode = XPathNavigatorHost.UnWrap(xmlEventArgs.OldParent);
			XPathNavigator xPathNavigator2 = FindParentItemNode(changedNode);
			if (xPathNavigator2 == null)
			{
				return;
			}
			InfoPathNodeMetadata metadata2 = GetMetadata(xPathNavigator2);
			if (metadata2.TryGetListItemVersion(out var itemId2, out var _))
			{
				if (xPathNavigator.LocalName.Equals("attachmentURL", StringComparison.Ordinal) && string.IsNullOrEmpty(xPathNavigator.NamespaceURI))
				{
					MarkAttachmentItemDeleted(internalDataFieldsNode, itemId2, xPathNavigator);
				}
				MarkItemChanged(internalDataFieldsNode, itemId2);
			}
		}
		else
		{
			if (((int)xmlEventArgs.Operation != 1 && (int)xmlEventArgs.Operation != 4) || (xPathNavigator.LocalName.Equals("SharePointListItem_RW", StringComparison.Ordinal) && xPathNavigator.NamespaceURI.Equals("http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields", StringComparison.Ordinal)))
			{
				return;
			}
			XPathNavigator xPathNavigator3 = FindParentItemNode(xPathNavigator);
			if (xPathNavigator3 != null)
			{
				InfoPathNodeMetadata metadata3 = GetMetadata(xPathNavigator3);
				if (metadata3.TryGetListItemVersion(out var itemId3, out var _))
				{
					MarkItemChanged(internalDataFieldsNode, itemId3);
				}
			}
		}
	}

	private static XPathNavigator FindParentItemNode(XPathNavigator changedNode)
	{
		XPathNavigator xPathNavigator = changedNode.Clone();
		XPathNavigator xPathNavigator2 = null;
		do
		{
			if (xPathNavigator.LocalName.Equals("SharePointListItem_RW", StringComparison.Ordinal) && xPathNavigator.NamespaceURI.Equals("http://schemas.microsoft.com/office/infopath/2009/WSSList/cmeDataFields", StringComparison.Ordinal))
			{
				xPathNavigator2 = xPathNavigator;
			}
			else if (!xPathNavigator.MoveToParent())
			{
				break;
			}
		}
		while (xPathNavigator2 == null);
		return xPathNavigator2;
	}

	private void MarkItemChanged(XPathNavigator internalDataFieldsNode, int itemIdValue)
	{
		string text = itemIdValue.ToString(CultureInfo.InvariantCulture);
		XPathNavigator xPathNavigator = EnsureTrackingNode(internalDataFieldsNode);
		if (xPathNavigator == null)
		{
			ULS.SendTraceTag(1831942507u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Change tracking node not found while editing main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return;
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "*[local-name()='diffItem' and @ID='{0}']", new object[1] { text });
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath);
		if (xPathNavigator2 == null || !xPathNavigator2.Value.Equals("Dirty", StringComparison.Ordinal))
		{
			if (xPathNavigator2 != null)
			{
				xPathNavigator2.SetValue("Dirty");
			}
			else
			{
				CreateItemTrackingNode(xPathNavigator, text, "Dirty");
			}
		}
	}

	private void MarkItemDeleted(XPathNavigator internalDataFieldsNode, int itemIdValue)
	{
		string text = itemIdValue.ToString(CultureInfo.InvariantCulture);
		XPathNavigator xPathNavigator = EnsureTrackingNode(internalDataFieldsNode);
		if (xPathNavigator == null)
		{
			ULS.SendTraceTag(1831942509u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "MarkItemDeleted - Change tracking node not found while editing main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return;
		}
		string xpath = string.Format(CultureInfo.InvariantCulture, "*[local-name()='diffItem' and @ID='{0}']", new object[1] { text });
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode(xpath);
		if (xPathNavigator2 != null && xPathNavigator2.Value.Equals("Delete", StringComparison.Ordinal))
		{
			ULS.SendTraceTag(1831942510u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "MarkItemDeleted - double delete of the same item with ID={0} from main dom of solution: {1}", text, _solution.Information.SolutionId.DisplayValue);
		}
		else if (xPathNavigator2 != null)
		{
			xPathNavigator2.SetValue("Delete");
		}
		else
		{
			CreateItemTrackingNode(xPathNavigator, text, "Delete");
		}
	}

	private void MarkAttachmentItemDeleted(XPathNavigator internalDataFieldsNode, int itemIdValue, XPathNavigator internalChangedNode)
	{
		string itemId = itemIdValue.ToString(CultureInfo.InvariantCulture);
		bool flag = false;
		InfoPathNodeMetadata metadata = GetMetadata(internalChangedNode);
		if (metadata.SPFileAttachmentIsServerUrl)
		{
			XPathNavigator xPathNavigator = EnsureTrackingNode(internalDataFieldsNode);
			if (xPathNavigator == null)
			{
				ULS.SendTraceTag(1831942512u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "MarkItemDeleted - Change tracking node not found while editing main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			}
			else
			{
				string value = internalChangedNode.Value;
				CreateAttachmentTrackingNode(xPathNavigator, itemId, "Delete", value);
			}
		}
	}

	private static void CreateItemTrackingNode(XPathNavigator changeTrackingNode, string itemId, string itemStatus)
	{
		using XmlWriter xmlWriter = changeTrackingNode.AppendChild();
		xmlWriter.WriteStartElement("xdado", "diffItem", "http://schemas.microsoft.com/office/infopath/2003/adomapping");
		xmlWriter.WriteStartAttribute("ID");
		xmlWriter.WriteString(itemId);
		xmlWriter.WriteEndAttribute();
		xmlWriter.WriteStartAttribute("Status");
		xmlWriter.WriteString(itemStatus);
		xmlWriter.WriteEndAttribute();
		xmlWriter.WriteEndElement();
	}

	private static void CreateAttachmentTrackingNode(XPathNavigator changeTrackingNode, string itemId, string itemStatus, string serverUrl)
	{
		using XmlWriter xmlWriter = changeTrackingNode.AppendChild();
		xmlWriter.WriteStartElement("xdado", "diffAttachItem", "http://schemas.microsoft.com/office/infopath/2003/adomapping");
		xmlWriter.WriteStartAttribute("ID");
		xmlWriter.WriteString(itemId);
		xmlWriter.WriteEndAttribute();
		xmlWriter.WriteStartAttribute("Status");
		xmlWriter.WriteString(itemStatus);
		xmlWriter.WriteEndAttribute();
		xmlWriter.WriteValue(serverUrl);
		xmlWriter.WriteEndElement();
	}

	private XPathNavigator EnsureTrackingNode(XPathNavigator internalDataFieldsNode)
	{
		XPathNavigator xPathNavigator = internalDataFieldsNode.SelectSingleNode("/*[local-name()='myFields']/*[local-name()='trackingData']");
		if (xPathNavigator != null)
		{
			return xPathNavigator;
		}
		XPathNavigator xPathNavigator2 = internalDataFieldsNode.SelectSingleNode("/*[local-name()='myFields']");
		if (xPathNavigator2 == null)
		{
			ULS.SendTraceTag(1831942513u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "EnsureTrackingNode - cannot find myField for main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return null;
		}
		EnsureTrackingAttribute(xPathNavigator2, "true");
		using (XmlWriter xmlWriter = xPathNavigator2.AppendChild())
		{
			xmlWriter.WriteStartElement("xdado", "trackingData", "http://schemas.microsoft.com/office/infopath/2003/adomapping");
			xmlWriter.WriteEndElement();
		}
		xPathNavigator = xPathNavigator2.SelectSingleNode("*[local-name()='trackingData']");
		if (xPathNavigator == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return xPathNavigator;
	}

	private static void EnsureTrackingAttribute(XPathNavigator myFields, string attributeValue)
	{
		XPathNavigator xPathNavigator = myFields.Clone();
		if (!xPathNavigator.MoveToAttribute("dataModified", "http://schemas.microsoft.com/office/infopath/2003/adomapping"))
		{
			myFields.CreateAttribute("xdado", "dataModified", "http://schemas.microsoft.com/office/infopath/2003/adomapping", attributeValue);
		}
		else if (!attributeValue.Equals(xPathNavigator.Value, StringComparison.Ordinal))
		{
			xPathNavigator.SetValue(attributeValue);
		}
	}

	protected void RemoveTrackingInformation(XPathNavigator resultFields, Dictionary<int, int> indexesToKeep)
	{
		XPathNavigator xPathNavigator = resultFields.SelectSingleNode("/*[local-name()='myFields']");
		if (xPathNavigator == null)
		{
			ULS.SendTraceTag(1831942514u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "RemoveTrackingInformation - cannot find myFields for main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return;
		}
		XPathNavigator xPathNavigator2 = resultFields.SelectSingleNode("/*[local-name()='myFields']/*[local-name()='trackingData']");
		if (xPathNavigator2 == null)
		{
			ULS.SendTraceTag(1831942515u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "RemoveTrackingInformation - cannot find Tracking Node root for main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return;
		}
		if (indexesToKeep.Count == 0)
		{
			xPathNavigator2.DeleteSelf();
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator2.Select("*[local-name() = 'diffItem']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("ID", string.Empty);
			int key = int.Parse(attribute, CultureInfo.InvariantCulture);
			if (!indexesToKeep.ContainsKey(key))
			{
				item.DeleteSelf();
			}
		}
	}

	protected void RemoveTrackingInformation(XPathNavigator resultFields)
	{
		XPathNavigator xPathNavigator = resultFields.SelectSingleNode("/*[local-name()='myFields']");
		if (xPathNavigator == null)
		{
			ULS.SendTraceTag(1831942516u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "RemoveTrackingInformation - cannot find myFields for main dom of solution: {0}", _solution.Information.SolutionId.DisplayValue);
			return;
		}
		XPathNavigator xPathNavigator2 = resultFields.SelectSingleNode("/*[local-name()='myFields']/*[local-name()='trackingData']");
		if (xPathNavigator2 != null)
		{
			xPathNavigator2.DeleteSelf();
			xPathNavigator2 = null;
		}
		if (xPathNavigator.MoveToAttribute("dataModified", "http://schemas.microsoft.com/office/infopath/2003/adomapping"))
		{
			xPathNavigator.DeleteSelf();
			xPathNavigator = null;
		}
	}

	protected void CollectTrackingInformation(XPathNavigator mainDocumentNode, Dictionary<string, TrackingStatus> trackingInfo)
	{
		XPathNavigator xPathNavigator = mainDocumentNode.SelectSingleNode("/*[local-name()='myFields']/*[local-name()='trackingData']");
		if (xPathNavigator == null)
		{
			return;
		}
		XPathNodeIterator xPathNodeIterator = xPathNavigator.Select("*[local-name() = 'diffItem']");
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string attribute = item.GetAttribute("Status", string.Empty);
			string attribute2 = item.GetAttribute("ID", string.Empty);
			if (trackingInfo.ContainsKey(attribute2))
			{
				ULS.SendTraceTag(1831942518u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "CollectTrackingInformation - duplicate itemId = {0} found for main dom of solution: {1}", attribute2, _solution.Information.SolutionId.DisplayValue);
				throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
			}
			if (attribute.Equals("Dirty", StringComparison.Ordinal))
			{
				trackingInfo.Add(attribute2, TrackingStatus.Modified);
				continue;
			}
			if (attribute.Equals("Delete", StringComparison.Ordinal))
			{
				trackingInfo.Add(attribute2, TrackingStatus.Deleted);
				continue;
			}
			ULS.SendTraceTag(1831942519u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.VerboseEx, "ColectTrackingInformation - Unexpected status {0} (itemId = {1}) for main dom of solution: {2}", attribute, attribute2, _solution.Information.SolutionId.DisplayValue);
		}
	}

	protected void OverrideName(string newName)
	{
		_name = newName;
	}

	private string BuildSoapMessage(XPathNavigator queryFields, Document document, Guid listGuid)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		XPathNavigator xPathNavigator = xmlDocument.CreateNavigator();
		using (XmlWriter xmlWriter = xPathNavigator.AppendChild())
		{
			xmlWriter.WriteStartDocument();
			xmlWriter.WriteStartElement("SOAP-ENV", "Envelope", "http://schemas.xmlsoap.org/soap/envelope/");
			xmlWriter.WriteStartElement("SOAP-ENV", "Body", "http://schemas.xmlsoap.org/soap/envelope/");
			xmlWriter.WriteStartElement(string.Empty, "GetListItems", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteStartElement(string.Empty, "listName", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteString(listGuid.ToString());
			xmlWriter.WriteEndElement();
			SPQuery val = CreateQueryFilter(queryFields, null, document, isMainQuery: false, SPContentTypeId.Empty, 0u);
			xmlWriter.WriteStartElement(string.Empty, "query", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteStartElement(string.Empty, "Query", "http://schemas.microsoft.com/sharepoint/soap/");
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			using (XmlReader reader = XmlReader.Create(new StringReader(val.Query), xmlReaderSettings))
			{
				xmlWriter.WriteNode(reader, defattr: false);
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement(string.Empty, "viewFields", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteStartElement(string.Empty, "ViewFields", "http://schemas.microsoft.com/sharepoint/soap/");
			foreach (ListField listField in _listFields)
			{
				xmlWriter.WriteStartElement(string.Empty, "FieldRef", "http://schemas.microsoft.com/sharepoint/soap/");
				xmlWriter.WriteAttributeString("Name", listField.SharePointFieldSOAPInternalName);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement(string.Empty, "queryOptions", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteStartElement(string.Empty, "QueryOptions", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteStartElement(string.Empty, "IncludeAttachmentUrls", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteString("true");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement(string.Empty, "ExpandUserField", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteString("true");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteStartElement(string.Empty, "ViewAttributes", "http://schemas.microsoft.com/sharepoint/soap/");
			xmlWriter.WriteAttributeString("Scope", "RecursiveAll");
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndDocument();
		}
		return xmlDocument.OuterXml;
	}

	private static XmlNamespaceManager CreateDefaultNamespaceManager()
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("dfs", "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution");
		xmlNamespaceManager.AddNamespace("d", "http://schemas.microsoft.com/office/infopath/2009/WSSList/dataFields");
		xmlNamespaceManager.AddNamespace("q", "http://schemas.microsoft.com/office/infopath/2009/WSSList/queryFields");
		return xmlNamespaceManager;
	}
}
