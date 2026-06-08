using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F03 RID: 12035
	internal sealed class SPEditorPartStringPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1C6 RID: 119238 RVA: 0x009F7854 File Offset: 0x009F5A54
		internal SPEditorPartStringPropertySyncChangesEventArgs()
		{
		}

		// Token: 0x17009668 RID: 38504
		// (get) Token: 0x0601D1C7 RID: 119239 RVA: 0x009F785C File Offset: 0x009F5A5C
		// (set) Token: 0x0601D1C8 RID: 119240 RVA: 0x009F7864 File Offset: 0x009F5A64
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.StringValue = (string)value;
			}
		}

		// Token: 0x17009669 RID: 38505
		// (get) Token: 0x0601D1C9 RID: 119241 RVA: 0x009F7872 File Offset: 0x009F5A72
		// (set) Token: 0x0601D1CA RID: 119242 RVA: 0x009F787A File Offset: 0x009F5A7A
		public string StringValue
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

		// Token: 0x04018778 RID: 100216
		private string m_value;
	}
}
