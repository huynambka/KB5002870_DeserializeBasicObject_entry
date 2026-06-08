using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000588 RID: 1416
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GroupSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class GroupSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x060033F2 RID: 13298 RVA: 0x001F7B02 File Offset: 0x001F5D02
		// (set) Token: 0x060033F3 RID: 13299 RVA: 0x001F7B0A File Offset: 0x001F5D0A
		[DataMember]
		public AccountSkuIdentifier AccountSku
		{
			get
			{
				return this.AccountSkuField;
			}
			set
			{
				this.AccountSkuField = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x060033F4 RID: 13300 RVA: 0x001F7B13 File Offset: 0x001F5D13
		// (set) Token: 0x060033F5 RID: 13301 RVA: 0x001F7B1B File Offset: 0x001F5D1B
		[DataMember]
		public GroupType? GroupType
		{
			get
			{
				return this.GroupTypeField;
			}
			set
			{
				this.GroupTypeField = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x060033F6 RID: 13302 RVA: 0x001F7B24 File Offset: 0x001F5D24
		// (set) Token: 0x060033F7 RID: 13303 RVA: 0x001F7B2C File Offset: 0x001F5D2C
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

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x060033F8 RID: 13304 RVA: 0x001F7B35 File Offset: 0x001F5D35
		// (set) Token: 0x060033F9 RID: 13305 RVA: 0x001F7B3D File Offset: 0x001F5D3D
		[DataMember]
		public bool? HasLicenseErrorsOnly
		{
			get
			{
				return this.HasLicenseErrorsOnlyField;
			}
			set
			{
				this.HasLicenseErrorsOnlyField = value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x060033FA RID: 13306 RVA: 0x001F7B46 File Offset: 0x001F5D46
		// (set) Token: 0x060033FB RID: 13307 RVA: 0x001F7B4E File Offset: 0x001F5D4E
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

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x060033FC RID: 13308 RVA: 0x001F7B57 File Offset: 0x001F5D57
		// (set) Token: 0x060033FD RID: 13309 RVA: 0x001F7B5F File Offset: 0x001F5D5F
		[DataMember]
		public bool? IsAgentRole
		{
			get
			{
				return this.IsAgentRoleField;
			}
			set
			{
				this.IsAgentRoleField = value;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060033FE RID: 13310 RVA: 0x001F7B68 File Offset: 0x001F5D68
		// (set) Token: 0x060033FF RID: 13311 RVA: 0x001F7B70 File Offset: 0x001F5D70
		[DataMember]
		public Guid? UserObjectId
		{
			get
			{
				return this.UserObjectIdField;
			}
			set
			{
				this.UserObjectIdField = value;
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x001F7B79 File Offset: 0x001F5D79
		// (set) Token: 0x06003401 RID: 13313 RVA: 0x001F7B81 File Offset: 0x001F5D81
		[DataMember]
		public string UserPrincipalName
		{
			get
			{
				return this.UserPrincipalNameField;
			}
			set
			{
				this.UserPrincipalNameField = value;
			}
		}

		// Token: 0x04002351 RID: 9041
		private AccountSkuIdentifier AccountSkuField;

		// Token: 0x04002352 RID: 9042
		private GroupType? GroupTypeField;

		// Token: 0x04002353 RID: 9043
		private bool? HasErrorsOnlyField;

		// Token: 0x04002354 RID: 9044
		private bool? HasLicenseErrorsOnlyField;

		// Token: 0x04002355 RID: 9045
		private string[] IncludedPropertiesField;

		// Token: 0x04002356 RID: 9046
		private bool? IsAgentRoleField;

		// Token: 0x04002357 RID: 9047
		private Guid? UserObjectIdField;

		// Token: 0x04002358 RID: 9048
		private string UserPrincipalNameField;
	}
}
