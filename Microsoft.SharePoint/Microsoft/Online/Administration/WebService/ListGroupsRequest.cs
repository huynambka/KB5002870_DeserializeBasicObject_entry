using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E8 RID: 1000
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListGroupsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListGroupsRequest : Request
	{
		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x001F4CBC File Offset: 0x001F2EBC
		// (set) Token: 0x06002E69 RID: 11881 RVA: 0x001F4CC4 File Offset: 0x001F2EC4
		[DataMember]
		public GroupSearchDefinition GroupSearchDefinition
		{
			get
			{
				return this.GroupSearchDefinitionField;
			}
			set
			{
				this.GroupSearchDefinitionField = value;
			}
		}

		// Token: 0x04002138 RID: 8504
		private GroupSearchDefinition GroupSearchDefinitionField;
	}
}
