using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000436 RID: 1078
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GetAdministrativeUnitRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class GetAdministrativeUnitRequest : Request
	{
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06002FF2 RID: 12274 RVA: 0x001F59AA File Offset: 0x001F3BAA
		// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x001F59B2 File Offset: 0x001F3BB2
		[DataMember]
		public Guid ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x040021D6 RID: 8662
		private Guid ObjectIdField;
	}
}
