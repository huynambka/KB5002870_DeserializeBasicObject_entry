using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E59 RID: 7769
	internal class DocumentAcl : DocLibFolderAcl
	{
		// Token: 0x06013323 RID: 78627 RVA: 0x0075EF45 File Offset: 0x0075D145
		internal DocumentAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005D08 RID: 23816
		// (get) Token: 0x06013324 RID: 78628 RVA: 0x0075EF4E File Offset: 0x0075D14E
		public override string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningDocument_Text", new object[0]);
			}
		}

		// Token: 0x17005D09 RID: 23817
		// (get) Token: 0x06013325 RID: 78629 RVA: 0x0075EF66 File Offset: 0x0075D166
		public override string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningDocument_HasUniqueColumns_Text", new object[0]);
			}
		}

		// Token: 0x17005D0A RID: 23818
		// (get) Token: 0x06013326 RID: 78630 RVA: 0x0075EF80 File Offset: 0x0075D180
		public override string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionDocumentUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionDocumentUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005D0B RID: 23819
		// (get) Token: 0x06013327 RID: 78631 RVA: 0x0075EFCD File Offset: 0x0075D1CD
		public override string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionDocumentInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005D0C RID: 23820
		// (get) Token: 0x06013328 RID: 78632 RVA: 0x0075EFFE File Offset: 0x0075D1FE
		public override string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusDocumentInherit", new object[0]);
			}
		}

		// Token: 0x17005D0D RID: 23821
		// (get) Token: 0x06013329 RID: 78633 RVA: 0x0075F016 File Offset: 0x0075D216
		public override string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusDocumentUnique", new object[0]);
			}
		}

		// Token: 0x17005D0E RID: 23822
		// (get) Token: 0x0601332A RID: 78634 RVA: 0x0075F02E File Offset: 0x0075D22E
		public override string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_document", new object[0]);
			}
		}
	}
}
