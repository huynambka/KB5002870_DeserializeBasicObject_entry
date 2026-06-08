using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000461 RID: 1121
	[DataContract(Name = "ListContactReferencesRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListContactReferencesRequest : Request
	{
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003099 RID: 12441 RVA: 0x001F5F20 File Offset: 0x001F4120
		// (set) Token: 0x0600309A RID: 12442 RVA: 0x001F5F28 File Offset: 0x001F4128
		[DataMember]
		public ReferenceSearchDefinition ContactReferenceSearchDefinition
		{
			get
			{
				return this.ContactReferenceSearchDefinitionField;
			}
			set
			{
				this.ContactReferenceSearchDefinitionField = value;
			}
		}

		// Token: 0x04002214 RID: 8724
		private ReferenceSearchDefinition ContactReferenceSearchDefinitionField;
	}
}
