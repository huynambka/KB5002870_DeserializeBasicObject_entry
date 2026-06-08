using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047C RID: 1148
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserViewByNameResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetUserViewByNameResponse : Response
	{
		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003108 RID: 12552 RVA: 0x001F62C2 File Offset: 0x001F44C2
		// (set) Token: 0x06003109 RID: 12553 RVA: 0x001F62CA File Offset: 0x001F44CA
		[DataMember]
		public UserView ReturnValue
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

		// Token: 0x0400223E RID: 8766
		private UserView ReturnValueField;
	}
}
