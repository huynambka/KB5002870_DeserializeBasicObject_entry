using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A13 RID: 2579
	internal sealed class SPResourceTrackingRuleValue : SPAutoSerializingObject
	{
		// Token: 0x06006C1B RID: 27675 RVA: 0x0032E237 File Offset: 0x0032C437
		public SPResourceTrackingRuleValue()
		{
		}

		// Token: 0x06006C1C RID: 27676 RVA: 0x0032E23F File Offset: 0x0032C43F
		internal SPResourceTrackingRuleValue(int throttlingLimit, int loggingLimit, Dictionary<string, SPResourceThrottlingThresholds> customThrottlingLimits = null)
		{
			this.m_throttlingLimit = throttlingLimit;
			this.m_loggingLimit = loggingLimit;
			this.m_CustomThrottlingLimits = customThrottlingLimits;
		}

		// Token: 0x17001EA7 RID: 7847
		// (get) Token: 0x06006C1D RID: 27677 RVA: 0x0032E25C File Offset: 0x0032C45C
		internal int ThrottlingLimit
		{
			get
			{
				return this.m_throttlingLimit;
			}
		}

		// Token: 0x17001EA8 RID: 7848
		// (get) Token: 0x06006C1E RID: 27678 RVA: 0x0032E264 File Offset: 0x0032C464
		internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits
		{
			get
			{
				return this.m_CustomThrottlingLimits;
			}
		}

		// Token: 0x17001EA9 RID: 7849
		// (get) Token: 0x06006C1F RID: 27679 RVA: 0x0032E26C File Offset: 0x0032C46C
		internal int LoggingLimit
		{
			get
			{
				return this.m_loggingLimit;
			}
		}

		// Token: 0x04003F91 RID: 16273
		[Persisted]
		private int m_throttlingLimit;

		// Token: 0x04003F92 RID: 16274
		[Persisted]
		private int m_loggingLimit;

		// Token: 0x04003F93 RID: 16275
		[Persisted]
		private Dictionary<string, SPResourceThrottlingThresholds> m_CustomThrottlingLimits;
	}
}
