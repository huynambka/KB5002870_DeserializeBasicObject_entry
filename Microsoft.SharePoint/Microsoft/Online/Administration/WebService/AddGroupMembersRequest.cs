using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003EA RID: 1002
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddGroupMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class AddGroupMembersRequest : Request
	{
		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002E70 RID: 11888 RVA: 0x001F4CFF File Offset: 0x001F2EFF
		// (set) Token: 0x06002E71 RID: 11889 RVA: 0x001F4D07 File Offset: 0x001F2F07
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

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x001F4D10 File Offset: 0x001F2F10
		// (set) Token: 0x06002E73 RID: 11891 RVA: 0x001F4D18 File Offset: 0x001F2F18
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

		// Token: 0x0400213B RID: 8507
		private GroupMember[] GroupMembersField;

		// Token: 0x0400213C RID: 8508
		private Guid GroupObjectIdField;
	}
}
