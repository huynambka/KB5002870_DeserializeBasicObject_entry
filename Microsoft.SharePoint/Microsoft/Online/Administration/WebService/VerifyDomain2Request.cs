using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000468 RID: 1128
	[DataContract(Name = "VerifyDomain2Request", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class VerifyDomain2Request : Request
	{
		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x060030B4 RID: 12468 RVA: 0x001F6002 File Offset: 0x001F4202
		// (set) Token: 0x060030B5 RID: 12469 RVA: 0x001F600A File Offset: 0x001F420A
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

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x060030B6 RID: 12470 RVA: 0x001F6013 File Offset: 0x001F4213
		// (set) Token: 0x060030B7 RID: 12471 RVA: 0x001F601B File Offset: 0x001F421B
		[DataMember]
		public DomainFederationSettings FederationSettings
		{
			get
			{
				return this.FederationSettingsField;
			}
			set
			{
				this.FederationSettingsField = value;
			}
		}

		// Token: 0x0400221E RID: 8734
		private string DomainNameField;

		// Token: 0x0400221F RID: 8735
		private DomainFederationSettings FederationSettingsField;
	}
}
