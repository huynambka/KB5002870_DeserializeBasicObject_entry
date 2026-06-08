using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.SiteHealth
{
	// Token: 0x02003090 RID: 12432
	[SubsetCallableType]
	[ClientCallableType(Name = "SiteHealthSummary", ServerTypeId = "9b6a775c-ee99-4df4-b251-3e004216d5b0")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPSiteHealthSummary
	{
		// Token: 0x17009ABB RID: 39611
		// (get) Token: 0x0601E172 RID: 123250 RVA: 0x00A67257 File Offset: 0x00A65457
		// (set) Token: 0x0601E173 RID: 123251 RVA: 0x00A6725F File Offset: 0x00A6545F
		public SPSite Site
		{
			get
			{
				return this.m_Site;
			}
			set
			{
				this.m_Site = value;
			}
		}

		// Token: 0x17009ABC RID: 39612
		// (get) Token: 0x0601E174 RID: 123252 RVA: 0x00A67268 File Offset: 0x00A65468
		[ClientCallableProperty]
		public List<SPSiteHealthResult> Results
		{
			get
			{
				return this.m_Results;
			}
		}

		// Token: 0x17009ABD RID: 39613
		// (get) Token: 0x0601E175 RID: 123253 RVA: 0x00A67270 File Offset: 0x00A65470
		[ClientCallableProperty]
		public int PassedCount
		{
			get
			{
				return this.m_PassedCount;
			}
		}

		// Token: 0x17009ABE RID: 39614
		// (get) Token: 0x0601E176 RID: 123254 RVA: 0x00A67278 File Offset: 0x00A65478
		[ClientCallableProperty]
		public int FailedWarningCount
		{
			get
			{
				return this.m_FailedWarningCount;
			}
		}

		// Token: 0x17009ABF RID: 39615
		// (get) Token: 0x0601E177 RID: 123255 RVA: 0x00A67280 File Offset: 0x00A65480
		[ClientCallableProperty]
		public int FailedErrorCount
		{
			get
			{
				return this.m_FailedErrorCount;
			}
		}

		// Token: 0x0601E178 RID: 123256 RVA: 0x00A67288 File Offset: 0x00A65488
		internal SPSiteHealthSummary(SPSite spSite, List<SPSiteHealthResult> results)
		{
			this.m_Site = spSite;
			this.m_Results = results;
			foreach (SPSiteHealthResult spsiteHealthResult in results)
			{
				this.IncrementCount(spsiteHealthResult);
			}
		}

		// Token: 0x0601E179 RID: 123257 RVA: 0x00A672EC File Offset: 0x00A654EC
		private void IncrementCount(SPSiteHealthResult result)
		{
			switch (result.Status)
			{
			case SPSiteHealthStatusType.Passed:
				this.m_PassedCount++;
				return;
			case SPSiteHealthStatusType.FailedWarning:
				this.m_FailedWarningCount++;
				return;
			case SPSiteHealthStatusType.FailedError:
				this.m_FailedErrorCount++;
				return;
			default:
				return;
			}
		}

		// Token: 0x040191EB RID: 102891
		private SPSite m_Site;

		// Token: 0x040191EC RID: 102892
		private List<SPSiteHealthResult> m_Results;

		// Token: 0x040191ED RID: 102893
		private int m_PassedCount;

		// Token: 0x040191EE RID: 102894
		private int m_FailedWarningCount;

		// Token: 0x040191EF RID: 102895
		private int m_FailedErrorCount;
	}
}
