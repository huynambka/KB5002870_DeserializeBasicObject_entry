using System;
using System.Data;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E5A RID: 11866
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
	public class RowReadyEventArgs : EventArgs
	{
		// Token: 0x170094D9 RID: 38105
		// (get) Token: 0x0601CAD5 RID: 117461 RVA: 0x009C8E7D File Offset: 0x009C707D
		// (set) Token: 0x0601CAD6 RID: 117462 RVA: 0x009C8E85 File Offset: 0x009C7085
		public DataRow[] Rows
		{
			get
			{
				return this.rows;
			}
			set
			{
				this.rows = value;
			}
		}

		// Token: 0x170094DA RID: 38106
		// (get) Token: 0x0601CAD7 RID: 117463 RVA: 0x009C8E8E File Offset: 0x009C708E
		// (set) Token: 0x0601CAD8 RID: 117464 RVA: 0x009C8E96 File Offset: 0x009C7096
		public string SelectionStatus
		{
			get
			{
				return this.selectionStatus;
			}
			set
			{
				this.selectionStatus = value;
			}
		}

		// Token: 0x04017EE2 RID: 98018
		private DataRow[] rows;

		// Token: 0x04017EE3 RID: 98019
		private string selectionStatus;
	}
}
