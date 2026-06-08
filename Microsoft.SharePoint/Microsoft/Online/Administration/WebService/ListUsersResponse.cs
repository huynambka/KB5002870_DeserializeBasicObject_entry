using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B1 RID: 1201
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListUsersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListUsersResponse : Response
	{
		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x001F67EF File Offset: 0x001F49EF
		// (set) Token: 0x060031A8 RID: 12712 RVA: 0x001F67F7 File Offset: 0x001F49F7
		[DataMember]
		public ListUserResults ReturnValue
		{
			get
			{
				return this.ReturnValueField;
			}
			set
			{
				this.ReturnValueField = value;
			}
		}

		// Token: 0x04002273 RID: 8819
		private ListUserResults ReturnValueField;
	}
}
