using System;
using System.Data;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E42 RID: 11842
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
	public class ListReadyEventArgs : EventArgs
	{
		// Token: 0x170094C1 RID: 38081
		// (get) Token: 0x0601CA67 RID: 117351 RVA: 0x009C8626 File Offset: 0x009C6826
		// (set) Token: 0x0601CA68 RID: 117352 RVA: 0x009C862E File Offset: 0x009C682E
		public DataTable List
		{
			get
			{
				return this.list;
			}
			set
			{
				this.list = value;
			}
		}

		// Token: 0x04017ECE RID: 97998
		private DataTable list;
	}
}
