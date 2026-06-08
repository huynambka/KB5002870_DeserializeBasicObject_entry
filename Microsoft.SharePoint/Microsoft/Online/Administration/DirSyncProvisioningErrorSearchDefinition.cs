using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000591 RID: 1425
	[DataContract(Name = "DirSyncProvisioningErrorSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DirSyncProvisioningErrorSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06003439 RID: 13369 RVA: 0x001F7D59 File Offset: 0x001F5F59
		// (set) Token: 0x0600343A RID: 13370 RVA: 0x001F7D61 File Offset: 0x001F5F61
		[DataMember]
		public string ErrorCategory
		{
			get
			{
				return this.ErrorCategoryField;
			}
			set
			{
				this.ErrorCategoryField = value;
			}
		}

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x0600343B RID: 13371 RVA: 0x001F7D6A File Offset: 0x001F5F6A
		// (set) Token: 0x0600343C RID: 13372 RVA: 0x001F7D72 File Offset: 0x001F5F72
		[DataMember]
		public string PropertyName
		{
			get
			{
				return this.PropertyNameField;
			}
			set
			{
				this.PropertyNameField = value;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x0600343D RID: 13373 RVA: 0x001F7D7B File Offset: 0x001F5F7B
		// (set) Token: 0x0600343E RID: 13374 RVA: 0x001F7D83 File Offset: 0x001F5F83
		[DataMember]
		public string PropertyValue
		{
			get
			{
				return this.PropertyValueField;
			}
			set
			{
				this.PropertyValueField = value;
			}
		}

		// Token: 0x04002370 RID: 9072
		private string ErrorCategoryField;

		// Token: 0x04002371 RID: 9073
		private string PropertyNameField;

		// Token: 0x04002372 RID: 9074
		private string PropertyValueField;
	}
}
