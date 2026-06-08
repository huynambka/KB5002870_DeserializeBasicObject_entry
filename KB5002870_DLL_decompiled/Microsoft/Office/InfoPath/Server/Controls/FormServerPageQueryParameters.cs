using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using System.Web;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class FormServerPageQueryParameters
{
	private string _xmlLocation;

	private string _xsnLocation;

	private string _saveLocation;

	private string _defaultView;

	private string _source;

	private string _readOnlyView;

	private string _clientInstalled;

	private List<string> _options;

	private Dictionary<string, string> _otherParameters;

	private OpenIn _openIn;

	private OpenIn _openInTemporaryToDetectDefaultItemOverride;

	private OpenIn _openInFromDefaultItemOpen;

	internal string XmlLocation => _xmlLocation;

	internal string XsnLocation => _xsnLocation;

	internal string SaveLocation => _saveLocation;

	internal string DefaultView => _defaultView;

	internal bool ReadOnlyView
	{
		get
		{
			if (!string.IsNullOrEmpty(_readOnlyView))
			{
				return _readOnlyView.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	internal string Source
	{
		get
		{
			return _source;
		}
		set
		{
			ULS.SendTraceTag(1831874916u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "Setting the source query parameter");
			_source = value;
		}
	}

	internal bool ClientInstalled
	{
		get
		{
			if (!string.IsNullOrEmpty(_clientInstalled))
			{
				return _clientInstalled.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	internal List<string> Options => _options;

	internal OpenIn OpenIn => _openIn;

	internal OpenIn OpenInFromDefaultItemOpen => _openInFromDefaultItemOpen;

	internal Dictionary<string, string> OtherParameters => _otherParameters;

	internal FormServerPageQueryParameters(HttpRequest request)
	{
		NameValueCollection queryString = request.QueryString;
		_options = new List<string>();
		_openIn = OpenIn.None;
		_openInFromDefaultItemOpen = OpenIn.None;
		_otherParameters = new Dictionary<string, string>(StringComparer.Ordinal);
		AddQueryParameters(queryString);
		ReportSqm(request);
		if (_openInTemporaryToDetectDefaultItemOverride != OpenIn.None)
		{
			_openIn = _openInTemporaryToDetectDefaultItemOverride;
		}
		else if (_openInFromDefaultItemOpen != OpenIn.None)
		{
			_openIn = _openInFromDefaultItemOpen;
		}
		else
		{
			_openIn = OpenIn.PreferClient;
		}
		if (_saveLocation != null && !_saveLocation.EndsWith("/", StringComparison.CurrentCulture))
		{
			_saveLocation += "/";
		}
	}

	private void ReportSqm(HttpRequest request)
	{
		if (request.HttpMethod == "GET")
		{
			switch (_openInFromDefaultItemOpen)
			{
			case OpenIn.PreferClient:
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCDEFAULTITEMOPENCLIENT);
				break;
			case OpenIn.Browser:
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCDEFAULTITEMOPENBROWSER);
				break;
			case OpenIn.Client:
				break;
			}
		}
	}

	private void AddQueryParameters(NameValueCollection queryParameters)
	{
		using (new GlobalStorageSingleContext())
		{
			foreach (string queryParameter in queryParameters)
			{
				string[] values = queryParameters.GetValues(queryParameter);
				if (values.Length > 0 && !string.IsNullOrEmpty(queryParameter))
				{
					ProccessParameter(queryParameter, values[0]);
				}
			}
		}
	}

	private void ProccessParameter(string name, string value)
	{
		switch (name.ToUpperInvariant())
		{
		case "XSNLOCATION":
			if (string.IsNullOrEmpty(_xsnLocation))
			{
				if (TryParseAndSplitUrl(value, out var location, out var parameters))
				{
					_xsnLocation = location;
					AddQueryParameters(parameters);
				}
				else
				{
					_xsnLocation = value;
				}
			}
			break;
		case "XMLLOCATION":
			if (string.IsNullOrEmpty(_xmlLocation))
			{
				if (TryParseAndSplitUrl(value, out var location2, out var parameters2))
				{
					_xmlLocation = location2;
					AddQueryParameters(parameters2);
				}
				else
				{
					_xmlLocation = value;
				}
			}
			break;
		case "SAVELOCATION":
			if (string.IsNullOrEmpty(_saveLocation))
			{
				_saveLocation = value;
			}
			break;
		case "DEFAULTVIEW":
			if (string.IsNullOrEmpty(_defaultView))
			{
				_defaultView = value;
			}
			break;
		case "SOURCE":
			if (string.IsNullOrEmpty(_source))
			{
				_source = value;
			}
			break;
		case "OPTIONS":
		{
			string[] array = value.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string item in array2)
			{
				_options.Add(item);
			}
			break;
		}
		case "OPENIN":
			if (_openInTemporaryToDetectDefaultItemOverride == OpenIn.None)
			{
				switch (value.ToUpperInvariant())
				{
				case "BROWSER":
					_openInTemporaryToDetectDefaultItemOverride = OpenIn.Browser;
					break;
				case "CLIENT":
					_openInTemporaryToDetectDefaultItemOverride = OpenIn.Client;
					break;
				case "PREFERCLIENT":
					_openInTemporaryToDetectDefaultItemOverride = OpenIn.PreferClient;
					break;
				case "MOBILE":
					_openInTemporaryToDetectDefaultItemOverride = OpenIn.Mobile;
					break;
				default:
					throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.InvalidOpenInQueryParameter);
				}
			}
			break;
		case "DEFAULTITEMOPEN":
			if (_openInFromDefaultItemOpen == OpenIn.None)
			{
				switch (value)
				{
				case "0":
					_openInFromDefaultItemOpen = OpenIn.PreferClient;
					break;
				case "1":
					_openInFromDefaultItemOpen = OpenIn.Browser;
					break;
				}
			}
			break;
		case "READONLY":
			if (string.IsNullOrEmpty(_readOnlyView))
			{
				_readOnlyView = value;
			}
			break;
		case "CLIENTINSTALLED":
			if (string.IsNullOrEmpty(_clientInstalled))
			{
				_clientInstalled = value;
			}
			break;
		default:
			if (!_otherParameters.ContainsKey(name))
			{
				_otherParameters.Add(name, value);
			}
			break;
		}
	}

	internal static bool TryParseAndSplitUrl(string url, out string location, out NameValueCollection parameters)
	{
		int num = url.IndexOf('?');
		if (num < 0)
		{
			location = null;
			parameters = null;
			return false;
		}
		location = url.Substring(0, num);
		parameters = new NameValueCollection();
		string text = url.Substring(num + 1);
		int num2 = text.IndexOf('?');
		int num3 = text.IndexOf('#');
		int length = Math.Min((num2 > 0) ? num2 : text.Length, (num3 > 0) ? num3 : text.Length);
		string text2 = text.Substring(0, length);
		string[] array = text2.Split(new char[1] { '&' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text3 in array2)
		{
			string[] array3 = text3.Split(new char[1] { '=' }, StringSplitOptions.None);
			switch (array3.Length)
			{
			case 1:
				parameters.Add(array3[0], string.Empty);
				break;
			default:
				parameters.Add(array3[0], array3[1]);
				break;
			case 0:
				break;
			}
		}
		return true;
	}

	internal Dictionary<string, string> BuildQueryParameterCollection()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
		if (!string.IsNullOrEmpty(_xmlLocation))
		{
			dictionary.Add("XmlLocation", _xmlLocation);
		}
		if (!string.IsNullOrEmpty(_xsnLocation))
		{
			dictionary.Add("XsnLocation", _xsnLocation);
		}
		if (!string.IsNullOrEmpty(_saveLocation))
		{
			dictionary.Add("SaveLocation", _saveLocation);
		}
		if (!string.IsNullOrEmpty(_defaultView))
		{
			dictionary.Add("DefaultView", _defaultView);
		}
		if (!string.IsNullOrEmpty(_source))
		{
			dictionary.Add("Source", _source);
		}
		if (!string.IsNullOrEmpty(_clientInstalled))
		{
			dictionary.Add("ClientInstalled", _clientInstalled);
		}
		if (Options.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			JoinList(Options, stringBuilder, "", " ");
			dictionary.Add("Options", stringBuilder.ToString());
		}
		if (_openIn != OpenIn.None)
		{
			dictionary.Add("OpenIn", OpenInAsString(_openIn));
		}
		foreach (KeyValuePair<string, string> otherParameter in _otherParameters)
		{
			if (string.Compare(otherParameter.Key, "noredirect", StringComparison.OrdinalIgnoreCase) != 0)
			{
				dictionary.Add(otherParameter.Key, otherParameter.Value);
			}
		}
		return dictionary;
	}

	internal static string OpenInAsString(OpenIn openIn)
	{
		return openIn switch
		{
			OpenIn.None => "None", 
			OpenIn.Browser => "Browser", 
			OpenIn.Client => "Client", 
			OpenIn.PreferClient => "PreferClient", 
			OpenIn.Mobile => "Mobile", 
			_ => string.Empty, 
		};
	}

	internal string ConstructRedirectUrl(string absoluteSolutionLocation, string absoluteDocumentLocation)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = null;
		string text2 = null;
		if (!string.IsNullOrEmpty(absoluteDocumentLocation))
		{
			stringBuilder.Append(absoluteDocumentLocation);
		}
		else
		{
			if (string.IsNullOrEmpty(absoluteSolutionLocation))
			{
				return null;
			}
			stringBuilder.Append(absoluteSolutionLocation);
		}
		Dictionary<string, string> dictionary = BuildQueryParameterCollection();
		dictionary.Add("NoRedirect", "true");
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			if (string.Compare(item.Key, "xsnlocation", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text = item.Value;
			}
			else if (string.Compare(item.Key, "xmllocation", StringComparison.OrdinalIgnoreCase) == 0)
			{
				text2 = item.Value;
			}
			else
			{
				list.Add(HttpEncodingUtility.UrlPathEncode(item.Key) + "=" + HttpEncodingUtility.UrlPathEncode(item.Value));
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			list.Add("XsnLocation=" + HttpEncodingUtility.UrlPathEncode(text));
		}
		if (!string.IsNullOrEmpty(text2))
		{
			list.Add("XmlLocation=" + HttpEncodingUtility.UrlPathEncode(text2));
		}
		if (list.Count > 0)
		{
			JoinList(list, stringBuilder, "?", "&");
		}
		return stringBuilder.ToString();
	}

	internal static void JoinList(IEnumerable<string> list, StringBuilder result, string prefix, string separator)
	{
		bool flag = false;
		result.Append(prefix);
		foreach (string item in list)
		{
			if (flag)
			{
				result.Append(separator);
			}
			result.Append(item);
			flag = true;
		}
	}
}
