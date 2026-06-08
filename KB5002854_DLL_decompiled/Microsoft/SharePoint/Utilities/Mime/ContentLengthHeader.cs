using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class ContentLengthHeader : MimeHeader
{
	private int m_length;

	public int Length => m_length;

	public ContentLengthHeader(string name, string value)
		: base(name, value)
	{
		if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out m_length) || m_length < 0)
		{
			throw DiagnosticUtility.ExceptionUtility.ThrowHelperError(new FormatException(SR.GetString("MimeContentLengthHeaderInvalid")));
		}
	}
}
