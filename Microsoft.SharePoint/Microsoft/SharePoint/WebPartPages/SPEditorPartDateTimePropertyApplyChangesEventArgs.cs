using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0A RID: 12042
	internal sealed class SPEditorPartDateTimePropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1E3 RID: 119267 RVA: 0x009F7986 File Offset: 0x009F5B86
		internal SPEditorPartDateTimePropertyApplyChangesEventArgs(DateTime value)
		{
			this.m_value = value;
		}

		// Token: 0x17009676 RID: 38518
		// (get) Token: 0x0601D1E4 RID: 119268 RVA: 0x009F7995 File Offset: 0x009F5B95
		public override object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17009677 RID: 38519
		// (get) Token: 0x0601D1E5 RID: 119269 RVA: 0x009F79A2 File Offset: 0x009F5BA2
		public DateTime DateTimeValue
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0401877F RID: 100223
		private DateTime m_value;
	}
}
