using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000467 RID: 1127
	[DebuggerStepThrough]
	[DataContract(Name = "VerifyDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class VerifyDomainRequest : Request
	{
		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x001F5FD8 File Offset: 0x001F41D8
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x001F5FE0 File Offset: 0x001F41E0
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

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x001F5FE9 File Offset: 0x001F41E9
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x001F5FF1 File Offset: 0x001F41F1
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

		// Token: 0x0400221C RID: 8732
		private string DomainNameField;

		// Token: 0x0400221D RID: 8733
		private DomainFederationSettings FederationSettingsField;
	}
}
