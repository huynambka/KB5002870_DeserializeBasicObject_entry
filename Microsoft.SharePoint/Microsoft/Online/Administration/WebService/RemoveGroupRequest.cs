using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E5 RID: 997
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RemoveGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class RemoveGroupRequest : Request
	{
		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x001F4C71 File Offset: 0x001F2E71
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x001F4C79 File Offset: 0x001F2E79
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

		// Token: 0x04002135 RID: 8501
		private Guid ObjectIdField;
	}
}
