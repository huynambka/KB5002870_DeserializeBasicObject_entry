using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DFE RID: 11774
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
	public class CellReadyEventArgs : EventArgs
	{
		// Token: 0x17009447 RID: 37959
		// (get) Token: 0x0601C89E RID: 116894 RVA: 0x009BF28F File Offset: 0x009BD48F
		// (set) Token: 0x0601C89F RID: 116895 RVA: 0x009BF297 File Offset: 0x009BD497
		public object Cell
		{
			get
			{
				return this.cell;
			}
			set
			{
				this.cell = value;
			}
		}

		// Token: 0x04017C84 RID: 97412
		private object cell;
	}
}
