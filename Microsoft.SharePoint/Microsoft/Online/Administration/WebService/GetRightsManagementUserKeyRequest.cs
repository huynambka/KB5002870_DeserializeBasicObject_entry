using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042C RID: 1068
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetRightsManagementUserKeyRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetRightsManagementUserKeyRequest : Request
	{
		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x001F5817 File Offset: 0x001F3A17
		// (set) Token: 0x06002FC3 RID: 12227 RVA: 0x001F581F File Offset: 0x001F3A1F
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

		// Token: 0x040021C3 RID: 8643
		private string NetIdField;
	}
}
