using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C2 RID: 962
	[DataContract(Name = "GetUserViewRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserViewRequest : Request
	{
		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06002DC4 RID: 11716 RVA: 0x001F475D File Offset: 0x001F295D
		// (set) Token: 0x06002DC5 RID: 11717 RVA: 0x001F4765 File Offset: 0x001F2965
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

		// Token: 0x040020F9 RID: 8441
		private Guid ObjectIdField;
	}
}
