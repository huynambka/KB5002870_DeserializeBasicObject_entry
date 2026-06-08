using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004D3 RID: 1235
	[DebuggerStepThrough]
	[DataContract(Name = "GetApplicationByAppIdResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetApplicationByAppIdResponse : Response
	{
		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x0600322F RID: 12847 RVA: 0x001F6C62 File Offset: 0x001F4E62
		// (set) Token: 0x06003230 RID: 12848 RVA: 0x001F6C6A File Offset: 0x001F4E6A
		[DataMember]
		public Application ReturnValue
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

		// Token: 0x040022A6 RID: 8870
		private Application ReturnValueField;
	}
}
