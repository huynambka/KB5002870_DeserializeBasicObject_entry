using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ResourcePath", ValueObject = true, ServerTypeId = "{a265a356-274b-4e6c-b0ef-bbc22bd0969a}")]
public class ResourcePath : ClientValueObject
{
	private string m_decodedUrl;

	[Remote]
	public string DecodedUrl => m_decodedUrl;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{a265a356-274b-4e6c-b0ef-bbc22bd0969a}";

	public static ResourcePath FromDecodedUrl(string decodedUrl)
	{
		if (decodedUrl == null)
		{
			return null;
		}
		ResourcePath resourcePath = new ResourcePath();
		resourcePath.m_decodedUrl = decodedUrl;
		return resourcePath;
	}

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
		writer.WriteAttributeString("Name", "DecodedUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)DecodedUrl, serializationContext);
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
		if ((text = peekedName) != null && text == "DecodedUrl")
		{
			flag = true;
			reader.ReadName();
			m_decodedUrl = reader.ReadString();
		}
		return flag;
	}
}
