using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Web;
using Microsoft.CookieCompliance.NetStd.IP2Geo;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.CookieCompliance;

public class CookieComplianceUserLocaleInformation : ICookieComplianceUserLocaleInformation
{
	private readonly HttpRequestBase _request;

	private readonly IPAddressResolver _ipResolver;

	private readonly IpAddressScrubber _ipScrubber;

	private readonly ICookieComplianceSettings _settings;

	private bool _initialized;

	private string _userDataMarket;

	private string _userUiCulture;

	private string _countryCode;

	private string _ipAddress;

	private const string X_FD_ClientIp_Header = "X-FD-ClientIP";

	private const string X_Forwarded_For_Header = "X-Forwarded-For";

	public string DataMarket
	{
		get
		{
			Initialize();
			return _userDataMarket;
		}
	}

	public string UiCulture
	{
		get
		{
			Initialize();
			return _userUiCulture;
		}
	}

	public string CountryCode
	{
		get
		{
			Initialize();
			return _countryCode;
		}
	}

	public string IpAddress
	{
		get
		{
			Initialize();
			return _ipAddress;
		}
	}

	public string BestGuessLocale
	{
		get
		{
			Initialize();
			if (!string.IsNullOrEmpty(_userUiCulture))
			{
				return _userUiCulture;
			}
			if (!string.IsNullOrEmpty(_userDataMarket))
			{
				return _userDataMarket;
			}
			return "en-GB";
		}
	}

	public CookieComplianceUserLocaleInformation(HttpRequestBase request, IPAddressResolver ipResolver, IpAddressScrubber ipScrubber, ICookieComplianceSettings settings)
	{
		_request = request;
		_ipResolver = ipResolver;
		_ipScrubber = ipScrubber;
		_settings = settings;
	}

	private void Initialize()
	{
		if (_initialized)
		{
			return;
		}
		RegionalSettings regionalSettings = new RegionalSettings(_request, new CultureInfo("en-GB"));
		_userDataMarket = regionalSettings.DataCulture?.ToString();
		_userUiCulture = regionalSettings.UICulture?.ToString();
		bool flag = true;
		_countryCode = ExtractCountryCodeFromAfdHeader();
		IPAddressResolver val = null;
		if (_countryCode == null)
		{
			flag = false;
			_ipAddress = DetermineClientIp();
			val = _ipResolver;
			if (!string.IsNullOrEmpty(_ipAddress) && val != null)
			{
				_countryCode = val.GetCountryCode(_ipAddress);
			}
		}
		if (_settings.AdditionalLoggingIsEnabled)
		{
			string text = DataMiningLoggingUtils.FormatValues("UserLocaleSettings", new Dictionary<string, object>
			{
				{ "IsAfdCountryCode", flag },
				{
					"CountryCode",
					_countryCode ?? "(null)"
				},
				{
					"DataMarket",
					_userDataMarket ?? "(null)"
				},
				{
					"IpResolver",
					(val == null) ? "Null" : "Not Null"
				},
				{
					"UiCulture",
					_userUiCulture ?? "(null)"
				},
				{
					"UserHostAddress",
					_ipScrubber.Scrub(_request.UserHostAddress)?.ToLongString() ?? "(null)"
				},
				{
					"X_FD_ClientIP",
					_ipScrubber.Scrub(_request.Headers["X-FD-ClientIP"])?.ToLongString() ?? "(null)"
				},
				{
					"X_Forwarded_For",
					_ipScrubber.Scrub(_request.Headers["X-Forwarded-For"])?.ToLongString() ?? "(null)"
				}
			});
			Log.TraceTag(24991522u, (LogCategory)901, Log.Level.Info, "UserLocaleSettings: {0}", text);
		}
		_initialized = true;
	}

	internal string ExtractCountryCodeFromAfdHeader()
	{
		string text = _request.Headers["X-FD-RevIP"];
		if (text == null)
		{
			return null;
		}
		int num = text.IndexOf("iso=", StringComparison.OrdinalIgnoreCase);
		if (num == -1)
		{
			return null;
		}
		checked
		{
			if (num > 0 && text[num - 1] != ',')
			{
				return null;
			}
			num += 4;
			int num2 = text.IndexOf(",", num, StringComparison.Ordinal);
			if (num2 == -1)
			{
				num2 = text.Length;
			}
			if (num == num2)
			{
				return null;
			}
			return text.Substring(num, num2 - num);
		}
	}

	public string DetermineClientIp()
	{
		string text = _request.Headers["X-FD-ClientIP"];
		if (IsValidIpAddress(text))
		{
			return text;
		}
		string text2 = _request.Headers["X-Forwarded-For"];
		if (!string.IsNullOrEmpty(text2))
		{
			int num = text2.IndexOf(',');
			string text3 = ((num == -1) ? text2 : text2.Substring(0, num));
			if (IsValidIpAddress(text3))
			{
				return text3;
			}
		}
		if (!IsValidIpAddress(_request.UserHostAddress))
		{
			return null;
		}
		return _request.UserHostAddress;
	}

	public bool IsValidIpAddress(string ipString)
	{
		if (string.IsNullOrEmpty(ipString))
		{
			return false;
		}
		if (uint.TryParse(ipString, out var _))
		{
			return false;
		}
		if (IPAddress.TryParse(ipString, out var address))
		{
			if (address.AddressFamily != AddressFamily.InterNetwork)
			{
				return address.AddressFamily == AddressFamily.InterNetworkV6;
			}
			return true;
		}
		return false;
	}
}
