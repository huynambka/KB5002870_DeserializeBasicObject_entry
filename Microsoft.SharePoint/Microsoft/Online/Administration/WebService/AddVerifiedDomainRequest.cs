using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000474 RID: 1140
	[DataContract(Name = "AddVerifiedDomainRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddVerifiedDomainRequest : Request
	{
		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x001F61A5 File Offset: 0x001F43A5
		// (set) Token: 0x060030E7 RID: 12519 RVA: 0x001F61AD File Offset: 0x001F43AD
		[DataMember]
		public Domain Domain
		{
			get
			{
				return this.DomainField;
			}
			set
			{
				this.DomainField = value;
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x001F61B6 File Offset: 0x001F43B6
		// (set) Token: 0x060030E9 RID: 12521 RVA: 0x001F61BE File Offset: 0x001F43BE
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

		// Token: 0x04002231 RID: 8753
		private Domain DomainField;

		// Token: 0x04002232 RID: 8754
		private DomainFederationSettings FederationSettingsField;
	}
}
