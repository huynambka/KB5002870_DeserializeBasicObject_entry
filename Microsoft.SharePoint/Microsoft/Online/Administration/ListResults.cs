using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E3 RID: 1507
	[KnownType(typeof(ListGroupResults))]
	[KnownType(typeof(ListUserResults))]
	[KnownType(typeof(ListRoleScopedMemberResults))]
	[KnownType(typeof(ListRoleMemberResults))]
	[KnownType(typeof(ListGroupMemberResults))]
	[KnownType(typeof(ListObjectReferenceResults))]
	[KnownType(typeof(ListServicePrincipalResults))]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ListResults", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[KnownType(typeof(ListAdministrativeUnitResults))]
	[KnownType(typeof(ListAdministrativeUnitMemberResults))]
	[KnownType(typeof(ListPartnerContractResults))]
	[KnownType(typeof(ListObjectsWithDirSyncErrorResults))]
	[KnownType(typeof(ListContactResults))]
	internal class ListResults : IExtensibleDataObject
	{
		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06003743 RID: 14147 RVA: 0x001F9713 File Offset: 0x001F7913
		// (set) Token: 0x06003744 RID: 14148 RVA: 0x001F971B File Offset: 0x001F791B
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

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x001F9724 File Offset: 0x001F7924
		// (set) Token: 0x06003746 RID: 14150 RVA: 0x001F972C File Offset: 0x001F792C
		[DataMember]
		public bool IsFirstPage
		{
			get
			{
				return this.IsFirstPageField;
			}
			set
			{
				this.IsFirstPageField = value;
			}
		}

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x001F9735 File Offset: 0x001F7935
		// (set) Token: 0x06003748 RID: 14152 RVA: 0x001F973D File Offset: 0x001F793D
		[DataMember]
		public bool IsLastPage
		{
			get
			{
				return this.IsLastPageField;
			}
			set
			{
				this.IsLastPageField = value;
			}
		}

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x001F9746 File Offset: 0x001F7946
		// (set) Token: 0x0600374A RID: 14154 RVA: 0x001F974E File Offset: 0x001F794E
		[DataMember]
		public byte[] ListContext
		{
			get
			{
				return this.ListContextField;
			}
			set
			{
				this.ListContextField = value;
			}
		}

		// Token: 0x040025D6 RID: 9686
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025D7 RID: 9687
		private bool IsFirstPageField;

		// Token: 0x040025D8 RID: 9688
		private bool IsLastPageField;

		// Token: 0x040025D9 RID: 9689
		private byte[] ListContextField;
	}
}
