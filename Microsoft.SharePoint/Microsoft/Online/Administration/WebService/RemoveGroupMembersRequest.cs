using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003EB RID: 1003
	[DataContract(Name = "RemoveGroupMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveGroupMembersRequest : Request
	{
		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x001F4D29 File Offset: 0x001F2F29
		// (set) Token: 0x06002E76 RID: 11894 RVA: 0x001F4D31 File Offset: 0x001F2F31
		[DataMember]
		public GroupMember[] GroupMembers
		{
			get
			{
				return this.GroupMembersField;
			}
			set
			{
				this.GroupMembersField = value;
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06002E77 RID: 11895 RVA: 0x001F4D3A File Offset: 0x001F2F3A
		// (set) Token: 0x06002E78 RID: 11896 RVA: 0x001F4D42 File Offset: 0x001F2F42
		[DataMember]
		public Guid GroupObjectId
		{
			get
			{
				return this.GroupObjectIdField;
			}
			set
			{
				this.GroupObjectIdField = value;
			}
		}

		// Token: 0x0400213D RID: 8509
		private GroupMember[] GroupMembersField;

		// Token: 0x0400213E RID: 8510
		private Guid GroupObjectIdField;
	}
}
