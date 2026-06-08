using System;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterWebServiceSubmit : DataAdapter
{
	private sealed class DataAdapterWebServiceSubmitConfig : DataAdapterConfig
	{
		private string _wsdlUrl;

		private string _operationName;

		private string _soapAction;

		private string _serviceUrl;

		private string _inputXml;

		private int _timeOutMillisec;

		internal string WsdlUrl => _wsdlUrl;

		internal string SoapAction => _soapAction;

		internal string ServiceUrl => _serviceUrl;

		internal string InputXml => _inputXml;

		internal int TimeOutMillisec => _timeOutMillisec;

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

		internal void SetTimeOutMillisec(int timeOutMillisec)
		{
			_timeOutMillisec = timeOutMillisec;
		}

		internal void Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(_wsdlUrl);
			writer.WriteStringOrNull(_operationName);
			writer.WriteStringOrNull(_soapAction);
			writer.WriteStringOrNull(_serviceUrl);
			writer.WriteStringOrNull(_inputXml);
			writer.Write(_timeOutMillisec);
		}

		internal void Deserialize(EnhancedBinaryReader reader)
		{
			_wsdlUrl = reader.ReadStringOrNull();
			_operationName = reader.ReadStringOrNull();
			_soapAction = reader.ReadStringOrNull();
			_serviceUrl = reader.ReadStringOrNull();
			_inputXml = reader.ReadStringOrNull();
			_timeOutMillisec = reader.ReadInt32();
		}
	}

	private string _name;

	private DataAdapterWebServiceSubmitConfig _activeConfig;

	private PartFragmentHelper.PartFragment[] _partFragments;

	private bool _submitAllowed;

	private bool _useDataSet;

	private string _replaceUrl;

	public override string Name => _name;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

	internal override string UdcType => "WebService";

	internal int TimeOutMillisec => _activeConfig.TimeOutMillisec;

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

	internal string ReplaceUrl => _replaceUrl;

	internal DataAdapterWebServiceSubmit()
	{
	}

	internal DataAdapterWebServiceSubmit(Solution solution, EnhancedBinaryReader reader)
		: this()
	{
		_solution = solution;
		Deserialize(reader);
	}

	public sealed override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		_activeConfig.Serialize(writer);
		writer.Write(_partFragments != null);
		if (_partFragments != null)
		{
			writer.WriteObjectArray(_partFragments);
		}
		writer.Write(_submitAllowed);
		writer.WriteStringOrNull(_replaceUrl);
		BaseSerialize(writer);
	}

	internal sealed override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_activeConfig = new DataAdapterWebServiceSubmitConfig();
		_activeConfig.Deserialize(reader);
		if (reader.ReadBoolean())
		{
			_partFragments = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out PartFragmentHelper.PartFragment item)
			{
				item = new PartFragmentHelper.PartFragment(innerReader, _solution);
			});
		}
		_submitAllowed = reader.ReadBoolean();
		_replaceUrl = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		DataAdapterWebServiceSubmitConfig dataAdapterWebServiceSubmitConfig = (_activeConfig = new DataAdapterWebServiceSubmitConfig());
		_submitAllowed = dataAdapterNode.GetAttribute("submitAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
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
				_solution.ConverterLog.Add(ConverterLogId.MissingDataAdapterParameterWebServiceSubmit, ConverterLogLocation.Manifest(xPathNavigator), _name, text);
			}
			dataAdapterWebServiceSubmitConfig.SetWsdlUrl(attribute);
			dataAdapterWebServiceSubmitConfig.SetOperationName(attribute2);
			dataAdapterWebServiceSubmitConfig.SetSoapAction(attribute3);
			dataAdapterWebServiceSubmitConfig.SetServiceUrl(attribute4);
		}
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("xsf:input", solutionNamespaceManager);
		if (xPathNavigator2 != null)
		{
			dataAdapterWebServiceSubmitConfig.SetInputXml(xPathNavigator2.GetAttribute("source", string.Empty));
			_partFragments = PartFragmentHelper.ParsePartFragments(solution, xPathNavigator2);
		}
		dataAdapterWebServiceSubmitConfig.SetTimeOutMillisec(30000);
		_solution.SetUpDataSet();
		WebServiceHelper.ParseServerConfig(serverConfigNode, _name, solutionNamespaceManager, _solution, out var serviceUrl, out _replaceUrl);
		if (base.IsDcl && !string.IsNullOrEmpty(_replaceUrl))
		{
			_solution.ConverterLog.Add(ConverterLogId.RelativeQueryDclNotAllowedWebServiceSubmit, ConverterLogLocation.Manifest(serverConfigNode), _name);
		}
		if (!string.IsNullOrEmpty(serviceUrl))
		{
			dataAdapterWebServiceSubmitConfig.SetServiceUrl(serviceUrl);
		}
		_useDataSet = dataAdapterNode.GetAttribute("useDataSet", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		try
		{
			return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterWebServiceSubmit(this, document);
		}
		catch (DataAdapterException dataAdapterException)
		{
			DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
			throw;
		}
	}

	private XPathNavigator GetSubmitSeedDOM()
	{
		SolutionFile solutionFile = _solution.Files[_activeConfig.InputXml];
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoad(solutionFile.ReadFile());
		return safeXmlDocument.CreateNavigator();
	}

	private XPathNavigator GetResultsSubDOM(Document document, XPathNavigator querySubDOM)
	{
		XPathNavigator xPathNavigator = null;
		if (querySubDOM != null)
		{
			return querySubDOM.CreateNavigator();
		}
		if (!string.IsNullOrEmpty(_activeConfig.InputXml))
		{
			XPathNavigator submitSeedDOM = GetSubmitSeedDOM();
			return submitSeedDOM.SelectSingleNode("/dfs:myFields/dfs:dataFields", WebServiceHelper.DfsNamespaceManager);
		}
		return document.MainXml.CreateNavigator().SelectSingleNode("/dfs:myFields/dfs:dataFields", WebServiceHelper.DfsNamespaceManager);
	}

	internal void Execute(Document document, Uri soapAction, Uri serviceUrl, XPathNavigator querySubDOM, XPathNavigator resultsSubDOM, XPathNavigator errorsSubDOM, long timeout, DataAdapterCredentials credentials, bool useDcl, bool useProxy, bool useSelf)
	{
		Canary.CheckCanaryPassedValidation(document);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831953007u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "WebServiceSubmit: Begin soln={0} adapter={1}", _solution.Information.Name, _name);
		}
		if (!_submitAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSubmitNotAllowed);
			throw ex;
		}
		try
		{
			bool[] inputUseDataset = new bool[1] { _useDataSet };
			XPathNavigator resultsSubDOM2 = GetResultsSubDOM(document, querySubDOM);
			if (querySubDOM == null && PartFragmentHelper.ApplyPartFragmentGather(this, document.MainXml.CreateNavigator(), document.DataObjects, resultsSubDOM2, _partFragments, out var areDataSets))
			{
				inputUseDataset = areDataSets;
			}
			DatabaseHelper.CheckErrorBoard(document, this, null);
			try
			{
				WebServiceHelper.ExecWebRequestSync(resultsSubDOM2, inputUseDataset, resultsSubDOM, resultUseDataset: false, errorsSubDOM, serviceUrl, soapAction, timeout, this, document, credentials, useDcl, useProxy, useSelf);
			}
			catch (DataAdapterException dataAdapterException)
			{
				DataAdapter.EnsureSubmitCustomMessage(dataAdapterException, this);
				throw;
			}
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953009u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "WebServiceSubmit: End");
			}
		}
	}

	internal XPathNavigator GenerateDataSetDiffGram(Document document)
	{
		return WebServiceHelper.GenerateDataSetDiffGram(GetResultsSubDOM(document, null), _solution, fGenerateSchema: true);
	}
}
