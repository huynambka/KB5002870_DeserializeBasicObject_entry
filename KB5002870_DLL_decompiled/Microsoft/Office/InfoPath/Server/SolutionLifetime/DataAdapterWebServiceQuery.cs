using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterWebServiceQuery : DataAdapter
{
	private sealed class DataAdapterWebServiceQueryConfig : DataAdapterConfig
	{
		private string _wsdlUrl;

		private string _operationName;

		private string _soapAction;

		private string _serviceUrl;

		private string _inputXml;

		internal string WsdlUrl => _wsdlUrl;

		internal string SoapAction => _soapAction;

		internal string ServiceUrl => _serviceUrl;

		internal string InputXml => _inputXml;

		internal void SetWsdlUrl(string wsdlUrl)
		{
			_wsdlUrl = wsdlUrl;
		}

		internal void SetOperationName(string operationName)
		{
			_operationName = operationName;
		}

		internal void SetSoapAction(string soapAction)
		{
			_soapAction = soapAction;
		}

		internal void SetServiceUrl(string serviceUrl)
		{
			_serviceUrl = serviceUrl;
		}

		internal void SetInputXml(string inputXml)
		{
			_inputXml = inputXml;
		}

		internal void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(_wsdlUrl);
			writer.WriteStringOrNull(_operationName);
			writer.WriteStringOrNull(_soapAction);
			writer.WriteStringOrNull(_serviceUrl);
			writer.WriteStringOrNull(_inputXml);
		}

		internal void Deserialize(EnhancedBinaryReader reader)
		{
			_wsdlUrl = reader.ReadStringOrNull();
			_operationName = reader.ReadStringOrNull();
			_soapAction = reader.ReadStringOrNull();
			_serviceUrl = reader.ReadStringOrNull();
			_inputXml = reader.ReadStringOrNull();
		}
	}

	private string _name;

	private DataAdapterWebServiceQueryConfig _activeConfig;

	private string _dataObjectName;

	private bool _queryOnLoad;

	private bool _queryAllowed;

	private bool _useDataSet;

	private string _replaceUrl;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	internal override string UdcType => "WebService";

	internal Uri WsdlUrl
	{
		get
		{
			if (_activeConfig.WsdlUrl != null)
			{
				return new Uri(_activeConfig.WsdlUrl, UriKind.RelativeOrAbsolute);
			}
			return null;
		}
	}

	internal Uri SoapAction
	{
		get
		{
			if (_activeConfig.SoapAction != null)
			{
				return new Uri(_activeConfig.SoapAction, UriKind.RelativeOrAbsolute);
			}
			return null;
		}
	}

	internal Uri ServiceUrl
	{
		get
		{
			if (_activeConfig.ServiceUrl != null)
			{
				return new Uri(_activeConfig.ServiceUrl, UriKind.RelativeOrAbsolute);
			}
			return null;
		}
	}

	internal bool UseDataSet => _useDataSet;

	internal string DataObjectName => _dataObjectName;

	internal string InputXml => _activeConfig.InputXml;

	internal string ReplaceUrl => _replaceUrl;

	internal DataAdapterWebServiceQuery()
	{
	}

	internal DataAdapterWebServiceQuery(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		_activeConfig.Serialize(writer);
		writer.WriteStringOrNull(_dataObjectName);
		writer.Write(_queryOnLoad);
		writer.Write(_queryAllowed);
		writer.Write(_useDataSet);
		writer.WriteStringOrNull(_replaceUrl);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_activeConfig = new DataAdapterWebServiceQueryConfig();
		_activeConfig.Deserialize(reader);
		_dataObjectName = reader.ReadStringOrNull();
		_queryOnLoad = reader.ReadBoolean();
		_queryAllowed = reader.ReadBoolean();
		_useDataSet = reader.ReadBoolean();
		_replaceUrl = reader.ReadStringOrNull();
		if (!string.IsNullOrEmpty(_dataObjectName) && !string.IsNullOrEmpty(InputXml) && _solution.Files.TryGetValue(InputXml, out var value) && _solution.DataObjects.TryGetValue(_dataObjectName, out var value2))
		{
			value2.CreateSeedDocument(value);
		}
		BaseDeserialize(reader);
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		DataAdapterWebServiceQueryConfig dataAdapterWebServiceQueryConfig = (_activeConfig = new DataAdapterWebServiceQueryConfig());
		_queryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		XPathNavigator xPathNavigator = dataAdapterNode.SelectSingleNode("xsf:operation", solutionNamespaceManager);
		string attribute = dataAdapterNode.GetAttribute("wsdlUrl", string.Empty);
		string attribute2 = xPathNavigator.GetAttribute("name", string.Empty);
		string attribute3 = xPathNavigator.GetAttribute("soapAction", string.Empty);
		string attribute4 = xPathNavigator.GetAttribute("serviceUrl", string.Empty);
		ReadDclInformation(serverConfigNode, "xsf2:webServiceAdapterExtension", solutionNamespaceManager);
		if (!base.IsDcl)
		{
			string text = null;
			if (string.IsNullOrEmpty(attribute2))
			{
				text = "operation/@name";
			}
			else if (string.IsNullOrEmpty(attribute4))
			{
				text = "operation/@serviceUrl";
			}
			else if (string.IsNullOrEmpty(attribute))
			{
				text = "wsdlUrl";
			}
			if (!string.IsNullOrEmpty(text))
			{
				_solution.ConverterLog.Add(ConverterLogId.MissingDataAdapterParameterWebServiceQuery, ConverterLogLocation.Manifest(xPathNavigator), _name, text);
			}
			dataAdapterWebServiceQueryConfig.SetWsdlUrl(attribute);
			dataAdapterWebServiceQueryConfig.SetOperationName(attribute2);
			dataAdapterWebServiceQueryConfig.SetSoapAction(attribute3);
			dataAdapterWebServiceQueryConfig.SetServiceUrl(attribute4);
		}
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("xsf:input", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			dataAdapterWebServiceQueryConfig.SetInputXml(xPathNavigator2.GetAttribute("source", string.Empty));
		}
		XPathNavigator xPathNavigator3 = dataAdapterNode.SelectSingleNode("../parent::*[local-name(.) = 'dataObject']", solutionNamespaceManager);
		if (xPathNavigator3 != null)
		{
			_dataObjectName = xPathNavigator3.GetAttribute("name", string.Empty);
			if (string.IsNullOrEmpty(_name))
			{
				_name = _dataObjectName;
			}
			if (!string.IsNullOrEmpty(_dataObjectName) && !string.IsNullOrEmpty(InputXml) && _solution.Files.TryGetValue(InputXml, out var value) && _solution.DataObjects.TryGetValue(_dataObjectName, out var value2))
			{
				value2.CreateSeedDocument(value);
			}
			_queryOnLoad = dataAdapterNode.GetAttribute("initOnLoad", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		}
		_useDataSet = dataAdapterNode.GetAttribute("useDataSet", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_solution.SetUpDataSet();
		WebServiceHelper.ParseServerConfig(serverConfigNode, _name, solutionNamespaceManager, _solution, out var serviceUrl, out _replaceUrl);
		if (base.IsDcl && !string.IsNullOrEmpty(_replaceUrl))
		{
			_solution.ConverterLog.Add(ConverterLogId.RelativeQueryDclNotAllowedWebServiceQuery, ConverterLogLocation.Manifest(serverConfigNode), _name);
		}
		if (!string.IsNullOrEmpty(serviceUrl))
		{
			dataAdapterWebServiceQueryConfig.SetServiceUrl(serviceUrl);
		}
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterWebServiceQuery(this, document);
	}

	internal void Execute(Uri soapAction, Uri serviceUrl, XPathNavigator queryParamSubDOM, XPathNavigator resultsSubDOM, XPathNavigator errorsSubDOM, long timeout, Document document, DataAdapterCredentials credentials, bool useDcl, bool useProxy, bool useSelf)
	{
		Canary.CheckCanaryPassedValidation();
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831953004u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "WebServiceQuery: Begin soln={0} adapter={1}", _solution.Information.Name, _name);
		}
		if (!_queryAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterQueryNotAllowed);
			throw ex;
		}
		try
		{
			bool[] inputUseDataset = new bool[1];
			WebServiceHelper.ExecWebRequestSync(queryParamSubDOM, inputUseDataset, resultsSubDOM, _useDataSet, errorsSubDOM, serviceUrl, soapAction, timeout, this, document, credentials, useDcl, useProxy, useSelf);
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953005u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "WebServiceQuery: End");
			}
		}
	}

	internal XPathNavigator GenerateDataSetDiffGram(XPathNavigator inputDOM)
	{
		return WebServiceHelper.GenerateDataSetDiffGram(inputDOM, _solution, fGenerateSchema: true);
	}
}
