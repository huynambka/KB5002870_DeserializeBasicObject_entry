using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.CopyMigrationOptions", ValueObject = true, ServerTypeId = "{e9c85d2d-0451-4b77-ae22-76365a2e9f0c}")]
public class CopyMigrationOptions : ClientValueObject
{
	private bool m_allowSchemaMismatch;

	private bool m_allowSmallerVersionLimitOnDestination;

	private bool m_ignoreVersionHistory;

	private bool m_isMoveMode;

	private MigrationNameConflictBehavior m_nameConflictBehavior;

	[Remote]
	public bool AllowSchemaMismatch
	{
		get
		{
			return m_allowSchemaMismatch;
		}
		set
		{
			m_allowSchemaMismatch = value;
		}
	}

	[Remote]
	public bool AllowSmallerVersionLimitOnDestination
	{
		get
		{
			return m_allowSmallerVersionLimitOnDestination;
		}
		set
		{
			m_allowSmallerVersionLimitOnDestination = value;
		}
	}

	[Remote]
	public bool IgnoreVersionHistory
	{
		get
		{
			return m_ignoreVersionHistory;
		}
		set
		{
			m_ignoreVersionHistory = value;
		}
	}

	[Remote]
	public bool IsMoveMode
	{
		get
		{
			return m_isMoveMode;
		}
		set
		{
			m_isMoveMode = value;
		}
	}

	[Remote]
	public MigrationNameConflictBehavior NameConflictBehavior
	{
		get
		{
			return m_nameConflictBehavior;
		}
		set
		{
			m_nameConflictBehavior = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{e9c85d2d-0451-4b77-ae22-76365a2e9f0c}";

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
		writer.WriteAttributeString("Name", "AllowSchemaMismatch");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowSchemaMismatch, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "AllowSmallerVersionLimitOnDestination");
		DataConvert.WriteValueToXmlElement(writer, (object)AllowSmallerVersionLimitOnDestination, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IgnoreVersionHistory");
		DataConvert.WriteValueToXmlElement(writer, (object)IgnoreVersionHistory, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "IsMoveMode");
		DataConvert.WriteValueToXmlElement(writer, (object)IsMoveMode, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "NameConflictBehavior");
		DataConvert.WriteValueToXmlElement(writer, (object)NameConflictBehavior, serializationContext);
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
		case "AllowSchemaMismatch":
			flag = true;
			reader.ReadName();
			m_allowSchemaMismatch = reader.ReadBoolean();
			break;
		case "AllowSmallerVersionLimitOnDestination":
			flag = true;
			reader.ReadName();
			m_allowSmallerVersionLimitOnDestination = reader.ReadBoolean();
			break;
		case "IgnoreVersionHistory":
			flag = true;
			reader.ReadName();
			m_ignoreVersionHistory = reader.ReadBoolean();
			break;
		case "IsMoveMode":
			flag = true;
			reader.ReadName();
			m_isMoveMode = reader.ReadBoolean();
			break;
		case "NameConflictBehavior":
			flag = true;
			reader.ReadName();
			m_nameConflictBehavior = reader.ReadEnum<MigrationNameConflictBehavior>();
			break;
		}
		return flag;
	}
}
