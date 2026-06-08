using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004B5 RID: 1205
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateUserResultsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class NavigateUserResultsResponse : Response
	{
		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x060031B3 RID: 12723 RVA: 0x001F6853 File Offset: 0x001F4A53
		// (set) Token: 0x060031B4 RID: 12724 RVA: 0x001F685B File Offset: 0x001F4A5B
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

		// Token: 0x04002277 RID: 8823
		private ListUserResults ReturnValueField;
	}
}
