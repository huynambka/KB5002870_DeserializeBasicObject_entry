using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E7 RID: 1255
	[DebuggerStepThrough]
	[DataContract(Name = "GetContactResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetContactResponse : Response
	{
		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x001F6E56 File Offset: 0x001F5056
		// (set) Token: 0x0600326C RID: 12908 RVA: 0x001F6E5E File Offset: 0x001F505E
		[DataMember]
		public Contact ReturnValue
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

		// Token: 0x040022BA RID: 8890
		private Contact ReturnValueField;
	}
}
