using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004A7 RID: 1191
	[DataContract(Name = "AddUser2Response", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddUser2Response : Response
	{
		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003189 RID: 12681 RVA: 0x001F66F5 File Offset: 0x001F48F5
		// (set) Token: 0x0600318A RID: 12682 RVA: 0x001F66FD File Offset: 0x001F48FD
		[DataMember]
		public UserExtended ReturnValue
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

		// Token: 0x04002269 RID: 8809
		private UserExtended ReturnValueField;
	}
}
