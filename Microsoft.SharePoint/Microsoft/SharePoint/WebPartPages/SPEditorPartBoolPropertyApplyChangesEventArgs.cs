using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F06 RID: 12038
	internal sealed class SPEditorPartBoolPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1D3 RID: 119251 RVA: 0x009F78D6 File Offset: 0x009F5AD6
		internal SPEditorPartBoolPropertyApplyChangesEventArgs(bool value)
		{
			this.m_value = value;
		}

		// Token: 0x1700966E RID: 38510
		// (get) Token: 0x0601D1D4 RID: 119252 RVA: 0x009F78E5 File Offset: 0x009F5AE5
		public override object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x1700966F RID: 38511
		// (get) Token: 0x0601D1D5 RID: 119253 RVA: 0x009F78F2 File Offset: 0x009F5AF2
		public bool BooleanValue
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0401877B RID: 100219
		private bool m_value;
	}
}
