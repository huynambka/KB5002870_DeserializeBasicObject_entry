using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042B RID: 1067
	[DebuggerStepThrough]
	[DataContract(Name = "SetRightsManagementUserKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class SetRightsManagementUserKeyRequest : Request
	{
		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06002FBD RID: 12221 RVA: 0x001F57ED File Offset: 0x001F39ED
		// (set) Token: 0x06002FBE RID: 12222 RVA: 0x001F57F5 File Offset: 0x001F39F5
		[DataMember]
		public string NetId
		{
			get
			{
				return this.NetIdField;
			}
			set
			{
				this.NetIdField = value;
			}
		}

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06002FBF RID: 12223 RVA: 0x001F57FE File Offset: 0x001F39FE
		// (set) Token: 0x06002FC0 RID: 12224 RVA: 0x001F5806 File Offset: 0x001F3A06
		[DataMember]
		public RightsManagementUserKey UserKey
		{
			get
			{
				return this.UserKeyField;
			}
			set
			{
				this.UserKeyField = value;
			}
		}

		// Token: 0x040021C1 RID: 8641
		private string NetIdField;

		// Token: 0x040021C2 RID: 8642
		private RightsManagementUserKey UserKeyField;
	}
}
