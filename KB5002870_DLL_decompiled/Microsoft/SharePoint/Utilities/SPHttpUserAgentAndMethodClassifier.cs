using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHttpUserAgentAndMethodClassifier : SPRequestThrottleClassifier
{
	[Flags]
	public enum MatchSettings
	{
		UserAgentMatch = 1,
		HttpMethodMatch = 2,
		UserAgentStartWith = 4
	}

	[Persisted]
	private string m_UserAgent = string.Empty;

	[Persisted]
	private string m_Method = string.Empty;

	[Persisted]
	private MatchSettings m_MatchSetting = MatchSettings.UserAgentMatch | MatchSettings.HttpMethodMatch;

	[Persisted]
	private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.Never;

	public string UserAgent => m_UserAgent;

	public string HttpMethod => m_Method;

	public MatchSettings MatchSetting => m_MatchSetting;

	public override SPRequestThrottleLevel ThrottleLevel => m_ThrottleLevel;

	public SPHttpUserAgentAndMethodClassifier(string userAgent, string httpMethod, MatchSettings matchFlag, SPRequestThrottleLevel throttleLevel)
	{
		m_UserAgent = ((userAgent == null) ? string.Empty : userAgent);
		m_Method = ((httpMethod == null) ? string.Empty : httpMethod);
		m_MatchSetting = matchFlag;
		m_ThrottleLevel = throttleLevel;
	}

	public SPHttpUserAgentAndMethodClassifier()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Match(HttpRequest request)
	{
		if (request == null)
		{
			throw new ArgumentNullException("request is null");
		}
		return Match(new SPHttpRequest(request));
	}

	internal bool Match(ISPHttpRequest request)
	{
		bool result = false;
		if (request != null)
		{
			bool flag = true;
			bool flag2 = true;
			bool flag3 = true;
			if ((m_MatchSetting & MatchSettings.HttpMethodMatch) > (MatchSettings)0)
			{
				flag = request.HttpMethod != null && SPUtilityInternal.StsCompareStrings(m_Method, request.HttpMethod);
			}
			if ((m_MatchSetting & MatchSettings.UserAgentMatch) > (MatchSettings)0)
			{
				flag2 = request.UserAgent != null && SPUtilityInternal.StsCompareStrings(m_UserAgent, request.UserAgent);
			}
			if ((m_MatchSetting & MatchSettings.UserAgentStartWith) > (MatchSettings)0)
			{
				flag3 = request.UserAgent != null && request.UserAgent.StartsWith(m_UserAgent, StringComparison.OrdinalIgnoreCase);
			}
			result = flag && flag2 && flag3;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		bool result = false;
		if (obj is SPHttpUserAgentAndMethodClassifier)
		{
			SPHttpUserAgentAndMethodClassifier sPHttpUserAgentAndMethodClassifier = (SPHttpUserAgentAndMethodClassifier)obj;
			bool flag = SPUtilityInternal.StsCompareStrings(UserAgent, sPHttpUserAgentAndMethodClassifier.UserAgent);
			bool flag2 = SPUtilityInternal.StsCompareStrings(HttpMethod, sPHttpUserAgentAndMethodClassifier.HttpMethod);
			bool flag3 = MatchSetting.Equals(sPHttpUserAgentAndMethodClassifier.MatchSetting);
			result = flag && flag2 && flag3;
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		string text = m_UserAgent + m_Method + m_MatchSetting;
		return text.GetHashCode();
	}

	internal static List<SPRequestThrottleClassifier> CreateDefaultClassifiers()
	{
		List<SPRequestThrottleClassifier> list = new List<SPRequestThrottleClassifier>();
		list.Add(new SPSearchCrawlingRequestClassifier(SPRequestThrottleLevel.FirstStage));
		return list;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(m_Method))
		{
			stringBuilder.Append("Http Method:");
			stringBuilder.Append(m_Method);
			stringBuilder.Append("\t");
		}
		if (!string.IsNullOrEmpty(m_UserAgent))
		{
			stringBuilder.Append("User Agent:");
			stringBuilder.Append(m_UserAgent);
			stringBuilder.Append("\t");
		}
		stringBuilder.Append(m_MatchSetting.ToString());
		stringBuilder.Append("\t");
		stringBuilder.Append(m_ThrottleLevel.ToString());
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}
}
