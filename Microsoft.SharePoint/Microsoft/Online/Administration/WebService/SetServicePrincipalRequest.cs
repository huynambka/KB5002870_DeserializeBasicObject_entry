using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003D6 RID: 982
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "SetServicePrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class SetServicePrincipalRequest : Request
	{
		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06002E24 RID: 11812 RVA: 0x001F4A83 File Offset: 0x001F2C83
		// (set) Token: 0x06002E25 RID: 11813 RVA: 0x001F4A8B File Offset: 0x001F2C8B
		[DataMember]
		public ServicePrincipal ServicePrincipal
		{
			get
			{
				return this.ServicePrincipalField;
			}
			set
			{
				this.ServicePrincipalField = value;
			}
		}

		// Token: 0x0400211F RID: 8479
		private ServicePrincipal ServicePrincipalField;
	}
}
