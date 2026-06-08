using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F2 RID: 1010
	[DebuggerStepThrough]
	[DataContract(Name = "GetGroupMembershipForPrincipalRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetGroupMembershipForPrincipalRequest : Request
	{
		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06002E90 RID: 11920 RVA: 0x001F4E0B File Offset: 0x001F300B
		// (set) Token: 0x06002E91 RID: 11921 RVA: 0x001F4E13 File Offset: 0x001F3013
		[DataMember]
		public Guid[] GroupObjectIds
		{
			get
			{
				return this.GroupObjectIdsField;
			}
			set
			{
				this.GroupObjectIdsField = value;
			}
		}

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06002E92 RID: 11922 RVA: 0x001F4E1C File Offset: 0x001F301C
		// (set) Token: 0x06002E93 RID: 11923 RVA: 0x001F4E24 File Offset: 0x001F3024
		[DataMember]
		public PrincipalIdentifier Principal
		{
			get
			{
				return this.PrincipalField;
			}
			set
			{
				this.PrincipalField = value;
			}
		}

		// Token: 0x04002147 RID: 8519
		private Guid[] GroupObjectIdsField;

		// Token: 0x04002148 RID: 8520
		private PrincipalIdentifier PrincipalField;
	}
}
