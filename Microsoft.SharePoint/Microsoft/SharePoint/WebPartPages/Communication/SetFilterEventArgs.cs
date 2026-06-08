using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E11 RID: 11793
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public class SetFilterEventArgs : EventArgs
	{
		// Token: 0x1700945C RID: 37980
		// (get) Token: 0x0601C8E6 RID: 116966 RVA: 0x009BFF20 File Offset: 0x009BE120
		// (set) Token: 0x0601C8E7 RID: 116967 RVA: 0x009BFF28 File Offset: 0x009BE128
		public string FilterExpression
		{
			get
			{
				return this.filterExpression;
			}
			set
			{
				this.filterExpression = value;
			}
		}

		// Token: 0x04017CB8 RID: 97464
		private string filterExpression;
	}
}
