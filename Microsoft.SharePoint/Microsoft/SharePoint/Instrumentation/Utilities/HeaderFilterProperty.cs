using System;

namespace Microsoft.SharePoint.Instrumentation.Utilities
{
	// Token: 0x02001BC1 RID: 7105
	internal class HeaderFilterProperty
	{
		// Token: 0x06011A07 RID: 72199 RVA: 0x006D4F0F File Offset: 0x006D310F
		internal HeaderFilterProperty(bool isPii, HeaderLoggingLevel loggingLevel)
		{
			this.IsPii = isPii;
			this.LoggingLevel = loggingLevel;
		}

		// Token: 0x1700562F RID: 22063
		// (get) Token: 0x06011A08 RID: 72200 RVA: 0x006D4F25 File Offset: 0x006D3125
		// (set) Token: 0x06011A09 RID: 72201 RVA: 0x006D4F2D File Offset: 0x006D312D
		internal bool IsPii { get; set; }

		// Token: 0x17005630 RID: 22064
		// (get) Token: 0x06011A0A RID: 72202 RVA: 0x006D4F36 File Offset: 0x006D3136
		// (set) Token: 0x06011A0B RID: 72203 RVA: 0x006D4F3E File Offset: 0x006D313E
		internal HeaderLoggingLevel LoggingLevel { get; set; }
	}
}
