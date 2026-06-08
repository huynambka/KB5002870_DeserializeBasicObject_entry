using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000449 RID: 1097
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "SetCompanyContactInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetCompanyContactInformationRequest : Request
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x001F5BFC File Offset: 0x001F3DFC
		// (set) Token: 0x0600303A RID: 12346 RVA: 0x001F5C04 File Offset: 0x001F3E04
		[DataMember]
		public string[] MarketingNotificationEmails
		{
			get
			{
				return this.MarketingNotificationEmailsField;
			}
			set
			{
				this.MarketingNotificationEmailsField = value;
			}
		}

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x001F5C0D File Offset: 0x001F3E0D
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x001F5C15 File Offset: 0x001F3E15
		[DataMember]
		public string[] TechnicalNotificationEmails
		{
			get
			{
				return this.TechnicalNotificationEmailsField;
			}
			set
			{
				this.TechnicalNotificationEmailsField = value;
			}
		}

		// Token: 0x040021F0 RID: 8688
		private string[] MarketingNotificationEmailsField;

		// Token: 0x040021F1 RID: 8689
		private string[] TechnicalNotificationEmailsField;
	}
}
