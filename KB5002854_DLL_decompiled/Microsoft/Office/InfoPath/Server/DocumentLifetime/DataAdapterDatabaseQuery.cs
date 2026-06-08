using System;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterDatabaseQuery : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterDatabaseQuery _solnDataAdapter;

	private string _name;

	private string _connectionString;

	private string _commandText;

	private long _timeoutInMilliSeconds;

	private string _connectionStringFromUdc;

	private string _commandTextFromUdc;

	private bool _connectionStringSetThroughOM;

	private bool _commandTextSetThroughOM;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal string ConnectionString
	{
		get
		{
			if (!_connectionStringSetThroughOM && EnsureUdcInfo(_solnDataAdapter, "Database", ref _connectionStringFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ConnectionString", ref _commandTextFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"))
			{
				return _connectionStringFromUdc;
			}
			if (_connectionString != null)
			{
				return _connectionString;
			}
			return _solnDataAdapter.ConnectionString;
		}
		set
		{
			ConnectionStringParser connectionStringParser = new ConnectionStringParser(value);
			if (string.IsNullOrEmpty(value) || !connectionStringParser.ParseString())
			{
				throw new DataAdapterException(SolutionAdapter, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterInvalidConnectionError, ULSEvent.eventIpfsDataAdapterQueryFailure);
			}
			if (string.IsNullOrEmpty(connectionStringParser.FindValue("Provider")))
			{
				_connectionString = "Provider=MSDASQL;";
			}
			else
			{
				_connectionString = value;
			}
			_connectionStringSetThroughOM = true;
		}
	}

	internal string CommandText
	{
		get
		{
			if (!_commandTextSetThroughOM && EnsureUdcInfo(_solnDataAdapter, "Database", ref _connectionStringFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ConnectionString", ref _commandTextFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"))
			{
				return _commandTextFromUdc;
			}
			if (_commandText != null)
			{
				return _commandText;
			}
			return _solnDataAdapter.CommandText;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentException(string.Empty);
			}
			_commandText = value;
			_commandTextSetThroughOM = true;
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

	internal override AdapterType Type => AdapterType.DatabaseQuery;

	internal DataAdapterDatabaseQuery(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterDatabaseQuery solnDataAdapter, Document document)
		: base(document)
	{
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
		_timeoutInMilliSeconds = DatabaseHelper.GetAdminOMTimeout();
	}

	internal DataAdapterDatabaseQuery(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		_connectionString = reader.ReadStringOrNull();
		_commandText = reader.ReadStringOrNull();
		_timeoutInMilliSeconds = reader.ReadInt64();
		_connectionStringFromUdc = reader.ReadStringOrNull();
		_commandTextFromUdc = reader.ReadStringOrNull();
		_connectionStringSetThroughOM = reader.ReadBoolean();
		_commandTextSetThroughOM = reader.ReadBoolean();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterDatabaseQuery)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull(_connectionString);
		writer.WriteStringOrNull(_commandText);
		writer.Write(_timeoutInMilliSeconds);
		writer.WriteStringOrNull(_connectionStringFromUdc);
		writer.WriteStringOrNull(_commandTextFromUdc);
		writer.Write(_connectionStringSetThroughOM);
		writer.Write(_commandTextSetThroughOM);
		BaseSerialize(writer);
	}

	internal override void Execute()
	{
		string dataObjectName = _solnDataAdapter.DataObjectName;
		string connectionString = ConnectionString;
		string commandText = CommandText;
		bool flag = !string.IsNullOrEmpty(dataObjectName);
		InfoPathXmlDocument infoPathXmlDocument = null;
		XPathNavigator xPathNavigator;
		XPathNavigator xPathNavigator2;
		if (flag)
		{
			infoPathXmlDocument = new InfoPathXmlDocument(new InfoPathNameTable(_document.Solution.NameTable));
			using (StringReader input = new StringReader("<dfs:myFields xmlns:dfs=\"http://schemas.microsoft.com/office/infopath/2003/dataFormSolution\"><dfs:dataFields /></dfs:myFields>"))
			{
				XmlTextReader xmlTextReader = new XmlTextReader(input);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				infoPathXmlDocument.Load(xmlTextReader);
			}
			xPathNavigator = infoPathXmlDocument.CreateNavigator();
			xPathNavigator.MoveToFirstChild();
			xPathNavigator.MoveToFirstChild();
			xPathNavigator2 = _document.DataObjects[dataObjectName].Xml.CreateNavigator().SelectSingleNode("//*[local-name() = 'queryFields']");
		}
		else
		{
			xPathNavigator = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
			xPathNavigator2 = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'queryFields']");
		}
		if (xPathNavigator2 != null)
		{
			DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, xPathNavigator2, schemaErrorOnly: true);
		}
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, "Database", ref _connectionStringFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:ConnectionString", ref _commandTextFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"))
		{
			if (!_connectionStringSetThroughOM)
			{
				connectionString = _connectionStringFromUdc;
				useDcl = true;
			}
			if (!_commandTextSetThroughOM)
			{
				commandText = _commandTextFromUdc;
			}
		}
		using (RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name))
		{
			using (DataAdapterCredentials credentials = GetUdcCredentials())
			{
				using PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterQuery, base.Document.Solution);
				_solnDataAdapter.Execute(base.Document, xPathNavigator2, xPathNavigator, connectionString, commandText, _timeoutInMilliSeconds, useDcl, credentials, out _auxDomSize);
				_dataChangedThisPostback = true;
				performanceAgent.CompletedSuccesfully = true;
			}
			if (base.Document != null && base.Document.Solution != null)
			{
				roundTripTimeMonitoredScope.Solution = base.Document.Solution;
			}
		}
		if (!flag)
		{
			return;
		}
		XmlDocument xml = _document.DataObjects[dataObjectName].Xml;
		if (xml.DocumentElement == null)
		{
			using (XmlWriter w = xml.CreateNavigator().AppendChild())
			{
				infoPathXmlDocument.DocumentElement.WriteTo(w);
				return;
			}
		}
		XPathNavigator xPathNavigator3 = xml.CreateNavigator();
		XPathNavigator xPathNavigator4 = infoPathXmlDocument.CreateNavigator();
		xPathNavigator3.MoveToChild(XPathNodeType.Element);
		xPathNavigator4.MoveToChild(XPathNodeType.Element);
		using (base.Document.BlockOnInitCalculations())
		{
			xPathNavigator3.ReplaceSelf(xPathNavigator4);
		}
	}

	internal override bool NeedsSerialization()
	{
		if (_connectionString == null && _commandText == null && _connectionStringFromUdc == null && _commandTextFromUdc == null && !_connectionStringSetThroughOM && !_commandTextSetThroughOM)
		{
			return _timeoutInMilliSeconds != DatabaseHelper.GetAdminOMTimeout();
		}
		return true;
	}

	internal string BuildSqlFromXmlNodes(XPathNavigator input)
	{
		XPathNavigator output = _document.MainXml.CreateNavigator().SelectSingleNode("//*[local-name() = 'dataFields']");
		return _solnDataAdapter.BuildSqlFromXmlNodes(input, output, ConnectionString, CommandText);
	}
}
