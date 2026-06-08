using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHttpHeaderThrottleClassifier : SPRequestThrottleClassifier
{
	[Persisted]
	private string m_Header = string.Empty;

	[Persisted]
	private string m_Value = string.Empty;

	[Persisted]
	private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;

	public override SPRequestThrottleLevel ThrottleLevel => m_ThrottleLevel;

	public string Header => m_Header;

	public string Value => m_Value;

	public override bool Match(HttpRequest request)
	{
		bool result = false;
		if (request != null)
		{
			return Match(new SPHttpRequest(request));
		}
		return result;
	}

	internal bool Match(ISPHttpRequest request)
	{
		bool result = false;
		string text = request.Headers[m_Header];
		if (text != null)
		{
			result = string.IsNullOrEmpty(m_Value) || m_Value.Equals(text, StringComparison.OrdinalIgnoreCase);
		}
		else if (string.IsNullOrEmpty(m_Value))
		{
			result = Array.Exists(request.Headers.AllKeys, (string header) => m_Header.Equals(header, StringComparison.OrdinalIgnoreCase));
		}
		return result;
	}

	public SPHttpHeaderThrottleClassifier()
	{
	}

	public SPHttpHeaderThrottleClassifier(string header, SPRequestThrottleLevel level)
		: this(header, string.Empty, level)
	{
	}

	public SPHttpHeaderThrottleClassifier(string header, string value, SPRequestThrottleLevel level)
	{
		if (header == null)
		{
			throw new ArgumentNullException("header");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		m_Header = header;
		m_Value = value;
		m_ThrottleLevel = level;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPHttpHeaderThrottleClassifier sPHttpHeaderThrottleClassifier))
		{
			return false;
		}
		if (Header == sPHttpHeaderThrottleClassifier.Header && Value == sPHttpHeaderThrottleClassifier.Value)
		{
			return ThrottleLevel == sPHttpHeaderThrottleClassifier.ThrottleLevel;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SPHttpFileExtensionThrottleClassifier\t");
		stringBuilder.Append("Header:");
		stringBuilder.Append(Header);
		stringBuilder.Append("\t");
		stringBuilder.Append("Value:");
		stringBuilder.Append((Value == null) ? string.Empty : Value);
		stringBuilder.Append("\t");
		stringBuilder.Append(m_ThrottleLevel.ToString());
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}
}
