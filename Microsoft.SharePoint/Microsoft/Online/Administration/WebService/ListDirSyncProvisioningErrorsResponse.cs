using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E5 RID: 1253
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListDirSyncProvisioningErrorsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class ListDirSyncProvisioningErrorsResponse : Response
	{
		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06003265 RID: 12901 RVA: 0x001F6E24 File Offset: 0x001F5024
		// (set) Token: 0x06003266 RID: 12902 RVA: 0x001F6E2C File Offset: 0x001F502C
		[DataMember]
		public ListObjectsWithDirSyncErrorResults ReturnValue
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

		// Token: 0x040022B8 RID: 8888
		private ListObjectsWithDirSyncErrorResults ReturnValueField;
	}
}
