using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xml;
using System.Xml.Schema;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataObject : IBinarySerializable
{
	internal enum DelayQueryStatus
	{
		NotSupported,
		NeedQuery,
		DataAvailable,
		QueryBlockedAfterSerialization
	}

	private const int SerializationVersion = 1;

	private string _name;

	private Document _document;

	private InfoPathXmlDocument _xml;

	private string _queryAdapterName;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataObject _solutionDataObject;

	private bool _elementDefaultAnnotationWasDefeatedSQM;

	private DelayQueryStatus _delayQueryStatus;

	private bool _delayQuerySupported;

	private bool _isEventHookupDisable;

	internal DataAdapter QueryAdapter => _document.DataAdapters[_queryAdapterName];

	internal bool IsAuxDom => !string.IsNullOrEmpty(Name);

	internal bool DelayQuerySupported
	{
		get
		{
			return _delayQuerySupported;
		}
		set
		{
			_delayQuerySupported = value;
		}
	}

	internal DelayQueryStatus DelayQuery
	{
		get
		{
			return _delayQueryStatus;
		}
		set
		{
			_delayQueryStatus = value;
		}
	}

	internal string Name => _name;

	internal InfoPathXmlDocument Xml
	{
		get
		{
			if (_xml == null && IsAuxDom)
			{
				_xml = SolutionDataObject.InstantiateSeedFile();
				_xml.SetParentDocument(Document);
				_xml.DomChangeTracking.TrackChanges = true;
				HookupEvents();
			}
			if (IsAuxDom && DelayQuerySupported && DelayQuery == DelayQueryStatus.NeedQuery)
			{
				DelayQuery = DelayQueryStatus.DataAvailable;
				QueryAdapter.Execute();
			}
			return _xml;
		}
		set
		{
			_xml = value;
			if (_xml != null)
			{
				_xml.SetParentDocument(Document);
			}
		}
	}

	internal bool IsEventHookupDisable
	{
		get
		{
			return _isEventHookupDisable;
		}
		set
		{
			_isEventHookupDisable = value;
		}
	}

	internal XmlSchemaSet SchemaSet => SolutionDataObject.XmlSchemaSet;

	internal Microsoft.Office.InfoPath.Server.SolutionLifetime.DataObject SolutionDataObject
	{
		get
		{
			if (_solutionDataObject == null)
			{
				_solutionDataObject = _document.Solution.DataObjects[Name];
			}
			return _solutionDataObject;
		}
	}

	internal string QueryAdapterName => _queryAdapterName;

	internal Document Document => _document;

	internal DataObject(Document document, string name, InfoPathXmlDocument xml, string queryAdapterName)
	{
		_document = document;
		_name = name;
		_xml = xml;
		if (_xml != null)
		{
			_xml.SetParentDocument(Document);
		}
		_queryAdapterName = queryAdapterName;
		_delayQueryStatus = DelayQueryStatus.NotSupported;
	}

	internal DataObject(EnhancedBinaryReader reader, Solution solution)
	{
		if (reader.VersionTable[VersionTableEntryId.DataObject] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataObject);
		}
		_name = reader.ReadString();
		_queryAdapterName = reader.ReadString();
		_elementDefaultAnnotationWasDefeatedSQM = reader.ReadBoolean();
		if (!reader.ReadBoolean())
		{
			return;
		}
		BinaryXmlReadStream binaryXml = new BinaryXmlReadStream(reader, solution.NameTable);
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CheckCharacters = true;
			_xml = new InfoPathXmlDocument(new InfoPathNameTable(solution.NameTable));
			ULS.SendWatsonOnExceptionTag(1831888944u, ULSCat.msoulscat_formservices_runtime, "DataObject constructor failure", fRethrowException: true, delegate
			{
				using XmlReader reader2 = XmlReader.Create(binaryXml, xmlReaderSettings);
				Stopwatch stopwatch = Stopwatch.StartNew();
				_xml.Load(reader2);
				ULS.SendTraceTag(1831888945u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DataObject.Deserialize.Load for XML name:{0} finished in:{1}.", Name, stopwatch.Elapsed);
			}, null, null);
		}
		finally
		{
			if (binaryXml != null)
			{
				((IDisposable)binaryXml).Dispose();
			}
		}
		if (!IsAuxDom)
		{
			RegenerateSchemaDefaultAnnotations(reader, solution);
		}
		_xml.UnpersistMetadata(reader);
		if (IsAuxDom)
		{
			_xml.DomChangeTracking.TrackChanges = true;
		}
		_delayQuerySupported = reader.ReadBoolean();
		_delayQueryStatus = (DelayQueryStatus)reader.ReadCompressedInt();
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
		if (_xml != null)
		{
			_xml.SetParentDocument(Document);
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.DataObject] = 1;
		writer.Write(_name);
		writer.Write(_queryAdapterName);
		writer.Write(_elementDefaultAnnotationWasDefeatedSQM);
		bool flag = _xml != null && _xml.DocumentElement != null;
		writer.Write(flag);
		if (!flag)
		{
			return;
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		BinaryXmlWriteStream binaryXml = new BinaryXmlWriteStream(SolutionDataObject.Solution.NameTable);
		try
		{
			_xml.PrepareBase64Fields(Document.Base64DataStorage);
			xmlWriterSettings.NewLineHandling = NewLineHandling.Replace;
			XmlWriter xmlWriter = XmlWriter.Create(binaryXml, xmlWriterSettings);
			try
			{
				ULS.SendWatsonOnExceptionTag(1831888946u, ULSCat.msoulscat_formservices_runtime, "DataObject serialization failure", fRethrowException: true, delegate
				{
					binaryXml.Decoder = xmlWriterSettings.Encoding.GetDecoder();
					Stopwatch stopwatch = Stopwatch.StartNew();
					_xml.Save(xmlWriter);
					ULS.SendTraceTag(1831888947u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "DataObject.Serialize.Save for XML name:{0} finished in:{1}.", Name, stopwatch.Elapsed);
				}, null, null);
			}
			finally
			{
				if (xmlWriter != null)
				{
					((IDisposable)xmlWriter).Dispose();
				}
			}
			binaryXml.SerializeToBinaryWriter(writer);
			if (!IsAuxDom)
			{
				SerializeSchemaDefaultAnnotations(writer);
			}
			_xml.PersistMetadata(writer);
		}
		finally
		{
			if (binaryXml != null)
			{
				((IDisposable)binaryXml).Dispose();
			}
		}
		writer.Write(_delayQuerySupported);
		writer.WriteCompressedInt((int)_delayQueryStatus);
		if (_delayQueryStatus == DelayQueryStatus.NeedQuery)
		{
			_delayQueryStatus = DelayQueryStatus.QueryBlockedAfterSerialization;
		}
	}

	internal void ElementDefaultSuppressionIncrementSQM()
	{
		if (!IsAuxDom && !_elementDefaultAnnotationWasDefeatedSQM)
		{
			_elementDefaultAnnotationWasDefeatedSQM = true;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSESSIONSELEMENTDEFAULTVALUEREMOVED);
		}
	}

	internal void HookupEvents()
	{
		if (!IsEventHookupDisable && _xml != null && _document.XmlEventsNotifier != null)
		{
			_document.XmlEventsNotifier.AttachDocument(this);
		}
	}

	internal void UnhookupEvents()
	{
		if (_document.XmlEventsNotifier != null && _document.XmlEventsNotifier.IsAttached(this))
		{
			_document.XmlEventsNotifier.DetachDocument(this);
		}
	}

	private void RegenerateSchemaDefaultAnnotations(EnhancedBinaryReader reader, Solution solution)
	{
		int num = reader.ReadInt32();
		if (num <= 0)
		{
			return;
		}
		Dictionary<int, bool> parentsOfUnspecifiedAttrs = new Dictionary<int, bool>(num);
		for (int i = 0; i < num; i++)
		{
			int key = reader.ReadInt32();
			parentsOfUnspecifiedAttrs.Add(key, value: true);
		}
		_xml.Schemas = solution.SchemaValidation.SchemaSet;
		InfoPathXmlDocument.OrderedWalk(_xml, InfoPathXmlDocument.Root.Visit, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Skip, delegate(int pos, XPathNavigator nav)
		{
			if (parentsOfUnspecifiedAttrs.ContainsKey(pos))
			{
				InfoPathXmlDocument.RemoveElementDefaultAnnotations removeElementDefaultAnnotations = new InfoPathXmlDocument.RemoveElementDefaultAnnotations(_xml);
				using (removeElementDefaultAnnotations)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831888952u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Entering default annotations schema validation. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
					}
					try
					{
						_xml.Validate(delegate
						{
						}, ((IHasXmlNode)nav).GetNode());
					}
					finally
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
						{
							ULS.SendTraceTag(1831888953u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Leaving default annotations schema validation. FormTemplate: {0}", (solution != null) ? solution.Information.Name.ToString() : string.Empty);
						}
					}
				}
				if (removeElementDefaultAnnotations.DidSomething)
				{
					ElementDefaultSuppressionIncrementSQM();
				}
			}
			return true;
		});
	}

	private void SerializeSchemaDefaultAnnotations(EnhancedBinaryWriter writer)
	{
		using (new InfoPathXmlDocument.InternalBehaviorPermitted(_xml, permitInternalBehavior: true))
		{
			Dictionary<object, bool> parentsOfUnspecifiedAttrs = new Dictionary<object, bool>();
			XPathNavigator xPathNavigator = _xml.CreateNavigator();
			xPathNavigator.MoveToFollowing(XPathNodeType.Element);
			do
			{
				if (!xPathNavigator.MoveToFirstAttribute())
				{
					continue;
				}
				bool flag = false;
				do
				{
					if (xPathNavigator.UnderlyingObject.GetType().Name == "XmlUnspecifiedAttribute" && !InfoPathXmlDocument.XmlUnspecifiedAttributeIsSpecified(xPathNavigator))
					{
						flag = true;
					}
				}
				while (xPathNavigator.MoveToNextAttribute());
				xPathNavigator.MoveToParent();
				if (flag)
				{
					parentsOfUnspecifiedAttrs.Add(xPathNavigator.UnderlyingObject, value: true);
				}
			}
			while (xPathNavigator.MoveToFollowing(XPathNodeType.Element));
			writer.Write(parentsOfUnspecifiedAttrs.Count);
			if (parentsOfUnspecifiedAttrs.Count <= 0)
			{
				return;
			}
			InfoPathXmlDocument.OrderedWalk(_xml, InfoPathXmlDocument.Root.Visit, InfoPathXmlDocument.UnspecifiedDefaultAttrs.Skip, delegate(int pos, XPathNavigator nav2)
			{
				if (parentsOfUnspecifiedAttrs.ContainsKey(nav2.UnderlyingObject))
				{
					writer.Write(pos);
				}
				return true;
			});
		}
	}
}
