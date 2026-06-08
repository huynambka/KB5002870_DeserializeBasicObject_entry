using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Utilities;

[ScriptType("SP.Utilities.WopiWebAppProperties", ValueObject = true, ServerTypeId = "{e6e88ca4-b529-4e87-9199-aeaa3f9d0cf9}")]
public class WopiWebAppProperties : ClientValueObject
{
	private string m_app;

	private string m_bootstrapperUrl;

	private IList<WebAppUrlsByAction> m_listByAction;

	[Remote]
	public string App
	{
		get
		{
			return m_app;
		}
		set
		{
			m_app = value;
		}
	}

	[Remote]
	public string BootstrapperUrl
	{
		get
		{
			return m_bootstrapperUrl;
		}
		set
		{
			m_bootstrapperUrl = value;
		}
	}

	[Remote]
	public IList<WebAppUrlsByAction> ListByAction
	{
		get
		{
			return m_listByAction;
		}
		set
		{
			m_listByAction = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{e6e88ca4-b529-4e87-9199-aeaa3f9d0cf9}";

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
		writer.WriteAttributeString("Name", "App");
		DataConvert.WriteValueToXmlElement(writer, (object)App, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "BootstrapperUrl");
		DataConvert.WriteValueToXmlElement(writer, (object)BootstrapperUrl, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ListByAction");
		DataConvert.WriteValueToXmlElement(writer, (object)ListByAction, serializationContext);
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
		case "App":
			flag = true;
			reader.ReadName();
			m_app = reader.ReadString();
			break;
		case "BootstrapperUrl":
			flag = true;
			reader.ReadName();
			m_bootstrapperUrl = reader.ReadString();
			break;
		case "ListByAction":
			flag = true;
			reader.ReadName();
			m_listByAction = reader.ReadList<WebAppUrlsByAction>();
			break;
		}
		return flag;
	}
}
