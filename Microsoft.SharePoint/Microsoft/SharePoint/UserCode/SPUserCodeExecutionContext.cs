using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F54 RID: 8020
	[Serializable]
	public class SPUserCodeExecutionContext
	{
		// Token: 0x17005FA6 RID: 24486
		// (get) Token: 0x06013D61 RID: 81249 RVA: 0x007B0CB0 File Offset: 0x007AEEB0
		// (set) Token: 0x06013D62 RID: 81250 RVA: 0x007B0CB8 File Offset: 0x007AEEB8
		public Guid SolutionId
		{
			get
			{
				return this.solutionId;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.solutionId = value;
			}
		}

		// Token: 0x17005FA7 RID: 24487
		// (get) Token: 0x06013D63 RID: 81251 RVA: 0x007B0CC1 File Offset: 0x007AEEC1
		// (set) Token: 0x06013D64 RID: 81252 RVA: 0x007B0CC9 File Offset: 0x007AEEC9
		public string SolutionHash
		{
			get
			{
				return this.solutionHash;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.solutionHash = value;
			}
		}

		// Token: 0x17005FA8 RID: 24488
		// (get) Token: 0x06013D65 RID: 81253 RVA: 0x007B0CD2 File Offset: 0x007AEED2
		// (set) Token: 0x06013D66 RID: 81254 RVA: 0x007B0CDA File Offset: 0x007AEEDA
		public string SolutionValidatorsHash
		{
			get
			{
				return this.solutionValidatorsHash;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.solutionValidatorsHash = value;
			}
		}

		// Token: 0x17005FA9 RID: 24489
		// (get) Token: 0x06013D67 RID: 81255 RVA: 0x007B0CE3 File Offset: 0x007AEEE3
		// (set) Token: 0x06013D68 RID: 81256 RVA: 0x007B0CEB File Offset: 0x007AEEEB
		public string SolutionValidationErrorUrl
		{
			get
			{
				return this.solutionValidationErrorUrl;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.solutionValidationErrorUrl = value;
			}
		}

		// Token: 0x17005FAA RID: 24490
		// (get) Token: 0x06013D69 RID: 81257 RVA: 0x007B0CF4 File Offset: 0x007AEEF4
		// (set) Token: 0x06013D6A RID: 81258 RVA: 0x007B0CFC File Offset: 0x007AEEFC
		public string SolutionValidationErrorMessage
		{
			get
			{
				return this.solutionValidationErrorMessage;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.solutionValidationErrorMessage = value;
			}
		}

		// Token: 0x17005FAB RID: 24491
		// (get) Token: 0x06013D6B RID: 81259 RVA: 0x007B0D05 File Offset: 0x007AEF05
		// (set) Token: 0x06013D6C RID: 81260 RVA: 0x007B0D0D File Offset: 0x007AEF0D
		public string ProxyOperationAssemblyName
		{
			get
			{
				return this.proxyAssemblyName;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.proxyAssemblyName = value;
			}
		}

		// Token: 0x17005FAC RID: 24492
		// (get) Token: 0x06013D6D RID: 81261 RVA: 0x007B0D16 File Offset: 0x007AEF16
		// (set) Token: 0x06013D6E RID: 81262 RVA: 0x007B0D1E File Offset: 0x007AEF1E
		public string ProxyOperationTypeName
		{
			get
			{
				return this.proxyTypeName;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.proxyTypeName = value;
			}
		}

		// Token: 0x17005FAD RID: 24493
		// (get) Token: 0x06013D6F RID: 81263 RVA: 0x007B0D27 File Offset: 0x007AEF27
		// (set) Token: 0x06013D70 RID: 81264 RVA: 0x007B0D2F File Offset: 0x007AEF2F
		internal double? ResourceValue
		{
			get
			{
				return this.resourceValue;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.resourceValue = value;
			}
		}

		// Token: 0x17005FAE RID: 24494
		// (get) Token: 0x06013D71 RID: 81265 RVA: 0x007B0D38 File Offset: 0x007AEF38
		// (set) Token: 0x06013D72 RID: 81266 RVA: 0x007B0D40 File Offset: 0x007AEF40
		internal string HttpRequestMethod { get; set; }

		// Token: 0x17005FAF RID: 24495
		// (get) Token: 0x06013D73 RID: 81267 RVA: 0x007B0D49 File Offset: 0x007AEF49
		// (set) Token: 0x06013D74 RID: 81268 RVA: 0x007B0D51 File Offset: 0x007AEF51
		internal string HttpFormDigest { get; set; }

		// Token: 0x17005FB0 RID: 24496
		// (get) Token: 0x06013D75 RID: 81269 RVA: 0x007B0D5A File Offset: 0x007AEF5A
		// (set) Token: 0x06013D76 RID: 81270 RVA: 0x007B0D62 File Offset: 0x007AEF62
		internal uint HttpRequestFlags { get; set; }

		// Token: 0x17005FB1 RID: 24497
		// (get) Token: 0x06013D77 RID: 81271 RVA: 0x007B0D6B File Offset: 0x007AEF6B
		// (set) Token: 0x06013D78 RID: 81272 RVA: 0x007B0D73 File Offset: 0x007AEF73
		internal bool? ResourceQuotaExceeded
		{
			get
			{
				return this.resourceQuotaExceeded;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.resourceQuotaExceeded = value;
			}
		}

		// Token: 0x17005FB2 RID: 24498
		// (get) Token: 0x06013D79 RID: 81273 RVA: 0x007B0D7C File Offset: 0x007AEF7C
		// (set) Token: 0x06013D7A RID: 81274 RVA: 0x007B0D84 File Offset: 0x007AEF84
		internal string CurrentCulture
		{
			get
			{
				return this.currentCulture;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.currentCulture = value;
			}
		}

		// Token: 0x17005FB3 RID: 24499
		// (get) Token: 0x06013D7B RID: 81275 RVA: 0x007B0D8D File Offset: 0x007AEF8D
		// (set) Token: 0x06013D7C RID: 81276 RVA: 0x007B0D95 File Offset: 0x007AEF95
		internal string CurrentUICulture
		{
			get
			{
				return this.currentUICulture;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.currentUICulture = value;
			}
		}

		// Token: 0x17005FB4 RID: 24500
		// (get) Token: 0x06013D7D RID: 81277 RVA: 0x007B0D9E File Offset: 0x007AEF9E
		// (set) Token: 0x06013D7E RID: 81278 RVA: 0x007B0DA6 File Offset: 0x007AEFA6
		internal Guid CorrelationId
		{
			get
			{
				return this.executingCorrelationId;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.executingCorrelationId = value;
			}
		}

		// Token: 0x17005FB5 RID: 24501
		// (get) Token: 0x06013D7F RID: 81279 RVA: 0x007B0DAF File Offset: 0x007AEFAF
		// (set) Token: 0x06013D80 RID: 81280 RVA: 0x007B0DB7 File Offset: 0x007AEFB7
		internal Guid SiteSubscriptionId
		{
			get
			{
				return this.siteSubscriptionId;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.siteSubscriptionId = value;
			}
		}

		// Token: 0x17005FB6 RID: 24502
		// (get) Token: 0x06013D81 RID: 81281 RVA: 0x007B0DC0 File Offset: 0x007AEFC0
		// (set) Token: 0x06013D82 RID: 81282 RVA: 0x007B0DC8 File Offset: 0x007AEFC8
		internal int RequestId
		{
			get
			{
				return this.executingRequestId;
			}
			[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
			set
			{
				this.executingRequestId = value;
			}
		}

		// Token: 0x0400CF8B RID: 53131
		private Guid solutionId = Guid.Empty;

		// Token: 0x0400CF8C RID: 53132
		private string solutionHash;

		// Token: 0x0400CF8D RID: 53133
		private string solutionValidatorsHash;

		// Token: 0x0400CF8E RID: 53134
		private string solutionValidationErrorUrl;

		// Token: 0x0400CF8F RID: 53135
		private string solutionValidationErrorMessage;

		// Token: 0x0400CF90 RID: 53136
		private string proxyAssemblyName;

		// Token: 0x0400CF91 RID: 53137
		private string proxyTypeName;

		// Token: 0x0400CF92 RID: 53138
		private double? resourceValue = null;

		// Token: 0x0400CF93 RID: 53139
		private bool? resourceQuotaExceeded = null;

		// Token: 0x0400CF94 RID: 53140
		private string currentCulture;

		// Token: 0x0400CF95 RID: 53141
		private string currentUICulture;

		// Token: 0x0400CF96 RID: 53142
		private Guid executingCorrelationId = Guid.Empty;

		// Token: 0x0400CF97 RID: 53143
		private Guid siteSubscriptionId = Guid.Empty;

		// Token: 0x0400CF98 RID: 53144
		private int executingRequestId;
	}
}
