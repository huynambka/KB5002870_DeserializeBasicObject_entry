using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F09 RID: 12041
	internal sealed class SPEditorPartDateTimePropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1DE RID: 119262 RVA: 0x009F7952 File Offset: 0x009F5B52
		internal SPEditorPartDateTimePropertySyncChangesEventArgs()
		{
		}

		// Token: 0x17009674 RID: 38516
		// (get) Token: 0x0601D1DF RID: 119263 RVA: 0x009F795A File Offset: 0x009F5B5A
		// (set) Token: 0x0601D1E0 RID: 119264 RVA: 0x009F7967 File Offset: 0x009F5B67
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.DateTimeValue = (DateTime)value;
			}
		}

		// Token: 0x17009675 RID: 38517
		// (get) Token: 0x0601D1E1 RID: 119265 RVA: 0x009F7975 File Offset: 0x009F5B75
		// (set) Token: 0x0601D1E2 RID: 119266 RVA: 0x009F797D File Offset: 0x009F5B7D
		public DateTime DateTimeValue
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

		// Token: 0x0401877E RID: 100222
		private DateTime m_value;
	}
}
