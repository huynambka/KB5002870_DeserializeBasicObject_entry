using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004F7 RID: 1271
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ReadApplicationPasswordsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ReadApplicationPasswordsResponse : Response
	{
		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x0600329B RID: 12955 RVA: 0x001F6FE6 File Offset: 0x001F51E6
		// (set) Token: 0x0600329C RID: 12956 RVA: 0x001F6FEE File Offset: 0x001F51EE
		[DataMember]
		public ApplicationPasswordInfo[] ReturnValue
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

		// Token: 0x040022CA RID: 8906
		private ApplicationPasswordInfo[] ReturnValueField;
	}
}
