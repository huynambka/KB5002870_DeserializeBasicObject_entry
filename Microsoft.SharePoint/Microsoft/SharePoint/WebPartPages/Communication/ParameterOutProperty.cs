using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E51 RID: 11857
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public sealed class ParameterOutProperty
	{
		// Token: 0x170094D2 RID: 38098
		// (get) Token: 0x0601CAAA RID: 117418 RVA: 0x009C8ADE File Offset: 0x009C6CDE
		// (set) Token: 0x0601CAAB RID: 117419 RVA: 0x009C8AE6 File Offset: 0x009C6CE6
		public string ParameterName
		{
			get
			{
				return this.parameterName;
			}
			set
			{
				this.parameterName = value;
			}
		}

		// Token: 0x170094D3 RID: 38099
		// (get) Token: 0x0601CAAC RID: 117420 RVA: 0x009C8AEF File Offset: 0x009C6CEF
		// (set) Token: 0x0601CAAD RID: 117421 RVA: 0x009C8AF7 File Offset: 0x009C6CF7
		public string ParameterDisplayName
		{
			get
			{
				return this.parameterDisplayName;
			}
			set
			{
				this.parameterDisplayName = value;
			}
		}

		// Token: 0x170094D4 RID: 38100
		// (get) Token: 0x0601CAAE RID: 117422 RVA: 0x009C8B00 File Offset: 0x009C6D00
		// (set) Token: 0x0601CAAF RID: 117423 RVA: 0x009C8B08 File Offset: 0x009C6D08
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				this.description = value;
			}
		}

		// Token: 0x04017EDB RID: 98011
		private string parameterName;

		// Token: 0x04017EDC RID: 98012
		private string parameterDisplayName;

		// Token: 0x04017EDD RID: 98013
		private string description;
	}
}
