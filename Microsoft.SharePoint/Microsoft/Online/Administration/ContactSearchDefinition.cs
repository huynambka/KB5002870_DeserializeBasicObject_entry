using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000592 RID: 1426
	[DataContract(Name = "ContactSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ContactSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06003440 RID: 13376 RVA: 0x001F7D94 File Offset: 0x001F5F94
		// (set) Token: 0x06003441 RID: 13377 RVA: 0x001F7D9C File Offset: 0x001F5F9C
		[DataMember]
		public bool? HasErrorsOnly
		{
			get
			{
				return this.HasErrorsOnlyField;
			}
			set
			{
				this.HasErrorsOnlyField = value;
			}
		}

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06003442 RID: 13378 RVA: 0x001F7DA5 File Offset: 0x001F5FA5
		// (set) Token: 0x06003443 RID: 13379 RVA: 0x001F7DAD File Offset: 0x001F5FAD
		[DataMember]
		public string[] IncludedProperties
		{
			get
			{
				return this.IncludedPropertiesField;
			}
			set
			{
				this.IncludedPropertiesField = value;
			}
		}

		// Token: 0x04002373 RID: 9075
		private bool? HasErrorsOnlyField;

		// Token: 0x04002374 RID: 9076
		private string[] IncludedPropertiesField;
	}
}
