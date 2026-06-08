using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F0 RID: 1008
	[DataContract(Name = "GetGroupErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupErrorsRequest : Request
	{
		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x06002E8A RID: 11914 RVA: 0x001F4DD9 File Offset: 0x001F2FD9
		// (set) Token: 0x06002E8B RID: 11915 RVA: 0x001F4DE1 File Offset: 0x001F2FE1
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

		// Token: 0x04002145 RID: 8517
		private Guid ObjectIdField;
	}
}
