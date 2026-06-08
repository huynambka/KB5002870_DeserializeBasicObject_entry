using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Search;

namespace Microsoft.Search.Administration.CommandLine;

internal class RegexValidator : NonEmptyValidator
{
	private string m_strRegex;

	private RegexValidationType m_validationType;

	internal RegexValidator(string strRegex, RegexValidationType validationType)
	{
		m_strRegex = strRegex;
		m_validationType = validationType;
	}

	internal RegexValidator(string strRegex)
		: this(strRegex, RegexValidationType.Legal)
	{
	}

	internal override string Validate(Field[] fields)
	{
		string text = base.Validate(fields);
		if (text == null)
		{
			string value = fields[0].Value;
			Regex regex = new Regex(m_strRegex, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			bool success = regex.Match(value).Success;
			if ((m_validationType == RegexValidationType.Legal && !success) || (m_validationType == RegexValidationType.Illegal && success))
			{
				text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.InvalidValueErrorText), new object[1] { value });
			}
		}
		return text;
	}
}
