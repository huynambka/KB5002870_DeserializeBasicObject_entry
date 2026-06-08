using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ListDataSource", ValueObject = true, ServerTypeId = "{06bfe4a5-1516-4b55-a6d7-ecbe3ff7a3c8}")]
public sealed class ListDataSource : ClientValueObject
{
	private IDictionary<string, string> m_properties;

	[Remote]
	public IDictionary<string, string> Properties => m_properties;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{06bfe4a5-1516-4b55-a6d7-ecbe3ff7a3c8}";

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
		writer.WriteAttributeString("Name", "Properties");
		DataConvert.WriteValueToXmlElement(writer, (object)Properties, serializationContext);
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
		string text;
		if ((text = peekedName) != null && text == "Properties")
		{
			flag = true;
			reader.ReadName();
			m_properties = reader.ReadDictionary<string>();
		}
		return flag;
	}
}
