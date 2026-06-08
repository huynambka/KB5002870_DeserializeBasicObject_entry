using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F08 RID: 12040
	internal sealed class SPEditorPartCharPropertyApplyChangesEventArgs : SPEditorPartPropertyApplyChangesEventArgs
	{
		// Token: 0x0601D1DB RID: 119259 RVA: 0x009F792E File Offset: 0x009F5B2E
		internal SPEditorPartCharPropertyApplyChangesEventArgs(char value)
		{
			this.m_value = value;
		}

		// Token: 0x17009672 RID: 38514
		// (get) Token: 0x0601D1DC RID: 119260 RVA: 0x009F793D File Offset: 0x009F5B3D
		public override object Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x17009673 RID: 38515
		// (get) Token: 0x0601D1DD RID: 119261 RVA: 0x009F794A File Offset: 0x009F5B4A
		public char CharValue
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0401877D RID: 100221
		private char m_value;
	}
}
