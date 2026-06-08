using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MoveCopyOptions", ValueObject = true, ServerTypeId = "{b3ff81b8-6cec-4ad3-ae27-9d5cff515d8e}")]
public class MoveCopyOptions : ClientValueObject
{
	private bool m_keepBoth;

	[Remote]
	public bool KeepBoth
	{
		get
		{
			return m_keepBoth;
		}
		set
		{
			m_keepBoth = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{b3ff81b8-6cec-4ad3-ae27-9d5cff515d8e}";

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
		writer.WriteAttributeString("Name", "KeepBoth");
		DataConvert.WriteValueToXmlElement(writer, (object)KeepBoth, serializationContext);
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
		if ((text = peekedName) != null && text == "KeepBoth")
		{
			flag = true;
			reader.ReadName();
			m_keepBoth = reader.ReadBoolean();
		}
		return flag;
	}
}
