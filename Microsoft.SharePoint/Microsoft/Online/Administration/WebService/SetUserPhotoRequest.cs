using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000423 RID: 1059
	[DebuggerStepThrough]
	[DataContract(Name = "SetUserPhotoRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetUserPhotoRequest : Request
	{
		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x001F56AE File Offset: 0x001F38AE
		// (set) Token: 0x06002F98 RID: 12184 RVA: 0x001F56B6 File Offset: 0x001F38B6
		[DataMember]
		public byte[] UserPhoto
		{
			get
			{
				return this.UserPhotoField;
			}
			set
			{
				this.UserPhotoField = value;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x001F56BF File Offset: 0x001F38BF
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x001F56C7 File Offset: 0x001F38C7
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x040021B2 RID: 8626
		private byte[] UserPhotoField;

		// Token: 0x040021B3 RID: 8627
		private string UserPrincipalNameField;
	}
}
