using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Sharing;

[ScriptType("SP.Sharing.UserRoleAssignment", ValueObject = true, ServerTypeId = "{74485063-e2b5-424b-950c-4b62e816e31f}")]
public class UserRoleAssignment : ClientValueObject
{
	private Role m_role;

	private string m_userId;

	[Remote]
	public Role Role
	{
		get
		{
			return m_role;
		}
		set
		{
			m_role = value;
		}
	}

	[Remote]
	public string UserId
	{
		get
		{
			return m_userId;
		}
		set
		{
			m_userId = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{74485063-e2b5-424b-950c-4b62e816e31f}";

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
		writer.WriteAttributeString("Name", "Role");
		DataConvert.WriteValueToXmlElement(writer, (object)Role, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "UserId");
		DataConvert.WriteValueToXmlElement(writer, (object)UserId, serializationContext);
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
		case "Role":
			flag = true;
			reader.ReadName();
			m_role = reader.ReadEnum<Role>();
			break;
		case "UserId":
			flag = true;
			reader.ReadName();
			m_userId = reader.ReadString();
			break;
		}
		return flag;
	}
}
