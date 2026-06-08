using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200047B RID: 1147
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetUserViewResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetUserViewResponse : Response
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003105 RID: 12549 RVA: 0x001F62A9 File Offset: 0x001F44A9
		// (set) Token: 0x06003106 RID: 12550 RVA: 0x001F62B1 File Offset: 0x001F44B1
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

		// Token: 0x0400223D RID: 8765
		private UserView ReturnValueField;
	}
}
