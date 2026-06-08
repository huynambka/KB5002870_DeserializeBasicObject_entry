using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

internal sealed class CultureMessageItem
{
	private ULSEvent m_ulsEventId;

	private AccessServerMessageId m_messageId;

	private string m_unsupportedCultureTag;

	private string m_fallbackCultureTag;

	internal string FallbackCultureTag => m_fallbackCultureTag;

	internal bool HasMessage => m_messageId != AccessServerMessageId.Blank;

	internal AccessServerMessageId MessageId => m_messageId;

	internal ULSEvent UlsEventId => m_ulsEventId;

	internal string UnsupportedCultureTag => m_unsupportedCultureTag;

	internal CultureMessageItem(string unsupportedCultureTag, string fallbackCultureTag, ULSEvent ulsEventId)
		: this(unsupportedCultureTag, fallbackCultureTag, ulsEventId, AccessServerMessageId.Blank)
	{
	}

	internal CultureMessageItem(string unsupportedCultureTag, string fallbackCultureTag, ULSEvent ulsEventId, AccessServerMessageId messageId)
	{
		m_unsupportedCultureTag = unsupportedCultureTag;
		m_fallbackCultureTag = fallbackCultureTag;
		m_ulsEventId = ulsEventId;
		m_messageId = messageId;
	}
}
