using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003FA RID: 1018
	[DataContract(Name = "AddRoleMembersRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddRoleMembersRequest : Request
	{
		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06002EA8 RID: 11944 RVA: 0x001F4ED3 File Offset: 0x001F30D3
		// (set) Token: 0x06002EA9 RID: 11945 RVA: 0x001F4EDB File Offset: 0x001F30DB
		[DataMember]
		public RoleMember[] RoleMembers
		{
			get
			{
				return this.RoleMembersField;
			}
			set
			{
				this.RoleMembersField = value;
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06002EAA RID: 11946 RVA: 0x001F4EE4 File Offset: 0x001F30E4
		// (set) Token: 0x06002EAB RID: 11947 RVA: 0x001F4EEC File Offset: 0x001F30EC
		[DataMember]
		public Guid RoleObjectId
		{
			get
			{
				return this.RoleObjectIdField;
			}
			set
			{
				this.RoleObjectIdField = value;
			}
		}

		// Token: 0x0400214F RID: 8527
		private RoleMember[] RoleMembersField;

		// Token: 0x04002150 RID: 8528
		private Guid RoleObjectIdField;
	}
}
