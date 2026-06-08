using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003EC RID: 1004
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListGroupMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListGroupMembersRequest : Request
	{
		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x001F4D53 File Offset: 0x001F2F53
		// (set) Token: 0x06002E7B RID: 11899 RVA: 0x001F4D5B File Offset: 0x001F2F5B
		[DataMember]
		public GroupMemberSearchDefinition GroupMemberSearchDefinition
		{
			get
			{
				return this.GroupMemberSearchDefinitionField;
			}
			set
			{
				this.GroupMemberSearchDefinitionField = value;
			}
		}

		// Token: 0x0400213F RID: 8511
		private GroupMemberSearchDefinition GroupMemberSearchDefinitionField;
	}
}
