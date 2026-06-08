using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003F7 RID: 1015
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListRolesForUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListRolesForUserRequest : Request
	{
		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x001F4E77 File Offset: 0x001F3077
		// (set) Token: 0x06002E9E RID: 11934 RVA: 0x001F4E7F File Offset: 0x001F307F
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

		// Token: 0x0400214B RID: 8523
		private Guid ObjectIdField;
	}
}
