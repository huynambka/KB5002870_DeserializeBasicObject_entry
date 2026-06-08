using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000417 RID: 1047
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListUserReferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListUserReferencesRequest : Request
	{
		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06002F5B RID: 12123 RVA: 0x001F54B6 File Offset: 0x001F36B6
		// (set) Token: 0x06002F5C RID: 12124 RVA: 0x001F54BE File Offset: 0x001F36BE
		[DataMember]
		public ReferenceSearchDefinition UserReferenceSearchDefinition
		{
			get
			{
				return this.UserReferenceSearchDefinitionField;
			}
			set
			{
				this.UserReferenceSearchDefinitionField = value;
			}
		}

		// Token: 0x0400219A RID: 8602
		private ReferenceSearchDefinition UserReferenceSearchDefinitionField;
	}
}
