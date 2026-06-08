using System;
using System.ComponentModel;
using System.Xml;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FieldRatingScaleQuestionAnswer", ValueObject = true, ServerTypeId = "{9b88fe8e-47cd-4ddc-9d66-0d12d70dde28}")]
public class FieldRatingScaleQuestionAnswer : ClientValueObject
{
	private int m_answer;

	private string m_question;

	[Remote]
	public int Answer
	{
		get
		{
			return m_answer;
		}
		set
		{
			m_answer = value;
		}
	}

	[Remote]
	public string Question
	{
		get
		{
			return m_question;
		}
		set
		{
			m_question = value;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public override string TypeId => "{9b88fe8e-47cd-4ddc-9d66-0d12d70dde28}";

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
		writer.WriteAttributeString("Name", "Answer");
		DataConvert.WriteValueToXmlElement(writer, (object)Answer, serializationContext);
		writer.WriteEndElement();
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Name", "Question");
		DataConvert.WriteValueToXmlElement(writer, (object)Question, serializationContext);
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
		case "Answer":
			flag = true;
			reader.ReadName();
			m_answer = reader.ReadInt32();
			break;
		case "Question":
			flag = true;
			reader.ReadName();
			m_question = reader.ReadString();
			break;
		}
		return flag;
	}
}
