using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x02000460 RID: 1120
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListContactsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	internal class ListContactsRequest : Request
	{
		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x001F5F07 File Offset: 0x001F4107
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x001F5F0F File Offset: 0x001F410F
		[DataMember]
		public ContactSearchDefinition ContactSearchDefinition
		{
			get
			{
				return this.ContactSearchDefinitionField;
			}
			set
			{
				this.ContactSearchDefinitionField = value;
			}
		}

		// Token: 0x04002213 RID: 8723
		private ContactSearchDefinition ContactSearchDefinitionField;
	}
}
