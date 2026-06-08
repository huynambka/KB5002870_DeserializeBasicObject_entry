using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.ProvisionedMigrationQueueInfo", ValueObject = true, ServerTypeId = "{1d940081-60cb-44cb-8415-334ef96369ca}")]
public class ProvisionedMigrationQueueInfo : ClientValueObject
{
	private string m_jobQueueUri;

	[Remote]
	public string JobQueueUri
	{
		get
		{
			return m_jobQueueUri;
		}
		set
		{
			m_jobQueueUri = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{1d940081-60cb-44cb-8415-334ef96369ca}";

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
		writer.WriteAttributeString("Name", "JobQueueUri");
		DataConvert.WriteValueToXmlElement(writer, (object)JobQueueUri, serializationContext);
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
		if ((text = peekedName) != null && text == "JobQueueUri")
		{
			flag = true;
			reader.ReadName();
			m_jobQueueUri = reader.ReadString();
		}
		return flag;
	}
}
