using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BE RID: 1214
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RestoreUserByUpnResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class RestoreUserByUpnResponse : Response
	{
		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060031CE RID: 12750 RVA: 0x001F6934 File Offset: 0x001F4B34
		// (set) Token: 0x060031CF RID: 12751 RVA: 0x001F693C File Offset: 0x001F4B3C
		[DataMember]
		public User ReturnValue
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

		// Token: 0x04002280 RID: 8832
		private User ReturnValueField;
	}
}
