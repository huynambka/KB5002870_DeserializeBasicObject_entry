using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.CostRateCreationInformation", ValueObject = true, ServerTypeId = "{bc115e20-54ef-46e2-aabc-c67615dc9c93}")]
public class CostRateCreationInformation : ClientValueObject
{
	private double m_costPerUse;

	private DateTime m_effectiveDate;

	private double m_overtimeRate;

	private double m_standardRate;

	[Remote]
	public double CostPerUse
	{
		get
		{
			return m_costPerUse;
		}
		set
		{
			m_costPerUse = value;
		}
	}

	[Remote]
	public DateTime EffectiveDate
	{
		get
		{
			return m_effectiveDate;
		}
		set
		{
			m_effectiveDate = value;
		}
	}

	[Remote]
	public double OvertimeRate
	{
		get
		{
			return m_overtimeRate;
		}
		set
		{
			m_overtimeRate = value;
		}
	}

	[Remote]
	public double StandardRate
	{
		get
		{
			return m_standardRate;
		}
		set
		{
			m_standardRate = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{bc115e20-54ef-46e2-aabc-c67615dc9c93}";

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
		writer.WriteAttributeString("Name", "CostPerUse");
		DataConvert.WriteValueToXmlElement(writer, (object)CostPerUse, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "EffectiveDate");
		DataConvert.WriteValueToXmlElement(writer, (object)EffectiveDate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "OvertimeRate");
		DataConvert.WriteValueToXmlElement(writer, (object)OvertimeRate, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "StandardRate");
		DataConvert.WriteValueToXmlElement(writer, (object)StandardRate, serializationContext);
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
		case "CostPerUse":
			flag = true;
			reader.ReadName();
			m_costPerUse = reader.ReadDouble();
			break;
		case "EffectiveDate":
			flag = true;
			reader.ReadName();
			m_effectiveDate = reader.ReadDateTime();
			break;
		case "OvertimeRate":
			flag = true;
			reader.ReadName();
			m_overtimeRate = reader.ReadDouble();
			break;
		case "StandardRate":
			flag = true;
			reader.ReadName();
			m_standardRate = reader.ReadDouble();
			break;
		}
		return flag;
	}
}
