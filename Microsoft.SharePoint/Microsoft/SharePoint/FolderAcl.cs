using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E57 RID: 7767
	internal class FolderAcl : ItemAcl
	{
		// Token: 0x06013311 RID: 78609 RVA: 0x0075ECF8 File Offset: 0x0075CEF8
		internal FolderAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CF8 RID: 23800
		// (get) Token: 0x06013312 RID: 78610 RVA: 0x0075ED01 File Offset: 0x0075CF01
		public override string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningFolder_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CF9 RID: 23801
		// (get) Token: 0x06013313 RID: 78611 RVA: 0x0075ED19 File Offset: 0x0075CF19
		public override string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningFolder_HasUniqueColumns_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CFA RID: 23802
		// (get) Token: 0x06013314 RID: 78612 RVA: 0x0075ED34 File Offset: 0x0075CF34
		public override string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionFolderUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionFolderUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005CFB RID: 23803
		// (get) Token: 0x06013315 RID: 78613 RVA: 0x0075ED81 File Offset: 0x0075CF81
		public override string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionFolderInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005CFC RID: 23804
		// (get) Token: 0x06013316 RID: 78614 RVA: 0x0075EDB2 File Offset: 0x0075CFB2
		public override string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusFolderInherit", new object[0]);
			}
		}

		// Token: 0x17005CFD RID: 23805
		// (get) Token: 0x06013317 RID: 78615 RVA: 0x0075EDCA File Offset: 0x0075CFCA
		public override string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusFolderUnique", new object[0]);
			}
		}

		// Token: 0x17005CFE RID: 23806
		// (get) Token: 0x06013318 RID: 78616 RVA: 0x0075EDE2 File Offset: 0x0075CFE2
		public override string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_folder", new object[0]);
			}
		}
	}
}
