using System;
using System.Collections.Generic;
using Cil;
using Cil.Config;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020AC RID: 8364
	internal class KillSwitchConfiguration : IConfiguration
	{
		// Token: 0x0601489D RID: 84125 RVA: 0x007F3E6C File Offset: 0x007F206C
		public KillSwitchConfiguration(Guid killSwitch, string lastModifiedDate, string label)
		{
			this.killSwitch = killSwitch;
			this.lastModifiedDate = lastModifiedDate;
			this.label = label;
		}

		// Token: 0x0601489E RID: 84126 RVA: 0x007F3E89 File Offset: 0x007F2089
		public ShouldLogDecision ShouldLogEvent(LoggableEvent e)
		{
			if (SPKillSwitch.IsActivated(this.killSwitch, this.lastModifiedDate, this.label))
			{
				return ShouldLogDecision.No;
			}
			return ShouldLogDecision.NoPreference;
		}

		// Token: 0x0601489F RID: 84127 RVA: 0x007F3EA7 File Offset: 0x007F20A7
		public IEnumerable<IEventSink> SinksForEvent(LoggableEvent e)
		{
			return null;
		}

		// Token: 0x0400D69F RID: 54943
		private readonly Guid killSwitch;

		// Token: 0x0400D6A0 RID: 54944
		private readonly string lastModifiedDate;

		// Token: 0x0400D6A1 RID: 54945
		private readonly string label;
	}
}
