using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D2 RID: 1234
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "GetApplicationInfoByAppIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class GetApplicationInfoByAppIdResponse : Response
	{
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x001F6C49 File Offset: 0x001F4E49
		// (set) Token: 0x0600322D RID: 12845 RVA: 0x001F6C51 File Offset: 0x001F4E51
		[DataMember]
		public ApplicationInfo ReturnValue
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

		// Token: 0x040022A5 RID: 8869
		private ApplicationInfo ReturnValueField;
	}
}
