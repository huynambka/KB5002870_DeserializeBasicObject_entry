using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000410 RID: 1040
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserRequest : Request
	{
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x001F537F File Offset: 0x001F357F
		// (set) Token: 0x06002F37 RID: 12087 RVA: 0x001F5387 File Offset: 0x001F3587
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

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06002F38 RID: 12088 RVA: 0x001F5390 File Offset: 0x001F3590
		// (set) Token: 0x06002F39 RID: 12089 RVA: 0x001F5398 File Offset: 0x001F3598
		[DataMember]
		public bool? ReturnDeletedUsers
		{
			get
			{
				return this.ReturnDeletedUsersField;
			}
			set
			{
				this.ReturnDeletedUsersField = value;
			}
		}

		// Token: 0x0400218B RID: 8587
		private Guid ObjectIdField;

		// Token: 0x0400218C RID: 8588
		private bool? ReturnDeletedUsersField;
	}
}
