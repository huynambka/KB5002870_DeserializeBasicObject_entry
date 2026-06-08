using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0D RID: 12045
	internal sealed class SPEditorPartChoicePropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1EB RID: 119275 RVA: 0x009F7A2E File Offset: 0x009F5C2E
		internal SPEditorPartChoicePropertySyncChangesEventArgs()
		{
		}

		// Token: 0x1700967A RID: 38522
		// (get) Token: 0x0601D1EC RID: 119276 RVA: 0x009F7A36 File Offset: 0x009F5C36
		// (set) Token: 0x0601D1ED RID: 119277 RVA: 0x009F7A43 File Offset: 0x009F5C43
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.SelectedIndex = (int)value;
			}
		}

		// Token: 0x1700967B RID: 38523
		// (get) Token: 0x0601D1EE RID: 119278 RVA: 0x009F7A51 File Offset: 0x009F5C51
		// (set) Token: 0x0601D1EF RID: 119279 RVA: 0x009F7A59 File Offset: 0x009F5C59
		public int SelectedIndex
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

		// Token: 0x04018782 RID: 100226
		private int m_value;
	}
}
