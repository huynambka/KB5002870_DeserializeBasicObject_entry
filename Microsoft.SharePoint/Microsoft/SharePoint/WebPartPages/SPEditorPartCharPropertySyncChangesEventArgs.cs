using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F07 RID: 12039
	internal sealed class SPEditorPartCharPropertySyncChangesEventArgs : SPEditorPartPropertySyncChangesEventArgs
	{
		// Token: 0x0601D1D6 RID: 119254 RVA: 0x009F78FA File Offset: 0x009F5AFA
		internal SPEditorPartCharPropertySyncChangesEventArgs()
		{
		}

		// Token: 0x17009670 RID: 38512
		// (get) Token: 0x0601D1D7 RID: 119255 RVA: 0x009F7902 File Offset: 0x009F5B02
		// (set) Token: 0x0601D1D8 RID: 119256 RVA: 0x009F790F File Offset: 0x009F5B0F
		public override object Value
		{
			get
			{
				return this.m_value;
			}
			set
			{
				this.CharValue = (char)value;
			}
		}

		// Token: 0x17009671 RID: 38513
		// (get) Token: 0x0601D1D9 RID: 119257 RVA: 0x009F791D File Offset: 0x009F5B1D
		// (set) Token: 0x0601D1DA RID: 119258 RVA: 0x009F7925 File Offset: 0x009F5B25
		public char CharValue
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

		// Token: 0x0401877C RID: 100220
		private char m_value;
	}
}
