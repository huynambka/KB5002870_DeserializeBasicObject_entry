using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F01 RID: 12033
	internal abstract class SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1BF RID: 119231 RVA: 0x009F7833 File Offset: 0x009F5A33
		internal SPEditorPartPropertySyncChangesEventArgs()
		{
		}

		// Token: 0x17009665 RID: 38501
		// (get) Token: 0x0601D1C0 RID: 119232 RVA: 0x009F783B File Offset: 0x009F5A3B
		// (set) Token: 0x0601D1C1 RID: 119233 RVA: 0x009F7843 File Offset: 0x009F5A43
		public bool Enabled
		{
			get
			{
				return this.m_enabled;
			}
			set
			{
				this.m_enabled = value;
			}
		}

		// Token: 0x17009666 RID: 38502
		// (get) Token: 0x0601D1C2 RID: 119234
		// (set) Token: 0x0601D1C3 RID: 119235
		public abstract object Value { get; set; }

		// Token: 0x04018777 RID: 100215
		private bool m_enabled;
	}
}
