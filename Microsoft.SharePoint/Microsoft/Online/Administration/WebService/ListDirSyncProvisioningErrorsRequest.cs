using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration.WebService
{
	// Token: 0x0200045C RID: 1116
	[DataContract(Name = "ListDirSyncProvisioningErrorsRequest", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration.WebService")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ListDirSyncProvisioningErrorsRequest : Request
	{
		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003088 RID: 12424 RVA: 0x001F5E92 File Offset: 0x001F4092
		// (set) Token: 0x06003089 RID: 12425 RVA: 0x001F5E9A File Offset: 0x001F409A
		[DataMember]
		public DirSyncProvisioningErrorSearchDefinition DirSyncProvisioningErrorSearchDefinition
		{
			get
			{
				return this.DirSyncProvisioningErrorSearchDefinitionField;
			}
			set
			{
				this.DirSyncProvisioningErrorSearchDefinitionField = value;
			}
		}

		// Token: 0x0400220E RID: 8718
		private DirSyncProvisioningErrorSearchDefinition DirSyncProvisioningErrorSearchDefinitionField;
	}
}
