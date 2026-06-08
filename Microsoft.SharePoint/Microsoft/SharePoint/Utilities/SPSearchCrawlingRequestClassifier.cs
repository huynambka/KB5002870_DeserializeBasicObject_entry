using System;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020C4 RID: 8388
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSearchCrawlingRequestClassifier : SPRequestThrottleClassifier
	{
		// Token: 0x06014966 RID: 84326 RVA: 0x007F697F File Offset: 0x007F4B7F
		public SPSearchCrawlingRequestClassifier(SPRequestThrottleLevel throttleLevel)
		{
			this.m_ThrottleLevel = throttleLevel;
		}

		// Token: 0x06014967 RID: 84327 RVA: 0x007F6996 File Offset: 0x007F4B96
		public SPSearchCrawlingRequestClassifier()
		{
		}

		// Token: 0x17006290 RID: 25232
		// (get) Token: 0x06014968 RID: 84328 RVA: 0x007F69A6 File Offset: 0x007F4BA6
		public override SPRequestThrottleLevel ThrottleLevel
		{
			get
			{
				return this.m_ThrottleLevel;
			}
		}

		// Token: 0x06014969 RID: 84329 RVA: 0x007F69B0 File Offset: 0x007F4BB0
		public override bool Match(HttpRequest request)
		{
			bool flag = false;
			if (request != null)
			{
				SPHttpRequest sphttpRequest = new SPHttpRequest(request);
				flag = this.Match(sphttpRequest);
			}
			return flag;
		}

		// Token: 0x0601496A RID: 84330 RVA: 0x007F69D2 File Offset: 0x007F4BD2
		internal bool Match(ISPHttpRequest request)
		{
			return SPSearchCrawlingRequestClassifier.IsSiteDataServiceRequest(request) || SPSearchCrawlingRequestClassifier.IsMSSearchRobotRequest(request);
		}

		// Token: 0x0601496B RID: 84331 RVA: 0x007F69E4 File Offset: 0x007F4BE4
		internal static bool IsSiteDataServiceRequest(ISPHttpRequest request)
		{
			return !string.IsNullOrEmpty(request.Url) && request.Url.IndexOf("sitedata.asmx", StringComparison.OrdinalIgnoreCase) != -1;
		}

		// Token: 0x0601496C RID: 84332 RVA: 0x007F6A0C File Offset: 0x007F4C0C
		internal static bool IsMSSearchRobotRequest(ISPHttpRequest request)
		{
			return !string.IsNullOrEmpty(request.UserAgent) && request.UserAgent.IndexOf("ms+search+6.0+robot", StringComparison.OrdinalIgnoreCase) != -1;
		}

		// Token: 0x0601496D RID: 84333 RVA: 0x007F6A34 File Offset: 0x007F4C34
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object obj)
		{
			SPSearchCrawlingRequestClassifier spsearchCrawlingRequestClassifier = obj as SPSearchCrawlingRequestClassifier;
			return spsearchCrawlingRequestClassifier != null && this.m_ThrottleLevel == spsearchCrawlingRequestClassifier.ThrottleLevel;
		}

		// Token: 0x0601496E RID: 84334 RVA: 0x007F6A5B File Offset: 0x007F4C5B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x0601496F RID: 84335 RVA: 0x007F6A68 File Offset: 0x007F4C68
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SPSearchCrawlingRequestClassifier\t");
			stringBuilder.Append(this.m_ThrottleLevel.ToString());
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x0400D702 RID: 55042
		[Persisted]
		private SPRequestThrottleLevel m_ThrottleLevel = SPRequestThrottleLevel.FirstStage;
	}
}
