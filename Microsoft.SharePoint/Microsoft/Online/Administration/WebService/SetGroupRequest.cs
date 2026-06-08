using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E6 RID: 998
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SetGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class SetGroupRequest : Request
	{
		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x001F4C8A File Offset: 0x001F2E8A
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x001F4C92 File Offset: 0x001F2E92
		[DataMember]
		public Group Group
		{
			get
			{
				return this.GroupField;
			}
			set
			{
				this.GroupField = value;
			}
		}

		// Token: 0x04002136 RID: 8502
		private Group GroupField;
	}
}
