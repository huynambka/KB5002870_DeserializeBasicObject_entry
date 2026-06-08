using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F0C RID: 12044
	internal sealed class SPEditorPartNumericPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1E9 RID: 119273 RVA: 0x009F7A17 File Offset: 0x009F5C17
		internal SPEditorPartNumericPropertyApplyChangesEventArgs(object value)
		{
			this.m_value = value;
		}

		// Token: 0x17009679 RID: 38521
		// (get) Token: 0x0601D1EA RID: 119274 RVA: 0x009F7A26 File Offset: 0x009F5C26
		public override object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x04018781 RID: 100225
		private object m_value;
	}
}
