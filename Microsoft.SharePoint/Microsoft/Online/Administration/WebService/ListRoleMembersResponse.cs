using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A2 RID: 1186
	[DebuggerStepThrough]
	[DataContract(Name = "ListRoleMembersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListRoleMembersResponse : Response
	{
		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600317A RID: 12666 RVA: 0x001F6678 File Offset: 0x001F4878
		// (set) Token: 0x0600317B RID: 12667 RVA: 0x001F6680 File Offset: 0x001F4880
		[DataMember]
		public ListRoleMemberResults ReturnValue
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

		// Token: 0x04002264 RID: 8804
		private ListRoleMemberResults ReturnValueField;
	}
}
