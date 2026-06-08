using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000465 RID: 1125
	[DataContract(Name = "RetryContactProvisioningRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RetryContactProvisioningRequest : Request
	{
		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x001F5FA6 File Offset: 0x001F41A6
		// (set) Token: 0x060030AA RID: 12458 RVA: 0x001F5FAE File Offset: 0x001F41AE
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x0400221A RID: 8730
		private Guid ObjectIdField;
	}
}
