using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049C RID: 1180
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ListRolesForUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListRolesForUserResponse : Response
	{
		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003168 RID: 12648 RVA: 0x001F65E2 File Offset: 0x001F47E2
		// (set) Token: 0x06003169 RID: 12649 RVA: 0x001F65EA File Offset: 0x001F47EA
		[DataMember]
		public Role[] ReturnValue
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

		// Token: 0x0400225E RID: 8798
		private Role[] ReturnValueField;
	}
}
