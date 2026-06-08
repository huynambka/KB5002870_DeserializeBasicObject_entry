using System;
using System.Collections.Generic;
using Cil;
using Cil.Config;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B5 RID: 8373
	internal class SiphonSinkConfiguration : IConfiguration
	{
		// Token: 0x060148FC RID: 84220 RVA: 0x007F50FC File Offset: 0x007F32FC
		public SiphonSinkConfiguration(IConfiguration configurationToCheck = null)
		{
			this.configurationToCheck = configurationToCheck;
		}

		// Token: 0x060148FD RID: 84221 RVA: 0x007F510B File Offset: 0x007F330B
		public ShouldLogDecision ShouldLogEvent(LoggableEvent e)
		{
			return ShouldLogDecision.NoPreference;
		}

		// Token: 0x060148FE RID: 84222 RVA: 0x007F510E File Offset: 0x007F330E
		public IEnumerable<IEventSink> SinksForEvent(LoggableEvent e)
		{
			return null;
		}

		// Token: 0x0400D6DF RID: 55007
		private readonly IConfiguration configurationToCheck;
	}
}
