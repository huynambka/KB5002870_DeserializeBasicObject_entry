using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B1D RID: 2845
	[Guid("09927821-C61A-45E8-AF8A-E214B0F323F1")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPThrottlingRule : SPRequestManagementRule
	{
		// Token: 0x1700238B RID: 9099
		// (get) Token: 0x06007A17 RID: 31255 RVA: 0x003857C3 File Offset: 0x003839C3
		// (set) Token: 0x06007A18 RID: 31256 RVA: 0x003857CB File Offset: 0x003839CB
		public int Threshold
		{
			get
			{
				return this.m_Threshold;
			}
			set
			{
				if (value < 0 || value > 10)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_Threshold = value;
			}
		}

		// Token: 0x06007A19 RID: 31257 RVA: 0x003857E8 File Offset: 0x003839E8
		public SPThrottlingRule()
		{
		}

		// Token: 0x06007A1A RID: 31258 RVA: 0x003857F0 File Offset: 0x003839F0
		public SPThrottlingRule(string displayName)
			: base(displayName)
		{
		}

		// Token: 0x04004547 RID: 17735
		[NonSerialized]
		internal const int c_MinThreshold = 0;

		// Token: 0x04004548 RID: 17736
		[NonSerialized]
		internal const int c_MaxThreshold = 10;

		// Token: 0x04004549 RID: 17737
		private int m_Threshold;
	}
}
