using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BD RID: 1213
	[DebuggerStepThrough]
	[DataContract(Name = "RestoreUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RestoreUserResponse : Response
	{
		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x001F691B File Offset: 0x001F4B1B
		// (set) Token: 0x060031CC RID: 12748 RVA: 0x001F6923 File Offset: 0x001F4B23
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

		// Token: 0x0400227F RID: 8831
		private User ReturnValueField;
	}
}
