using System;

namespace Microsoft.Office.Access.Services;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class AccessServerMessageIdAttribute : Attribute
{
	private AccessServerMessageSeverity m_severity;

	private AccessServerMessageType m_type;

	private StringManager.StringId m_descriptionStringId;

	private StringManager.StringId m_extendedDescriptionStringId;

	private StringManager.StringId m_confirmationMessageCaptionStringId;

	private StringManager.StringId m_helpDisplayTextStringId = StringManager.StringId.Unknown;

	private string m_helpTopicId;

	private AccessServerMessageButtons m_buttons;

	private bool m_supportsMessageConcatentation;

	public AccessServerMessageType Type => m_type;

	public AccessServerMessageSeverity Severity => m_severity;

	public StringManager.StringId DescriptionStringId => m_descriptionStringId;

	public StringManager.StringId ExtendedDescriptionStringId => m_extendedDescriptionStringId;

	public StringManager.StringId ConfirmationMessageCaptionStringId => m_confirmationMessageCaptionStringId;

	public AccessServerMessageButtons Buttons => m_buttons;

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

	public StringManager.StringId HelpDisplayTextStringId
	{
		get
		{
			return m_helpDisplayTextStringId;
		}
		set
		{
			m_helpDisplayTextStringId = value;
		}
	}

	public bool SupportsMessageConcatenation
	{
		get
		{
			return m_supportsMessageConcatentation;
		}
		set
		{
			m_supportsMessageConcatentation = value;
		}
	}

	public AccessServerMessageIdAttribute(AccessServerMessageSeverity accessServerMessageSeverity, AccessServerMessageType accessServerMessageType, StringManager.StringId descriptionStringId)
		: this(accessServerMessageSeverity, accessServerMessageType, descriptionStringId, StringManager.StringId.Unknown, StringManager.StringId.Unknown, AccessServerMessageButtons.OK)
	{
	}

	public AccessServerMessageIdAttribute(AccessServerMessageSeverity accessServerMessageSeverity, AccessServerMessageType accessServerMessageType, StringManager.StringId descriptionStringId, StringManager.StringId extendedDescriptionStringId)
		: this(accessServerMessageSeverity, accessServerMessageType, descriptionStringId, extendedDescriptionStringId, StringManager.StringId.Unknown, AccessServerMessageButtons.OK)
	{
	}

	public AccessServerMessageIdAttribute(AccessServerMessageSeverity accessServerMessageSeverity, AccessServerMessageType accessServerMessageType, StringManager.StringId descriptionStringId, StringManager.StringId extendedDescriptionStringId, StringManager.StringId confirmationMessageCaption, AccessServerMessageButtons buttons)
	{
		m_severity = accessServerMessageSeverity;
		m_type = accessServerMessageType;
		m_descriptionStringId = descriptionStringId;
		m_extendedDescriptionStringId = extendedDescriptionStringId;
		m_confirmationMessageCaptionStringId = confirmationMessageCaption;
		m_buttons = buttons;
	}
}
