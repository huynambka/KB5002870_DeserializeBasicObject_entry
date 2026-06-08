using System;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices.Tabular;

[Guid("91A789BC-E474-4cc1-BD9C-94AD212B3F52")]
public sealed class TraceEvent : ICloneable, IXmlSerializable
{
	internal TraceEventCollection owningCollection;

	private TraceEventClass eventID;

	private TraceColumnCollection columns = new TraceColumnCollection();

	public TraceEventClass EventID
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return eventID;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (eventID != value)
			{
				if (owningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("EventID", typeof(TraceEvent).Name));
				}
				eventID = value;
			}
		}
	}

	public TraceColumnCollection Columns => columns;

	object ICloneable.Clone()
	{
		return CopyTo(new TraceEvent());
	}

	XmlSchema IXmlSerializable.GetSchema()
	{
		return null;
	}

	void IXmlSerializable.WriteXml(XmlWriter xmlWriter)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected I4, but got Unknown
		if (xmlWriter == null)
		{
			throw new ArgumentNullException("xmlWriter");
		}
		if ((int)eventID != 0)
		{
			xmlWriter.WriteElementString("EventID", XmlConvert.ToString((int)eventID));
		}
		if (columns.Count > 0)
		{
			xmlWriter.WriteStartElement("Columns");
			int i = 0;
			for (int count = columns.Count; i < count; i++)
			{
				xmlWriter.WriteElementString("ColumnID", XmlConvert.ToString((int)columns[i]));
			}
			xmlWriter.WriteEndElement();
		}
	}

	void IXmlSerializable.ReadXml(XmlReader xmlReader)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (xmlReader == null)
		{
			throw new ArgumentNullException("xmlReader");
		}
		eventID = (TraceEventClass)0;
		columns.Clear();
		xmlReader.ReadStartElement("Event", "http://schemas.microsoft.com/analysisservices/2003/engine");
		if (xmlReader.IsStartElement("EventID", "http://schemas.microsoft.com/analysisservices/2003/engine"))
		{
			EventID = (TraceEventClass)XmlConvert.ToInt32(xmlReader.ReadElementString("EventID"));
		}
		if (xmlReader.IsStartElement("Columns", "http://schemas.microsoft.com/analysisservices/2003/engine"))
		{
			xmlReader.ReadStartElement("Columns");
			while (xmlReader.IsStartElement("ColumnID", "http://schemas.microsoft.com/analysisservices/2003/engine"))
			{
				columns.Add((TraceColumn)XmlConvert.ToInt32(xmlReader.ReadElementString("ColumnID")));
			}
			xmlReader.ReadEndElement();
		}
		xmlReader.ReadEndElement();
	}

	public TraceEvent()
	{
	}

	public TraceEvent(TraceEventClass eventClass)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		eventID = eventClass;
	}

	public TraceEvent CopyTo(TraceEvent obj)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.EventID = EventID;
		Columns.CopyTo(obj.Columns);
		return obj;
	}

	public TraceEvent Clone()
	{
		return CopyTo(new TraceEvent());
	}
}
