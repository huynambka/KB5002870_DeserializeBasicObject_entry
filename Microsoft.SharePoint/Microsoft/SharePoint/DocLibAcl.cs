using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E55 RID: 7765
	internal class DocLibAcl : ListAcl
	{
		// Token: 0x060132F4 RID: 78580 RVA: 0x0075E79D File Offset: 0x0075C99D
		internal DocLibAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CDD RID: 23773
		// (get) Token: 0x060132F5 RID: 78581 RVA: 0x0075E7A8 File Offset: 0x0075C9A8
		public override string StrMailSubject
		{
			get
			{
				return SPResource.GetString("ACLAddDocLibSubject", new object[] { this.StrName });
			}
		}

		// Token: 0x17005CDE RID: 23774
		// (get) Token: 0x060132F6 RID: 78582 RVA: 0x0075E7D0 File Offset: 0x0075C9D0
		public override string StrMailBody
		{
			get
			{
				return SPResource.GetString("ACLAddDocLibBody", new object[]
				{
					string.Concat(new string[]
					{
						"<a href=\"",
						SPHttpUtility.UrlPathEncode(this.StrMailUrl, true, false),
						"\">",
						SPHttpUtility.HtmlEncode(this.StrMailUrl),
						"</a>"
					}),
					SPHttpUtility.HtmlEncode(this.m_cbap.Web.CurrentUser.Name),
					SPHttpUtility.HtmlEncode(this.m_cbap.Web.CurrentUser.LoginName),
					SPHttpUtility.HtmlEncode(this.m_cbap.StrRoleBindings)
				});
			}
		}

		// Token: 0x17005CDF RID: 23775
		// (get) Token: 0x060132F7 RID: 78583 RVA: 0x0075E884 File Offset: 0x0075CA84
		public override string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningDoclib_Text", new object[0]);
			}
		}

		// Token: 0x17005CE0 RID: 23776
		// (get) Token: 0x060132F8 RID: 78584 RVA: 0x0075E89C File Offset: 0x0075CA9C
		public override string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17005CE1 RID: 23777
		// (get) Token: 0x060132F9 RID: 78585 RVA: 0x0075E8A4 File Offset: 0x0075CAA4
		public override string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionDocLibUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionDocLibUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005CE2 RID: 23778
		// (get) Token: 0x060132FA RID: 78586 RVA: 0x0075E8F1 File Offset: 0x0075CAF1
		public override string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionDocLibInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005CE3 RID: 23779
		// (get) Token: 0x060132FB RID: 78587 RVA: 0x0075E922 File Offset: 0x0075CB22
		public override string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusDocLibInherit", new object[0]);
			}
		}

		// Token: 0x17005CE4 RID: 23780
		// (get) Token: 0x060132FC RID: 78588 RVA: 0x0075E93A File Offset: 0x0075CB3A
		public override string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusDocLibUnique", new object[0]);
			}
		}

		// Token: 0x17005CE5 RID: 23781
		// (get) Token: 0x060132FD RID: 78589 RVA: 0x0075E952 File Offset: 0x0075CB52
		public override string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_doclib", new object[0]);
			}
		}
	}
}
