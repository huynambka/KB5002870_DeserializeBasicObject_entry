using System;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E58 RID: 7768
	internal class DocLibFolderAcl : ItemAcl
	{
		// Token: 0x06013319 RID: 78617 RVA: 0x0075EDFA File Offset: 0x0075CFFA
		internal DocLibFolderAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CFF RID: 23807
		// (get) Token: 0x0601331A RID: 78618 RVA: 0x0075EE03 File Offset: 0x0075D003
		public override string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningDocLibFolder_TEXT", new object[0]);
			}
		}

		// Token: 0x17005D00 RID: 23808
		// (get) Token: 0x0601331B RID: 78619 RVA: 0x0075EE1B File Offset: 0x0075D01B
		public override string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningDocLibFolder_HasUniqueColumns_TEXT", new object[0]);
			}
		}

		// Token: 0x17005D01 RID: 23809
		// (get) Token: 0x0601331C RID: 78620 RVA: 0x0075EE33 File Offset: 0x0075D033
		public override string StrWarningToInherit
		{
			get
			{
				return this.m_cbap.GetResourceString("user_InheritWarningDocument_TEXT", new object[0]);
			}
		}

		// Token: 0x17005D02 RID: 23810
		// (get) Token: 0x0601331D RID: 78621 RVA: 0x0075EE4C File Offset: 0x0075D04C
		public override string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005D03 RID: 23811
		// (get) Token: 0x0601331E RID: 78622 RVA: 0x0075EE99 File Offset: 0x0075D099
		public override string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionFolderInDoclibInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005D04 RID: 23812
		// (get) Token: 0x0601331F RID: 78623 RVA: 0x0075EECA File Offset: 0x0075D0CA
		public override string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusFolderInDoclibInherit", new object[0]);
			}
		}

		// Token: 0x17005D05 RID: 23813
		// (get) Token: 0x06013320 RID: 78624 RVA: 0x0075EEE2 File Offset: 0x0075D0E2
		public override string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusFolderInDoclibUnique", new object[0]);
			}
		}

		// Token: 0x17005D06 RID: 23814
		// (get) Token: 0x06013321 RID: 78625 RVA: 0x0075EEFA File Offset: 0x0075D0FA
		public override string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_folder", new object[0]);
			}
		}

		// Token: 0x17005D07 RID: 23815
		// (get) Token: 0x06013322 RID: 78626 RVA: 0x0075EF14 File Offset: 0x0075D114
		public override bool CanManageSharingLink
		{
			get
			{
				SPListItem splistItem = this.m_cbap.Securable as SPListItem;
				ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem);
				return ispshareableByLinkObject != null && ispshareableByLinkObject.CanManageSharingLink(false);
			}
		}
	}
}
