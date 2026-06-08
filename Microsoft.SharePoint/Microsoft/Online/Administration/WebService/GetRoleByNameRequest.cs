using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F6 RID: 1014
	[DataContract(Name = "GetRoleByNameRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	internal class GetRoleByNameRequest : Request
	{
		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06002E9A RID: 11930 RVA: 0x001F4E5E File Offset: 0x001F305E
		// (set) Token: 0x06002E9B RID: 11931 RVA: 0x001F4E66 File Offset: 0x001F3066
		[DataMember]
		public string RoleName
		{
			get
			{
				return this.RoleNameField;
			}
			set
			{
				this.RoleNameField = value;
			}
		}

		// Token: 0x0400214A RID: 8522
		private string RoleNameField;
	}
}
