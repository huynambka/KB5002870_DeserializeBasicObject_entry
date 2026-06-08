using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D0 RID: 1232
	[DataContract(Name = "ListAdministrativeUnitMembersResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListAdministrativeUnitMembersResponse : Response
	{
		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003226 RID: 12838 RVA: 0x001F6C17 File Offset: 0x001F4E17
		// (set) Token: 0x06003227 RID: 12839 RVA: 0x001F6C1F File Offset: 0x001F4E1F
		[DataMember]
		public ListAdministrativeUnitMemberResults ReturnValue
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

		// Token: 0x040022A3 RID: 8867
		private ListAdministrativeUnitMemberResults ReturnValueField;
	}
}
