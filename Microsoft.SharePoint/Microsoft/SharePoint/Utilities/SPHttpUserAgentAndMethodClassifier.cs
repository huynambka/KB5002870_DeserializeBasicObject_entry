using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C2 RID: 8386
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPHttpUserAgentAndMethodClassifier : SPRequestThrottleClassifier
	{
		// Token: 0x1700628C RID: 25228
		// (get) Token: 0x0601495A RID: 84314 RVA: 0x007F6671 File Offset: 0x007F4871
		public string UserAgent
		{
			get
			{
				return this.m_UserAgent;
			}
		}

		// Token: 0x1700628D RID: 25229
		// (get) Token: 0x0601495B RID: 84315 RVA: 0x007F6679 File Offset: 0x007F4879
		public string HttpMethod
		{
			get
			{
				return this.m_Method;
			}
		}

		// Token: 0x1700628E RID: 25230
		// (get) Token: 0x0601495C RID: 84316 RVA: 0x007F6681 File Offset: 0x007F4881
		public SPHttpUserAgentAndMethodClassifier.MatchSettings MatchSetting
		{
			get
			{
				return this.m_MatchSetting;
			}
		}

		// Token: 0x1700628F RID: 25231
		// (get) Token: 0x0601495D RID: 84317 RVA: 0x007F6689 File Offset: 0x007F4889
		public override SPRequestThrottleLevel ThrottleLevel
		{
			get
			{
				return this.m_ThrottleLevel;
			}
		}

		// Token: 0x0601495E RID: 84318 RVA: 0x007F6694 File Offset: 0x007F4894
		public SPHttpUserAgentAndMethodClassifier(string userAgent, string httpMethod, SPHttpUserAgentAndMethodClassifier.MatchSettings matchFlag, SPRequestThrottleLevel throttleLevel)
		{
			this.m_UserAgent = ((userAgent == null) ? string.Empty : userAgent);
			this.m_Method = ((httpMethod == null) ? string.Empty : httpMethod);
			this.m_MatchSetting = matchFlag;
			this.m_ThrottleLevel = throttleLevel;
		}

		// Token: 0x0601495F RID: 84319 RVA: 0x007F66FD File Offset: 0x007F48FD
		public SPHttpUserAgentAndMethodClassifier()
		{
		}

		// Token: 0x06014960 RID: 84320 RVA: 0x007F672A File Offset: 0x007F492A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Match(HttpRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request is null");
			}
			return this.Match(new SPHttpRequest(request));
		}

		// Token: 0x06014961 RID: 84321 RVA: 0x007F6748 File Offset: 0x007F4948
		internal bool Match(ISPHttpRequest request)
		{
			bool flag = false;
			if (request != null)
			{
				bool flag2 = true;
				bool flag3 = true;
				bool flag4 = true;
				if ((this.m_MatchSetting & SPHttpUserAgentAndMethodClassifier.MatchSettings.HttpMethodMatch) > (SPHttpUserAgentAndMethodClassifier.MatchSettings)0)
				{
					flag2 = request.HttpMethod != null && SPUtilityInternal.StsCompareStrings(this.m_Method, request.HttpMethod);
				}
				if ((this.m_MatchSetting & SPHttpUserAgentAndMethodClassifier.MatchSettings.UserAgentMatch) > (SPHttpUserAgentAndMethodClassifier.MatchSettings)0)
				{
					flag3 = request.UserAgent != null && SPUtilityInternal.StsCompareStrings(this.m_UserAgent, request.UserAgent);
				}
				if ((this.m_MatchSetting & SPHttpUserAgentAndMethodClassifier.MatchSettings.UserAgentStartWith) > (SPHttpUserAgentAndMethodClassifier.MatchSettings)0)
				{
					flag4 = request.UserAgent != null && request.UserAgent.StartsWith(this.m_UserAgent, StringComparison.OrdinalIgnoreCase);
				}
				flag = flag2 && flag3 && flag4;
			}
			return flag;
		}

		// Token: 0x06014962 RID: 84322 RVA: 0x007F67EC File Offset: 0x007F49EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			bool flag = false;
			if (obj is SPHttpUserAgentAndMethodClassifier)
			{
				SPHttpUserAgentAndMethodClassifier sphttpUserAgentAndMethodClassifier = (SPHttpUserAgentAndMethodClassifier)obj;
				bool flag2 = SPUtilityInternal.StsCompareStrings(this.UserAgent, sphttpUserAgentAndMethodClassifier.UserAgent);
				bool flag3 = SPUtilityInternal.StsCompareStrings(this.HttpMethod, sphttpUserAgentAndMethodClassifier.HttpMethod);
				bool flag4 = this.MatchSetting.Equals(sphttpUserAgentAndMethodClassifier.MatchSetting);
				flag = flag2 && flag3 && flag4;
			}
			return flag;
		}

		// Token: 0x06014963 RID: 84323 RVA: 0x007F6860 File Offset: 0x007F4A60
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			string text = this.m_UserAgent + this.m_Method + this.m_MatchSetting.ToString();
			return text.GetHashCode();
		}

		// Token: 0x06014964 RID: 84324 RVA: 0x007F6898 File Offset: 0x007F4A98
		internal static List<SPRequestThrottleClassifier> CreateDefaultClassifiers()
		{
			return new List<SPRequestThrottleClassifier>
			{
				new SPSearchCrawlingRequestClassifier(SPRequestThrottleLevel.FirstStage)
			};
		}

		// Token: 0x06014965 RID: 84325 RVA: 0x007F68BC File Offset: 0x007F4ABC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(this.m_Method))
			{
				stringBuilder.Append("Http Method:");
				stringBuilder.Append(this.m_Method);
				stringBuilder.Append("\t");
			}
			if (!string.IsNullOrEmpty(this.m_UserAgent))
			{
				stringBuilder.Append("User Agent:");
				stringBuilder.Append(this.m_UserAgent);
				stringBuilder.Append("\t");
			}
			stringBuilder.Append(this.m_MatchSetting.ToString());
			stringBuilder.Append("\t");
			stringBuilder.Append(this.m_ThrottleLevel.ToString());
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0400D6FA RID: 55034
		[Persisted]
		private string m_UserAgent = string.Empty;

		// Token: 0x0400D6FB RID: 55035
		[Persisted]
		private string m_Method = string.Empty;

		// Token: 0x0400D6FC RID: 55036
		[Persisted]
		private SPHttpUserAgentAndMethodClassifier.MatchSettings m_MatchSetting = SPHttpUserAgentAndMethodClassifier.MatchSettings.UserAgentMatch | SPHttpUserAgentAndMethodClassifier.MatchSettings.HttpMethodMatch;

		// Token: 0x0400D6FD RID: 55037
		[Persisted]
		private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.Never;

		// Token: 0x020020C3 RID: 8387
		[Flags]
		public enum MatchSettings
		{
			// Token: 0x0400D6FF RID: 55039
			UserAgentMatch = 1,
			// Token: 0x0400D700 RID: 55040
			HttpMethodMatch = 2,
			// Token: 0x0400D701 RID: 55041
			UserAgentStartWith = 4
		}
	}
}
