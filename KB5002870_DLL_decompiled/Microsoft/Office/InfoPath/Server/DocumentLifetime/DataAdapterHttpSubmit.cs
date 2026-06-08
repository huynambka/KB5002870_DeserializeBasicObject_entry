using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterHttpSubmit : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterHttpSubmit _solnDataAdapter;

	private string _name;

	private string _hrefFromUdc;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal override AdapterType Type => AdapterType.HttpSubmit;

	internal DataAdapterHttpSubmit(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterHttpSubmit solnDataAdapter, Document document)
		: base(document)
	{
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
	}

	internal DataAdapterHttpSubmit(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_hrefFromUdc = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterHttpSubmit)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull(_hrefFromUdc);
		BaseSerialize(writer);
	}

	internal override void Execute()
	{
		XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator();
		string href = null;
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, "XmlSubmit", ref _hrefFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:Submit"))
		{
			href = _hrefFromUdc;
			useDcl = true;
		}
		xPathNavigator.MoveToRoot();
		DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, null);
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		using (DataAdapterCredentials credentials = GetUdcCredentials())
		{
			using PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterSubmit, base.Document.Solution);
			_solnDataAdapter.Execute(href, xPathNavigator, base.Document, credentials, useDcl);
			performanceAgent.CompletedSuccesfully = true;
		}
		if (_document != null && _document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = _document.Solution;
		}
	}

	internal override bool NeedsSerialization()
	{
		return true;
	}
}
