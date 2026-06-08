using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E1 RID: 993
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetKeyGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetKeyGroupRequest : Request
	{
		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06002E51 RID: 11857 RVA: 0x001F4BFC File Offset: 0x001F2DFC
		// (set) Token: 0x06002E52 RID: 11858 RVA: 0x001F4C04 File Offset: 0x001F2E04
		[DataMember]
		public Guid KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x04002130 RID: 8496
		private Guid KeyGroupIdField;
	}
}
