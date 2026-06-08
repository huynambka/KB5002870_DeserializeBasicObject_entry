using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003C6 RID: 966
	[DataContract(Name = "SetUserViewRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetUserViewRequest : Request
	{
		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06002DD0 RID: 11728 RVA: 0x001F47C1 File Offset: 0x001F29C1
		// (set) Token: 0x06002DD1 RID: 11729 RVA: 0x001F47C9 File Offset: 0x001F29C9
		[DataMember]
		public UserView View
		{
			get
			{
				return this.ViewField;
			}
			set
			{
				this.ViewField = value;
			}
		}

		// Token: 0x040020FD RID: 8445
		private UserView ViewField;
	}
}
