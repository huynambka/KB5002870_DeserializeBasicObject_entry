using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DF8 RID: 7672
	[Serializable]
	public class SPResourceThrottlingThresholds : SPAutoSerializingObject
	{
		// Token: 0x06012F09 RID: 77577 RVA: 0x007491DD File Offset: 0x007473DD
		public SPResourceThrottlingThresholds()
		{
		}

		// Token: 0x06012F0A RID: 77578 RVA: 0x007491E5 File Offset: 0x007473E5
		public SPResourceThrottlingThresholds(int warningThreshold, int throttlingThreshold)
		{
			this.WarningThreshold = warningThreshold;
			this.ThrottlingThreshold = throttlingThreshold;
		}

		// Token: 0x17005B56 RID: 23382
		// (get) Token: 0x06012F0B RID: 77579 RVA: 0x007491FB File Offset: 0x007473FB
		// (set) Token: 0x06012F0C RID: 77580 RVA: 0x00749203 File Offset: 0x00747403
		public int WarningThreshold
		{
			get
			{
				return this.m_WarningThreshold;
			}
			set
			{
				this.m_WarningThreshold = value;
			}
		}

		// Token: 0x17005B57 RID: 23383
		// (get) Token: 0x06012F0D RID: 77581 RVA: 0x0074920C File Offset: 0x0074740C
		// (set) Token: 0x06012F0E RID: 77582 RVA: 0x00749214 File Offset: 0x00747414
		public int ThrottlingThreshold
		{
			get
			{
				return this.m_ThrottlingThreshold;
			}
			set
			{
				this.m_ThrottlingThreshold = value;
			}
		}

		// Token: 0x0400C670 RID: 50800
		[Persisted]
		private int m_WarningThreshold;

		// Token: 0x0400C671 RID: 50801
		[Persisted]
		private int m_ThrottlingThreshold;
	}
}
