using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A3 RID: 1187
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "NavigateRoleMemberResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateRoleMemberResultsResponse : Response
	{
		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x0600317D RID: 12669 RVA: 0x001F6691 File Offset: 0x001F4891
		// (set) Token: 0x0600317E RID: 12670 RVA: 0x001F6699 File Offset: 0x001F4899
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

		// Token: 0x04002265 RID: 8805
		private ListRoleMemberResults ReturnValueField;
	}
}
