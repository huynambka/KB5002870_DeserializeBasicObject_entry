using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000438 RID: 1080
	[DataContract(Name = "RemoveAdministrativeUnitRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class RemoveAdministrativeUnitRequest : Request
	{
		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x001F59DC File Offset: 0x001F3BDC
		// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x001F59E4 File Offset: 0x001F3BE4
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

		// Token: 0x040021D8 RID: 8664
		private Guid ObjectIdField;
	}
}
