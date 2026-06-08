using System;
using System.ComponentModel;
using System.Xml;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.ProjectEngagementCreationInformation", ValueObject = true, ServerTypeId = "{f16468f3-36d1-4840-9ead-b271168a7870}")]
public class ProjectEngagementCreationInformation : EngagementCreationInformation
{
	private EnterpriseResource m_resource;

	[Remote]
	public EnterpriseResource Resource
	{
		get
		{
			return m_resource;
		}
		set
		{
			m_resource = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{f16468f3-36d1-4840-9ead-b271168a7870}";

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
		writer.WriteAttributeString("Name", "Resource");
		DataConvert.WriteValueToXmlElement(writer, (object)Resource, serializationContext);
		writer.WriteEndElement();
		base.WriteToXml(writer, serializationContext);
	}
}
