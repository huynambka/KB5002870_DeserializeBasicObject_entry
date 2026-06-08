using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F7 RID: 1527
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LicenseErrorDetail", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class LicenseErrorDetail : IExtensibleDataObject
	{
		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x060037E6 RID: 14310 RVA: 0x001F9C73 File Offset: 0x001F7E73
		// (set) Token: 0x060037E7 RID: 14311 RVA: 0x001F9C7B File Offset: 0x001F7E7B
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

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x060037E8 RID: 14312 RVA: 0x001F9C84 File Offset: 0x001F7E84
		// (set) Token: 0x060037E9 RID: 14313 RVA: 0x001F9C8C File Offset: 0x001F7E8C
		[DataMember]
		public string[] DependsOnServicePlans
		{
			get
			{
				return this.DependsOnServicePlansField;
			}
			set
			{
				this.DependsOnServicePlansField = value;
			}
		}

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x060037EA RID: 14314 RVA: 0x001F9C95 File Offset: 0x001F7E95
		// (set) Token: 0x060037EB RID: 14315 RVA: 0x001F9C9D File Offset: 0x001F7E9D
		[DataMember]
		public LicenseErrorType ErrorType
		{
			get
			{
				return this.ErrorTypeField;
			}
			set
			{
				this.ErrorTypeField = value;
			}
		}

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x060037EC RID: 14316 RVA: 0x001F9CA6 File Offset: 0x001F7EA6
		// (set) Token: 0x060037ED RID: 14317 RVA: 0x001F9CAE File Offset: 0x001F7EAE
		[DataMember]
		public bool IsWarning
		{
			get
			{
				return this.IsWarningField;
			}
			set
			{
				this.IsWarningField = value;
			}
		}

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x060037EE RID: 14318 RVA: 0x001F9CB7 File Offset: 0x001F7EB7
		// (set) Token: 0x060037EF RID: 14319 RVA: 0x001F9CBF File Offset: 0x001F7EBF
		[DataMember]
		public string[] ServicePlans
		{
			get
			{
				return this.ServicePlansField;
			}
			set
			{
				this.ServicePlansField = value;
			}
		}

		// Token: 0x04002622 RID: 9762
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002623 RID: 9763
		private string[] DependsOnServicePlansField;

		// Token: 0x04002624 RID: 9764
		private LicenseErrorType ErrorTypeField;

		// Token: 0x04002625 RID: 9765
		private bool IsWarningField;

		// Token: 0x04002626 RID: 9766
		private string[] ServicePlansField;
	}
}
