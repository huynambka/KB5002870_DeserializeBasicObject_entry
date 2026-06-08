using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003DF RID: 991
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "AddOrUpdateKeyGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class AddOrUpdateKeyGroupRequest : Request
	{
		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06002E4B RID: 11851 RVA: 0x001F4BCA File Offset: 0x001F2DCA
		// (set) Token: 0x06002E4C RID: 11852 RVA: 0x001F4BD2 File Offset: 0x001F2DD2
		[DataMember]
		public KeyGroup KeyGroup
		{
			get
			{
				return this.KeyGroupField;
			}
			set
			{
				this.KeyGroupField = value;
			}
		}

		// Token: 0x0400212E RID: 8494
		private KeyGroup KeyGroupField;
	}
}
