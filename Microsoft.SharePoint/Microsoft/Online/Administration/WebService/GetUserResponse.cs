using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004AC RID: 1196
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetUserResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserResponse : Response
	{
		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003198 RID: 12696 RVA: 0x001F6772 File Offset: 0x001F4972
		// (set) Token: 0x06003199 RID: 12697 RVA: 0x001F677A File Offset: 0x001F497A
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

		// Token: 0x0400226E RID: 8814
		private User ReturnValueField;
	}
}
