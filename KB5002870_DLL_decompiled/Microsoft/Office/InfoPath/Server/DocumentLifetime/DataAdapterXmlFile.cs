using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterXmlFile : DataAdapter, IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterXmlFile _solnDataAdapter;

	private string _name;

	private string _fileUrl;

	private string _fileUrlFromUdc;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal override AdapterType Type => AdapterType.XmlFile;

	internal string FileUrlFromUdc
	{
		get
		{
			if (_fileUrlFromUdc == null)
			{
				EnsureUdcInfo(_solnDataAdapter, _solnDataAdapter.UdcType, ref _fileUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query");
			}
			return _fileUrlFromUdc;
		}
	}

	internal string FileUrl
	{
		get
		{
			if (!_setThroughOM && EnsureUdcInfo(_solnDataAdapter, _solnDataAdapter.UdcType, ref _fileUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query"))
			{
				return _fileUrlFromUdc;
			}
			if (_fileUrl == null)
			{
				return _solnDataAdapter.FileUrl;
			}
			return _fileUrl;
		}
		set
		{
			if (value == null)
			{
				_fileUrl = string.Empty;
			}
			else
			{
				_fileUrl = value;
			}
			_setThroughOM = true;
		}
	}

	internal DataAdapterXmlFile(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterXmlFile solnDataAdapter, Document document)
		: base(document)
	{
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
	}

	internal DataAdapterXmlFile(EnhancedBinaryReader reader)
	{
		if (reader.VersionTable[VersionTableEntryId.DataAdapterXmlFile] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataAdapterXmlFile);
		}
		_name = reader.ReadString();
		_fileUrl = reader.ReadStringOrNull();
		_fileUrlFromUdc = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterXmlFile)_document.Solution.DataAdapters[Name];
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.DataAdapterXmlFile] = 1;
		writer.Write(_name);
		writer.WriteStringOrNull(_fileUrl);
		writer.WriteStringOrNull(_fileUrlFromUdc);
		BaseSerialize(writer);
	}

	private void ExecuteInternal(XPathNavigator output)
	{
		XPathNavigator xPathNavigator = output;
		if (xPathNavigator == null)
		{
			xPathNavigator = _document.DataObjects[_solnDataAdapter.DataObjectName].Xml.CreateNavigator();
		}
		string fileUrl = FileUrl;
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, _solnDataAdapter.UdcType, ref _fileUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:SelectCommand/udc:Query") && !_setThroughOM)
		{
			fileUrl = _fileUrlFromUdc;
			useDcl = true;
		}
		using DataAdapterCredentials credentials = GetUdcCredentials();
		using PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterQuery, base.Document.Solution);
		_solnDataAdapter.Execute(fileUrl, xPathNavigator, base.Document, credentials, useDcl, out _auxDomSize);
		_dataChangedThisPostback = true;
		performanceAgent.CompletedSuccesfully = true;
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
		if (_fileUrl == null)
		{
			return _fileUrlFromUdc != null;
		}
		return true;
	}
}
