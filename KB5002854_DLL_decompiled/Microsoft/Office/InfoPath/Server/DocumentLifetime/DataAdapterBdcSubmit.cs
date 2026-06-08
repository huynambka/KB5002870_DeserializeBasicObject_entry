using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterBdcSubmit : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterBdcSubmit _solnDataAdapter;

	private string _name = string.Empty;

	private string _lobSystemInstance = string.Empty;

	private string _eir = string.Empty;

	internal override string Name => _name;

	internal string LobSystemInstance => _solnDataAdapter.LobSystemInstance;

	internal string SpecificFinder => _solnDataAdapter.SpecificFinder;

	internal string EntityNamespace => _solnDataAdapter.EntityNamespace;

	internal string EntityName => _solnDataAdapter.EntityName;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal override AdapterType Type => AdapterType.BdcSubmit;

	internal DataAdapterBdcSubmit(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterBdcSubmit solnDataAdapter, Document document)
		: base(document)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831888748u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "DocumentLifetime.DataAdapterBdcSubmit::DataAdapterBdcSubmit()");
		}
		_solnDataAdapter = solnDataAdapter;
		_name = _solnDataAdapter.Name;
		XPathNavigator xPathNavigator = document.MainXml.CreateNavigator();
		XPathNavigator xPathNavigator2 = xPathNavigator.SelectSingleNode("//*[local-name() = 'queryFields']");
		XPathNavigator xPathNavigator3 = xPathNavigator2.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']");
		if (xPathNavigator3 != null)
		{
			_eir = xPathNavigator3.Value;
		}
		xPathNavigator3 = null;
		xPathNavigator3 = xPathNavigator2.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'lobSystemInstance']");
		if (xPathNavigator3 != null)
		{
			_lobSystemInstance = xPathNavigator3.Value;
		}
	}

	internal DataAdapterBdcSubmit(EnhancedBinaryReader reader)
	{
		_name = reader.ReadStringOrNull();
		_lobSystemInstance = reader.ReadStringOrNull();
		_eir = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterBdcSubmit)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_name);
		writer.WriteStringOrNull(_lobSystemInstance);
		writer.WriteStringOrNull(_eir);
		BaseSerialize(writer);
	}

	internal override bool NeedsSerialization()
	{
		if (string.IsNullOrEmpty(_lobSystemInstance))
		{
			return !string.IsNullOrEmpty(_eir);
		}
		return true;
	}

	internal override void Execute()
	{
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831888749u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "DocumentLifetime.DataAdapterBdcSubmit::Execute()");
		}
		XPathNavigator queryFields = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'queryFields']");
		XPathNavigator resultFields = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
		_solnDataAdapter.Execute(queryFields, resultFields, base.Document, out _auxDomSize);
		_dataChangedThisPostback = true;
		if (_document != null && _document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = _document.Solution;
		}
	}
}
