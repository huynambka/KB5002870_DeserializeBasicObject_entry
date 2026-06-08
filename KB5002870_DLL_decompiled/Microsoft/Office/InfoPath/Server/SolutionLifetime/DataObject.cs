using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataObject : IBinarySerializable, IXPathNavigable
{
	internal enum Kind
	{
		Query,
		Submit
	}

	private Solution _solution;

	private string _name;

	private string _dataAdapterName;

	private Kind _dataObjectKind;

	private bool _initOnLoad;

	private string _rootSchemaName;

	private string[] _schemaFiles;

	private Dictionary<string, ParsedXPath> _externalOMUniqueXPathMappings;

	private SimpleXPathTracker _simpleXPathTracker;

	private XmlQualifiedName _documentElement;

	private XmlSchemaSet _xmlSchemaSet;

	private SchemaAnnotation _schemaAnnotation;

	private Dictionary<ParsedXPath, XmlEventExternal> _externalOMSubscribersList;

	private XmlEventsInternal _internalXmlEventsManagerBefore;

	private XmlEventsInternal _internalXmlEventsManagerAfter;

	private bool _runtime;

	private XmlDocument _seedDocument;

	internal Solution Solution
	{
		get
		{
			return _solution;
		}
		set
		{
			_solution = value;
		}
	}

	internal string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	internal bool IsAuxDom => !string.IsNullOrEmpty(_name);

	internal string DataAdapterName
	{
		get
		{
			return _dataAdapterName;
		}
		set
		{
			_dataAdapterName = value;
		}
	}

	internal string RootSchemaName
	{
		get
		{
			return _rootSchemaName;
		}
		set
		{
			_rootSchemaName = value;
		}
	}

	internal Kind DataObjectKind
	{
		get
		{
			return _dataObjectKind;
		}
		set
		{
			_dataObjectKind = value;
		}
	}

	internal XmlSchemaSet XmlSchemaSet
	{
		get
		{
			if (_xmlSchemaSet == null)
			{
				_xmlSchemaSet = GetXmlSchemaSet();
			}
			return _xmlSchemaSet;
		}
	}

	internal string[] SchemaFiles
	{
		get
		{
			if (_schemaFiles == null)
			{
				_schemaFiles = new string[0];
			}
			return _schemaFiles;
		}
		set
		{
			_schemaFiles = value;
		}
	}

	internal bool InitOnLoad
	{
		get
		{
			return _initOnLoad;
		}
		set
		{
			_initOnLoad = value;
		}
	}

	internal XmlQualifiedName DocumentElement
	{
		set
		{
			_documentElement = value;
		}
	}

	internal Dictionary<ParsedXPath, XmlEventExternal> ExternalOMSubscribers => _externalOMSubscribersList;

	internal Dictionary<string, ParsedXPath> ExternalOMUniqueXPathMappings => _externalOMUniqueXPathMappings;

	internal XmlEventsInternal InternalXmlEventsManagerBefore
	{
		get
		{
			return _internalXmlEventsManagerBefore;
		}
		set
		{
			_internalXmlEventsManagerBefore = value;
		}
	}

	internal XmlEventsInternal InternalXmlEventsManagerAfter
	{
		get
		{
			return _internalXmlEventsManagerAfter;
		}
		set
		{
			_internalXmlEventsManagerAfter = value;
		}
	}

	internal SimpleXPathTracker SimpleXPathTracker => _simpleXPathTracker;

	internal DataObject(Solution solution)
	{
		_solution = solution;
		InitializeObject();
	}

	internal DataObject(Solution solution, EnhancedBinaryReader reader)
	{
		_solution = solution;
		InitializeObject();
		EventManagerHost eventsManager = Solution.EventsManager;
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(Solution.XPathManager);
		_name = reader.ReadString();
		_dataAdapterName = reader.ReadStringOrNull();
		_dataObjectKind = (Kind)reader.ReadByte();
		SchemaFiles = reader.ReadStringArray();
		_initOnLoad = reader.ReadBoolean();
		_rootSchemaName = reader.ReadStringOrNull();
		reader.ReadObjectMap(_externalOMUniqueXPathMappings, serializationHelper.Deserialize);
		foreach (ParsedXPath value in _externalOMUniqueXPathMappings.Values)
		{
			_externalOMSubscribersList.Add(value, new XmlEventExternal(eventsManager, _solution, IsAuxDom));
			_simpleXPathTracker.Add(value);
		}
		_runtime = true;
	}

	internal void CreateSeedDocument(SolutionFile seedFile)
	{
		SafeXmlDocument safeXmlDocument = null;
		try
		{
			using Stream inStream = seedFile.ReadFile();
			safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput, _solution.NameTable);
			safeXmlDocument.PreserveWhitespace = true;
			safeXmlDocument.SafeLoad(inStream);
		}
		catch (XmlException ex)
		{
			ULS.ShipAssertTag(1831953012u, ULSCat.msoulscat_formservices_runtime_dataconnections, false, "Seed data for data adapter was not valid XML");
			_seedDocument = null;
			if (IsAuxDom)
			{
				Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidAuxDomSeed, ConverterLogLocation.Create(null, seedFile.Name, ex.LineNumber, ex.LinePosition), ex.Message, Name);
			}
			else
			{
				Solution.ConverterLog.Add(ConverterLogId.XsfCantCreateInvalidTemplateSeed, ConverterLogLocation.Create(null, seedFile.Name, ex.LineNumber, ex.LinePosition), ex.Message, Name);
			}
		}
		_seedDocument = safeXmlDocument;
	}

	internal void CreateSeedDocument(XmlDocument seedDocument)
	{
		_seedDocument = seedDocument;
	}

	internal InfoPathXmlDocument InstantiateSeedFile()
	{
		InfoPathXmlDocument infoPathXmlDocument = new InfoPathXmlDocument(new InfoPathNameTable(_solution.NameTable));
		if (_seedDocument != null)
		{
			using XmlReader reader = new XmlNodeReader(_seedDocument);
			infoPathXmlDocument.Load(reader);
		}
		return infoPathXmlDocument;
	}

	internal void InitializeObject()
	{
		_externalOMUniqueXPathMappings = new Dictionary<string, ParsedXPath>(StringComparer.Ordinal);
		_externalOMSubscribersList = new Dictionary<ParsedXPath, XmlEventExternal>();
		_internalXmlEventsManagerBefore = new XmlEventsInternal(this);
		_internalXmlEventsManagerAfter = new XmlEventsInternal(this);
		_simpleXPathTracker = new SimpleXPathTracker();
	}

	public XPathNavigator CreateNavigator()
	{
		if (_schemaAnnotation == null)
		{
			_schemaAnnotation = new SchemaAnnotation();
			SchemaNavigator schemaNavigator = new SchemaNavigator(XmlSchemaSet, _schemaAnnotation, _name, _documentElement);
			_schemaAnnotation.AnnotateSchemas(schemaNavigator);
		}
		return new SchemaNavigator(XmlSchemaSet, _schemaAnnotation, _name, _documentElement);
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		writer.WriteStringOrNull(_dataAdapterName);
		writer.Write((byte)_dataObjectKind);
		writer.WriteArray(SchemaFiles);
		writer.Write(_initOnLoad);
		writer.WriteStringOrNull(_rootSchemaName);
		writer.WriteObjectMap(_externalOMUniqueXPathMappings, EnhancedBinaryWriter.ItemWriterDelegateForString, ParsedXPath.SerializationHelper.Serialize);
	}

	private XmlSchemaSet GetXmlSchemaSet()
	{
		if (!IsAuxDom)
		{
			return _solution.SchemaValidation.SchemaSet;
		}
		if (_schemaFiles.Length == 0)
		{
			return null;
		}
		XmlSchemaSet xmlSchemaSet = new XmlSchemaSet(_solution.NameTable);
		xmlSchemaSet.XmlResolver = new SchemaXmlResolver(_solution, _schemaFiles);
		for (int i = 0; i < _schemaFiles.Length; i++)
		{
			string key = _schemaFiles[i];
			SolutionFile solutionFile = _solution.Files[key];
			string text = solutionFile.FindStringProperty("namespace");
			using XmlTextReader xmlTextReader = new XmlTextReader(solutionFile.ReadFile());
			xmlTextReader.XmlResolver = null;
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (string.IsNullOrEmpty(text))
			{
				xmlSchemaSet.Add(XmlSchema.Read(xmlTextReader, null));
			}
			else
			{
				xmlSchemaSet.Add(text, xmlTextReader);
			}
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831953017u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Entering get schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
		}
		try
		{
			xmlSchemaSet.Compile();
			return xmlSchemaSet;
		}
		finally
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
			{
				ULS.SendTraceTag(1831953018u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Leaving get schema set compile. FormTemplate: {0}", (_solution != null) ? _solution.Information.Name.ToString() : string.Empty);
			}
		}
	}
}
