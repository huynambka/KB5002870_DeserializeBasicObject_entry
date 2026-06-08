using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Vroom;

namespace Microsoft.FileServices;

internal class DataUri
{
	public const string UriSchemeData = "data";

	private const string MediaTypeToken = "mediaType";

	private const string CharSetToken = "charSet";

	private const string Base64Token = "base64";

	private const string DataToken = "data";

	private const string DefaultMediaType = "text/plain";

	private const string DefaultCharSet = "us-ascii";

	private static readonly Regex DataRegex = new Regex(string.Format(CultureInfo.InvariantCulture, "^(?:(?<{0}>[\\w\\-\\.]+/[\\w\\-\\.]+)(?:;charset=(?<{1}>[\\w\\-\\.]+))*)*(?<{2}>;base64)?,(?<{3}>.*)$", "mediaType", "charSet", "base64", "data"), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex DataRegexKilled = new Regex(string.Format(CultureInfo.InvariantCulture, "^(?:(?<{0}>[\\w\\-\\.]+/[\\w\\-\\.]+)(?:;charset=(?<{1}>[\\w\\-\\.]+))*)*(?<{2}>;base64)?,(?<{3}>.*)$", "mediaType", "charSet", "base64", "data"), RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public string MediaType { get; private set; }

	public byte[] Data { get; private set; }

	public DataUri(string uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		if (!Uri.TryCreate(uri, UriKind.Absolute, out var result))
		{
			throw new ArgumentException("The value could not be parsed as an absolute URI.", "uri");
		}
		if (!result.Scheme.Equals("data", StringComparison.Ordinal))
		{
			throw new ArgumentException("The URI does not use the data scheme.", "uri");
		}
		Match match = FileServiceHelper.SelectKillSwitchedObject(VroomSPConstants.KillSwitches.UseCultureInvariantRegexKillSwitch, "20180410", "UseCultureIgnoreForRegexKillSwitch", DataRegex, DataRegexKilled).Match(result.AbsolutePath);
		if (!match.Success)
		{
			throw new ArgumentException("Invalid data URI path formatting.", "uri");
		}
		Group obj = match.Groups["mediaType"];
		MediaType = (obj.Success ? obj.Value : "text/plain");
		string value = match.Groups["data"].Value;
		Group obj2 = match.Groups["base64"];
		if (obj2.Success)
		{
			Data = Convert.FromBase64String(value);
			return;
		}
		Group obj3 = match.Groups["charSet"];
		Data = Encoding.GetEncoding(obj3.Success ? obj3.Value : "us-ascii").GetBytes(value);
	}

	public static bool IsDataUri(string uri)
	{
		return uri?.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ?? false;
	}
}
