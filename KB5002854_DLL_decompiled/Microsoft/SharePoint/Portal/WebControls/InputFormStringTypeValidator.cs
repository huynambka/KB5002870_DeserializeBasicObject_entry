using System;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormStringTypeValidator : InputFormCustomValidator
{
	private const string SQLInstanceNameInitialChars = "&_#";

	private const string SQLInstanceNameLegalChars = "$_#";

	private StringType m_st;

	public bool AllowEmpty = true;

	public StringType StringType
	{
		get
		{
			return m_st;
		}
		set
		{
			m_st = value;
		}
	}

	protected override bool OnServerValidate(string value)
	{
		return ValidateString(value, StringType);
	}

	private bool ContainsOnlyCharClass(string strValue, string strPattern)
	{
		Match match = Regex.Match(strValue, strPattern + "+", RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
		if (match.Success)
		{
			return match.Length == strValue.Length;
		}
		return false;
	}

	private string ConstructReverseCharacterClass(string strPattern)
	{
		return "[^" + strPattern + "]";
	}

	private string ConstructCharacterClass(string strPattern)
	{
		return "[" + strPattern + "]";
	}

	protected bool ValidateString(string value, StringType st)
	{
		if (value == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(value))
		{
			if (AllowEmpty)
			{
				return true;
			}
			return false;
		}
		switch (st)
		{
		case StringType.ServerName:
			return ContainsOnlyCharClass(value, ConstructCharacterClass("-a-zA-Z0-9_"));
		case StringType.Url:
			return SPUrlUtility.IsProtocolAllowed(value);
		case StringType.UrlFull:
			if (SPUrlUtility.IsProtocolAllowed(value))
			{
				Uri uri = null;
				try
				{
					uri = new Uri(value);
				}
				catch (UriFormatException)
				{
					return false;
				}
				return UriHostNameType.Unknown != uri.HostNameType;
			}
			return false;
		case StringType.PortalDisplayName:
			return ContainsOnlyCharClass(value, ConstructReverseCharacterClass("<>"));
		case StringType.NtUserName:
			return ContainsOnlyCharClass(value, ConstructReverseCharacterClass("/\\\\:\\[\\]|<>+=;,?*\"@\\s"));
		case StringType.NtDomainName:
			if (ContainsOnlyCharClass(value, ConstructReverseCharacterClass("/\\\\:\\[\\]|<>+=;,?*\"@")))
			{
				return ValidateString("http://" + value, StringType.UrlFull);
			}
			return false;
		case StringType.NtPassword:
			return true;
		case StringType.SqlUserName:
			return true;
		case StringType.SqlPassword:
			return true;
		case StringType.PortalName:
			if (ContainsOnlyCharClass(value, ConstructReverseCharacterClass("\\\\/:*?\"<>|")))
			{
				return ValidateString("http://localhost:8080/" + value, StringType.UrlFull);
			}
			return false;
		case StringType.VirtualDirectoryName:
			return ValidateString("http://localhost:8080/" + value, StringType.UrlFull);
		case StringType.Email:
		{
			Match match = Regex.Match(value, "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#email must be in <username>@<server>.<domain> or <username>@<server> form\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#<username>@<server>.<domain> form\r\n\t\t\t\t\t\t((?<username>[^@]+)@(?<server>[^.@]+)\\.(?<domain>[^@]+))\r\n\t\t\t\t\t\t#or\r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t#<username>@<server> form\r\n\t\t\t\t\t\t((?<username>[^@]+)@(?<server>[^.@]+))\r\n\t\t\t\t\t)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
			if (match.Success)
			{
				if (!ValidateString(match.Groups["username"].Value, StringType.NtUserName) || !ValidateString(match.Groups["server"].Value, StringType.ServerName))
				{
					return false;
				}
				string value4 = match.Groups["domain"].Value;
				if (!string.IsNullOrEmpty(value4) && !ValidateString(value4, StringType.NtDomainName))
				{
					return false;
				}
				return true;
			}
			return false;
		}
		case StringType.NtDomainNameUserName:
		{
			Match match = Regex.Match(value, "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#must be in <domain>\\<username> form\r\n\t\t\t\t\t(?<domain>[^\\\\]+)\\\\(?<username>[^\\\\]+)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
			if (match.Success)
			{
				if (!ValidateString(match.Groups["domain"].Value, StringType.NtDomainName) || !ValidateString(match.Groups["username"].Value, StringType.NtUserName))
				{
					return false;
				}
				return true;
			}
			return false;
		}
		case StringType.SQLServerName:
		{
			Match match = Regex.Match(value, "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#must be in <server>\\<sqlinstance> or <server> form\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#<server>\\<sqlinstance> form\r\n\t\t\t\t\t\t((?<server>[^\\\\]+)\\\\(?<sqlinstance>[^\\\\]+))\r\n\t\t\t\t\t\t#or \r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t# <server> form\r\n\t\t\t\t\t\t(?<server>[^\\\\]+)\r\n\t\t\t\t\t)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
			if (match.Success)
			{
				if (!ValidateString(match.Groups["server"].Value, StringType.ServerName))
				{
					return false;
				}
				string value3 = match.Groups["sqlinstance"].Value;
				if (!string.IsNullOrEmpty(value3) && !ValidateSQLInstanceName(value3))
				{
					return false;
				}
				return true;
			}
			return false;
		}
		case StringType.SQLDatabaseName:
			return ValidateSQLDatabaseName(value);
		case StringType.UrlMappingName:
		{
			Match match = Regex.Match(value.Trim(), "\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#non-space characters followed by spaces\r\n\t\t\t\t\t\t(?<server>\\S+)\\s+\r\n\t\t\t\t\t\t#or\r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t#non-sapce characters followed by end of string\r\n\t\t\t\t\t\t(?<server>\\S+)$\r\n\t\t\t\t\t)", RegexOptions.ExplicitCapture | RegexOptions.Compiled | RegexOptions.IgnorePatternWhitespace);
			while (match.Success)
			{
				string value2 = match.Groups["server"].Value;
				if (!StringOnlyContainsSomeChars(value2, ""))
				{
					return false;
				}
				match = match.NextMatch();
			}
			return true;
		}
		default:
			return false;
		}
	}

	private bool StringOnlyContainsSomeChars(string strToValidate, string strChars)
	{
		foreach (char c in strToValidate)
		{
			if (!char.IsLetterOrDigit(c) && -1 == strChars.IndexOf(c))
			{
				return false;
			}
		}
		return true;
	}

	private bool ValidateSQLDatabaseName(string strDBName)
	{
		return StringOnlyContainsSomeChars(strDBName, "-_");
	}

	private bool ValidateSQLInstanceName(string value)
	{
		if (value.Length == 0)
		{
			return false;
		}
		if (StringSupport.StringCompareInvariantCulture(value, "default", ignoreCase: true) == 0 || StringSupport.StringCompareInvariantCulture(value, "mssqlserver", ignoreCase: true) == 0)
		{
			return false;
		}
		char[] array = value.ToCharArray();
		if (!char.IsLetter(array[0]) && -1 == "&_#".IndexOf(array[0]))
		{
			return false;
		}
		for (int i = 1; i < value.Length; i = checked(i + 1))
		{
			if (!char.IsLetter(array[i]) && !char.IsDigit(array[i]) && -1 == "$_#".IndexOf(array[i]))
			{
				return false;
			}
		}
		return true;
	}
}
