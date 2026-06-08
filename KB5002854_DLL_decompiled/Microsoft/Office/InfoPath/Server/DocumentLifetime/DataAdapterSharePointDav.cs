using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterSharePointDav : DataAdapter, IBinarySerializable
{
	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharePointDav _solnDataAdapter;

	private XPathTypedValueHost _filename;

	private string _name;

	private Uri _folderUri;

	private string _folderUrlFromUdc;

	private string _allowOverwriteFromUdc;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal override AdapterType Type => AdapterType.SharePointDAVSubmit;

	internal Uri FolderUri
	{
		get
		{
			if (!_setThroughOM && EnsureUdcInfo(_solnDataAdapter, "SharePointLibrary", ref _folderUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName", ref _allowOverwriteFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName/@AllowOverwrite"))
			{
				return SolutionAdapter.CreateUriForDataConnection(_document, _folderUrlFromUdc, UriKind.Absolute);
			}
			return _folderUri;
		}
		set
		{
			_folderUri = value;
			_setThroughOM = true;
		}
	}

	internal XPathTypedValue FileName => (XPathTypedValue)(object)_filename;

	internal DataAdapterSharePointDav(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharePointDav solnDataAdapter, Document document)
		: base(document)
	{
		_document = document;
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
		if (!string.IsNullOrEmpty(_solnDataAdapter.Properties.FolderUrl.Value))
		{
			_folderUri = SolutionAdapter.CreateUriForDataConnection(_document, _solnDataAdapter.Properties.FolderUrl.Value, UriKind.Absolute);
		}
		_filename = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.Properties.FileName, allowEmptyLiteral: false, allowEmptyXPathResult: false);
	}

	internal DataAdapterSharePointDav(EnhancedBinaryReader reader)
	{
		_name = reader.ReadString();
		string text = reader.ReadStringOrNull();
		if (!string.IsNullOrEmpty(text))
		{
			_folderUri = new Uri(text);
		}
		_filename = new XPathTypedValueHost(reader);
		_folderUrlFromUdc = reader.ReadStringOrNull();
		_allowOverwriteFromUdc = reader.ReadStringOrNull();
		BaseDeserialize(reader);
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterSharePointDav)_document.Solution.DataAdapters[Name];
		_filename.FinishDeserialization(document, this);
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull((_folderUri != null) ? _folderUri.ToString() : null);
		_filename.Serialize(writer);
		writer.WriteStringOrNull(_folderUrlFromUdc);
		writer.WriteStringOrNull(_allowOverwriteFromUdc);
		BaseSerialize(writer);
	}

	internal override void Execute()
	{
		XPathNavigator xPathNavigator = _document.MainXml.CreateNavigator();
		xPathNavigator.MoveToRoot();
		Execute(xPathNavigator);
	}

	internal void Execute(XPathNavigator input)
	{
		DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, input);
		Uri uri = FolderUri;
		bool allowOverwrite = _solnDataAdapter.AllowOverwrite;
		bool useDcl = false;
		if (EnsureUdcInfo(_solnDataAdapter, "SharePointLibrary", ref _folderUrlFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName", ref _allowOverwriteFromUdc, "/udc:DataSource/udc:ConnectionInfo/udc:UpdateCommand/udc:FolderName/@AllowOverwrite"))
		{
			if (!_setThroughOM)
			{
				uri = SolutionAdapter.CreateUriForDataConnection(_document, _folderUrlFromUdc, UriKind.Absolute);
				useDcl = true;
			}
			allowOverwrite = string.Compare(_allowOverwriteFromUdc, "true", StringComparison.OrdinalIgnoreCase) == 0 || _allowOverwriteFromUdc == "1";
		}
		using DataAdapterCredentials credentials = GetUdcCredentials(_solnDataAdapter.IsUrlLocalSite(uri.ToString()));
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		using (PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterSubmit, base.Document.Solution))
		{
			_solnDataAdapter.Execute(input, uri, allowOverwrite, FileName, ensureXMLExtension: true, base.Document, credentials, useDcl);
			performanceAgent.CompletedSuccesfully = true;
		}
		if (base.Document != null && base.Document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = base.Document.Solution;
		}
	}

	internal override bool NeedsSerialization()
	{
		return true;
	}
}
