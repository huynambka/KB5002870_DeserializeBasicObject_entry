using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000472 RID: 1138
	[DataContract(Name = "GetDomainVerificationDnsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetDomainVerificationDnsRequest : Request
	{
		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x060030DC RID: 12508 RVA: 0x001F6151 File Offset: 0x001F4351
		// (set) Token: 0x060030DD RID: 12509 RVA: 0x001F6159 File Offset: 0x001F4359
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x060030DE RID: 12510 RVA: 0x001F6162 File Offset: 0x001F4362
		// (set) Token: 0x060030DF RID: 12511 RVA: 0x001F616A File Offset: 0x001F436A
		[DataMember]
		public DomainVerificationMode? Mode
		{
			get
			{
				return this.ModeField;
			}
			set
			{
				this.ModeField = value;
			}
		}

		// Token: 0x0400222D RID: 8749
		private string DomainNameField;

		// Token: 0x0400222E RID: 8750
		private DomainVerificationMode? ModeField;
	}
}
