using System;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingUriValidationAttribute : Attribute
{
	[Flags]
	internal enum UriScheme
	{
		Empty = 1,
		File = 2,
		Http = 4,
		Https = 8,
		Unc = 0x10
	}

	private int m_minLength;

	private int m_maxLength;

	private UriScheme m_scheme;

	private bool m_allowSchemeOnlyValue;

	internal UriScheme Scheme => m_scheme;

	internal int MinLength => m_minLength;

	internal int MaxLength => m_maxLength;

	internal bool AllowSchemeOnlyValue => m_allowSchemeOnlyValue;

	internal SettingUriValidationAttribute(UriScheme uriScheme, int minLength, int maxLength)
	{
		m_minLength = minLength;
		m_maxLength = maxLength;
		m_scheme = uriScheme;
	}

	internal SettingUriValidationAttribute(UriScheme uriScheme, int minLength, int maxLength, bool allowSchemeOnlyValue)
		: this(uriScheme, minLength, maxLength)
	{
		m_allowSchemeOnlyValue = allowSchemeOnlyValue;
	}
}
