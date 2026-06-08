using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.IO;
using System.Xml;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

internal class AnalysisServicesClient : AnalysisServicesClient
{
	public AnalysisServicesClient()
	{
	}

	public AnalysisServicesClient(StringCollection log)
		: base(log)
	{
	}

	public static void WriteCreate(XmlWriter output, ObjectReference parentReference, IMajorObject obj, bool allowOverwrite, JaXmlSerializer serializer)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Create", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowOverwrite)
		{
			output.WriteAttributeString("AllowOverwrite", XmlConvert.ToString(allowOverwrite));
		}
		if (parentReference != null)
		{
			output.WriteStartElement("ParentObject", "http://schemas.microsoft.com/analysisservices/2003/engine");
			parentReference.WriteContent(output);
			output.WriteEndElement();
		}
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = (MajorObjectState)2;
			serializer.SerializeComponent(output, obj.BaseType, (IComponent)obj);
		}
		finally
		{
			((MajorObject)obj).internalState = (MajorObjectState)0;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteCreate(XmlWriter output, IMajorObject parent, IMajorObject obj, ObjectExpansion expansion, bool allowOverwrite, JaXmlSerializer serializer)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Create", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowOverwrite)
		{
			output.WriteAttributeString("AllowOverwrite", XmlConvert.ToString(allowOverwrite));
		}
		if (parent != null && !(parent is Server))
		{
			output.WriteStartElement("ParentObject");
			parent.WriteRef(output);
			output.WriteEndElement();
		}
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = (MajorObjectState)2;
			serializer.SerializeComponent(output, obj.BaseType, (IComponent)obj);
		}
		finally
		{
			((MajorObject)obj).internalState = (MajorObjectState)0;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteAlter(XmlWriter output, ObjectReference objectReference, IMajorObject obj, ObjectExpansion expansion, bool allowCreate, JaXmlSerializer serializer)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (objectReference == null)
		{
			throw new ArgumentNullException("objectReference");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Alter", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowCreate)
		{
			output.WriteAttributeString("AllowCreate", XmlConvert.ToString(allowCreate));
		}
		output.WriteAttributeString("ObjectExpansion", ((int)expansion == 0) ? "ExpandFull" : "ObjectProperties");
		objectReference.Serialize(output);
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = (MajorObjectState)2;
			serializer.SerializeComponent(output, obj.BaseType, (IComponent)obj);
		}
		finally
		{
			((MajorObject)obj).internalState = (MajorObjectState)0;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteAlter(XmlWriter output, IMajorObject obj, ObjectExpansion expansion, bool allowCreate, JaXmlSerializer serializer)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Alter", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (allowCreate)
		{
			output.WriteAttributeString("AllowCreate", "true");
		}
		output.WriteAttributeString("ObjectExpansion", ((int)expansion == 0) ? "ExpandFull" : "ObjectProperties");
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		output.WriteStartElement("ObjectDefinition");
		try
		{
			((MajorObject)obj).internalState = (MajorObjectState)2;
			serializer.SerializeComponent(output, obj.BaseType, (IComponent)obj);
		}
		finally
		{
			((MajorObject)obj).internalState = (MajorObjectState)0;
		}
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteDelete(XmlWriter output, ObjectReference obj, bool ignoreFailures)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Delete", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (ignoreFailures)
		{
			output.WriteAttributeString("IgnoreFailures", XmlConvert.ToString(ignoreFailures));
		}
		obj.Serialize(output);
		output.WriteEndElement();
	}

	public static void WriteDelete(XmlWriter output, IMajorObject obj, bool ignoreFailures)
	{
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Delete", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (ignoreFailures)
		{
			output.WriteAttributeString("IgnoreFailures", XmlConvert.ToString(ignoreFailures));
		}
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		output.WriteEndElement();
	}

	public static void WriteProcess(XmlWriter output, IMajorObject obj, ProcessType type, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, JaXmlSerializer serializer)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (output == null)
		{
			throw new ArgumentNullException("output");
		}
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		output.WriteStartElement("Process", "http://schemas.microsoft.com/analysisservices/2003/engine");
		output.WriteElementString("Type", ((object)type).ToString());
		output.WriteStartElement("Object");
		obj.WriteRef(output);
		output.WriteEndElement();
		if (source != null)
		{
			output.WriteStartElement("Bindings");
			output.WriteStartElement("Binding");
			obj.WriteRef(output);
			output.WriteStartElement("Source");
			output.WriteAttributeString("type", "http://www.w3.org/2001/XMLSchema-instance", ((object)source).GetType().Name);
			if (!(source is IQueryBinding))
			{
				throw new NotImplementedException();
			}
			output.WriteElementString("DataSourceID", ((IQueryBinding)source).DataSourceID);
			output.WriteElementString("QueryDefinition", ((IQueryBinding)source).QueryDefinition);
			output.WriteEndElement();
			output.WriteEndElement();
			output.WriteEndElement();
		}
		if (errorConfig != null)
		{
			serializer.Serialize(output, (object)errorConfig);
		}
		if ((int)writebackOption != 2)
		{
			output.WriteElementString("WriteBackTableCreation", ((object)writebackOption).ToString());
		}
		output.WriteEndElement();
	}

	public void Create(IMajorObject parent, IMajorObject obj, ObjectExpansion expansion, ImpactDetailCollection impact, bool allowOverwrite, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			WriteCreate(((XmlaClient)this).writer, parent, obj, expansion, allowOverwrite, serializer);
			((AnalysisServicesClient)this).WriteEndCommand(null != impact, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).CopyXmlaWarnings(((AnalysisServicesClient)this).SendExecuteAndReadResponse(impact, true, true), warnings);
	}

	internal void WriteCreate(IMajorObject obj, ObjectExpansion expansion, bool allowOverwrite, JaXmlSerializer serializer)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		WriteCreate(((XmlaClient)this).writer, (IMajorObject)((IModelComponent)obj).Parent, obj, expansion, allowOverwrite, serializer);
	}

	internal void WriteAlter(IMajorObject obj, ObjectExpansion expansion, bool allowCreate, JaXmlSerializer serializer)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		WriteAlter(((XmlaClient)this).writer, obj, expansion, allowCreate, serializer);
	}

	public void Alter(IMajorObject obj, ObjectExpansion expansion, ImpactDetailCollection impact, bool allowCreate, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			WriteAlter(((XmlaClient)this).writer, obj, expansion, allowCreate, serializer);
			((AnalysisServicesClient)this).WriteEndCommand(null != impact, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).CopyXmlaWarnings(((AnalysisServicesClient)this).SendExecuteAndReadResponse(impact, true, true), warnings);
	}

	public void Alter(IMajorObject[] objects, ImpactDetailCollection impact, bool transactional, JaXmlSerializer serializer)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		((XmlaClient)this).CheckConnection();
		if (objects == null)
		{
			throw new ArgumentNullException("objects");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			((XmlaClient)this).WriteStartBatch(transactional, false, false);
			foreach (IMajorObject obj in objects)
			{
				WriteAlter(((XmlaClient)this).writer, obj, (ObjectExpansion)0, allowCreate: true, serializer);
			}
			((XmlaClient)this).WriteEndBatch();
			((AnalysisServicesClient)this).WriteEndCommand(null != impact, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).SendExecuteAndReadResponse(impact, true, true);
	}

	public void Delete(IMajorObject obj, ImpactDetailCollection impact, bool ignoreFailures)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			WriteDelete(((XmlaClient)this).writer, obj, ignoreFailures);
			((AnalysisServicesClient)this).WriteEndCommand(null != impact, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).SendExecuteAndReadResponse(impact, true, true);
	}

	public void Process(IMajorObject obj, ProcessType type, IBinding source, ErrorConfiguration errorConfig, WriteBackTableCreation writebackOption, ImpactDetailCollection impact, XmlaWarningCollection warnings, JaXmlSerializer serializer)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			WriteProcess(((XmlaClient)this).writer, obj, type, source, errorConfig, writebackOption, serializer);
			((AnalysisServicesClient)this).WriteEndCommand(null != impact, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).CopyXmlaWarnings(((AnalysisServicesClient)this).SendExecuteAndReadResponse(impact, true, true), warnings);
	}

	public void MergePartitions(IEnumerable sources, Partition target)
	{
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		((XmlaClient)this).CheckConnection();
		if (sources == null)
		{
			throw new ArgumentNullException("sources");
		}
		if (target == null)
		{
			throw new ArgumentNullException("target");
		}
		foreach (object source in sources)
		{
			if (source == null)
			{
				throw new InvalidOperationException(SR.MergePartitions_NullSource);
			}
			if (!(source is Partition))
			{
				throw new InvalidOperationException(SR.MergePartitions_InvalidSourceType(source.GetType().ToString()));
			}
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			((XmlaClient)this).writer.WriteStartElement("MergePartitions", "http://schemas.microsoft.com/analysisservices/2003/engine");
			((XmlaClient)this).writer.WriteStartElement("Sources");
			foreach (IMajorObject source2 in sources)
			{
				((XmlaClient)this).writer.WriteStartElement("Source");
				source2.WriteRef(((XmlaClient)this).writer);
				((XmlaClient)this).writer.WriteEndElement();
			}
			((XmlaClient)this).writer.WriteEndElement();
			((XmlaClient)this).writer.WriteStartElement("Target");
			((IMajorObject)target).WriteRef(((XmlaClient)this).writer);
			((XmlaClient)this).writer.WriteEndElement();
			((XmlaClient)this).writer.WriteEndElement();
			((XmlaClient)this).WriteEndCommand((IDictionary)((XmlaClient)this).ConnectionInfo.ExtendedProperties, dictionary, (IDataParameterCollection)null);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).SendExecuteAndReadResponse((ImpactDetailCollection)null, true, true);
	}

	public MajorObject Discover(IMajorObject obj, ObjectExpansion expansion, JaXmlSerializer serializer)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		((XmlaClient)this).CheckConnection();
		bool captureXml = ((XmlaClient)this).CaptureXml;
		((XmlaClient)this).CaptureXml = false;
		try
		{
			try
			{
				string xmlaFromObjectExpansion = AnalysisServicesClient.GetXmlaFromObjectExpansion(expansion);
				((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Discover\"");
				((XmlaClient)this).WriteStartDiscover("DISCOVER_XML_METADATA", (string)null);
				((XmlaClient)this).writer.WriteStartElement("Restrictions");
				((XmlaClient)this).writer.WriteStartElement("RestrictionList");
				if (!(obj is Server))
				{
					obj.WriteRef(((XmlaClient)this).writer);
				}
				((XmlaClient)this).writer.WriteElementString("ObjectExpansion", xmlaFromObjectExpansion);
				((XmlaClient)this).writer.WriteEndElement();
				((XmlaClient)this).writer.WriteEndElement();
				((XmlaClient)this).WriteEndDiscover(((XmlaClient)this).ConnectionInfo.ExtendedProperties);
				((XmlaClient)this).EndMessage();
			}
			catch (IOException ex)
			{
				((XmlaClient)this).CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
			}
			catch
			{
				((XmlaClient)this).HandleMessageCreationException();
				throw;
			}
			((XmlaClient)this).SendMessage(true, false, false);
			try
			{
				((XmlaClient)this).reader.ReadStartElement("DiscoverResponse", "urn:schemas-microsoft-com:xml-analysis");
				((XmlaClient)this).reader.ReadStartElement("return");
				((XmlaClient)this).reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
				if (((XmlaClient)this).reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
				{
					((XmlaClient)this).reader.Skip();
				}
				if (!((XmlaClient)this).reader.IsStartElement())
				{
					((XmlaClient)this).EndReceival();
					return null;
				}
				((XmlaClient)this).reader.ReadStartElement("row");
				if (((XmlaClient)this).reader.IsStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset") && ((XmlaClient)this).reader.IsEmptyElement)
				{
					((XmlaClient)this).EndReceival();
					return null;
				}
				((XmlaClient)this).reader.ReadStartElement("METADATA", "urn:schemas-microsoft-com:xml-analysis:rowset");
				XmlaClient.CheckForRowsetError(((XmlaClient)this).reader, new XmlaResult(), true);
				try
				{
					obj = (IMajorObject)serializer.DeserializeComponent((IDesignerSerializationManager)null, ((XmlaClient)this).reader, obj.BaseType);
				}
				catch (XmlSerializationException)
				{
					XmlaClient.CheckForException(((XmlaClient)this).reader, new XmlaResult(), true);
					throw;
				}
				XmlaClient.CheckEndElement(((XmlaClient)this).reader, "METADATA");
				((XmlaClient)this).reader.ReadEndElement();
				((XmlaClient)this).reader.ReadEndElement();
				XmlaClient.CheckForException(((XmlaClient)this).reader, new XmlaResult(), true);
				if (((XmlaClient)this).reader.IsStartElement("Messages", "urn:schemas-microsoft-com:xml-analysis:exception"))
				{
					XmlaClient.ReadXmlaMessages(((XmlaClient)this).reader, new XmlaMessageCollection());
				}
				((XmlaClient)this).reader.ReadEndElement();
				((XmlaClient)this).reader.ReadEndElement();
				((XmlaClient)this).reader.ReadEndElement();
				((XmlaClient)this).reader.ReadEndElement();
				XmlaClient.CheckEndElement(((XmlaClient)this).reader, "Envelope");
				((XmlaClient)this).reader.ReadEndElement();
				((XmlaClient)this).EndReceival();
				return (MajorObject)obj;
			}
			catch (IOException ex3)
			{
				((XmlaClient)this).CloseAll();
				throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex3);
			}
			catch (XmlException ex4)
			{
				((XmlaClient)this).EndReceival();
				throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, (Exception)ex4);
			}
			catch
			{
				((XmlaClient)this).EndReceival();
				throw;
			}
		}
		finally
		{
			((XmlaClient)this).CaptureXml = captureXml;
		}
	}

	internal DesignAggregationsResult DesignAggregations(AggregationDesign obj, TimeSpan time, int steps, double optimization, long storage, bool materialize, StringCollection queries)
	{
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			((XmlaClient)this).writer.WriteStartElement("DesignAggregations", "http://schemas.microsoft.com/analysisservices/2003/engine");
			((XmlaClient)this).writer.WriteStartElement("Object");
			((IMajorObject)obj).WriteRef(((XmlaClient)this).writer);
			((XmlaClient)this).writer.WriteEndElement();
			if (time != TimeSpan.Zero)
			{
				((XmlaClient)this).writer.WriteElementString("Time", XmlConvert.ToString(time));
			}
			if (steps != 0)
			{
				((XmlaClient)this).writer.WriteStartElement("Steps");
				((XmlaClient)this).writer.WriteValue(steps);
				((XmlaClient)this).writer.WriteEndElement();
			}
			if (optimization != 0.0)
			{
				((XmlaClient)this).writer.WriteStartElement("Optimization");
				((XmlaClient)this).writer.WriteValue(optimization);
				((XmlaClient)this).writer.WriteEndElement();
			}
			if (storage != 0)
			{
				((XmlaClient)this).writer.WriteStartElement("Storage");
				((XmlaClient)this).writer.WriteValue(storage);
				((XmlaClient)this).writer.WriteEndElement();
			}
			((XmlaClient)this).writer.WriteStartElement("Materialize");
			((XmlaClient)this).writer.WriteValue(materialize);
			((XmlaClient)this).writer.WriteEndElement();
			if (queries != null && queries.Count > 0)
			{
				((XmlaClient)this).writer.WriteStartElement("Queries");
				int i = 0;
				for (int count = queries.Count; i < count; i++)
				{
					string text = queries[i];
					if (text != null && text.Length > 0)
					{
						((XmlaClient)this).writer.WriteElementString("Query", text);
					}
				}
				((XmlaClient)this).writer.WriteEndElement();
			}
			((XmlaClient)this).writer.WriteEndElement();
			((AnalysisServicesClient)this).WriteEndCommand(false, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		try
		{
			if (!((XmlaClient)this).captureXml)
			{
				XmlReader xmlReader = ((XmlaClient)this).SendMessage(true, false, false);
				try
				{
					xmlReader.ReadStartElement("ExecuteResponse", "urn:schemas-microsoft-com:xml-analysis");
					xmlReader.ReadStartElement("return");
					xmlReader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
					if (xmlReader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
					{
						xmlReader.Skip();
					}
					DesignAggregationsResult result = new DesignAggregationsResult(xmlReader);
					xmlReader.ReadEndElement();
					xmlReader.ReadEndElement();
					xmlReader.ReadEndElement();
					xmlReader.ReadEndElement();
					XmlaClient.CheckEndElement(xmlReader, "Envelope");
					xmlReader.ReadEndElement();
					return result;
				}
				finally
				{
					((XmlaClient)this).EndReceival();
				}
			}
			return null;
		}
		catch (XmlException ex2)
		{
			throw new ResponseFormatException(XmlaSR.UnknownServerResponseFormat, (Exception)ex2);
		}
		catch (IOException ex3)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex3);
		}
	}

	protected override void ReadImpact(XmlReader reader, ImpactDetailCollection impacts)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		if (reader.IsStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset") && reader.IsEmptyElement)
		{
			reader.Skip();
			return;
		}
		reader.ReadStartElement("root", "urn:schemas-microsoft-com:xml-analysis:rowset");
		if (reader.IsStartElement("schema", "http://www.w3.org/2001/XMLSchema"))
		{
			reader.Skip();
		}
		while (reader.IsStartElement("row"))
		{
			ImpactDetail val = new ImpactDetail();
			reader.ReadStartElement();
			reader.ReadStartElement("Object");
			reader.MoveToContent();
			val.ObjectReference = (IObjectReference)(object)ObjectReference.Deserialize(reader.ReadInnerXml().Replace("xmlns=\"urn:schemas-microsoft-com:xml-analysis:rowset\"", string.Empty), xmlFragmentIsComplete: false);
			reader.ReadEndElement();
			val.Impact = (ImpactAnalysisType)Enum.Parse(typeof(ImpactAnalysisType), reader.ReadElementString("Impact"));
			val.Severity = reader.ReadElementString("Severity");
			val.FaultCode = reader.ReadElementString("Faultcode");
			val.Description = reader.ReadElementString("Description");
			reader.ReadEndElement();
			impacts.Add(val);
		}
		XmlaClient.CheckForException(((XmlaClient)this).reader, new XmlaResult(), true);
		XmlaClient.CheckForMessages(((XmlaClient)this).reader, new XmlaMessageCollection());
		reader.ReadEndElement();
	}

	internal void NotifyTableChange(string databaseId, string dataSourceId, TableNotificationCollection tableNotifications)
	{
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((XmlaClient)this).StartMessage("SOAPAction: \"urn:schemas-microsoft-com:xml-analysis:Execute\"");
			IDictionary dictionary = null;
			((XmlaClient)this).WriteStartCommand(ref dictionary);
			((XmlaClient)this).writer.WriteStartElement("NotifyTableChange", "http://schemas.microsoft.com/analysisservices/2003/engine");
			((XmlaClient)this).writer.WriteStartElement("Object");
			((XmlaClient)this).writer.WriteElementString("DatabaseID", databaseId);
			((XmlaClient)this).writer.WriteElementString("DataSourceID", dataSourceId);
			((XmlaClient)this).writer.WriteEndElement();
			if (tableNotifications != null && tableNotifications.Count > 0)
			{
				((XmlaClient)this).writer.WriteStartElement("TableNotifications");
				int i = 0;
				for (int count = tableNotifications.Count; i < count; i++)
				{
					TableNotification tableNotification = tableNotifications[i];
					((XmlaClient)this).writer.WriteStartElement("TableNotification");
					string dbSchemaName;
					if ((dbSchemaName = tableNotification.DbSchemaName) != null)
					{
						((XmlaClient)this).writer.WriteElementString("DbSchemaName", dbSchemaName);
					}
					if ((dbSchemaName = tableNotification.DbTableName) != null)
					{
						((XmlaClient)this).writer.WriteElementString("DbTableName", dbSchemaName);
					}
					((XmlaClient)this).writer.WriteEndElement();
				}
				((XmlaClient)this).writer.WriteEndElement();
			}
			((XmlaClient)this).writer.WriteEndElement();
			((AnalysisServicesClient)this).WriteEndCommand(false, dictionary);
			((XmlaClient)this).EndMessage();
		}
		catch (IOException ex)
		{
			((XmlaClient)this).CloseAll();
			throw new ConnectionException(XmlaSR.ConnectionBroken, (Exception)ex);
		}
		catch
		{
			((XmlaClient)this).HandleMessageCreationException();
			throw;
		}
		((AnalysisServicesClient)this).SendExecuteAndReadResponse((ImpactDetailCollection)null, true, true);
	}
}
