using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014F8 RID: 5368
	[ClientCallableType(Name = "FieldCalculatedErrorValue", ValueObject = true, ServerTypeId = "3387286b-36e3-4199-bdca-f20048ce8328")]
	internal class SPFieldCalculatedErrorValue
	{
		// Token: 0x17004324 RID: 17188
		// (get) Token: 0x0600DA31 RID: 55857 RVA: 0x0055A970 File Offset: 0x00558B70
		// (set) Token: 0x0600DA32 RID: 55858 RVA: 0x0055A978 File Offset: 0x00558B78
		[ClientCallableProperty(SetProperty = false)]
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			internal set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x04008A23 RID: 35363
		private string m_errorMessage;
	}
}
