using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F1 RID: 1009
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RetryGroupProvisioningRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RetryGroupProvisioningRequest : Request
	{
		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06002E8D RID: 11917 RVA: 0x001F4DF2 File Offset: 0x001F2FF2
		// (set) Token: 0x06002E8E RID: 11918 RVA: 0x001F4DFA File Offset: 0x001F2FFA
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

		// Token: 0x04002146 RID: 8518
		private Guid ObjectIdField;
	}
}
