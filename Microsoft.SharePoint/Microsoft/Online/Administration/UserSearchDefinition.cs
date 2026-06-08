using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000585 RID: 1413
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserSearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class UserSearchDefinition : SearchDefinition
	{
		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x060033CE RID: 13262 RVA: 0x001F79D1 File Offset: 0x001F5BD1
		// (set) Token: 0x060033CF RID: 13263 RVA: 0x001F79D9 File Offset: 0x001F5BD9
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

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x060033D0 RID: 13264 RVA: 0x001F79E2 File Offset: 0x001F5BE2
		// (set) Token: 0x060033D1 RID: 13265 RVA: 0x001F79EA File Offset: 0x001F5BEA
		[DataMember]
		public bool? BlackberryUsersOnly
		{
			get
			{
				return this.BlackberryUsersOnlyField;
			}
			set
			{
				this.BlackberryUsersOnlyField = value;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060033D2 RID: 13266 RVA: 0x001F79F3 File Offset: 0x001F5BF3
		// (set) Token: 0x060033D3 RID: 13267 RVA: 0x001F79FB File Offset: 0x001F5BFB
		[DataMember]
		public string City
		{
			get
			{
				return this.CityField;
			}
			set
			{
				this.CityField = value;
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060033D4 RID: 13268 RVA: 0x001F7A04 File Offset: 0x001F5C04
		// (set) Token: 0x060033D5 RID: 13269 RVA: 0x001F7A0C File Offset: 0x001F5C0C
		[DataMember]
		public string Country
		{
			get
			{
				return this.CountryField;
			}
			set
			{
				this.CountryField = value;
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060033D6 RID: 13270 RVA: 0x001F7A15 File Offset: 0x001F5C15
		// (set) Token: 0x060033D7 RID: 13271 RVA: 0x001F7A1D File Offset: 0x001F5C1D
		[DataMember]
		public string Department
		{
			get
			{
				return this.DepartmentField;
			}
			set
			{
				this.DepartmentField = value;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060033D8 RID: 13272 RVA: 0x001F7A26 File Offset: 0x001F5C26
		// (set) Token: 0x060033D9 RID: 13273 RVA: 0x001F7A2E File Offset: 0x001F5C2E
		[DataMember]
		public string DomainName
		{
			get
			{
				return this.DomainNameField;
			}
			set
			{
				this.DomainNameField = value;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060033DA RID: 13274 RVA: 0x001F7A37 File Offset: 0x001F5C37
		// (set) Token: 0x060033DB RID: 13275 RVA: 0x001F7A3F File Offset: 0x001F5C3F
		[DataMember]
		public UserEnabledFilter? EnabledFilter
		{
			get
			{
				return this.EnabledFilterField;
			}
			set
			{
				this.EnabledFilterField = value;
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060033DC RID: 13276 RVA: 0x001F7A48 File Offset: 0x001F5C48
		// (set) Token: 0x060033DD RID: 13277 RVA: 0x001F7A50 File Offset: 0x001F5C50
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

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060033DE RID: 13278 RVA: 0x001F7A59 File Offset: 0x001F5C59
		// (set) Token: 0x060033DF RID: 13279 RVA: 0x001F7A61 File Offset: 0x001F5C61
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

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060033E0 RID: 13280 RVA: 0x001F7A6A File Offset: 0x001F5C6A
		// (set) Token: 0x060033E1 RID: 13281 RVA: 0x001F7A72 File Offset: 0x001F5C72
		[DataMember]
		public IndirectLicenseFilter IndirectLicenseFilter
		{
			get
			{
				return this.IndirectLicenseFilterField;
			}
			set
			{
				this.IndirectLicenseFilterField = value;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060033E2 RID: 13282 RVA: 0x001F7A7B File Offset: 0x001F5C7B
		// (set) Token: 0x060033E3 RID: 13283 RVA: 0x001F7A83 File Offset: 0x001F5C83
		[DataMember]
		public bool? LicenseReconciliationNeededOnly
		{
			get
			{
				return this.LicenseReconciliationNeededOnlyField;
			}
			set
			{
				this.LicenseReconciliationNeededOnlyField = value;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x060033E4 RID: 13284 RVA: 0x001F7A8C File Offset: 0x001F5C8C
		// (set) Token: 0x060033E5 RID: 13285 RVA: 0x001F7A94 File Offset: 0x001F5C94
		[DataMember]
		public bool? ReturnDeletedUsers
		{
			get
			{
				return this.ReturnDeletedUsersField;
			}
			set
			{
				this.ReturnDeletedUsersField = value;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x060033E6 RID: 13286 RVA: 0x001F7A9D File Offset: 0x001F5C9D
		// (set) Token: 0x060033E7 RID: 13287 RVA: 0x001F7AA5 File Offset: 0x001F5CA5
		[DataMember]
		public string State
		{
			get
			{
				return this.StateField;
			}
			set
			{
				this.StateField = value;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x060033E8 RID: 13288 RVA: 0x001F7AAE File Offset: 0x001F5CAE
		// (set) Token: 0x060033E9 RID: 13289 RVA: 0x001F7AB6 File Offset: 0x001F5CB6
		[DataMember]
		public bool? Synchronized
		{
			get
			{
				return this.SynchronizedField;
			}
			set
			{
				this.SynchronizedField = value;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x060033EA RID: 13290 RVA: 0x001F7ABF File Offset: 0x001F5CBF
		// (set) Token: 0x060033EB RID: 13291 RVA: 0x001F7AC7 File Offset: 0x001F5CC7
		[DataMember]
		public string Title
		{
			get
			{
				return this.TitleField;
			}
			set
			{
				this.TitleField = value;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x060033EC RID: 13292 RVA: 0x001F7AD0 File Offset: 0x001F5CD0
		// (set) Token: 0x060033ED RID: 13293 RVA: 0x001F7AD8 File Offset: 0x001F5CD8
		[DataMember]
		public bool? UnlicensedUsersOnly
		{
			get
			{
				return this.UnlicensedUsersOnlyField;
			}
			set
			{
				this.UnlicensedUsersOnlyField = value;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x060033EE RID: 13294 RVA: 0x001F7AE1 File Offset: 0x001F5CE1
		// (set) Token: 0x060033EF RID: 13295 RVA: 0x001F7AE9 File Offset: 0x001F5CE9
		[DataMember]
		public string UsageLocation
		{
			get
			{
				return this.UsageLocationField;
			}
			set
			{
				this.UsageLocationField = value;
			}
		}

		// Token: 0x0400233A RID: 9018
		private AccountSkuIdentifier AccountSkuField;

		// Token: 0x0400233B RID: 9019
		private bool? BlackberryUsersOnlyField;

		// Token: 0x0400233C RID: 9020
		private string CityField;

		// Token: 0x0400233D RID: 9021
		private string CountryField;

		// Token: 0x0400233E RID: 9022
		private string DepartmentField;

		// Token: 0x0400233F RID: 9023
		private string DomainNameField;

		// Token: 0x04002340 RID: 9024
		private UserEnabledFilter? EnabledFilterField;

		// Token: 0x04002341 RID: 9025
		private bool? HasErrorsOnlyField;

		// Token: 0x04002342 RID: 9026
		private string[] IncludedPropertiesField;

		// Token: 0x04002343 RID: 9027
		private IndirectLicenseFilter IndirectLicenseFilterField;

		// Token: 0x04002344 RID: 9028
		private bool? LicenseReconciliationNeededOnlyField;

		// Token: 0x04002345 RID: 9029
		private bool? ReturnDeletedUsersField;

		// Token: 0x04002346 RID: 9030
		private string StateField;

		// Token: 0x04002347 RID: 9031
		private bool? SynchronizedField;

		// Token: 0x04002348 RID: 9032
		private string TitleField;

		// Token: 0x04002349 RID: 9033
		private bool? UnlicensedUsersOnlyField;

		// Token: 0x0400234A RID: 9034
		private string UsageLocationField;
	}
}
