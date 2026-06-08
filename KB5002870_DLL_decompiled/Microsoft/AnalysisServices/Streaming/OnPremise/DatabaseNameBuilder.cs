using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal class DatabaseNameBuilder
{
	private static class Parsing
	{
		private const int GuidCount = 2;

		private const int GuidLength = 32;

		private const int SeparatorLength = 1;

		private const int MaximumFriendlyNameLength = 29;

		private const int MaximumLength = 100;

		private const int SuffixLength = 4;

		private const string NamePatternString = "^(?<EscapedFriendlyName>.*)_(?<ServiceId>[A-Fa-f0-9]{32})_(?<Salt>[A-Fa-f0-9]{32})_SSPM$";

		private static readonly Regex NamePattern = new Regex("^(?<EscapedFriendlyName>.*)_(?<ServiceId>[A-Fa-f0-9]{32})_(?<Salt>[A-Fa-f0-9]{32})_SSPM$", RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.CultureInvariant);

		public static string BuilderToString(DatabaseNameBuilder builder)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_{1}_{2}_SSPM", new object[3]
			{
				EscapeAndTruncateFriendlyName(builder.FriendlyName),
				builder.ServiceId.ToString("N"),
				builder.Salt.ToString("N")
			});
		}

		private static string EscapeAndTruncateFriendlyName(string friendlyName)
		{
			StringBuilder stringBuilder = new StringBuilder(29);
			foreach (char c in friendlyName)
			{
				if (stringBuilder.Length >= 29)
				{
					break;
				}
				switch (c)
				{
				case '!':
				case '"':
				case '$':
				case '%':
				case '&':
				case '\'':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '.':
				case '/':
				case ':':
				case ';':
				case '=':
				case '?':
				case '[':
				case '\\':
				case ']':
				case '`':
				case '{':
				case '|':
				case '}':
					continue;
				}
				stringBuilder.Append(c);
			}
			return stringBuilder.ToString();
		}

		public static bool TryParse(string sourceString, out DatabaseNameBuilder result)
		{
			Match match = NamePattern.Match(sourceString);
			if (!match.Success)
			{
				result = null;
				return false;
			}
			result = new DatabaseNameBuilder
			{
				FriendlyName = match.Groups["EscapedFriendlyName"].Value,
				ServiceId = new Guid(match.Groups["ServiceId"].Value),
				salt = new Guid(match.Groups["Salt"].Value)
			};
			return true;
		}
	}

	private string friendlyName;

	private Guid salt;

	private Guid serviceId;

	public string FriendlyName
	{
		get
		{
			return friendlyName;
		}
		set
		{
			friendlyName = value;
		}
	}

	public Guid Salt => salt;

	public Guid ServiceId
	{
		get
		{
			return serviceId;
		}
		set
		{
			serviceId = value;
		}
	}

	public DatabaseNameBuilder()
	{
		salt = Guid.NewGuid();
	}

	public override string ToString()
	{
		return Parsing.BuilderToString(this);
	}

	public static bool TryParse(string databaseNameString, out DatabaseNameBuilder result)
	{
		return Parsing.TryParse(databaseNameString, out result);
	}
}
