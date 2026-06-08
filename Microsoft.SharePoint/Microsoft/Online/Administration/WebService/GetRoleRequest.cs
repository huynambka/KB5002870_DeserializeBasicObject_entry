using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F5 RID: 1013
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetRoleRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetRoleRequest : Request
	{
		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x001F4E45 File Offset: 0x001F3045
		// (set) Token: 0x06002E98 RID: 11928 RVA: 0x001F4E4D File Offset: 0x001F304D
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

		// Token: 0x04002149 RID: 8521
		private Guid ObjectIdField;
	}
}
