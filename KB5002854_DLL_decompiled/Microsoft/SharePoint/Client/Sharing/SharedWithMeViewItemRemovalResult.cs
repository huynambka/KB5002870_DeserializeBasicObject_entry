using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client.Sharing;

[ScriptType("SP.Sharing.SharedWithMeViewItemRemovalResult", ValueObject = true, ServerTypeId = "{418572c1-2347-4190-90bd-30a19a251c11}")]
public class SharedWithMeViewItemRemovalResult : ClientValueObject
{
	private RemoveItemsFromSharedWithMeViewErrorCode m_errorCode;

	private string m_errorMessage;

	private bool m_success;

	[Remote]
	public RemoveItemsFromSharedWithMeViewErrorCode ErrorCode => m_errorCode;

	[Remote]
	public string ErrorMessage => m_errorMessage;

	[Remote]
	public bool Success => m_success;

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{418572c1-2347-4190-90bd-30a19a251c11}";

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
		writer.WriteAttributeString("Name", "ErrorCode");
		DataConvert.WriteValueToXmlElement(writer, (object)ErrorCode, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "ErrorMessage");
		DataConvert.WriteValueToXmlElement(writer, (object)ErrorMessage, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Success");
		DataConvert.WriteValueToXmlElement(writer, (object)Success, serializationContext);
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
		case "ErrorCode":
			flag = true;
			reader.ReadName();
			m_errorCode = reader.ReadEnum<RemoveItemsFromSharedWithMeViewErrorCode>();
			break;
		case "ErrorMessage":
			flag = true;
			reader.ReadName();
			m_errorMessage = reader.ReadString();
			break;
		case "Success":
			flag = true;
			reader.ReadName();
			m_success = reader.ReadBoolean();
			break;
		}
		return flag;
	}
}
