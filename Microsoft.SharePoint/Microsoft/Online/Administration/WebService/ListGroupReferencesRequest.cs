using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x020003EE RID: 1006
	[DataContract(Name = "ListGroupReferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListGroupReferencesRequest : Request
	{
		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06002E82 RID: 11906 RVA: 0x001F4D96 File Offset: 0x001F2F96
		// (set) Token: 0x06002E83 RID: 11907 RVA: 0x001F4D9E File Offset: 0x001F2F9E
		[DataMember]
		public ReferenceSearchDefinition GroupReferenceSearchDefinition
		{
			get
			{
				return this.GroupReferenceSearchDefinitionField;
			}
			set
			{
				this.GroupReferenceSearchDefinitionField = value;
			}
		}

		// Token: 0x04002142 RID: 8514
		private ReferenceSearchDefinition GroupReferenceSearchDefinitionField;
	}
}
