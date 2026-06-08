using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.ThemingOptions", ValueObject = true, ServerTypeId = "{22177c35-3b3b-4e8f-be80-97b53be0b0b5}")]
public class ThemingOptions : ClientValueObject
{
	private bool m_hideDefaultThemes;

	private JsonTheme[] m_themePreviews;

	[Remote]
	public bool hideDefaultThemes
	{
		get
		{
			return m_hideDefaultThemes;
		}
		set
		{
			m_hideDefaultThemes = value;
		}
	}

	[Remote]
	public JsonTheme[] themePreviews
	{
		get
		{
			return m_themePreviews;
		}
		set
		{
			m_themePreviews = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{22177c35-3b3b-4e8f-be80-97b53be0b0b5}";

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
		writer.WriteAttributeString("Name", "hideDefaultThemes");
		DataConvert.WriteValueToXmlElement(writer, (object)hideDefaultThemes, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "themePreviews");
		DataConvert.WriteValueToXmlElement(writer, (object)themePreviews, serializationContext);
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
		case "hideDefaultThemes":
			flag = true;
			reader.ReadName();
			m_hideDefaultThemes = reader.ReadBoolean();
			break;
		case "themePreviews":
			flag = true;
			reader.ReadName();
			m_themePreviews = reader.ReadArray<JsonTheme>();
			break;
		}
		return flag;
	}
}
