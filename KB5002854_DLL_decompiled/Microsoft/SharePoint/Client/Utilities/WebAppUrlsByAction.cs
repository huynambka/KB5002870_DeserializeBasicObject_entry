using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WebAppUrlsByAction", ValueObject = true, ServerTypeId = "{073e22d2-b763-4f8e-b3b0-8dc1e425ac62}")]
public class WebAppUrlsByAction : ClientValueObject
{
	private string m_action;

	private IList<WebAppExtUrlPair> m_urlsByExt;

	[Remote]
	public string Action
	{
		get
		{
			return m_action;
		}
		set
		{
			m_action = value;
		}
	}

	[Remote]
	public IList<WebAppExtUrlPair> UrlsByExt
	{
		get
		{
			return m_urlsByExt;
		}
		set
		{
			m_urlsByExt = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{073e22d2-b763-4f8e-b3b0-8dc1e425ac62}";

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
		writer.WriteAttributeString("Name", "Action");
		DataConvert.WriteValueToXmlElement(writer, (object)Action, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "UrlsByExt");
		DataConvert.WriteValueToXmlElement(writer, (object)UrlsByExt, serializationContext);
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
		case "Action":
			flag = true;
			reader.ReadName();
			m_action = reader.ReadString();
			break;
		case "UrlsByExt":
			flag = true;
			reader.ReadName();
			m_urlsByExt = reader.ReadList<WebAppExtUrlPair>();
			break;
		}
		return flag;
	}
}
