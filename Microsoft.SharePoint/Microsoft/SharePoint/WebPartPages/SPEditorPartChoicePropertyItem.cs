using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EFF RID: 12031
	internal sealed class SPEditorPartChoicePropertyItem
	{
		// Token: 0x0601D1B9 RID: 119225 RVA: 0x009F77EB File Offset: 0x009F59EB
		public SPEditorPartChoicePropertyItem(string displayName, string value)
		{
			this.m_displayName = displayName;
			this.m_value = value;
		}

		// Token: 0x17009662 RID: 38498
		// (get) Token: 0x0601D1BA RID: 119226 RVA: 0x009F7801 File Offset: 0x009F5A01
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17009663 RID: 38499
		// (get) Token: 0x0601D1BB RID: 119227 RVA: 0x009F7809 File Offset: 0x009F5A09
		public string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x04018774 RID: 100212
		private string m_displayName;

		// Token: 0x04018775 RID: 100213
		private string m_value;
	}
}
