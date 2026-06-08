using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003E4 RID: 996
	[DataContract(Name = "AddWellKnownGroupRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class AddWellKnownGroupRequest : Request
	{
		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x001F4C58 File Offset: 0x001F2E58
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x001F4C60 File Offset: 0x001F2E60
		[DataMember]
		public string WellKnownGroupName
		{
			get
			{
				return this.WellKnownGroupNameField;
			}
			set
			{
				this.WellKnownGroupNameField = value;
			}
		}

		// Token: 0x04002134 RID: 8500
		private string WellKnownGroupNameField;
	}
}
