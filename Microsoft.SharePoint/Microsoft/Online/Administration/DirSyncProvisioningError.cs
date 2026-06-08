using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005A7 RID: 1447
	[DataContract(Name = "DirSyncProvisioningError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class DirSyncProvisioningError : IExtensibleDataObject
	{
		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x060034DC RID: 13532 RVA: 0x001F82BC File Offset: 0x001F64BC
		// (set) Token: 0x060034DD RID: 13533 RVA: 0x001F82C4 File Offset: 0x001F64C4
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x060034DE RID: 13534 RVA: 0x001F82CD File Offset: 0x001F64CD
		// (set) Token: 0x060034DF RID: 13535 RVA: 0x001F82D5 File Offset: 0x001F64D5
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

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060034E0 RID: 13536 RVA: 0x001F82DE File Offset: 0x001F64DE
		// (set) Token: 0x060034E1 RID: 13537 RVA: 0x001F82E6 File Offset: 0x001F64E6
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

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x001F82EF File Offset: 0x001F64EF
		// (set) Token: 0x060034E3 RID: 13539 RVA: 0x001F82F7 File Offset: 0x001F64F7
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

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060034E4 RID: 13540 RVA: 0x001F8300 File Offset: 0x001F6500
		// (set) Token: 0x060034E5 RID: 13541 RVA: 0x001F8308 File Offset: 0x001F6508
		[DataMember]
		public DateTime? WhenStarted
		{
			get
			{
				return this.WhenStartedField;
			}
			set
			{
				this.WhenStartedField = value;
			}
		}

		// Token: 0x040023E2 RID: 9186
		private ExtensionDataObject extensionDataField;

		// Token: 0x040023E3 RID: 9187
		private string ErrorCategoryField;

		// Token: 0x040023E4 RID: 9188
		private string PropertyNameField;

		// Token: 0x040023E5 RID: 9189
		private string PropertyValueField;

		// Token: 0x040023E6 RID: 9190
		private DateTime? WhenStartedField;
	}
}
