using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200044A RID: 1098
	[DebuggerStepThrough]
	[DataContract(Name = "SetCompanySecurityComplianceContactInformationRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetCompanySecurityComplianceContactInformationRequest : Request
	{
		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x001F5C26 File Offset: 0x001F3E26
		// (set) Token: 0x0600303F RID: 12351 RVA: 0x001F5C2E File Offset: 0x001F3E2E
		[DataMember]
		public string[] SecurityComplianceNotificationEmails
		{
			get
			{
				return this.SecurityComplianceNotificationEmailsField;
			}
			set
			{
				this.SecurityComplianceNotificationEmailsField = value;
			}
		}

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06003040 RID: 12352 RVA: 0x001F5C37 File Offset: 0x001F3E37
		// (set) Token: 0x06003041 RID: 12353 RVA: 0x001F5C3F File Offset: 0x001F3E3F
		[DataMember]
		public string[] SecurityComplianceNotificationPhones
		{
			get
			{
				return this.SecurityComplianceNotificationPhonesField;
			}
			set
			{
				this.SecurityComplianceNotificationPhonesField = value;
			}
		}

		// Token: 0x040021F2 RID: 8690
		private string[] SecurityComplianceNotificationEmailsField;

		// Token: 0x040021F3 RID: 8691
		private string[] SecurityComplianceNotificationPhonesField;
	}
}
