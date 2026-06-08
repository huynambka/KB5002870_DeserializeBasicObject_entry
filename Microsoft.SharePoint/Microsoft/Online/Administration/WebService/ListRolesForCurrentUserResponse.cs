using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200049E RID: 1182
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListRolesForCurrentUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListRolesForCurrentUserResponse : Response
	{
		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x0600316E RID: 12654 RVA: 0x001F6614 File Offset: 0x001F4814
		// (set) Token: 0x0600316F RID: 12655 RVA: 0x001F661C File Offset: 0x001F481C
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

		// Token: 0x04002260 RID: 8800
		private Role[] ReturnValueField;
	}
}
