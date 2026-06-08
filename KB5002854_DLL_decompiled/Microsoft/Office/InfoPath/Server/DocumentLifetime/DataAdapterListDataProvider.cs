using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterListDataProvider : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider _solutionDataAdapter;

	private string _name;

	private string _siteUrl;

	private Guid _listId;

	private ListProviderQueryInformation _queryInformation;

	private SPContentTypeId _contentTypeId;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solutionDataAdapter;

	internal override AdapterType Type => AdapterType.ListProvider;

	internal Guid ListId
	{
		get
		{
			return _listId;
		}
		set
		{
			_queryInformation = null;
			_listId = value;
		}
	}

	internal SPContentTypeId ContentTypeId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _contentTypeId;
		}
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			_queryInformation = null;
			_contentTypeId = value;
		}
	}

	internal string SiteUrl
	{
		get
		{
			return _siteUrl;
		}
		set
		{
			_queryInformation = null;
			_siteUrl = value;
		}
	}

	internal Guid QueriedListId
	{
		get
		{
			if (_queryInformation != null)
			{
				return _queryInformation.ListId;
			}
			return Guid.Empty;
		}
	}

	internal ListProviderQueryInformation QueryInformation => _queryInformation;

	internal DataAdapterListDataProvider(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider solutionDataAdapter, Document document)
		: base(document)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		_solutionDataAdapter = solutionDataAdapter;
		_name = _solutionDataAdapter.Name;
		_contentTypeId = SPContentTypeId.Empty;
	}

	internal DataAdapterListDataProvider(EnhancedBinaryReader reader)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		_name = reader.ReadString();
		_siteUrl = reader.ReadStringOrNull();
		string g = reader.ReadString();
		_listId = new Guid(g);
		string text = reader.ReadString();
		_contentTypeId = new SPContentTypeId(text);
		if (reader.ReadBoolean())
		{
			_queryInformation = new ListProviderQueryInformation(reader);
		}
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solutionDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterListDataProvider)document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull(_siteUrl);
		writer.Write(_listId.ToString());
		writer.Write(((object)System.Runtime.CompilerServices.Unsafe.As<SPContentTypeId, SPContentTypeId>(ref _contentTypeId)/*cast due to .constrained prefix*/).ToString());
		if (_queryInformation == null)
		{
			writer.Write(value: false);
		}
		else
		{
			writer.Write(value: true);
			writer.Write(_queryInformation);
		}
		BaseSerialize(writer);
	}

	internal override bool SupportsDelayQuery()
	{
		if (base.Document.Solution.SupportsDisplayFormOptimization)
		{
			return base.Document.IsListItemDisplayFormMode(HttpContext.Current);
		}
		return false;
	}

	internal void QueryContextItem()
	{
		ExecuteInternal(null, null, useListItemMode: true);
	}

	private void ExecuteInternal(XPathNavigator queryFields, XPathNavigator resultFields, bool useListItemMode)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		PrepareFields(queryFields, resultFields, useListItemMode, out var queryFieldsToUse, out var resultFieldsToUse);
		ComputeOverrideLocation(useListItemMode, out var siteUrl, out var listId, out var contentTypeId, out var fUDC);
		using (RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name))
		{
			using (new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterQuery, base.Document.Solution))
			{
				_queryInformation = _solutionDataAdapter.Execute(siteUrl, listId, contentTypeId, base.Document, this, fUDC, queryFieldsToUse, resultFieldsToUse, useListItemMode, discoveryOnly: false, out _auxDomSize);
				if (useListItemMode)
				{
					_queryInformation.RootFolder = HttpContext.Current.Request.QueryString["RootFolder"];
				}
			}
			if (_document != null && _document.Solution != null)
			{
				roundTripTimeMonitoredScope.Solution = _document.Solution;
			}
		}
		if (!string.IsNullOrEmpty(_solutionDataAdapter.DataObjectName))
		{
			_document.DataObjects[_solutionDataAdapter.DataObjectName].DelayQuery = DataObject.DelayQueryStatus.DataAvailable;
		}
		_dataChangedThisPostback = true;
	}

	private void ComputeOverrideLocation(bool useListItemMode, out string siteUrl, out Guid listId, out SPContentTypeId contentTypeId, out bool fUDC)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		siteUrl = null;
		listId = Guid.Empty;
		contentTypeId = SPContentTypeId.Empty;
		fUDC = false;
		if (useListItemMode)
		{
			listId = GetContextListId();
			siteUrl = SPContext.Current.Web.Url;
			contentTypeId = SPContentTypeId.Empty;
			return;
		}
		string parameter = "";
		string parameter2 = "";
		if (EnsureUdcInfo(_solutionDataAdapter, "SharePointList", ref parameter2, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl", ref parameter, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ListId"))
		{
			fUDC = true;
		}
		if (fUDC)
		{
			siteUrl = parameter2;
			listId = new Guid(parameter);
			contentTypeId = SPContentTypeId.Empty;
		}
		if (!string.IsNullOrEmpty(SiteUrl))
		{
			siteUrl = SiteUrl;
		}
		if (ListId != Guid.Empty)
		{
			listId = ListId;
		}
		if (ContentTypeId != SPContentTypeId.Empty)
		{
			contentTypeId = ContentTypeId;
		}
	}

	private void PrepareFields(XPathNavigator queryFields, XPathNavigator resultFields, bool useListItemMode, out XPathNavigator queryFieldsToUse, out XPathNavigator resultFieldsToUse)
	{
		string dataObjectName = _solutionDataAdapter.DataObjectName;
		bool flag = !string.IsNullOrEmpty(dataObjectName);
		XmlDocument xmlDocument = null;
		queryFieldsToUse = queryFields;
		if (queryFieldsToUse == null && !useListItemMode)
		{
			if (flag)
			{
				xmlDocument = _document.DataObjects[dataObjectName].Xml;
				queryFieldsToUse = xmlDocument.CreateNavigator().SelectSingleNode("//*[local-name() = 'queryFields']");
			}
			else
			{
				queryFieldsToUse = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'queryFields']");
			}
		}
		resultFieldsToUse = resultFields;
		if (resultFieldsToUse == null)
		{
			if (flag)
			{
				if (xmlDocument == null)
				{
					xmlDocument = _document.DataObjects[dataObjectName].Xml;
				}
				resultFieldsToUse = xmlDocument.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
				if (resultFieldsToUse == null)
				{
					using (StringReader input = new StringReader("<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields></dfs:dataFields></dfs:myFields>"))
					{
						XmlTextReader xmlTextReader = new XmlTextReader(input);
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					resultFieldsToUse = xmlDocument.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
				}
			}
			else
			{
				resultFieldsToUse = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
			}
		}
		if (queryFieldsToUse != null && !useListItemMode)
		{
			DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, queryFieldsToUse);
		}
	}

	internal override void Execute()
	{
		ExecuteInternal(null, null, useListItemMode: false);
	}

	internal void Execute(XPathNavigator output)
	{
		ExecuteInternal(null, output, useListItemMode: false);
	}

	internal override bool NeedsSerialization()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(SiteUrl) && !(ListId != Guid.Empty) && !(_contentTypeId != SPContentTypeId.Empty))
		{
			return _queryInformation != null;
		}
		return true;
	}

	private static Guid GetContextListId()
	{
		return SPContext.Current.List.ID;
	}

	internal string GetPublicSiteUrl()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		string siteUrl = null;
		try
		{
			if (_queryInformation == null)
			{
				ComputeOverrideLocation(useListItemMode: false, out siteUrl, out var listId, out var contentTypeId, out var fUDC);
				if (string.IsNullOrEmpty(siteUrl))
				{
					_queryInformation = _solutionDataAdapter.Execute(siteUrl, listId, contentTypeId, base.Document, this, fUDC, null, null, isListItemEditing: false, discoveryOnly: true, out var _);
				}
			}
		}
		catch (DataAdapterException)
		{
		}
		if (string.IsNullOrEmpty(siteUrl))
		{
			if (_queryInformation != null)
			{
				siteUrl = _queryInformation.AbsoluteWebUrl;
			}
			else if (!SiteAndWebCache.TryCreateAbsoluteUrl(base.Document.ContextSite, _solutionDataAdapter.SiteUrl, SiteAndWebCache.UrlSyntaxType.RelativeToSiteCollection, out siteUrl))
			{
				siteUrl = string.Empty;
			}
		}
		return siteUrl;
	}

	internal Guid GetPublicListId()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		Guid listId = Guid.Empty;
		try
		{
			if (_queryInformation == null)
			{
				ComputeOverrideLocation(useListItemMode: false, out var siteUrl, out listId, out var contentTypeId, out var fUDC);
				if (listId == Guid.Empty)
				{
					_queryInformation = _solutionDataAdapter.Execute(siteUrl, listId, contentTypeId, base.Document, this, fUDC, null, null, isListItemEditing: false, discoveryOnly: true, out var _);
				}
			}
		}
		catch (DataAdapterException)
		{
		}
		if (listId == Guid.Empty)
		{
			listId = ((_queryInformation == null) ? _solutionDataAdapter.ListId : _queryInformation.ListId);
		}
		return listId;
	}

	internal unsafe string GetPublicContentTypeId()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		SPContentTypeId contentTypeId = SPContentTypeId.Empty;
		if (string.IsNullOrEmpty(_solutionDataAdapter.Name))
		{
			return null;
		}
		try
		{
			if (_queryInformation == null)
			{
				ComputeOverrideLocation(useListItemMode: false, out var siteUrl, out var listId, out contentTypeId, out var fUDC);
				if (contentTypeId == SPContentTypeId.Empty && !string.IsNullOrEmpty(_solutionDataAdapter.Name))
				{
					_queryInformation = _solutionDataAdapter.Execute(siteUrl, listId, contentTypeId, base.Document, this, fUDC, null, null, isListItemEditing: false, discoveryOnly: true, out var _);
				}
			}
		}
		catch (DataAdapterException)
		{
		}
		if (contentTypeId == SPContentTypeId.Empty)
		{
			contentTypeId = ((_queryInformation == null) ? _solutionDataAdapter.ContentTypeId : _queryInformation.ContentTypeId);
		}
		return ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString();
	}
}
