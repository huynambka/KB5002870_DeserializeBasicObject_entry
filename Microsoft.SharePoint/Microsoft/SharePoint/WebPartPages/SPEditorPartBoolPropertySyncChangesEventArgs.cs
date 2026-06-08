using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F05 RID: 12037
	internal sealed class SPEditorPartBoolPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1CE RID: 119246 RVA: 0x009F78A2 File Offset: 0x009F5AA2
		internal SPEditorPartBoolPropertySyncChangesEventArgs()
		{
		}

		// Token: 0x1700966C RID: 38508
		// (get) Token: 0x0601D1CF RID: 119247 RVA: 0x009F78AA File Offset: 0x009F5AAA
		// (set) Token: 0x0601D1D0 RID: 119248 RVA: 0x009F78B7 File Offset: 0x009F5AB7
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.BooleanValue = (bool)value;
			}
		}

		// Token: 0x1700966D RID: 38509
		// (get) Token: 0x0601D1D1 RID: 119249 RVA: 0x009F78C5 File Offset: 0x009F5AC5
		// (set) Token: 0x0601D1D2 RID: 119250 RVA: 0x009F78CD File Offset: 0x009F5ACD
		public bool BooleanValue
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.m_value = value;
			}
		}

		// Token: 0x0401877A RID: 100218
		private bool m_value;
	}
}
