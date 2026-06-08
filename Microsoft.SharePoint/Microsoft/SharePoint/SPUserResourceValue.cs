using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020015FC RID: 5628
	internal struct SPUserResourceValue
	{
		// Token: 0x0600E52F RID: 58671 RVA: 0x005A05CC File Offset: 0x0059E7CC
		public SPUserResourceValue(string value, bool changed, bool dirty)
		{
			this.Value = value;
			this.Changed = changed;
			this.Dirty = dirty;
		}

		// Token: 0x04009044 RID: 36932
		public string Value;

		// Token: 0x04009045 RID: 36933
		public bool Changed;

		// Token: 0x04009046 RID: 36934
		public bool Dirty;
	}
}
