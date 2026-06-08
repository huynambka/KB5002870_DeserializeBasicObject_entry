using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E54 RID: 7764
	internal class ListAcl : AclBase, IAcl
	{
		// Token: 0x060132E2 RID: 78562 RVA: 0x0075E4E2 File Offset: 0x0075C6E2
		internal ListAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CCC RID: 23756
		// (get) Token: 0x060132E3 RID: 78563 RVA: 0x0075E4EB File Offset: 0x0075C6EB
		public string StrWebUrl
		{
			get
			{
				return this.m_cbap.Web.Url;
			}
		}

		// Token: 0x17005CCD RID: 23757
		// (get) Token: 0x060132E4 RID: 78564 RVA: 0x0075E4FD File Offset: 0x0075C6FD
		public string StrUrl
		{
			get
			{
				return this.StrMailUrl;
			}
		}

		// Token: 0x17005CCE RID: 23758
		// (get) Token: 0x060132E5 RID: 78565 RVA: 0x0075E508 File Offset: 0x0075C708
		public virtual string StrMailUrl
		{
			get
			{
				Uri uri = new Uri(this.m_cbap.Web.Url);
				return uri.GetLeftPart(UriPartial.Authority) + this.m_cbap.m_list.DefaultViewUrl;
			}
		}

		// Token: 0x17005CCF RID: 23759
		// (get) Token: 0x060132E6 RID: 78566 RVA: 0x0075E547 File Offset: 0x0075C747
		public virtual string StrName
		{
			get
			{
				return this.m_cbap.m_list.Title;
			}
		}

		// Token: 0x17005CD0 RID: 23760
		// (get) Token: 0x060132E7 RID: 78567 RVA: 0x0075E55C File Offset: 0x0075C75C
		public virtual string StrMailSubject
		{
			get
			{
				return SPResource.GetString("ACLAddListSubject", new object[] { this.StrName });
			}
		}

		// Token: 0x17005CD1 RID: 23761
		// (get) Token: 0x060132E8 RID: 78568 RVA: 0x0075E584 File Offset: 0x0075C784
		public virtual string StrMailBody
		{
			get
			{
				return SPResource.GetString("ACLAddListBody", new object[]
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

		// Token: 0x17005CD2 RID: 23762
		// (get) Token: 0x060132E9 RID: 78569 RVA: 0x0075E638 File Offset: 0x0075C838
		public virtual string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningList_Text", new object[0]);
			}
		}

		// Token: 0x17005CD3 RID: 23763
		// (get) Token: 0x060132EA RID: 78570 RVA: 0x0075E650 File Offset: 0x0075C850
		public virtual string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17005CD4 RID: 23764
		// (get) Token: 0x060132EB RID: 78571 RVA: 0x0075E657 File Offset: 0x0075C857
		public virtual string StrWarningToInherit
		{
			get
			{
				return this.m_cbap.GetResourceString("user_InheritWarningList_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CD5 RID: 23765
		// (get) Token: 0x060132EC RID: 78572 RVA: 0x0075E670 File Offset: 0x0075C870
		public virtual string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionListUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionListUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005CD6 RID: 23766
		// (get) Token: 0x060132ED RID: 78573 RVA: 0x0075E6BD File Offset: 0x0075C8BD
		public virtual string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionListInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005CD7 RID: 23767
		// (get) Token: 0x060132EE RID: 78574 RVA: 0x0075E6EE File Offset: 0x0075C8EE
		public virtual string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusListInherit", new object[0]);
			}
		}

		// Token: 0x17005CD8 RID: 23768
		// (get) Token: 0x060132EF RID: 78575 RVA: 0x0075E706 File Offset: 0x0075C906
		public virtual string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusListUnique", new object[0]);
			}
		}

		// Token: 0x17005CD9 RID: 23769
		// (get) Token: 0x060132F0 RID: 78576 RVA: 0x0075E71E File Offset: 0x0075C91E
		public virtual string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_list", new object[0]);
			}
		}

		// Token: 0x17005CDA RID: 23770
		// (get) Token: 0x060132F1 RID: 78577 RVA: 0x0075E738 File Offset: 0x0075C938
		public string StrListID
		{
			get
			{
				string text = null;
				if (this.m_cbap.m_list != null)
				{
					text = this.m_cbap.m_list.ID.ToString();
				}
				return text;
			}
		}

		// Token: 0x17005CDB RID: 23771
		// (get) Token: 0x060132F2 RID: 78578 RVA: 0x0075E774 File Offset: 0x0075C974
		public bool IrmEnabled
		{
			get
			{
				bool flag = false;
				SPList list = this.m_cbap.m_list;
				if (list != null)
				{
					flag = list.IrmEnabled;
				}
				return flag;
			}
		}

		// Token: 0x17005CDC RID: 23772
		// (get) Token: 0x060132F3 RID: 78579 RVA: 0x0075E79A File Offset: 0x0075C99A
		public bool CanManageSharingLink
		{
			get
			{
				return false;
			}
		}
	}
}
