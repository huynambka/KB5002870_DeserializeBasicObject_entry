using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200042A RID: 1066
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LookupObjectNameByIdRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class LookupObjectNameByIdRequest : Request
	{
		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06002FBA RID: 12218 RVA: 0x001F57D4 File Offset: 0x001F39D4
		// (set) Token: 0x06002FBB RID: 12219 RVA: 0x001F57DC File Offset: 0x001F39DC
		[DataMember]
		public Guid[] IdList
		{
			get
			{
				return this.IdListField;
			}
			set
			{
				this.IdListField = value;
			}
		}

		// Token: 0x040021C0 RID: 8640
		private Guid[] IdListField;
	}
}
