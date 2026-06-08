using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using UAParser;

namespace Microsoft.Office.Web.Common.Util;

public class UserAgentInfo
{
	private const string Unknown = "Unknown";

	public const string YamlResourceName = "regexes.yaml";

	private readonly ClientInfo _clientInfo;

	private static readonly Lazy<Parser> UserAgentParser = new Lazy<Parser>(() => Parser.FromYaml(GetUaParserRegExes("regexes.yaml")));

	public string BrowserNameAndVersion { get; private set; }

	public string PlatformNameAndVersion { get; private set; }

	public string DeviceName { get; private set; }

	public string BrowserVersion { get; private set; }

	public string OsVersion { get; private set; }

	public ClientInfo UserAgentClientInfo => _clientInfo;

	public bool IsInternetExplorerOrEdge
	{
		get
		{
			if (!BrowserNameAndVersion.StartsWith("IE", StringComparison.OrdinalIgnoreCase))
			{
				return BrowserNameAndVersion.StartsWith("Edge", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
	}

	public bool IsSafari => BrowserNameAndVersion.StartsWith("Safari", StringComparison.OrdinalIgnoreCase);

	public UserAgentInfo(string userAgent)
	{
		_clientInfo = ((!string.IsNullOrEmpty(userAgent)) ? UserAgentParser.Value.Parse(userAgent) : null);
		BrowserNameAndVersion = GetBrowserNameAndVersion();
		PlatformNameAndVersion = GetPlatformNameAndVersion();
		DeviceName = GetDeviceName();
		BrowserVersion = GetBrowserVersion();
		OsVersion = GetOsVersion();
	}

	private string GetBrowserNameAndVersion()
	{
		string result = "Unknown";
		if (_clientInfo != null && !string.IsNullOrEmpty(_clientInfo.UserAgent.Family))
		{
			result = string.Format(CultureInfo.InvariantCulture, "{0} {1}{2}{3}", _clientInfo.UserAgent.Family, _clientInfo.UserAgent.Major ?? string.Empty, string.IsNullOrEmpty(_clientInfo.UserAgent.Minor) ? string.Empty : string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { _clientInfo.UserAgent.Minor }), string.IsNullOrEmpty(_clientInfo.UserAgent.Patch) ? string.Empty : string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { _clientInfo.UserAgent.Patch }));
		}
		return result;
	}

	private string GetBrowserVersion()
	{
		string empty = string.Empty;
		if (_clientInfo != null && _clientInfo.UserAgent != null)
		{
			UserAgent userAgent = _clientInfo.UserAgent;
			IEnumerable<string> source = new string[3] { userAgent.Major, userAgent.Minor, userAgent.Patch }.Where((string x) => !string.IsNullOrEmpty(x));
			return string.Join(".", source.ToArray());
		}
		return empty;
	}

	private string GetOsVersion()
	{
		string empty = string.Empty;
		if (_clientInfo != null && _clientInfo.OS != null)
		{
			IEnumerable<string> source = new string[4]
			{
				_clientInfo.OS.Major,
				_clientInfo.OS.Minor,
				_clientInfo.OS.Patch,
				_clientInfo.OS.PatchMinor
			}.Where((string x) => !string.IsNullOrEmpty(x));
			return string.Join(".", source.ToArray());
		}
		return empty;
	}

	private string GetPlatformNameAndVersion()
	{
		string result = "Unknown";
		if (_clientInfo != null && !string.IsNullOrEmpty(_clientInfo.OS.Family))
		{
			result = string.Format(CultureInfo.InvariantCulture, "{0} {1}{2}{3}{4}", _clientInfo.OS.Family, _clientInfo.OS.Major ?? string.Empty, string.IsNullOrEmpty(_clientInfo.OS.Minor) ? string.Empty : string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { _clientInfo.OS.Minor }), string.IsNullOrEmpty(_clientInfo.OS.Patch) ? string.Empty : string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { _clientInfo.OS.Patch }), string.IsNullOrEmpty(_clientInfo.OS.PatchMinor) ? string.Empty : string.Format(CultureInfo.InvariantCulture, ".{0}", new object[1] { _clientInfo.OS.PatchMinor }));
		}
		return result;
	}

	private string GetDeviceName()
	{
		string result = "Unknown";
		if (_clientInfo != null && !string.IsNullOrEmpty(_clientInfo.Device.Family))
		{
			result = _clientInfo.Device.Family;
		}
		return result;
	}

	public static string GetUaParserRegExes(string resourceName)
	{
		string result = null;
		try
		{
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
			if (manifestResourceStream != null)
			{
				using StreamReader streamReader = new StreamReader(manifestResourceStream);
				result = streamReader.ReadToEnd();
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(8951312u, (LogCategory)385, Log.Level.Warning, "Exception loading regexes.yaml from assembly: {0}", ex);
		}
		return result;
	}
}
