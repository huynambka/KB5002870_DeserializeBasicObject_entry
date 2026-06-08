using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000584 RID: 1412
	[KnownType(typeof(ServicePrincipalSearchDefinition))]
	[KnownType(typeof(ReferenceSearchDefinition))]
	[KnownType(typeof(ContactSearchDefinition))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "SearchDefinition", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[KnownType(typeof(GroupSearchDefinition))]
	[KnownType(typeof(GroupMemberSearchDefinition))]
	[KnownType(typeof(UserSearchDefinition))]
	[KnownType(typeof(RoleMemberSearchDefinition))]
	[KnownType(typeof(RoleScopedMemberSearchDefinition))]
	[KnownType(typeof(UserSearchByStrongAuthenticationDefinition))]
	[KnownType(typeof(AdministrativeUnitSearchDefinition))]
	[KnownType(typeof(AdministrativeUnitMemberSearchDefinition))]
	[KnownType(typeof(PartnerContractSearchDefinition))]
	[KnownType(typeof(DirSyncProvisioningErrorSearchDefinition))]
	internal class SearchDefinition : IExtensibleDataObject
	{
		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x001F7974 File Offset: 0x001F5B74
		// (set) Token: 0x060033C4 RID: 13252 RVA: 0x001F797C File Offset: 0x001F5B7C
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

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x001F7985 File Offset: 0x001F5B85
		// (set) Token: 0x060033C6 RID: 13254 RVA: 0x001F798D File Offset: 0x001F5B8D
		[DataMember]
		public int PageSize
		{
			get
			{
				return this.PageSizeField;
			}
			set
			{
				this.PageSizeField = value;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x001F7996 File Offset: 0x001F5B96
		// (set) Token: 0x060033C8 RID: 13256 RVA: 0x001F799E File Offset: 0x001F5B9E
		[DataMember]
		public string SearchString
		{
			get
			{
				return this.SearchStringField;
			}
			set
			{
				this.SearchStringField = value;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x060033C9 RID: 13257 RVA: 0x001F79A7 File Offset: 0x001F5BA7
		// (set) Token: 0x060033CA RID: 13258 RVA: 0x001F79AF File Offset: 0x001F5BAF
		[DataMember]
		public SortDirection SortDirection
		{
			get
			{
				return this.SortDirectionField;
			}
			set
			{
				this.SortDirectionField = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x060033CB RID: 13259 RVA: 0x001F79B8 File Offset: 0x001F5BB8
		// (set) Token: 0x060033CC RID: 13260 RVA: 0x001F79C0 File Offset: 0x001F5BC0
		[DataMember]
		public SortField SortField
		{
			get
			{
				return this.SortFieldField;
			}
			set
			{
				this.SortFieldField = value;
			}
		}

		// Token: 0x04002335 RID: 9013
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002336 RID: 9014
		private int PageSizeField;

		// Token: 0x04002337 RID: 9015
		private string SearchStringField;

		// Token: 0x04002338 RID: 9016
		private SortDirection SortDirectionField;

		// Token: 0x04002339 RID: 9017
		private SortField SortFieldField;
	}
}
