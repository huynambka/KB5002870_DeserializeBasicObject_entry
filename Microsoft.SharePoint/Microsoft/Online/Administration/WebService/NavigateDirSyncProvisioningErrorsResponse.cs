using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020004E6 RID: 1254
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "NavigateDirSyncProvisioningErrorsResponse", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	internal class NavigateDirSyncProvisioningErrorsResponse : Response
	{
		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x001F6E3D File Offset: 0x001F503D
		// (set) Token: 0x06003269 RID: 12905 RVA: 0x001F6E45 File Offset: 0x001F5045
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

		// Token: 0x040022B9 RID: 8889
		private ListObjectsWithDirSyncErrorResults ReturnValueField;
	}
}
