using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045A RID: 1114
	[DataContract(Name = "GetTenantsByAlternativeSecurityIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetTenantsByAlternativeSecurityIdRequest : Request
	{
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003080 RID: 12416 RVA: 0x001F5E4F File Offset: 0x001F404F
		// (set) Token: 0x06003081 RID: 12417 RVA: 0x001F5E57 File Offset: 0x001F4057
		[DataMember]
		public AlternativeSecurityId AlternativeSecurityId
		{
			get
			{
				return this.AlternativeSecurityIdField;
			}
			set
			{
				this.AlternativeSecurityIdField = value;
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003082 RID: 12418 RVA: 0x001F5E60 File Offset: 0x001F4060
		// (set) Token: 0x06003083 RID: 12419 RVA: 0x001F5E68 File Offset: 0x001F4068
		[DataMember]
		public bool UseLegacyBehaviour
		{
			get
			{
				return this.UseLegacyBehaviourField;
			}
			set
			{
				this.UseLegacyBehaviourField = value;
			}
		}

		// Token: 0x0400220B RID: 8715
		private AlternativeSecurityId AlternativeSecurityIdField;

		// Token: 0x0400220C RID: 8716
		private bool UseLegacyBehaviourField;
	}
}
