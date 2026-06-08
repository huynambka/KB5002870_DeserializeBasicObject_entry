using System;
using System.Net;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDiagnosticsCondition : SPAutoSerializingObject
{
	[Persisted]
	private DateTime m_ExpTime;

	[Persisted]
	private string m_Name;

	[Persisted]
	private string m_Pattern;

	[Persisted]
	private SPDiagnosticsConditionField m_Field;

	private Regex m_Regex;

	private static string s_MachineName;

	public string Name => m_Name;

	public string Pattern => m_Pattern;

	public SPDiagnosticsConditionField Field => m_Field;

	public DateTime Expiration => m_ExpTime;

	public bool IsExpired => DateTime.Compare(DateTime.UtcNow, m_ExpTime) >= 0;

	public SPDiagnosticsCondition()
	{
	}

	public SPDiagnosticsCondition(string name, string pattern, SPDiagnosticsConditionField field, uint expiration)
		: this(name, pattern, field)
	{
		if (string.IsNullOrWhiteSpace(name) && NeedsName(field))
		{
			throw new ArgumentNullException("name");
		}
		if (string.IsNullOrWhiteSpace(pattern))
		{
			throw new ArgumentNullException("pattern");
		}
		if (expiration > 525600)
		{
			throw new ArgumentOutOfRangeException("expiration");
		}
		m_ExpTime = DateTime.UtcNow.AddMinutes(expiration);
	}

	internal SPDiagnosticsCondition(string name, string pattern, SPDiagnosticsConditionField field)
	{
		m_ExpTime = DateTime.MaxValue;
		m_Name = name;
		m_Pattern = pattern;
		m_Field = field;
		m_Regex = BuildRegex(pattern);
		UpdateMachineName();
	}

	internal bool Matches(HttpRequest request)
	{
		if (IsExpired)
		{
			return false;
		}
		if ((string.IsNullOrEmpty(m_Name) && NeedsName(m_Field)) || null == m_Regex)
		{
			return false;
		}
		string text = null;
		switch (m_Field)
		{
		case SPDiagnosticsConditionField.Cookie:
		{
			HttpCookie httpCookie = request.Cookies[m_Name];
			if (httpCookie != null)
			{
				text = httpCookie.Value;
			}
			break;
		}
		case SPDiagnosticsConditionField.Header:
			text = request.Headers[m_Name];
			break;
		case SPDiagnosticsConditionField.Url:
			text = request.Url.ToString();
			break;
		case SPDiagnosticsConditionField.UrlParam:
			text = SPRequestParameterUtility.GetValue<string>(request, m_Name);
			break;
		case SPDiagnosticsConditionField.MachineName:
			text = s_MachineName;
			break;
		}
		if (text == null)
		{
			return false;
		}
		return m_Regex.Match(text).Success;
	}

	internal bool Matches(string userName)
	{
		if (IsExpired)
		{
			return false;
		}
		if ((string.IsNullOrEmpty(m_Name) && NeedsName(m_Field)) || null == m_Regex)
		{
			return false;
		}
		if (m_Field == SPDiagnosticsConditionField.UserId)
		{
			return m_Regex.Match(userName).Success;
		}
		return false;
	}

	private static Regex BuildRegex(string pattern)
	{
		if (pattern == null)
		{
			return null;
		}
		pattern = Regex.Escape(pattern);
		pattern = pattern.Replace("\\*", "(.*?)").Replace("\\?", ".");
		return new Regex("(?>^" + pattern + "$)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture | RegexOptions.Compiled);
	}

	private static void UpdateMachineName()
	{
		if (s_MachineName == null)
		{
			try
			{
				s_MachineName = Dns.GetHostName();
			}
			catch
			{
				ULS.SendTraceTag(2187799u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.High, "Could not resolve full machine name from DNS for diagnostics conditions.");
				s_MachineName = Environment.MachineName;
			}
		}
	}

	protected override void OnDeserialization()
	{
		base.OnDeserialization();
		m_Regex = BuildRegex(m_Pattern);
		UpdateMachineName();
	}

	private bool NeedsName(SPDiagnosticsConditionField field)
	{
		if (SPDiagnosticsConditionField.Url != field && SPDiagnosticsConditionField.MachineName != field)
		{
			return SPDiagnosticsConditionField.UserId != field;
		}
		return false;
	}
}
