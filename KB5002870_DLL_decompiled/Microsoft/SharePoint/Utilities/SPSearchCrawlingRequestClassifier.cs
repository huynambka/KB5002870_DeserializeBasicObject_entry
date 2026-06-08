using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSearchCrawlingRequestClassifier : SPRequestThrottleClassifier
{
	[Persisted]
	private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;

	public override SPRequestThrottleLevel ThrottleLevel => m_ThrottleLevel;

	public SPSearchCrawlingRequestClassifier(SPRequestThrottleLevel throttleLevel)
	{
		m_ThrottleLevel = throttleLevel;
	}

	public SPSearchCrawlingRequestClassifier()
	{
	}

	public override bool Match(HttpRequest request)
	{
		bool result = false;
		if (request != null)
		{
			SPHttpRequest request2 = new SPHttpRequest(request);
			result = Match(request2);
		}
		return result;
	}

	internal bool Match(ISPHttpRequest request)
	{
		if (!IsSiteDataServiceRequest(request))
		{
			return IsMSSearchRobotRequest(request);
		}
		return true;
	}

	internal static bool IsSiteDataServiceRequest(ISPHttpRequest request)
	{
		if (!string.IsNullOrEmpty(request.Url))
		{
			return request.Url.IndexOf("sitedata.asmx", StringComparison.OrdinalIgnoreCase) != -1;
		}
		return false;
	}

	internal static bool IsMSSearchRobotRequest(ISPHttpRequest request)
	{
		if (!string.IsNullOrEmpty(request.UserAgent))
		{
			return request.UserAgent.IndexOf("ms+search+6.0+robot", StringComparison.OrdinalIgnoreCase) != -1;
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is SPSearchCrawlingRequestClassifier sPSearchCrawlingRequestClassifier))
		{
			return false;
		}
		return m_ThrottleLevel == sPSearchCrawlingRequestClassifier.ThrottleLevel;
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
		stringBuilder.Append("SPSearchCrawlingRequestClassifier\t");
		stringBuilder.Append(m_ThrottleLevel.ToString());
		stringBuilder.Append(Environment.NewLine);
		return stringBuilder.ToString();
	}
}
