using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListDataValidationExceptionValue", ValueObject = true, ServerTypeId = "{356fe248-721a-4adf-af96-20822bc5476e}")]
public class ListDataValidationExceptionValue : ClientValueObject
{
	private IList<ListDataValidationFailure> m_fieldFailures;

	private ListDataValidationFailure m_itemFailure;

	[Remote]
	public IList<ListDataValidationFailure> FieldFailures => m_fieldFailures;

	[Remote]
	public ListDataValidationFailure ItemFailure => m_itemFailure;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{356fe248-721a-4adf-af96-20822bc5476e}";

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
		writer.WriteAttributeString("Name", "FieldFailures");
		DataConvert.WriteValueToXmlElement(writer, (object)FieldFailures, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ItemFailure");
		DataConvert.WriteValueToXmlElement(writer, (object)ItemFailure, serializationContext);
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
		case "FieldFailures":
			flag = true;
			reader.ReadName();
			m_fieldFailures = reader.ReadList<ListDataValidationFailure>();
			break;
		case "ItemFailure":
			flag = true;
			reader.ReadName();
			m_itemFailure = reader.Read<ListDataValidationFailure>();
			break;
		}
		return flag;
	}
}
