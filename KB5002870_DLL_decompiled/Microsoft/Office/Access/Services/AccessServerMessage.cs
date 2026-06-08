using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

[DataContract]
public sealed class AccessServerMessage
{
	private AccessServerMessageId m_id;

	private AccessServerMessageSeverity m_severity;

	private AccessServerMessageType m_type;

	private AccessServerMessageButtons m_confirmationMessageButtons;

	private string m_helpTopicId;

	private ServerHealthInformation m_healthInformation;

	private bool m_supportsMessageConcatentation;

	private Guid m_requestCorrelationId;

	private DateTime m_timestamp;

	private int? m_errorNumber;

	private StringManager.StringId m_descriptionStringId;

	private StringManager.StringId m_extendedDescriptionStringId;

	private StringManager.StringId m_confirmationMessageCaptionStringId;

	private StringManager.StringId m_helpDisplayTextStringId;

	private string m_description;

	private string m_extendedDescription;

	private string m_confirmationMessageCaption;

	private string m_helpDisplayText;

	private List<List<string>> m_descriptionArguments;

	private List<List<string>> m_extendedDescriptionArguments;

	private IDictionary<string, string> m_dataDict = new Dictionary<string, string>(StringComparer.Ordinal);

	[DataMember]
	public AccessServerMessageId Id
	{
		get
		{
			return m_id;
		}
		set
		{
			m_id = value;
		}
	}

	[DataMember]
	public AccessServerMessageSeverity Severity
	{
		get
		{
			return m_severity;
		}
		set
		{
			m_severity = value;
		}
	}

	[DataMember]
	public AccessServerMessageType MessageType
	{
		get
		{
			return m_type;
		}
		set
		{
			m_type = value;
		}
	}

	[DataMember]
	public AccessServerMessageButtons Buttons
	{
		get
		{
			return m_confirmationMessageButtons;
		}
		set
		{
			m_confirmationMessageButtons = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			FillDescriptionFromArguments(ref m_description, m_descriptionArguments, m_descriptionStringId);
			return m_description;
		}
		set
		{
			m_description = value;
		}
	}

	[DataMember]
	public Guid RequestCorrelationId
	{
		get
		{
			return m_requestCorrelationId;
		}
		set
		{
			m_requestCorrelationId = value;
		}
	}

	[DataMember]
	public DateTime Timestamp
	{
		get
		{
			return m_timestamp;
		}
		set
		{
			m_timestamp = value;
		}
	}

	[DataMember]
	public int? ErrorNumber
	{
		get
		{
			return m_errorNumber;
		}
		set
		{
			m_errorNumber = value;
		}
	}

	[DataMember]
	public string ExtendedDescription
	{
		get
		{
			FillDescriptionFromArguments(ref m_extendedDescription, m_extendedDescriptionArguments, m_extendedDescriptionStringId);
			return m_extendedDescription;
		}
		set
		{
			m_extendedDescription = value;
		}
	}

	[DataMember]
	public string Caption
	{
		get
		{
			if (string.IsNullOrEmpty(m_confirmationMessageCaption) && StringManager.StringId.Unknown != m_confirmationMessageCaptionStringId)
			{
				m_confirmationMessageCaption = StringManager.GetString(m_confirmationMessageCaptionStringId);
			}
			return m_confirmationMessageCaption;
		}
		set
		{
			m_confirmationMessageCaption = value;
		}
	}

	[DataMember]
	public string HelpTopicId
	{
		get
		{
			return m_helpTopicId;
		}
		set
		{
			m_helpTopicId = value;
		}
	}

	[DataMember]
	public string HelpDisplayText
	{
		get
		{
			if (string.IsNullOrEmpty(m_helpDisplayText) && m_helpDisplayTextStringId != StringManager.StringId.Unknown)
			{
				m_helpDisplayText = StringManager.GetString(m_helpDisplayTextStringId);
			}
			return m_helpDisplayText;
		}
		set
		{
			m_helpDisplayText = value;
		}
	}

	[DataMember]
	public ServerHealthInformation HealthInformation
	{
		get
		{
			return m_healthInformation;
		}
		set
		{
			m_healthInformation = value;
		}
	}

	[DataMember]
	public IDictionary<string, string> DataDictionary
	{
		get
		{
			return m_dataDict;
		}
		private set
		{
			m_dataDict = value;
		}
	}

	[Obsolete("Please use other constructor instead. This constructor is defined for Serialization purposes", false)]
	public AccessServerMessage()
	{
		InitFields();
	}

	internal AccessServerMessage(AccessServerMessageId messageId)
	{
		InitFields();
		Init(messageId);
		m_id = messageId;
		m_descriptionArguments.Capacity = 0;
	}

	internal AccessServerMessage(AccessServerMessageId messageId, params object[] descriptionArgs)
		: this(messageId)
	{
		AppendDescriptionArgs(descriptionArgs);
	}

	internal AccessServerMessage(AccessServerMessageId messageId, IEnumerable<KeyValuePair<string, string>> data, params object[] descriptionArgs)
		: this(messageId, descriptionArgs)
	{
		foreach (KeyValuePair<string, string> datum in data)
		{
			m_dataDict.Add(datum);
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is AccessServerMessage accessServerMessage))
		{
			return false;
		}
		return Equals(accessServerMessage);
	}

	public bool Equals(AccessServerMessage accessServerMessage)
	{
		if (accessServerMessage == null)
		{
			return false;
		}
		return m_id == accessServerMessage.m_id;
	}

	public override int GetHashCode()
	{
		return m_id.GetHashCode();
	}

	internal static AccessServerMessageType GetMessageType(AccessServerMessageId messageId)
	{
		object[] nonLocalizedDescriptionAttributes;
		object[] messageIdAttributes = GetMessageIdAttributes(messageId, out nonLocalizedDescriptionAttributes);
		if (messageIdAttributes.Length != 0 && messageIdAttributes[0] != null)
		{
			AccessServerMessageIdAttribute accessServerMessageIdAttribute = messageIdAttributes[0] as AccessServerMessageIdAttribute;
			return accessServerMessageIdAttribute.Type;
		}
		throw new InvalidOperationException("AccessServerMessage: AccessServerMessageId value must have an attribute");
	}

	internal void Serialize(XmlNode parentNode)
	{
		XmlDocument ownerDocument = parentNode.OwnerDocument;
		XmlNode xmlNode = ownerDocument.CreateNode(XmlNodeType.Element, typeof(AccessServerMessage).Name, string.Empty);
		XmlNode xmlNode2 = ownerDocument.CreateNode(XmlNodeType.CDATA, string.Empty, string.Empty);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(AccessServerMessage), string.Empty);
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			xmlSerializer.Serialize(stringWriter, this);
			xmlNode2.Value = stringWriter.ToString();
		}
		xmlNode.AppendChild(xmlNode2);
		parentNode.AppendChild(xmlNode);
	}

	internal void ConcatenateDescriptionArgument(int index, string argument, bool unique)
	{
		ConcatenateArgumentInternal(ref m_descriptionArguments, index, argument, unique);
	}

	internal void ConcatenateExtendedDescriptionArgument(int index, string argument, bool unique)
	{
		ConcatenateArgumentInternal(ref m_extendedDescriptionArguments, index, argument, unique);
	}

	internal void AppendDescriptionArgs(params object[] descriptionArgs)
	{
		if (descriptionArgs != null)
		{
			m_descriptionArguments.Capacity += descriptionArgs.Length;
			foreach (object obj in descriptionArgs)
			{
				List<string> list = new List<string>();
				list.Add((obj != null) ? obj.ToString() : string.Empty);
				m_descriptionArguments.Add(list);
			}
		}
	}

	private static object[] GetMessageIdAttributes(AccessServerMessageId messageId, out object[] nonLocalizedDescriptionAttributes)
	{
		Type type = messageId.GetType();
		MemberInfo[] member = type.GetMember(messageId.ToString());
		if (member.Length == 0 || member[0] == null)
		{
			throw ExceptionHelper.NewInvalidEnumArgumentException("messageId", (int)messageId, type);
		}
		Type typeFromHandle = typeof(AccessServerMessageIdAttribute);
		object[] customAttributes = member[0].GetCustomAttributes(typeFromHandle, inherit: true);
		typeFromHandle = typeof(NonLocalizedDescriptionAttribute);
		nonLocalizedDescriptionAttributes = member[0].GetCustomAttributes(typeFromHandle, inherit: true);
		return customAttributes;
	}

	private static void FillDescriptionFromArguments(ref string description, List<List<string>> argumentsList, StringManager.StringId descriptionStringId)
	{
		if (!string.IsNullOrEmpty(description) || StringManager.StringId.Unknown == descriptionStringId)
		{
			return;
		}
		string[] array = null;
		if (argumentsList.Count > 0)
		{
			string newLine = Environment.NewLine;
			array = new string[argumentsList.Count];
			for (int i = 0; i < argumentsList.Count; i++)
			{
				List<string> list = argumentsList[i];
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string item in list)
				{
					stringBuilder.Append(item);
					stringBuilder.Append(newLine);
				}
				stringBuilder.Remove(stringBuilder.Length - newLine.Length, newLine.Length);
				array[i] = stringBuilder.ToString();
			}
		}
		description = StringManager.GetString(descriptionStringId, array);
	}

	private static void ConcatenateArgumentInternal(ref List<List<string>> argumentsList, int index, string argument, bool unique)
	{
		List<string> list = null;
		if (argumentsList.Count > index)
		{
			list = argumentsList[index];
			if (unique && list.Contains(argument))
			{
				list = null;
			}
		}
		else
		{
			list = new List<string>();
			argumentsList.Insert(index, list);
		}
		list?.Add(argument);
	}

	private void InitFields()
	{
		m_confirmationMessageButtons = AccessServerMessageButtons.None;
		m_descriptionStringId = StringManager.StringId.Unknown;
		m_extendedDescriptionStringId = StringManager.StringId.Unknown;
		m_confirmationMessageCaptionStringId = StringManager.StringId.Unknown;
		m_helpDisplayTextStringId = StringManager.StringId.Unknown;
		m_description = string.Empty;
		m_extendedDescription = string.Empty;
		m_confirmationMessageCaption = string.Empty;
		m_helpDisplayText = string.Empty;
		m_timestamp = DateTime.Now;
		m_requestCorrelationId = ULS.CorrelationGetVisibleID();
	}

	[OnDeserializing]
	private void InitDefault(StreamingContext c)
	{
		InitFields();
	}

	private void Init(AccessServerMessageId messageId)
	{
		m_descriptionArguments = new List<List<string>>();
		m_extendedDescriptionArguments = new List<List<string>>();
		object[] nonLocalizedDescriptionAttributes;
		object[] messageIdAttributes = GetMessageIdAttributes(messageId, out nonLocalizedDescriptionAttributes);
		if (messageIdAttributes.Length != 0 && messageIdAttributes[0] != null)
		{
			AccessServerMessageIdAttribute accessServerMessageIdAttribute = messageIdAttributes[0] as AccessServerMessageIdAttribute;
			m_severity = accessServerMessageIdAttribute.Severity;
			m_type = accessServerMessageIdAttribute.Type;
			m_descriptionStringId = accessServerMessageIdAttribute.DescriptionStringId;
			m_extendedDescriptionStringId = accessServerMessageIdAttribute.ExtendedDescriptionStringId;
			m_confirmationMessageCaptionStringId = accessServerMessageIdAttribute.ConfirmationMessageCaptionStringId;
			m_confirmationMessageButtons = accessServerMessageIdAttribute.Buttons;
			m_helpDisplayTextStringId = accessServerMessageIdAttribute.HelpDisplayTextStringId;
			m_helpTopicId = accessServerMessageIdAttribute.HelpTopicId;
			m_supportsMessageConcatentation = accessServerMessageIdAttribute.SupportsMessageConcatenation;
		}
		else
		{
			if (nonLocalizedDescriptionAttributes.Length == 0 || nonLocalizedDescriptionAttributes[0] == null)
			{
				throw new InvalidOperationException("AccessServerMessage: AccessServerMessageId value must have an attribute");
			}
			NonLocalizedDescriptionAttribute nonLocalizedDescriptionAttribute = nonLocalizedDescriptionAttributes[0] as NonLocalizedDescriptionAttribute;
			m_description = nonLocalizedDescriptionAttribute.Description;
		}
	}
}
