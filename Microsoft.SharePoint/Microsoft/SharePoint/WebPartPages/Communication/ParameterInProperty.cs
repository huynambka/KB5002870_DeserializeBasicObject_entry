using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E4B RID: 11851
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public sealed class ParameterInProperty
	{
		// Token: 0x170094CC RID: 38092
		// (get) Token: 0x0601CA8D RID: 117389 RVA: 0x009C86FE File Offset: 0x009C68FE
		// (set) Token: 0x0601CA8E RID: 117390 RVA: 0x009C8706 File Offset: 0x009C6906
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

		// Token: 0x170094CD RID: 38093
		// (get) Token: 0x0601CA8F RID: 117391 RVA: 0x009C870F File Offset: 0x009C690F
		// (set) Token: 0x0601CA90 RID: 117392 RVA: 0x009C8717 File Offset: 0x009C6917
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

		// Token: 0x170094CE RID: 38094
		// (get) Token: 0x0601CA91 RID: 117393 RVA: 0x009C8720 File Offset: 0x009C6920
		// (set) Token: 0x0601CA92 RID: 117394 RVA: 0x009C8728 File Offset: 0x009C6928
		public bool Required
		{
			get
			{
				return this.required;
			}
			set
			{
				this.required = value;
			}
		}

		// Token: 0x170094CF RID: 38095
		// (get) Token: 0x0601CA93 RID: 117395 RVA: 0x009C8731 File Offset: 0x009C6931
		// (set) Token: 0x0601CA94 RID: 117396 RVA: 0x009C8739 File Offset: 0x009C6939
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

		// Token: 0x04017ED5 RID: 98005
		private string parameterName;

		// Token: 0x04017ED6 RID: 98006
		private string parameterDisplayName;

		// Token: 0x04017ED7 RID: 98007
		private bool required;

		// Token: 0x04017ED8 RID: 98008
		private string description;
	}
}
