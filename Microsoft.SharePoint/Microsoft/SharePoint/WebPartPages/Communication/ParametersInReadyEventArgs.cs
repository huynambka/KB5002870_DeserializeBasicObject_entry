using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E4D RID: 11853
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public class ParametersInReadyEventArgs : EventArgs
	{
		// Token: 0x170094D1 RID: 38097
		// (get) Token: 0x0601CA9B RID: 117403 RVA: 0x009C8AC5 File Offset: 0x009C6CC5
		// (set) Token: 0x0601CA9C RID: 117404 RVA: 0x009C8ACD File Offset: 0x009C6CCD
		public string[] ParameterValues
		{
			get
			{
				return this.paramValues;
			}
			set
			{
				this.paramValues = value;
			}
		}

		// Token: 0x04017EDA RID: 98010
		private string[] paramValues;
	}
}
