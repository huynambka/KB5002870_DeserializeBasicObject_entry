using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004BB RID: 1211
	[DataContract(Name = "GetUserPhotoResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class GetUserPhotoResponse : Response
	{
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x001F68E9 File Offset: 0x001F4AE9
		// (set) Token: 0x060031C6 RID: 12742 RVA: 0x001F68F1 File Offset: 0x001F4AF1
		[DataMember]
		public byte[] ReturnValue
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

		// Token: 0x0400227D RID: 8829
		private byte[] ReturnValueField;
	}
}
