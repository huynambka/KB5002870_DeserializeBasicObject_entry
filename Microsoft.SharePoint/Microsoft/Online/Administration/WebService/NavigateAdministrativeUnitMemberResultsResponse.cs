using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D1 RID: 1233
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateAdministrativeUnitMemberResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateAdministrativeUnitMemberResultsResponse : Response
	{
		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003229 RID: 12841 RVA: 0x001F6C30 File Offset: 0x001F4E30
		// (set) Token: 0x0600322A RID: 12842 RVA: 0x001F6C38 File Offset: 0x001F4E38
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

		// Token: 0x040022A4 RID: 8868
		private ListAdministrativeUnitMemberResults ReturnValueField;
	}
}
