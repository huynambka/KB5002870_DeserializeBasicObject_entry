using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049B RID: 1179
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListRolesResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListRolesResponse : Response
	{
		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003165 RID: 12645 RVA: 0x001F65C9 File Offset: 0x001F47C9
		// (set) Token: 0x06003166 RID: 12646 RVA: 0x001F65D1 File Offset: 0x001F47D1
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

		// Token: 0x0400225D RID: 8797
		private Role[] ReturnValueField;
	}
}
