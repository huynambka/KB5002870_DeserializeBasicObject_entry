using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterSharepointListQuery : DataAdapter
{
	internal interface IListFieldInfo
	{
		string SharePointFieldName { get; }

		string SharePointFieldInternalName { get; }
	}

	internal class ListItem : IBinarySerializable, IListFieldInfo
	{
		private string _sharepointName;

		private string _sharepointInternalName;

		private string _infopathName;

		private bool _isLookup;

		public string SharePointFieldName => _sharepointName;

		public string SharePointFieldInternalName => _sharepointInternalName;

		internal string InfoPathNodeName => _infopathName;

		internal bool IsLookup => _isLookup;

		internal ListItem(string sharepointName, string infopathName, bool isLookup)
		{
			_sharepointName = sharepointName;
			_sharepointInternalName = _sharepointName.Substring("ows_".Length);
			_infopathName = infopathName;
			_isLookup = isLookup;
		}

		internal ListItem(EnhancedBinaryReader reader)
		{
			Deserialize(reader);
			_sharepointInternalName = _sharepointName.Substring("ows_".Length);
		}

		public void Serialize(EnhancedBinaryWriter writer)
		{
			writer.Write(_sharepointName);
			writer.Write(_infopathName);
			writer.Write(_isLookup);
		}

		private void Deserialize(EnhancedBinaryReader reader)
		{
			_sharepointName = reader.ReadString();
			_infopathName = reader.ReadString();
			_isLookup = reader.ReadBoolean();
		}
	}

	internal abstract class AttachmentCollection
	{
		internal abstract int Count { get; }

		internal abstract string this[int index] { get; }

		internal abstract string UrlPrefix { get; }
	}

	internal sealed class SPItemAttachmentCollection : AttachmentCollection
	{
		private static readonly Guid AttachmentFieldId = new Guid("{67df98f4-9dec-48ff-a553-29bece9c5bf4}");

		private SPListItem _item;

		private bool _attachmentsPresent;

		internal override int Count
		{
			get
			{
				if (!_attachmentsPresent)
				{
					return 0;
				}
				return _item.Attachments.Count;
			}
		}

		internal override string this[int index]
		{
			get
			{
				if (!_attachmentsPresent)
				{
					ULS.SendTraceTag(1831952744u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.High, "Internal code tries to index empty array of attachments. Failing with exception");
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
				}
				return _item.Attachments[index];
			}
		}

		internal override string UrlPrefix => _item.Attachments.UrlPrefix;

		internal SPItemAttachmentCollection(SPListItem item)
		{
			_item = item;
			object obj = _item[AttachmentFieldId];
			_attachmentsPresent = !(obj is bool) || (bool)obj;
		}
	}

	internal sealed class XPathAttachmentCollection : AttachmentCollection
	{
		private static string[] separators = new string[1] { ";#" };

		private string[] _fileNames;

		internal override int Count => _fileNames.Length;

		internal override string this[int index] => _fileNames[index];

		internal override string UrlPrefix => string.Empty;

		internal XPathAttachmentCollection(XPathNavigator xmlNode)
		{
			string attribute = xmlNode.GetAttribute("ows_Attachments", string.Empty);
			_fileNames = attribute.Split(separators, StringSplitOptions.RemoveEmptyEntries);
		}
	}

	internal abstract class ResultListItem
	{
		internal abstract string GetSoapString(IListFieldInfo fieldInfo);

		internal abstract object GetValue(IListFieldInfo fieldInfo);

		internal abstract AttachmentCollection GetAttachments();

		internal abstract IEnumerable<SPListItemVersion> GetVersions();

		internal abstract int ItemVersion();
	}

	internal sealed class XPathResultListItem : ResultListItem
	{
		private XPathNavigator _xmlNode;

		internal XPathResultListItem(XPathNavigator xmlNode)
		{
			_xmlNode = xmlNode;
		}

		internal override string GetSoapString(IListFieldInfo fieldInfo)
		{
			return _xmlNode.GetAttribute(fieldInfo.SharePointFieldName, string.Empty);
		}

		internal override object GetValue(IListFieldInfo fieldInfo)
		{
			return GetSoapString(fieldInfo);
		}

		internal override AttachmentCollection GetAttachments()
		{
			return new XPathAttachmentCollection(_xmlNode);
		}

		internal override IEnumerable<SPListItemVersion> GetVersions()
		{
			return null;
		}

		internal override int ItemVersion()
		{
			throw new NotSupportedException();
		}
	}

	internal abstract class SPListResultListItemBase : ResultListItem
	{
		internal override string GetSoapString(IListFieldInfo fieldInfo)
		{
			object value = GetValue(fieldInfo);
			if (value != null)
			{
				return GetStringFromFieldValue(value);
			}
			return string.Empty;
		}

		private static string GetStringFromFieldValue(object fieldValue)
		{
			if (fieldValue is DateTime dateTime)
			{
				StringBuilder stringBuilder = new StringBuilder(20);
				int num = dateTime.Year;
				if (num < 0)
				{
					stringBuilder.Append("-");
					num *= -1;
				}
				while ((num *= 10) < 10000)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Year);
				stringBuilder.Append("-");
				if (dateTime.Month < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Month);
				stringBuilder.Append("-");
				if (dateTime.Day < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Day);
				stringBuilder.Append(" ");
				if (dateTime.Hour < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Hour);
				stringBuilder.Append(":");
				if (dateTime.Minute < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Minute);
				stringBuilder.Append(":");
				if (dateTime.Second < 10)
				{
					stringBuilder.Append("0");
				}
				stringBuilder.Append(dateTime.Second);
				return stringBuilder.ToString();
			}
			if (fieldValue is double num2)
			{
				NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
				numberFormatInfo.NumberGroupSeparator = string.Empty;
				if (num2 == 0.0)
				{
					return "0";
				}
				if (fieldValue.ToString().IndexOf('E') != -1)
				{
					return num2.ToString("E14", numberFormatInfo);
				}
				int num3 = (int)Math.Log10(Math.Abs(num2)) + 1;
				int num4 = 15 - num3;
				return num2.ToString("F" + num4, numberFormatInfo);
			}
			if (fieldValue is bool)
			{
				if (!(bool)fieldValue)
				{
					return "0";
				}
				return "-1";
			}
			return fieldValue.ToString();
		}
	}

	internal sealed class SPListResultListItem : SPListResultListItemBase
	{
		private SPListItem _spListItem;

		internal SPListResultListItem(SPListItem spListItem)
		{
			_spListItem = spListItem;
		}

		internal override object GetValue(IListFieldInfo fieldInfo)
		{
			object obj = null;
			try
			{
				return ((SPItem)_spListItem)[fieldInfo.SharePointFieldInternalName];
			}
			catch (ArgumentException)
			{
				return null;
			}
		}

		internal override AttachmentCollection GetAttachments()
		{
			return new SPItemAttachmentCollection(_spListItem);
		}

		internal override IEnumerable<SPListItemVersion> GetVersions()
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected O, but got Unknown
			List<SPListItemVersion> list = new List<SPListItemVersion>();
			foreach (SPListItemVersion item2 in (SPBaseCollection)_spListItem.Versions)
			{
				SPListItemVersion item = item2;
				list.Add(item);
			}
			return list;
		}

		internal override int ItemVersion()
		{
			if (int.TryParse(((SPItem)_spListItem)["owshiddenversion"].ToString(), out var result))
			{
				return result;
			}
			return 0;
		}
	}

	internal sealed class SPListResultVersionItem : SPListResultListItemBase
	{
		private SPListItemVersion _item;

		internal SPListResultVersionItem(SPListItemVersion item)
		{
			_item = item;
		}

		internal override object GetValue(IListFieldInfo fieldInfo)
		{
			object obj = null;
			try
			{
				return _item[fieldInfo.SharePointFieldInternalName];
			}
			catch (ArgumentException)
			{
				return null;
			}
		}

		internal override AttachmentCollection GetAttachments()
		{
			return new SPItemAttachmentCollection(_item.ListItem);
		}

		internal override IEnumerable<SPListItemVersion> GetVersions()
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Expected O, but got Unknown
			List<SPListItemVersion> list = new List<SPListItemVersion>();
			foreach (SPListItemVersion item in (SPBaseCollection)_item.ListItem.Versions)
			{
				SPListItemVersion val = item;
				if (val.VersionId <= _item.VersionId)
				{
					list.Add(val);
				}
			}
			return list;
		}

		internal override int ItemVersion()
		{
			return _item.VersionId;
		}
	}

	internal abstract class ResultListItemIterator
	{
		internal abstract ResultListItem Current { get; }

		internal abstract bool MoveNext();
	}

	internal class XPathResultListItemIterator : ResultListItemIterator
	{
		private XPathNodeIterator _xmlNodes;

		internal override ResultListItem Current => new XPathResultListItem(_xmlNodes.Current);

		internal XPathResultListItemIterator(XPathNodeIterator xmlNodes)
		{
			_xmlNodes = xmlNodes;
		}

		internal override bool MoveNext()
		{
			return _xmlNodes.MoveNext();
		}
	}

	internal class SPListResultListItemIterator : ResultListItemIterator
	{
		private SPList _spList;

		private SPListItemCollection _spListItemsCollection;

		private int _spListCurrent;

		internal override ResultListItem Current
		{
			get
			{
				if (_spList != null)
				{
					return new SPListResultListItem(_spList.Items[_spListCurrent]);
				}
				return new SPListResultListItem(_spListItemsCollection[_spListCurrent]);
			}
		}

		internal SPListResultListItemIterator(SPList spList)
		{
			_spList = spList;
			_spListCurrent = -1;
		}

		internal SPListResultListItemIterator(SPListItemCollection spListItemsCollection)
		{
			_spListCurrent = -1;
			_spListItemsCollection = spListItemsCollection;
		}

		internal override bool MoveNext()
		{
			_spListCurrent++;
			if (_spList != null)
			{
				if (_spListCurrent < _spList.ItemCount)
				{
					if (_spList.DefaultView != null)
					{
						return _spListCurrent < _spList.DefaultView.RowLimit;
					}
					return true;
				}
				return false;
			}
			return _spListCurrent < ((SPBaseCollection)_spListItemsCollection).Count;
		}
	}

	internal delegate void ResultDomCreator(ResultListItemIterator listItemsResult);

	internal const string SharePointFieldNamePrefix = "ows_";

	private const string _soapBodyTemplate = "<GetListItems xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><listName>{0}</listName><viewFields><ViewFields>{1}</ViewFields></viewFields></GetListItems>";

	private const string _soapDLCWorkFlowAdapterTemplate = "<GetListItems xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><listName>{0}</listName><query><Query><Where><Eq><FieldRef Name=\"FileLeafRef\" /><Value Type=\"Text\">{1}</Value></Eq></Where></Query></query><viewFields><ViewFields>{2}</ViewFields></viewFields></GetListItems>";

	private const string _fieldRefTemplate = "<FieldRef Name=\"{0}\"/>";

	private const string _soapEnvelopeBegin = "<SOAP-ENV:Envelope xmlns:SOAPSDK1=\"http://www.w3.org/2001/XMLSchema\" xmlns:SOAPSDK2=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:SOAPSDK3=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"><SOAP-ENV:Body>";

	private const string _soapEnvelopeEnd = "</SOAP-ENV:Body></SOAP-ENV:Envelope>";

	private const string _listUrl = "_vti_bin/Lists.asmx";

	private const string _getListItemsSoapAction = "http://schemas.microsoft.com/sharepoint/soap/GetListItems";

	private const string _dataFieldsPrefix = "dfs";

	private const string _dataFieldsNamespaceUri = "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution";

	private const string _dataFieldsXml = "<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields></dfs:dataFields></dfs:myFields>";

	private const string _responseRowsXPath = "//*[local-name()='data' and namespace-uri()='urn:schemas-microsoft-com:rowset']/*";

	private string _name;

	private string _siteUrl;

	private string _listGuid;

	private string _infopathGroup;

	private bool _queryOnLoad;

	private string _dataObjectName;

	private bool _queryAllowed;

	private bool _queryThisFormOnly;

	private ListItem[] _fields;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	internal override string UdcType => "SharePointList";

	internal string SiteUrl => _siteUrl;

	internal bool QueryThisFormOnly => _queryThisFormOnly;

	internal string ListGuid => _listGuid;

	internal string DataObjectName => _dataObjectName;

	internal DataAdapterSharepointListQuery()
	{
	}

	internal DataAdapterSharepointListQuery(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.Write(_siteUrl);
		writer.Write(_listGuid);
		writer.Write(_infopathGroup);
		writer.WriteObjectArray(_fields);
		writer.Write(_queryOnLoad);
		writer.WriteStringOrNull(_dataObjectName);
		writer.Write(_queryThisFormOnly);
		writer.Write(_queryAllowed);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_siteUrl = reader.ReadString();
		_listGuid = reader.ReadString();
		_infopathGroup = reader.ReadString();
		_fields = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out ListItem item)
		{
			item = new ListItem(reader);
		});
		_queryOnLoad = reader.ReadBoolean();
		_dataObjectName = reader.ReadStringOrNull();
		_queryThisFormOnly = reader.ReadBoolean();
		_queryAllowed = reader.ReadBoolean();
		BaseDeserialize(reader);
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		_siteUrl = dataAdapterNode.GetAttribute("siteUrl", string.Empty);
		_listGuid = dataAdapterNode.GetAttribute("sharepointGuid", string.Empty);
		_infopathGroup = dataAdapterNode.GetAttribute("infopathGroup", string.Empty);
		XPathNodeIterator xPathNodeIterator = dataAdapterNode.Select("xsf:field", solutionNamespaceManager);
		if (xPathNodeIterator.Count > 0)
		{
			_fields = new ListItem[xPathNodeIterator.Count];
		}
		int num = 0;
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			string sharepointName = "ows_" + item.GetAttribute("sharepointName", string.Empty);
			string attribute = item.GetAttribute("infopathName", string.Empty);
			string attribute2 = item.GetAttribute("isLookup", string.Empty);
			bool isLookup = !string.IsNullOrEmpty(attribute2) && string.Compare(attribute2, "yes", StringComparison.OrdinalIgnoreCase) == 0;
			ListItem listItem = new ListItem(sharepointName, attribute, isLookup);
			_fields[num++] = listItem;
		}
		GetSecondaryDataSourceInfo(dataAdapterNode, solutionNamespaceManager, ref _dataObjectName, ref _name, ref _queryOnLoad);
		_queryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		ReadDclInformation(serverConfigNode, "xsf2:sharepointListAdapterExtension", solutionNamespaceManager);
		_queryThisFormOnly = false;
		XPathNavigator xPathNavigator2 = dataAdapterNode.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "/xsf:xDocumentClass/xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf2:solutionDefinition/xsf2:dataConnections/xsf2:sharepointListAdapterExtension[@ref = '{0}']/@queryThisFormOnly", new object[1] { _name }), solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			_queryThisFormOnly = xPathNavigator2.Value.Equals("yes", StringComparison.Ordinal);
		}
	}

	internal static void GetSecondaryDataSourceInfo(XPathNavigator dataAdapterNode, XmlNamespaceManager solutionNamespaceManager, ref string dataObjectName, ref string name, ref bool queryOnLoad)
	{
		XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode("../parent::*[local-name(.) = 'dataObject']", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			dataObjectName = xPathNavigator.GetAttribute("name", string.Empty);
			if (string.IsNullOrEmpty(name))
			{
				name = dataObjectName;
			}
			queryOnLoad = dataAdapterNode.GetAttribute("initOnLoad", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterSharepointListQuery(this, document);
	}

	private static XmlDocument SendSoapRequestAndReturnResultSync(DataAdapter adapter, WebRequest request)
	{
		SafeXmlDocument safeXmlDocument = null;
		try
		{
			ULS.SendTraceTag(1831952749u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SharepointList Query Adapter Web Request:  Getting response");
			using (WebResponse webResponse = request.GetResponse())
			{
				using Stream inStream = new DataAdapterCheckSizeStream(webResponse.GetResponseStream(), adapter);
				safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
				safeXmlDocument.SafeLoad(inStream);
			}
			request = null;
		}
		catch (WebException exception)
		{
			request = null;
			HandleSendSoapRequestAndReturnResultException(adapter, exception);
		}
		finally
		{
			if (request != null)
			{
				request.Abort();
				request = null;
			}
			ULS.SendTraceTag(1831952750u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SharepointList Query Adapter Web Request:  Copying response to DOMs");
		}
		return safeXmlDocument;
	}

	private static void HandleSendSoapRequestAndReturnResultException(DataAdapter adapter, WebException exception)
	{
		if (exception != null)
		{
			throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, exception, exception.Message, ULSEvent.eventIpfsDataAdapterQueryFailure);
		}
	}

	private XPathNavigator CreateResultDom(ResultListItemIterator listItemsResult, out long auxDomSize)
	{
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml("<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields></dfs:dataFields></dfs:myFields>");
		int adminOMMaxResponseSize = DataAdapterUtil.GetAdminOMMaxResponseSize();
		long num = (long)DataAdapterUtil.GetAdminOMMaxResponseSize() * 1000L;
		int num2 = "<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields></dfs:dataFields></dfs:myFields>".Length;
		XPathNavigator xPathNavigator = safeXmlDocument.CreateNavigator().SelectSingleNode("/*/*");
		while (listItemsResult.MoveNext())
		{
			XPathNavigator xPathNavigator2 = GenericUtils.AppendChild(xPathNavigator, safeXmlDocument.CreateElement("dfs", _infopathGroup, "http://schemas.microsoft.com/office/infopath/2003/dataFormSolution").CreateNavigator());
			num2 += 1 + "dfs".Length + 1 + _infopathGroup.Length + 3;
			ListItem[] fields = _fields;
			foreach (ListItem listItem in fields)
			{
				if (string.IsNullOrEmpty(listItem.InfoPathNodeName))
				{
					continue;
				}
				string text = listItemsResult.Current.GetSoapString(listItem);
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				if (listItem.IsLookup)
				{
					int num3 = text.IndexOf("#", StringComparison.OrdinalIgnoreCase);
					if (num3 != -1)
					{
						int num4 = num3 + 1;
						text = text.Substring(num4, text.Length - num4);
					}
				}
				xPathNavigator2.CreateAttribute(string.Empty, listItem.InfoPathNodeName, string.Empty, text);
				num2 += 1 + listItem.InfoPathNodeName.Length + 2 + text.Length + 1;
			}
			if (num2 > num)
			{
				throw DataAdapterUtil.CreateResponseSizeExceptionAndSendEvent(this, adminOMMaxResponseSize);
			}
		}
		if (num2 > num)
		{
			throw DataAdapterUtil.CreateResponseSizeExceptionAndSendEvent(this, adminOMMaxResponseSize);
		}
		auxDomSize = num2;
		xPathNavigator.MoveToRoot();
		return xPathNavigator;
	}

	internal void Execute(string siteUrl, string listGuid, XPathNavigator output, Document document, DataAdapterCredentials credentials, bool useDcl, string xmlLocation, bool originalOutputIsNotNull, out long auxDomSize)
	{
		//IL_0124: Expected O, but got Unknown
		Canary.CheckCanaryPassedValidation();
		if (!_queryAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterQueryNotAllowed);
			throw ex;
		}
		Guid guidListGuid;
		try
		{
			guidListGuid = new Guid(listGuid);
		}
		catch (FormatException innerException)
		{
			throw new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
		}
		string mappedSiteUrl = DataAdapterUtil.GetDomainSafeUrl(this, document, siteUrl, useDcl);
		long localAuxDomSize = 0L;
		bool flag = IsUriLocal(CreateUriForDataConnection(document, mappedSiteUrl, UriKind.Absolute));
		PartialTrustExecutorHelper.DataConnectionSettingsSupported(this, credentials, flag, InfoPathResourceManager.Ids.UserCodeSharePointListImpersonationNotSupported, InfoPathResourceManager.Ids.UserCodeSharePointListNonLocalNotSupported);
		if (flag)
		{
			try
			{
				DataAdapterUtil.Impersonate(new DataAdapterInformation(Name, Kind), credentials.UserName, credentials.Password, delegate(bool differentIdentity)
				{
					SPSite siteToClose = null;
					SPWeb webToClose = null;
					try
					{
						SPWeb spWeb = null;
						if (differentIdentity)
						{
							DataAdapterUtil.RunWithoutHttpContext(delegate
							{
								//IL_0011: Unknown result type (might be due to invalid IL or missing references)
								//IL_001b: Expected O, but got Unknown
								siteToClose = new SPSite(mappedSiteUrl);
								webToClose = siteToClose.OpenWeb();
								spWeb = webToClose;
							});
						}
						else
						{
							spWeb = SiteAndWebCache.Fetch().EnsureWeb(mappedSiteUrl);
						}
						SPList val = spWeb.Lists[guidListGuid];
						XPathNavigator xPathNavigator;
						if (_queryThisFormOnly)
						{
							SPFile file = val.ParentWeb.GetFile(xmlLocation);
							ResultListItemIterator listItemsResult = new DataAdapterListDataProvider.SPListItemResultListItemIterator(new SPListResultListItem(file.Item));
							xPathNavigator = CreateResultDom(listItemsResult, out localAuxDomSize);
						}
						else
						{
							SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
							safeXmlDocument.SafeLoadXml(val.Items.Xml);
							ResultListItemIterator listItemsResult = new XPathResultListItemIterator(safeXmlDocument.CreateNavigator().Select("//*[local-name()='data' and namespace-uri()='urn:schemas-microsoft-com:rowset']/*"));
							xPathNavigator = CreateResultDom(listItemsResult, out localAuxDomSize);
							if (originalOutputIsNotNull)
							{
								xPathNavigator = xPathNavigator.SelectSingleNode("*/*");
							}
						}
						CommitIoResult(xPathNavigator, output, document);
					}
					finally
					{
						if (webToClose != null)
						{
							webToClose.Dispose();
						}
						if (siteToClose != null)
						{
							siteToClose.Dispose();
						}
					}
				});
				auxDomSize = localAuxDomSize;
				return;
			}
			catch (UnauthorizedAccessException innerException2)
			{
				throw new DataAdapterException(this, DataAdapterExceptionType.Internal, innerException2, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
			}
			catch (SPException ex2)
			{
				SPException innerException3 = ex2;
				throw new DataAdapterException(this, DataAdapterExceptionType.Internal, (Exception)(object)innerException3, InfoPathResourceManager.Ids.DataAdapterQueryGenericError, ULSEvent.eventIpfsDataAdapterQueryFailure);
			}
		}
		string soapMessage = BuildSoapMessage(listGuid, xmlLocation);
		ExecuteNonLocalQuery(this, siteUrl, credentials, soapMessage, delegate(ResultListItemIterator listItemsIterator)
		{
			XPathNavigator result = CreateResultDom(listItemsIterator, out localAuxDomSize);
			CommitIoResult(result, output, document);
		});
		auxDomSize = localAuxDomSize;
	}

	internal static void ExecuteNonLocalQuery(DataAdapter adapter, string siteUrl, DataAdapterCredentials credentials, string soapMessage, ResultDomCreator resultDomCreator)
	{
		adapter.CheckUdcDataRequireSsl(siteUrl, credentials);
		Uri listUri = adapter.CreateUriForDataConnection(null, siteUrl + "_vti_bin/Lists.asmx", UriKind.Absolute);
		Uri soapAction = adapter.CreateUriForDataConnection(null, "http://schemas.microsoft.com/sharepoint/soap/GetListItems", UriKind.RelativeOrAbsolute);
		ExecuteNonLocalQuerySync(adapter, soapMessage, listUri, soapAction, credentials, resultDomCreator);
	}

	private string BuildSoapMessage(string listGuid, string xmlLocation)
	{
		StringBuilder stringBuilder = new StringBuilder();
		ListItem[] fields = _fields;
		foreach (ListItem listItem in fields)
		{
			stringBuilder.AppendFormat("<FieldRef Name=\"{0}\"/>", listItem.SharePointFieldInternalName);
		}
		StringBuilder stringBuilder2;
		if (_queryThisFormOnly)
		{
			int num = xmlLocation.LastIndexOf('/');
			string arg = "";
			if (num != -1)
			{
				arg = xmlLocation.Substring(num + 1, xmlLocation.Length - num - 1);
			}
			stringBuilder2 = new StringBuilder().AppendFormat("<GetListItems xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><listName>{0}</listName><query><Query><Where><Eq><FieldRef Name=\"FileLeafRef\" /><Value Type=\"Text\">{1}</Value></Eq></Where></Query></query><viewFields><ViewFields>{2}</ViewFields></viewFields></GetListItems>", listGuid, arg, stringBuilder.ToString());
		}
		else
		{
			stringBuilder2 = new StringBuilder().AppendFormat("<GetListItems xmlns=\"http://schemas.microsoft.com/sharepoint/soap/\"><listName>{0}</listName><viewFields><ViewFields>{1}</ViewFields></viewFields></GetListItems>", listGuid, stringBuilder.ToString());
		}
		return new StringBuilder().Append("<SOAP-ENV:Envelope xmlns:SOAPSDK1=\"http://www.w3.org/2001/XMLSchema\" xmlns:SOAPSDK2=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:SOAPSDK3=\"http://schemas.xmlsoap.org/soap/encoding/\" xmlns:SOAP-ENV=\"http://schemas.xmlsoap.org/soap/envelope/\"><SOAP-ENV:Body>").Append(stringBuilder2.ToString()).Append("</SOAP-ENV:Body></SOAP-ENV:Envelope>")
			.ToString();
	}

	private static void ExecuteNonLocalQuerySync(DataAdapter adapter, string soapMessage, Uri listUri, Uri soapAction, DataAdapterCredentials credentials, ResultDomCreator resultDomCreator)
	{
		WebRequest request = null;
		Stopwatch stopwatch = Stopwatch.StartNew();
		bool flag = false;
		try
		{
			try
			{
				request = WebServiceHelper.CreateSoapRequestSync(soapMessage, listUri, soapAction, DatabaseHelper.GetAdminOMTimeout(), credentials);
			}
			catch (WebException exception)
			{
				HandleExecuteException(adapter, exception);
			}
			XmlDocument xmlDocument = SendSoapRequestAndReturnResultSync(adapter, request);
			DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
			flag = true;
			DataAdapter.LogSsoAttempted(credentials);
			resultDomCreator(new XPathResultListItemIterator(xmlDocument.CreateNavigator().Select("//*[local-name()='data' and namespace-uri()='urn:schemas-microsoft-com:rowset']/*")));
		}
		finally
		{
			if (!flag)
			{
				DataAdapterTimer.ReportExecutionTime(stopwatch.ElapsedMilliseconds);
			}
		}
	}

	private static void CommitIoResult(XPathNavigator result, XPathNavigator output, Document document)
	{
		WebServiceHelper.ReplaceChildren(result, output, document);
	}

	private static void HandleExecuteException(DataAdapter adapter, WebException exception)
	{
		throw new DataAdapterException(adapter, DataAdapterExceptionType.Internal, exception, exception.Message, ULSEvent.eventIpfsDataAdapterQueryFailure);
	}

	internal static bool IsUriLocal(string uri)
	{
		return IsUriLocal(new Uri(uri, UriKind.RelativeOrAbsolute));
	}

	internal static bool IsUriLocal(Uri uri)
	{
		if (!uri.IsAbsoluteUri)
		{
			return true;
		}
		return DatabaseHelper.SPSiteExists(uri);
	}
}
