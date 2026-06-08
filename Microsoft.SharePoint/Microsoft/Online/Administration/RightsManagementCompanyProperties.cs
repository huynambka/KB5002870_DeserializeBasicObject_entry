using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D9 RID: 1497
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "RightsManagementCompanyProperties", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class RightsManagementCompanyProperties : IExtensibleDataObject
	{
		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x001F93EF File Offset: 0x001F75EF
		// (set) Token: 0x060036E5 RID: 14053 RVA: 0x001F93F7 File Offset: 0x001F75F7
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

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x060036E6 RID: 14054 RVA: 0x001F9400 File Offset: 0x001F7600
		// (set) Token: 0x060036E7 RID: 14055 RVA: 0x001F9408 File Offset: 0x001F7608
		[DataMember]
		public RightsManagementCompanyKey[] CompanyKeys
		{
			get
			{
				return this.CompanyKeysField;
			}
			set
			{
				this.CompanyKeysField = value;
			}
		}

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x060036E8 RID: 14056 RVA: 0x001F9411 File Offset: 0x001F7611
		// (set) Token: 0x060036E9 RID: 14057 RVA: 0x001F9419 File Offset: 0x001F7619
		[DataMember]
		public RightsManagementCompanyConfiguration Configuration
		{
			get
			{
				return this.ConfigurationField;
			}
			set
			{
				this.ConfigurationField = value;
			}
		}

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x060036EA RID: 14058 RVA: 0x001F9422 File Offset: 0x001F7622
		// (set) Token: 0x060036EB RID: 14059 RVA: 0x001F942A File Offset: 0x001F762A
		[DataMember]
		public RightsManagementCompanyConfiguration[] LastKnownGoodConfiguration
		{
			get
			{
				return this.LastKnownGoodConfigurationField;
			}
			set
			{
				this.LastKnownGoodConfigurationField = value;
			}
		}

		// Token: 0x0400259F RID: 9631
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025A0 RID: 9632
		private RightsManagementCompanyKey[] CompanyKeysField;

		// Token: 0x040025A1 RID: 9633
		private RightsManagementCompanyConfiguration ConfigurationField;

		// Token: 0x040025A2 RID: 9634
		private RightsManagementCompanyConfiguration[] LastKnownGoodConfigurationField;
	}
}
