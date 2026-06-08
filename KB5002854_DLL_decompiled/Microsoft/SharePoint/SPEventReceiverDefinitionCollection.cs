using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "EventReceiverDefinitionCollection", ServerTypeId = "{8AEF5B03-F05E-46e9-9537-6C3AAD574B7A}", CollectionChildItemType = typeof(SPEventReceiverDefinition), CollectionCreateEntityMethodClientName = "Create", CollectionIndexerMethodClientName = "GetById", SampleUrl = "{apiroot}/web/eventreceivers")]
[Parent(typeof(SPContentType))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPEventReceiverDefinitionCollection : SPBaseCollection
{
	private const string m_eventNameSpace = "http://schemas.microsoft.com/sharepoint/events";

	private const string m_eventAbbreviatedNameSpace = "spe";

	private SPWeb m_web;

	private object m_host;

	private ISPEventReceiversHost m_eventReceiverHost;

	private SPEventHostType m_hostType;

	private int m_itemId;

	private bool m_ensured;

	private int m_count;

	private object[,] m_eventReceivers;

	private HybridDictionary m_eventReceiversByIdDict;

	private SPChangeMonitor m_cm;

	internal static string NameSpace => "http://schemas.microsoft.com/sharepoint/events";

	public SPEventReceiverDefinition this[int index]
	{
		get
		{
			EnsureEventReceivers();
			return CreateEventReceiver(index);
		}
	}

	public SPEventReceiverDefinition this[Guid eventReceiverId]
	{
		[ClientCallableMethod(Name = "GetById", ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true, OperationType = OperationType.Read)]
		get
		{
			if (m_eventReceiversByIdDict == null)
			{
				EnsureEventReceivers();
				m_eventReceiversByIdDict = new HybridDictionary();
				{
					IEnumerator enumerator = GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							SPEventReceiverDefinition sPEventReceiverDefinition = (SPEventReceiverDefinition)enumerator.Current;
							m_eventReceiversByIdDict.Add(sPEventReceiverDefinition.Id, sPEventReceiverDefinition);
						}
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
			}
			return (SPEventReceiverDefinition)m_eventReceiversByIdDict[eventReceiverId];
		}
	}

	public SPSite Site => m_web.Site;

	public SPWeb Web => m_web;

	internal object Host => m_host;

	public Guid HostId
	{
		get
		{
			switch (m_hostType)
			{
			case SPEventHostType.Site:
				return ((SPSite)m_host).SiteId;
			case SPEventHostType.Web:
				return ((SPWeb)m_host).ID;
			case SPEventHostType.List:
				return ((SPList)m_host).ID;
			default:
				if (m_eventReceiverHost != null)
				{
					return m_eventReceiverHost.GetReceiverHostId;
				}
				return Guid.Empty;
			}
		}
	}

	public SPEventHostType HostType => m_hostType;

	public int ItemId => m_itemId;

	internal override bool IsDirty => !m_ensured;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureEventReceivers();
			return m_count;
		}
	}

	internal event EventHandler<SPChangeEntry> Changed;

	private void Initialize(SPWeb web, object host, SPEventHostType hostType, Guid contextCollectionId)
	{
		m_web = web;
		m_host = host;
		m_eventReceiverHost = host as ISPEventReceiversHost;
		m_hostType = hostType;
		m_itemId = 0;
		m_ensured = false;
		m_count = 0;
		m_eventReceivers = null;
	}

	internal SPEventReceiverDefinitionCollection(SPSite site)
	{
		Initialize(site.OpenWeb(), site, SPEventHostType.Site, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPWeb web)
	{
		Initialize(web, web, SPEventHostType.Web, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPList list)
	{
		Initialize(list.ParentWeb, list, SPEventHostType.List, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPFile file)
	{
		Initialize(file.Files.Web, file, SPEventHostType.ListItem, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPContentType contentType)
	{
		Initialize(contentType.Web, contentType, SPEventHostType.ContentType, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPWeb web, SPEventElement eventElement)
	{
		Initialize(web, eventElement, SPEventHostType.Feature, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPSite site, SPWeb web)
	{
		Initialize(web, site, SPEventHostType.Site, Guid.Empty);
	}

	internal SPEventReceiverDefinitionCollection(SPWeb web, SPEventHostType hostType, Guid contextCollectionId, ISPEventReceiversHost host)
	{
		if (host == null)
		{
			host = this as ISPEventReceiversHost;
		}
		if (host == null || web == null || contextCollectionId == Guid.Empty)
		{
			throw new ArgumentNullException();
		}
		Initialize(web, host, hostType, contextCollectionId);
	}

	internal SPEventReceiverDefinition CreateEventReceiver(int index)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		return new SPEventReceiverDefinition(this, index);
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPEventReceiverDefinition CreateEventReceiver_Client(SPEventReceiverDefinitionCreationInformation parameters)
	{
		return Add_Client(parameters);
	}

	internal void SetDirty()
	{
		m_ensured = false;
	}

	internal void EnsureEventReceivers()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (m_ensured)
		{
			return;
		}
		int pdwCount = 0;
		object pvarEventReceivers = null;
		switch (m_hostType)
		{
		case SPEventHostType.Site:
		case SPEventHostType.Web:
		case SPEventHostType.List:
		{
			SPList sPList = m_host as SPList;
			m_web.Request.GetEventReceivers((EventHostType)m_hostType, m_web.Url, sPList?.InternalName, out pdwCount, out pvarEventReceivers);
			break;
		}
		case SPEventHostType.ListItem:
			if (m_host is SPFile sPFile)
			{
				StorePath bstrPath = SPResourcePath.ToStorePath(m_web.Path);
				m_web.Request.GetDocEventReceivers(bstrPath, SPResourcePath.ToStorePath(sPFile.Path), out pdwCount, out pvarEventReceivers);
			}
			else if (m_eventReceiverHost != null)
			{
				m_eventReceiverHost.FetchEventReceivers(out pdwCount, out pvarEventReceivers);
			}
			break;
		case SPEventHostType.ContentType:
			GetContentTypeEventReceivers(out pdwCount, out pvarEventReceivers);
			break;
		case SPEventHostType.Feature:
			GetFeatureEventReceivers(out pdwCount, out pvarEventReceivers);
			break;
		default:
			if (m_eventReceiverHost != null)
			{
				m_eventReceiverHost.FetchEventReceivers(out pdwCount, out pvarEventReceivers);
			}
			break;
		}
		m_count = pdwCount;
		m_eventReceivers = (object[,])pvarEventReceivers;
		m_ensured = true;
	}

	private void GetContentTypeEventReceivers(out int count, out object receivers)
	{
		SPContentType sPContentType = m_host as SPContentType;
		count = 0;
		receivers = null;
		string text = sPContentType.XmlDocuments["http://schemas.microsoft.com/sharepoint/events"];
		if (text != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNodeList childNodes = xmlDocument.DocumentElement.ChildNodes;
			GetEventReceiversFromXml(childNodes, SPEventHostType.ContentType, out count, out receivers);
		}
	}

	private void GetFeatureEventReceivers(out int count, out object receivers)
	{
		SPEventElement sPEventElement = m_host as SPEventElement;
		XmlNodeList childNodes = sPEventElement.XmlDefinition.ChildNodes;
		GetEventReceiversFromXml(childNodes, SPEventHostType.Feature, out count, out receivers);
	}

	private void GetEventReceiversFromXml(XmlNodeList receiversXml, SPEventHostType hostType, out int count, out object receivers)
	{
		count = CountEventReceiversInXml(receiversXml);
		receivers = null;
		if (count == 0)
		{
			return;
		}
		int num = 0;
		object[,] array = new object[32, count];
		foreach (XmlNode item in receiversXml)
		{
			if (IsXmlNodeReceiver(item))
			{
				GetOneEventReceiverFromXml(array, num, item);
				array[5, num] = hostType;
				num++;
			}
		}
		receivers = array;
	}

	private bool IsXmlNodeReceiver(XmlNode xmlNode)
	{
		bool result = false;
		if (xmlNode.NodeType == XmlNodeType.Element && xmlNode.LocalName == "Receiver")
		{
			result = true;
		}
		return result;
	}

	private int CountEventReceiversInXml(XmlNodeList receiversXml)
	{
		int num = 0;
		foreach (XmlNode item in receiversXml)
		{
			if (IsXmlNodeReceiver(item))
			{
				num++;
			}
		}
		return num;
	}

	private void GetOneEventReceiverFromXml(object[,] receivers, int i, XmlNode receiverXml)
	{
		SetDefaultReceiverFieldValues(receivers, i);
		XmlNodeList childNodes = receiverXml.ChildNodes;
		int count = childNodes.Count;
		for (int j = 0; j < count; j++)
		{
			SPEventReceiverField sPEventReceiverField = ConvertStringToEventReceiverField(childNodes[j].LocalName);
			string innerXml = childNodes[j].InnerXml;
			switch (sPEventReceiverField)
			{
			case SPEventReceiverField.Synchronization:
				receivers[(int)sPEventReceiverField, i] = ConvertStringToEventReceiverSynchronization(innerXml);
				break;
			case SPEventReceiverField.Type:
				receivers[(int)sPEventReceiverField, i] = ConvertStringToEventReceiverTypeAsInt(innerXml);
				break;
			case SPEventReceiverField.SequenceNumber:
				receivers[(int)sPEventReceiverField, i] = int.Parse(innerXml, NumberStyles.Integer, CultureInfo.InvariantCulture);
				break;
			case SPEventReceiverField.Name:
			case SPEventReceiverField.Url:
			case SPEventReceiverField.Assembly:
			case SPEventReceiverField.Class:
			case SPEventReceiverField.Data:
			case SPEventReceiverField.Filter:
				receivers[(int)sPEventReceiverField, i] = SPHttpUtility.HtmlDecode(innerXml);
				break;
			case SPEventReceiverField.SolutionId:
				receivers[(int)sPEventReceiverField, i] = new Guid(innerXml);
				break;
			case SPEventReceiverField.SourceId:
				receivers[(int)sPEventReceiverField, i] = HexStringConverter.ToByteArray(innerXml);
				break;
			case SPEventReceiverField.SourceType:
				receivers[(int)sPEventReceiverField, i] = int.Parse(innerXml, NumberStyles.Integer, CultureInfo.InvariantCulture);
				break;
			}
		}
	}

	private void SetDefaultReceiverFieldValues(object[,] receivers, int i)
	{
		receivers[0, i] = null;
		receivers[1, i] = null;
		receivers[2, i] = null;
		receivers[3, i] = null;
		receivers[4, i] = null;
		receivers[5, i] = SPEventHostType.Invalid;
		receivers[9, i] = 0;
		receivers[10, i] = -1;
		receivers[11, i] = 10000;
		receivers[12, i] = null;
		receivers[13, i] = null;
		receivers[14, i] = null;
		receivers[16, i] = null;
		receivers[17, i] = null;
		receivers[20, i] = 0;
		receivers[26, i] = SPEventReceiverUrlUse.Default;
	}

	private SPEventReceiverSynchronization ConvertStringToEventReceiverSynchronization(string stringSynchronization)
	{
		return SPEventReceiverDefinition.ParseEventReceiverSynchronization(stringSynchronization);
	}

	private SPEventReceiverField ConvertStringToEventReceiverField(string stringName)
	{
		try
		{
			return (SPEventReceiverField)Enum.Parse(typeof(SPEventReceiverField), stringName);
		}
		catch (ArgumentException)
		{
			return SPEventReceiverField.Max;
		}
	}

	private int ConvertStringToEventReceiverTypeAsInt(string stringType)
	{
		return (int)Enum.Parse(typeof(SPEventReceiverType), stringType);
	}

	internal void UpdateContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
	{
		for (int i = 0; i < Count; i++)
		{
			if (eventReceiver.Index == i)
			{
				SPEventReceiverDefinition erdOld = CreateEventReceiver(i);
				UpdateContentTypeEventReceiver(erdOld, eventReceiver);
				break;
			}
		}
	}

	internal void UpdateContentTypeEventReceiver(SPEventReceiverDefinition erdOld, SPEventReceiverDefinition erdNew)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AddEventReceiversNode(stringBuilder);
		for (int i = 0; i < Count; i++)
		{
			if (Equals(i, erdOld))
			{
				AddEventReceiverNode(stringBuilder, erdNew);
			}
			else
			{
				AddEventReceiverNode(stringBuilder, i);
			}
		}
		CloseEventReceiversNode(stringBuilder);
		SetEventReceiversInContentTypeHost(stringBuilder.ToString());
		SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Update, erdOld, erdNew, MethodBase.GetCurrentMethod());
		OnChanged(ce);
	}

	internal void InsertContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AddEventReceiversNode(stringBuilder);
		for (int i = 0; i < Count; i++)
		{
			AddEventReceiverNode(stringBuilder, i);
		}
		AddEventReceiverNode(stringBuilder, eventReceiver);
		CloseEventReceiversNode(stringBuilder);
		SetEventReceiversInContentTypeHost(stringBuilder.ToString());
		SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Add, null, eventReceiver, MethodBase.GetCurrentMethod());
		OnChanged(ce);
	}

	internal void DeleteContentTypeEventReceiver(SPEventReceiverDefinition eventReceiver)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AddEventReceiversNode(stringBuilder);
		for (int i = 0; i < Count; i++)
		{
			if (!Equals(i, eventReceiver))
			{
				AddEventReceiverNode(stringBuilder, i);
			}
		}
		CloseEventReceiversNode(stringBuilder);
		SetEventReceiversInContentTypeHost(stringBuilder.ToString());
		SPChangeEntry ce = new SPChangeEntry(SPChangeAction.Delete, eventReceiver, null, MethodBase.GetCurrentMethod());
		OnChanged(ce);
	}

	private void SetEventReceiversInContentTypeHost(string xmlReceivers)
	{
		SPContentType sPContentType = m_host as SPContentType;
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(xmlReceivers)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		sPContentType.SetEventReceiversXmlDoc(xmlDocument);
		SetDirty();
	}

	private void AddEventReceiversNode(StringBuilder xmlString)
	{
		xmlString.Append("<spe:Receivers xmlns:spe='http://schemas.microsoft.com/sharepoint/events'>");
	}

	private void CloseEventReceiversNode(StringBuilder xmlString)
	{
		xmlString.Append("</spe:Receivers>");
	}

	private void AddEventReceiverNode(StringBuilder xmlString, SPEventReceiverDefinition eventReceiver)
	{
		xmlString.Append("<Receiver>");
		AddEventReceiverName(xmlString, eventReceiver.Name);
		AddEventReceiverSynchronization(xmlString, eventReceiver.Synchronization);
		AddEventReceiverType(xmlString, eventReceiver.Type);
		AddEventReceiverSequenceNumber(xmlString, eventReceiver.SequenceNumber);
		AddEventReceiverUrl(xmlString, eventReceiver.Url);
		AddEventReceiverAssembly(xmlString, eventReceiver.Assembly);
		AddEventReceiverClass(xmlString, eventReceiver.Class);
		AddEventReceiverData(xmlString, eventReceiver.Data);
		AddEventReceiverFilter(xmlString, eventReceiver.Filter);
		xmlString.Append("</Receiver>");
	}

	private void AddEventReceiverNode(StringBuilder xmlString, int i)
	{
		xmlString.Append("<Receiver>");
		AddEventReceiverName(xmlString, (string)m_eventReceivers[1, i]);
		AddEventReceiverSynchronization(xmlString, (SPEventReceiverSynchronization)m_eventReceivers[9, i]);
		AddEventReceiverType(xmlString, (SPEventReceiverType)m_eventReceivers[10, i]);
		AddEventReceiverSequenceNumber(xmlString, (int)m_eventReceivers[11, i]);
		AddEventReceiverUrl(xmlString, (string)m_eventReceivers[12, i]);
		AddEventReceiverAssembly(xmlString, (string)m_eventReceivers[13, i]);
		AddEventReceiverClass(xmlString, (string)m_eventReceivers[14, i]);
		AddEventReceiverData(xmlString, (string)m_eventReceivers[16, i]);
		AddEventReceiverFilter(xmlString, (string)m_eventReceivers[17, i]);
		xmlString.Append("</Receiver>");
	}

	private void AddEventReceiverName(StringBuilder xmlString, string name)
	{
		xmlString.Append("<Name>");
		if (name != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(name));
		}
		xmlString.Append("</Name>");
	}

	private void AddEventReceiverSynchronization(StringBuilder xmlString, SPEventReceiverSynchronization synchronization)
	{
		xmlString.Append("<Synchronization>");
		xmlString.Append(synchronization.ToString());
		xmlString.Append("</Synchronization>");
	}

	private void AddEventReceiverType(StringBuilder xmlString, SPEventReceiverType type)
	{
		xmlString.Append("<Type>");
		int num = (int)type;
		xmlString.Append(num.ToString("D", CultureInfo.InvariantCulture));
		xmlString.Append("</Type>");
	}

	private void AddEventReceiverSequenceNumber(StringBuilder xmlString, int sequenceNumber)
	{
		xmlString.Append("<SequenceNumber>");
		xmlString.Append(sequenceNumber.ToString("D", CultureInfo.InvariantCulture));
		xmlString.Append("</SequenceNumber>");
	}

	private void AddEventReceiverUrl(StringBuilder xmlString, string url)
	{
		xmlString.Append("<Url>");
		if (url != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(url));
		}
		xmlString.Append("</Url>");
	}

	private void AddEventReceiverAssembly(StringBuilder xmlString, string assembly)
	{
		xmlString.Append("<Assembly>");
		if (assembly != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(assembly));
		}
		xmlString.Append("</Assembly>");
	}

	private void AddEventReceiverClass(StringBuilder xmlString, string className)
	{
		xmlString.Append("<Class>");
		if (className != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(className));
		}
		xmlString.Append("</Class>");
	}

	private void AddEventReceiverData(StringBuilder xmlString, string data)
	{
		xmlString.Append("<Data>");
		if (data != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(data));
		}
		xmlString.Append("</Data>");
	}

	private void AddEventReceiverFilter(StringBuilder xmlString, string filter)
	{
		xmlString.Append("<Filter>");
		if (filter != null)
		{
			xmlString.Append(SPHttpUtility.HtmlEncode(filter));
		}
		xmlString.Append("</Filter>");
	}

	private bool Equals(int i, SPEventReceiverDefinition erd)
	{
		if ((string)m_eventReceivers[1, i] != erd.Name)
		{
			return false;
		}
		SPEventReceiverSynchronization synchronization = (SPEventReceiverSynchronization)m_eventReceivers[9, i];
		SPEventReceiverType type = (SPEventReceiverType)m_eventReceivers[10, i];
		if (SPEventReceiverDefinition.EffectiveSynchronization(synchronization, type) != SPEventReceiverDefinition.EffectiveSynchronization(erd.Synchronization, erd.Type))
		{
			return false;
		}
		if ((SPEventReceiverType)m_eventReceivers[10, i] != erd.Type)
		{
			return false;
		}
		if ((int)m_eventReceivers[11, i] != erd.SequenceNumber)
		{
			return false;
		}
		string text = (string)m_eventReceivers[12, i];
		if (string.IsNullOrEmpty(text) && string.IsNullOrEmpty(erd.Url))
		{
			if ((string)m_eventReceivers[13, i] != erd.Assembly)
			{
				return false;
			}
			if ((string)m_eventReceivers[14, i] != erd.Class)
			{
				return false;
			}
			if ((string)m_eventReceivers[16, i] != erd.Data)
			{
				return false;
			}
			if ((string)m_eventReceivers[17, i] != erd.Filter)
			{
				return false;
			}
		}
		else
		{
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(erd.Url))
			{
				return false;
			}
			if (!SPUtility.StsCompareStrings(text, erd.Url))
			{
				return false;
			}
		}
		return true;
	}

	internal string GetSqlToAddEventReceiversToSite(SPSite site, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToAddEventReceivers(site.ID, Guid.Empty, site.ID, SPEventHostType.Site, sourceId, solutionId, sourceType, site.ContentDatabase);
	}

	internal string GetSqlToAddEventReceiversToWeb(SPWeb web, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToAddEventReceivers(web.Site.ID, web.ID, web.ID, SPEventHostType.Web, sourceId, solutionId, sourceType, web.Site.ContentDatabase);
	}

	internal string GetSqlToAddEventReceiversToList(SPList list, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToAddEventReceivers(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, SPEventHostType.List, sourceId, solutionId, sourceType, list.ParentWeb.Site.ContentDatabase);
	}

	private string GetSqlToAddEventReceivers(Guid siteId, Guid webId, Guid hostId, SPEventHostType hostType, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType, SPContentDatabase db)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		for (int i = 0; i < Count; i++)
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = this[i];
			bool flag = false;
			if (Guid.Empty == sPEventReceiverDefinition.SolutionId)
			{
				try
				{
					flag = sPEventReceiverDefinition.ValidReceiverFields();
				}
				catch (InvalidOperationException)
				{
				}
				if (!flag && Guid.Empty == solutionId)
				{
					throw new InvalidOperationException();
				}
			}
			sPSqlCommand.AppendQuery(" EXEC proc_InsertEventReceiver ");
			sPSqlCommand.AppendGuid(sPEventReceiverDefinition.NonEmptyId, bAddComma: true);
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.Name, bAddComma: true);
			sPSqlCommand.AppendGuid(siteId, bAddComma: true);
			sPSqlCommand.AppendGuid(webId, bAddComma: true);
			sPSqlCommand.AppendGuid(hostId, bAddComma: true);
			sPSqlCommand.AppendInt((int)hostType, bAddComma: true);
			sPSqlCommand.AppendInt(0, bAddComma: true);
			sPSqlCommand.AppendLiteral(null, bAddComma: true);
			sPSqlCommand.AppendLiteral(null, bAddComma: true);
			sPSqlCommand.AppendInt((int)sPEventReceiverDefinition.Synchronization, bAddComma: true);
			sPSqlCommand.AppendInt((int)sPEventReceiverDefinition.Type, bAddComma: true);
			sPSqlCommand.AppendInt(sPEventReceiverDefinition.SequenceNumber, bAddComma: true);
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.UrlWithAppIdentifier, bAddComma: true);
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.Assembly, bAddComma: true);
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.Class, bAddComma: true);
			if (sPEventReceiverDefinition.SolutionId != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.SolutionId, bAddComma: true);
			}
			else if (flag)
			{
				sPSqlCommand.AppendLiteral(null, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendGuid(solutionId, bAddComma: true);
			}
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.Data, bAddComma: true);
			sPSqlCommand.AppendLiteral(sPEventReceiverDefinition.Filter, bAddComma: true);
			if (sPEventReceiverDefinition.SourceId != null)
			{
				sPSqlCommand.AppendBinary(sPEventReceiverDefinition.SourceId, bAddComma: true);
				sPSqlCommand.AppendInt((int)sPEventReceiverDefinition.SourceType, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendBinary(sourceId, bAddComma: true);
				sPSqlCommand.AppendInt((int)sourceType, bAddComma: true);
			}
			sPSqlCommand.AppendInt(sPEventReceiverDefinition.Credential, bAddComma: true);
			if (sPEventReceiverDefinition.ContextType != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.ContextType, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendQuery("null,");
			}
			if (sPEventReceiverDefinition.ContextEventType != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.ContextEventType, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendQuery("null,");
			}
			if (sPEventReceiverDefinition.ContextId != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.ContextId, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendQuery("null,");
			}
			if (sPEventReceiverDefinition.ContextObjectId != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.ContextObjectId, bAddComma: true);
			}
			else
			{
				sPSqlCommand.AppendQuery("null,");
			}
			bool supportsEventUrlUse = db.SupportsEventUrlUse;
			if (sPEventReceiverDefinition.ContextCollectionId != Guid.Empty)
			{
				sPSqlCommand.AppendGuid(sPEventReceiverDefinition.ContextCollectionId, supportsEventUrlUse);
			}
			else
			{
				sPSqlCommand.AppendQuery("null");
				if (supportsEventUrlUse)
				{
					sPSqlCommand.AppendQuery(",");
				}
			}
			if (supportsEventUrlUse)
			{
				sPSqlCommand.AppendInt((int)sPEventReceiverDefinition.UrlUse, bAddComma: false);
			}
			sPSqlCommand.AppendQuery(";");
		}
		return ((SqlCommand)sPSqlCommand).CommandText;
	}

	internal string GetSqlToDeleteEventReceiversFromSite(SPSite site, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToDeleteEventReceivers(site.ID, Guid.Empty, site.ID, sourceId, sourceType);
	}

	internal string GetSqlToDeleteEventReceiversFromWeb(SPWeb web, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToDeleteEventReceivers(web.Site.ID, web.ID, web.ID, sourceId, sourceType);
	}

	internal string GetSqlToDeleteEventReceiversFromList(SPList list, byte[] sourceId, Guid solutionId, SPEventReceiverSource sourceType)
	{
		return GetSqlToDeleteEventReceivers(list.ParentWeb.Site.ID, list.ParentWeb.ID, list.ID, sourceId, sourceType);
	}

	private string GetSqlToDeleteEventReceivers(Guid siteId, Guid webId, Guid hostId, byte[] sourceId, SPEventReceiverSource sourceType)
	{
		using SPSqlCommand sPSqlCommand = new SPSqlCommand();
		sPSqlCommand.AppendQuery(" EXEC proc_DeleteEventReceiversBySourceId ");
		sPSqlCommand.AppendBinary(sourceId, bAddComma: true);
		sPSqlCommand.AppendInt((int)sourceType, bAddComma: true);
		sPSqlCommand.AppendGuid(siteId, bAddComma: true);
		sPSqlCommand.AppendGuid(webId, bAddComma: true);
		sPSqlCommand.AppendGuid(hostId, bAddComma: false);
		sPSqlCommand.AppendQuery(";");
		return ((SqlCommand)sPSqlCommand).CommandText;
	}

	public bool EventReceiverDefinitionExist(Guid eventReceiverId)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = null;
		try
		{
			sPEventReceiverDefinition = this[eventReceiverId];
		}
		catch
		{
		}
		return sPEventReceiverDefinition != null;
	}

	internal object GetEventReceiverField(int index, SPEventReceiverField field)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		return m_eventReceivers[(int)field, index];
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPEventReceiverDefinition Add()
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = new SPEventReceiverDefinition(Guid.Empty, this);
		if (m_eventReceiverHost != null)
		{
			m_eventReceiverHost.AddEventReceiverCallback(sPEventReceiverDefinition, null);
		}
		return sPEventReceiverDefinition;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPEventReceiverDefinition Add(Guid Id)
	{
		return Add(Id, null);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public SPEventReceiverDefinition Add(Guid Id, SPList contextList)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = new SPEventReceiverDefinition(Id, this);
		if (m_eventReceiverHost != null)
		{
			m_eventReceiverHost.AddEventReceiverCallback(sPEventReceiverDefinition, contextList);
		}
		return sPEventReceiverDefinition;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Add(SPEventReceiverType receiverType, string assembly, string className)
	{
		if (IsEventReceiverTypeDisallowed(receiverType))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeDisallowed", receiverType, (int)receiverType));
		}
		SPEventReceiverDefinition sPEventReceiverDefinition = new SPEventReceiverDefinition(Guid.Empty, this);
		sPEventReceiverDefinition.Type = receiverType;
		sPEventReceiverDefinition.Assembly = assembly;
		sPEventReceiverDefinition.Class = className;
		if (m_eventReceiverHost != null)
		{
			m_eventReceiverHost.AddEventReceiverCallback(sPEventReceiverDefinition, null);
		}
		sPEventReceiverDefinition.Update();
	}

	[ClientCallableMethod(Name = "Add")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	internal SPEventReceiverDefinition Add_Client(SPEventReceiverDefinitionCreationInformation eventReceiverCreationInformation)
	{
		if (eventReceiverCreationInformation.Name == null)
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverNameCannotBeNull"));
		}
		SPEventReceiverType type = eventReceiverCreationInformation.Type;
		if (IsEventReceiverTypeDisallowed(type))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "EventReceiverTypeDisallowed", type, (int)type));
		}
		SPEventReceiverDefinition sPEventReceiverDefinition = Add();
		sPEventReceiverDefinition.Name = eventReceiverCreationInformation.Name;
		sPEventReceiverDefinition.Type = eventReceiverCreationInformation.Type;
		sPEventReceiverDefinition.SequenceNumber = eventReceiverCreationInformation.SequenceNumber;
		sPEventReceiverDefinition.Synchronization = eventReceiverCreationInformation.Synchronization;
		sPEventReceiverDefinition.AppIdentifier = ((SPAppRequestContext.Current == null) ? null : SPAppRequestContext.Current.AppIdentifier);
		sPEventReceiverDefinition.Url = eventReceiverCreationInformation.Url;
		sPEventReceiverDefinition.Assembly = eventReceiverCreationInformation.Assembly;
		sPEventReceiverDefinition.Class = eventReceiverCreationInformation.Class;
		if (SPAppRequestContext.Current != null)
		{
			sPEventReceiverDefinition.AppIdentifier = SPAppRequestContext.Current.AppIdentifier;
		}
		sPEventReceiverDefinition.Update();
		return sPEventReceiverDefinition;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public void Add(SPEventReceiverType receiverType, string url)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = new SPEventReceiverDefinition(Guid.Empty, this);
		sPEventReceiverDefinition.Type = receiverType;
		sPEventReceiverDefinition.Url = url;
		sPEventReceiverDefinition.Update();
	}

	private bool IsEventReceiverTypeDisallowed(SPEventReceiverType receiverType)
	{
		switch (receiverType)
		{
		case SPEventReceiverType.AppInstalled:
		case SPEventReceiverType.AppUpgraded:
		case SPEventReceiverType.AppUninstalling:
			return true;
		default:
			return false;
		}
	}

	internal override object ItemAtIndex(int index)
	{
		return this[index];
	}

	internal override void Undirty()
	{
		EnsureEventReceivers();
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ArrayOfSPTypesParameter)]
	public void CopyTo(SPEventReceiverDefinition[] array, int index)
	{
		if (array == null)
		{
			throw new ArgumentNullException();
		}
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	private void OnChanged(SPChangeEntry ce)
	{
		if (this.Changed != null)
		{
			this.Changed(this, ce);
		}
	}

	internal void AttachMonitor(SPChangeMonitor cm)
	{
		if (m_cm != null)
		{
			DetachMonitor();
		}
		m_cm = cm;
		m_cm.Attach(ref this.Changed);
	}

	internal void DetachMonitor()
	{
		if (m_cm != null)
		{
			m_cm.Detach(ref this.Changed);
		}
		m_cm = null;
	}
}
