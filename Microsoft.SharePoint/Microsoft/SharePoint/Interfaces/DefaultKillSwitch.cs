using System;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Interfaces
{
	// Token: 0x02001BC3 RID: 7107
	internal class DefaultKillSwitch : IKillSwitch
	{
		// Token: 0x06011A0D RID: 72205 RVA: 0x006D4F47 File Offset: 0x006D3147
		public DefaultKillSwitch(Guid guid, string date, string label)
		{
			this.guid = guid;
			this.date = date;
			this.label = label;
		}

		// Token: 0x06011A0E RID: 72206 RVA: 0x006D4F64 File Offset: 0x006D3164
		public virtual bool IsActivated()
		{
			return SPKillSwitch.IsActivated(this.guid, this.date, this.label);
		}

		// Token: 0x0400B963 RID: 47459
		private Guid guid;

		// Token: 0x0400B964 RID: 47460
		private string date;

		// Token: 0x0400B965 RID: 47461
		private string label;
	}
}
