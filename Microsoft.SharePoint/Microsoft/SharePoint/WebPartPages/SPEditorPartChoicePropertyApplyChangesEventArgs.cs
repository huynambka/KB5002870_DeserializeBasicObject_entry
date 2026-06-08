using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0E RID: 12046
	internal sealed class SPEditorPartChoicePropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1F0 RID: 119280 RVA: 0x009F7A62 File Offset: 0x009F5C62
		internal SPEditorPartChoicePropertyApplyChangesEventArgs(int selectedIndex)
		{
			this.m_selectedIndex = selectedIndex;
		}

		// Token: 0x1700967C RID: 38524
		// (get) Token: 0x0601D1F1 RID: 119281 RVA: 0x009F7A71 File Offset: 0x009F5C71
		public override object Value
		{
			get
			{
				return this.m_selectedIndex;
			}
		}

		// Token: 0x1700967D RID: 38525
		// (get) Token: 0x0601D1F2 RID: 119282 RVA: 0x009F7A7E File Offset: 0x009F5C7E
		public int SelectedIndex
		{
			get
			{
				return this.m_selectedIndex;
			}
		}

		// Token: 0x04018783 RID: 100227
		private int m_selectedIndex;
	}
}
