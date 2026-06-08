using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppSiteContext", ValueObject = true, ServerTypeId = "{5d861cdf-2818-4912-afd3-82caa1032837}")]
public sealed class AppSiteContext : ClientValueObject
{
	private string m_siteUrl;

	[Remote]
	public string SiteUrl => m_siteUrl;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{5d861cdf-2818-4912-afd3-82caa1032837}";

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
		writer.WriteAttributeString("Name", "SiteUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)SiteUrl, serializationContext);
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
		if ((text = peekedName) != null && text == "SiteUrl")
		{
			flag = true;
			reader.ReadName();
			m_siteUrl = reader.ReadString();
		}
		return flag;
	}
}
