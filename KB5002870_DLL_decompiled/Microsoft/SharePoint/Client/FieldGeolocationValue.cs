using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldGeolocationValue", ValueObject = true, ServerTypeId = "{97650aff-7e7b-44be-ac6e-d559f7f897a2}")]
public class FieldGeolocationValue : ClientValueObject
{
	private double m_altitude;

	private double m_latitude = -99999.0;

	private double m_longitude = -99999.0;

	private double m_measure;

	[Remote]
	public double Altitude
	{
		get
		{
			return m_altitude;
		}
		set
		{
			m_altitude = value;
		}
	}

	[Remote]
	public double Latitude
	{
		get
		{
			return m_latitude;
		}
		set
		{
			m_latitude = value;
		}
	}

	[Remote]
	public double Longitude
	{
		get
		{
			return m_longitude;
		}
		set
		{
			m_longitude = value;
		}
	}

	[Remote]
	public double Measure
	{
		get
		{
			return m_measure;
		}
		set
		{
			m_measure = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{97650aff-7e7b-44be-ac6e-d559f7f897a2}";

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override void WriteToXml(XmlWriter writer, SerializationContext serializationContext)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (serializationContext == null)
		{
			throw new ArgumentNullException("serializationContext");
		}
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Altitude");
		DataConvert.WriteValueToXmlElement(writer, (object)Altitude, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Latitude");
		DataConvert.WriteValueToXmlElement(writer, (object)Latitude, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Longitude");
		DataConvert.WriteValueToXmlElement(writer, (object)Longitude, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Measure");
		DataConvert.WriteValueToXmlElement(writer, (object)Measure, serializationContext);
		writer.WriteEndElement();
		((ClientValueObject)this).WriteToXml(writer, serializationContext);
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientValueObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "Altitude":
			flag = true;
			reader.ReadName();
			m_altitude = reader.ReadDouble();
			break;
		case "Latitude":
			flag = true;
			reader.ReadName();
			m_latitude = reader.ReadDouble();
			break;
		case "Longitude":
			flag = true;
			reader.ReadName();
			m_longitude = reader.ReadDouble();
			break;
		case "Measure":
			flag = true;
			reader.ReadName();
			m_measure = reader.ReadDouble();
			break;
		}
		return flag;
	}
}
