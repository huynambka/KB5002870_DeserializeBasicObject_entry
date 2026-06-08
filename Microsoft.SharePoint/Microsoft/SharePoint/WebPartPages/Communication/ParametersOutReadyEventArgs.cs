using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E53 RID: 11859
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public class ParametersOutReadyEventArgs : EventArgs
	{
		// Token: 0x170094D6 RID: 38102
		// (get) Token: 0x0601CAB6 RID: 117430 RVA: 0x009C8CCF File Offset: 0x009C6ECF
		// (set) Token: 0x0601CAB7 RID: 117431 RVA: 0x009C8CD7 File Offset: 0x009C6ED7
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

		// Token: 0x04017EDF RID: 98015
		private string[] paramValues;
	}
}
