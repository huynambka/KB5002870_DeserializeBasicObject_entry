using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterSharepointListQuery : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharepointListQuery _solnDataAdapter;

	private string _name;

	private string _siteUrlFromUdc;

	private string _listGuidFromUdc;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal Uri SiteUrl
	{
		get
		{
			if (EnsureUdcInfo(_solnDataAdapter, "SharePointList", ref _siteUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl", ref _listGuidFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ListId"))
			{
				return UrlUtils.GetAlternateUri(new Uri(_siteUrlFromUdc));
			}
			return UrlUtils.GetAlternateUri(new Uri(_solnDataAdapter.SiteUrl));
		}
	}

	internal bool QueryThisFormOnly => _solnDataAdapter.QueryThisFormOnly;

	internal override AdapterType Type => AdapterType.SharepointListQuery;

	internal DataAdapterSharepointListQuery(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharepointListQuery solnDataAdapter, Document document)
		: base(document)
	{
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
	}

	internal DataAdapterSharepointListQuery(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_siteUrlFromUdc = reader.ReadStringOrNull();
		_listGuidFromUdc = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharepointListQuery)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull(_siteUrlFromUdc);
		writer.WriteStringOrNull(_listGuidFromUdc);
		BaseSerialize(writer);
	}

	private void ExecuteInternal(XPathNavigator output)
	{
		XPathNavigator xPathNavigator = output;
		if (xPathNavigator == null)
		{
			xPathNavigator = _document.DataObjects[_solnDataAdapter.DataObjectName].Xml.CreateNavigator();
		}
		string url = _solnDataAdapter.SiteUrl;
		string listGuid = _solnDataAdapter.ListGuid;
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, "SharePointList", ref _siteUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:WebUrl", ref _listGuidFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ListId"))
		{
			url = _siteUrlFromUdc;
			listGuid = _listGuidFromUdc;
			useDcl = true;
		}
		url = UrlUtils.EnsureTrailingSlash(url);
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		using (DataAdapterCredentials credentials = GetUdcCredentials(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharepointListQuery.IsUriLocal(url)))
		{
			using PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterQuery, base.Document.Solution);
			_solnDataAdapter.Execute(url, listGuid, xPathNavigator, base.Document, credentials, useDcl, _document.XmlLocation, output != null, out _auxDomSize);
			_dataChangedThisPostback = true;
			performanceAgent.CompletedSuccesfully = true;
		}
		if (_document != null && _document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = _document.Solution;
		}
	}

	internal override void Execute()
	{
		ExecuteInternal(null);
	}

	internal void Execute(XPathNavigator output)
	{
		ExecuteInternal(output);
	}

	internal override bool NeedsSerialization()
	{
		if (_siteUrlFromUdc == null)
		{
			return _listGuidFromUdc != null;
		}
		return true;
	}
}
