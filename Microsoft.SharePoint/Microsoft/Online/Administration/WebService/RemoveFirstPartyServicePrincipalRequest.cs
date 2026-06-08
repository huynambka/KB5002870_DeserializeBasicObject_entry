using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003CC RID: 972
	[DataContract(Name = "RemoveFirstPartyServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveFirstPartyServicePrincipalRequest : Request
	{
		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x001F4923 File Offset: 0x001F2B23
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x001F492B File Offset: 0x001F2B2B
		[DataMember]
		public Guid AppPrincipalId
		{
			get
			{
				return this.AppPrincipalIdField;
			}
			set
			{
				this.AppPrincipalIdField = value;
			}
		}

		// Token: 0x0400210F RID: 8463
		private Guid AppPrincipalIdField;
	}
}
