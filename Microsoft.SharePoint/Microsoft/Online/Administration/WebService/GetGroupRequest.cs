using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E7 RID: 999
	[DebuggerStepThrough]
	[DataContract(Name = "GetGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupRequest : Request
	{
		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x001F4CA3 File Offset: 0x001F2EA3
		// (set) Token: 0x06002E66 RID: 11878 RVA: 0x001F4CAB File Offset: 0x001F2EAB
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

		// Token: 0x04002137 RID: 8503
		private Guid ObjectIdField;
	}
}
