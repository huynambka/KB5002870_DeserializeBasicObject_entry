using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022FA RID: 8954
	internal class ListViewRibbonTabInfo
	{
		// Token: 0x170068E7 RID: 26855
		// (get) Token: 0x06015FCA RID: 90058 RVA: 0x00868E12 File Offset: 0x00867012
		public List<string> ContextualGroupIds
		{
			get
			{
				return this.m_contextualGroupIds;
			}
		}

		// Token: 0x170068E8 RID: 26856
		// (get) Token: 0x06015FCB RID: 90059 RVA: 0x00868E1A File Offset: 0x0086701A
		public List<string> ContextualGroupCommands
		{
			get
			{
				return this.m_contextualGroupCommands;
			}
		}

		// Token: 0x170068E9 RID: 26857
		// (get) Token: 0x06015FCC RID: 90060 RVA: 0x00868E22 File Offset: 0x00867022
		public List<string> TabIds
		{
			get
			{
				return this.m_tabIds;
			}
		}

		// Token: 0x170068EA RID: 26858
		// (get) Token: 0x06015FCD RID: 90061 RVA: 0x00868E2A File Offset: 0x0086702A
		// (set) Token: 0x06015FCE RID: 90062 RVA: 0x00868E32 File Offset: 0x00867032
		public string InitialTabId { get; set; }

		// Token: 0x0400E167 RID: 57703
		private List<string> m_contextualGroupIds = new List<string>();

		// Token: 0x0400E168 RID: 57704
		private List<string> m_tabIds = new List<string>();

		// Token: 0x0400E169 RID: 57705
		private List<string> m_contextualGroupCommands = new List<string>();
	}
}
