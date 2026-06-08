using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F04 RID: 12036
	internal sealed class SPEditorPartStringPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1CB RID: 119243 RVA: 0x009F7883 File Offset: 0x009F5A83
		internal SPEditorPartStringPropertyApplyChangesEventArgs(string value)
		{
			this.m_value = value;
		}

		// Token: 0x1700966A RID: 38506
		// (get) Token: 0x0601D1CC RID: 119244 RVA: 0x009F7892 File Offset: 0x009F5A92
		public override object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x1700966B RID: 38507
		// (get) Token: 0x0601D1CD RID: 119245 RVA: 0x009F789A File Offset: 0x009F5A9A
		public string StringValue
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x04018779 RID: 100217
		private string m_value;
	}
}
