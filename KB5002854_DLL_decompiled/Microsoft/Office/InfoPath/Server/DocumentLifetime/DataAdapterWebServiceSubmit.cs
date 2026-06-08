using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterWebServiceSubmit : DataAdapter, IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceSubmit _solnDataAdapter;

	private string _name;

	private Uri _soapAction;

	private Uri _serviceUrl;

	private long _timeoutInMilliSeconds;

	private string _serviceUrlFromUdc;

	private string _soapActionFromUdc;

	private string _useProxy;

	private string _wsdlFromUdc;

	private bool _serviceUrlSetThroughOM;

	private bool _soapActionSetThroughOM;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal Uri WsdlUrl
	{
		get
		{
			if (EnsureUdcInfo(_solnDataAdapter, "WebService", ref _soapActionFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction", optionalParameter1: true, ref _serviceUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl", ref _useProxy, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy", optionalParameter3: true, ref _wsdlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl", optionalParameter4: false))
			{
				return SolutionAdapter.CreateUriForDataConnection(_document, _wsdlFromUdc, UriKind.Absolute);
			}
			if (_solnDataAdapter.WsdlUrl != null)
			{
				return UrlUtils.GetAbsoluteUri(new Uri(_document.HostInformation.AbsoluteSolutionLocation), _solnDataAdapter.WsdlUrl);
			}
			return null;
		}
	}

	internal Uri SoapAction
	{
		get
		{
			if (!_soapActionSetThroughOM && EnsureUdcInfo(_solnDataAdapter, "WebService", ref _soapActionFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction", optionalParameter1: true, ref _serviceUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl", ref _useProxy, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy", optionalParameter3: true, ref _wsdlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl", optionalParameter4: false))
			{
				return SolutionAdapter.CreateUriForDataConnection(_document, (_soapActionFromUdc == null) ? string.Empty : _soapActionFromUdc, UriKind.RelativeOrAbsolute);
			}
			if (_soapAction == null)
			{
				if (_solnDataAdapter.SoapAction != null)
				{
					return new Uri(_solnDataAdapter.SoapAction.OriginalString, UriKind.RelativeOrAbsolute);
				}
				return null;
			}
			return _soapAction;
		}
		set
		{
			_soapAction = value;
			_soapActionSetThroughOM = true;
		}
	}

	internal Uri ServiceUrl
	{
		get
		{
			if (!_serviceUrlSetThroughOM && EnsureUdcInfo(_solnDataAdapter, "WebService", ref _soapActionFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction", optionalParameter1: true, ref _serviceUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl", ref _useProxy, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy", optionalParameter3: true, ref _wsdlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl", optionalParameter4: false))
			{
				return SolutionAdapter.CreateUriForDataConnection(_document, _serviceUrlFromUdc, UriKind.Absolute);
			}
			if (_serviceUrl == null)
			{
				if (_solnDataAdapter.ServiceUrl != null)
				{
					return UrlUtils.GetAbsoluteUri(new Uri(_document.HostInformation.AbsoluteSolutionLocation), _solnDataAdapter.ServiceUrl);
				}
				return null;
			}
			return _serviceUrl;
		}
		set
		{
			_serviceUrl = value;
			_serviceUrlSetThroughOM = true;
		}
	}

	internal int Timeout
	{
		get
		{
			return (int)(_timeoutInMilliSeconds / 1000);
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentException(string.Empty);
			}
			_timeoutInMilliSeconds = (long)value * 1000L;
		}
	}

	internal override AdapterType Type => AdapterType.WebServiceSubmit;

	internal DataAdapterWebServiceSubmit(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceSubmit solnDataAdapter, Document document)
		: base(document)
	{
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
		_timeoutInMilliSeconds = DatabaseHelper.GetAdminOMTimeout();
	}

	internal DataAdapterWebServiceSubmit(EnhancedBinaryReader reader)
	{
		if (reader.VersionTable[VersionTableEntryId.DataAdapterWebServiceSubmit] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataAdapterWebServiceSubmit);
		}
		_name = reader.ReadString();
		string text = reader.ReadStringOrNull();
		if (text != null)
		{
			_soapAction = new Uri(text, UriKind.RelativeOrAbsolute);
		}
		string text2 = reader.ReadStringOrNull();
		if (text2 != null)
		{
			_serviceUrl = new Uri(text2);
		}
		_timeoutInMilliSeconds = reader.ReadInt64();
		_serviceUrlFromUdc = reader.ReadStringOrNull();
		_soapActionFromUdc = reader.ReadStringOrNull();
		_useProxy = reader.ReadStringOrNull();
		_wsdlFromUdc = reader.ReadStringOrNull();
		_serviceUrlSetThroughOM = reader.ReadBoolean();
		_soapActionSetThroughOM = reader.ReadBoolean();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterWebServiceSubmit)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.DataAdapterWebServiceSubmit] = 1;
		writer.Write(_name);
		writer.WriteStringOrNull((_soapAction != null) ? _soapAction.ToString() : null);
		writer.WriteStringOrNull((_serviceUrl != null) ? _serviceUrl.ToString() : null);
		writer.Write(_timeoutInMilliSeconds);
		writer.WriteStringOrNull(_serviceUrlFromUdc);
		writer.WriteStringOrNull(_soapActionFromUdc);
		writer.WriteStringOrNull(_useProxy);
		writer.WriteStringOrNull(_wsdlFromUdc);
		writer.Write(_serviceUrlSetThroughOM);
		writer.Write(_soapActionSetThroughOM);
		BaseSerialize(writer);
	}

	private void ExecuteInternal(XPathNavigator queryFields, XPathNavigator resultFields, XPathNavigator errors)
	{
		Uri soapAction = SoapAction;
		Uri uri = ServiceUrl;
		bool useProxy = false;
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, "WebService", ref _soapActionFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:SoapAction", optionalParameter1: true, ref _serviceUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl", ref _useProxy, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:ServiceUrl/@UseFormsServiceProxy", optionalParameter3: true, ref _wsdlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:WsdlUrl", optionalParameter4: false))
		{
			if (!_soapActionSetThroughOM)
			{
				soapAction = SolutionAdapter.CreateUriForDataConnection(_document, (_soapActionFromUdc == null) ? string.Empty : _soapActionFromUdc, UriKind.RelativeOrAbsolute);
			}
			if (!_serviceUrlSetThroughOM)
			{
				uri = SolutionAdapter.CreateUriForDataConnection(_document, _serviceUrlFromUdc, UriKind.Absolute);
				useDcl = true;
			}
			useProxy = string.Compare(_useProxy, bool.TrueString, StringComparison.OrdinalIgnoreCase) == 0;
		}
		else
		{
			uri = WebServiceHelper.ConstructRelativeQueryServiceUrlIfNeeded(SolutionAdapter, uri, _solnDataAdapter.ReplaceUrl, base.Document.HostInformation.DataConnectionBaseUri);
		}
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		using (DataAdapterCredentials credentials = GetUdcCredentials())
		{
			using PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterSubmit, base.Document.Solution);
			_solnDataAdapter.Execute(_document, soapAction, uri, queryFields, resultFields, errors, _timeoutInMilliSeconds, credentials, useDcl, useProxy, useSelf: false);
			performanceAgent.CompletedSuccesfully = true;
		}
		if (_document != null && _document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = _document.Solution;
		}
	}

	internal override void Execute()
	{
		ExecuteInternal(null, null, null);
	}

	internal void Execute(XPathNavigator queryFields, XPathNavigator resultFields, XPathNavigator errors)
	{
		ExecuteInternal(queryFields, resultFields, errors);
	}

	internal override bool NeedsSerialization()
	{
		if (!(_soapAction != null) && !(_serviceUrl != null) && _soapActionFromUdc == null && _serviceUrlFromUdc == null && _useProxy == null && _wsdlFromUdc == null && !_serviceUrlSetThroughOM && !_soapActionSetThroughOM)
		{
			return _timeoutInMilliSeconds != DatabaseHelper.GetAdminOMTimeout();
		}
		return true;
	}

	internal XPathNavigator GenerateDataSetDiffGram()
	{
		return _solnDataAdapter.GenerateDataSetDiffGram(_document);
	}
}
