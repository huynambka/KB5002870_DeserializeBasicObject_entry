using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049A RID: 1178
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetRoleByNameResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetRoleByNameResponse : Response
	{
		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003162 RID: 12642 RVA: 0x001F65B0 File Offset: 0x001F47B0
		// (set) Token: 0x06003163 RID: 12643 RVA: 0x001F65B8 File Offset: 0x001F47B8
		[DataMember]
		public Role ReturnValue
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

		// Token: 0x0400225C RID: 8796
		private Role ReturnValueField;
	}
}
