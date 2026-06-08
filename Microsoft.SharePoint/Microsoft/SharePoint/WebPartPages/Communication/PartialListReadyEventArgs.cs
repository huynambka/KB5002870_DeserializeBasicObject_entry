using System;
using System.Data;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E43 RID: 11843
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
	public class PartialListReadyEventArgs : EventArgs
	{
		// Token: 0x170094C2 RID: 38082
		// (get) Token: 0x0601CA6A RID: 117354 RVA: 0x009C863F File Offset: 0x009C683F
		// (set) Token: 0x0601CA6B RID: 117355 RVA: 0x009C8647 File Offset: 0x009C6847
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

		// Token: 0x04017ECF RID: 97999
		private DataTable list;
	}
}
