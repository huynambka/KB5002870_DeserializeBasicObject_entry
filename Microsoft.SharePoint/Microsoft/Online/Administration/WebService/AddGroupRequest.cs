using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E3 RID: 995
	[DebuggerStepThrough]
	[DataContract(Name = "AddGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddGroupRequest : Request
	{
		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x001F4C3F File Offset: 0x001F2E3F
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x001F4C47 File Offset: 0x001F2E47
		[DataMember]
		public Group Group
		{
			get
			{
				return this.GroupField;
			}
			set
			{
				this.GroupField = value;
			}
		}

		// Token: 0x04002133 RID: 8499
		private Group GroupField;
	}
}
