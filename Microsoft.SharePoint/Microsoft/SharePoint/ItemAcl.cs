using System;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E56 RID: 7766
	internal class ItemAcl : AclBase, IAcl
	{
		// Token: 0x060132FE RID: 78590 RVA: 0x0075E96A File Offset: 0x0075CB6A
		internal ItemAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CE6 RID: 23782
		// (get) Token: 0x060132FF RID: 78591 RVA: 0x0075E974 File Offset: 0x0075CB74
		public virtual string StrName
		{
			get
			{
				SPListItem splistItem = this.m_cbap.Securable as SPListItem;
				return splistItem.DisplayName;
			}
		}

		// Token: 0x17005CE7 RID: 23783
		// (get) Token: 0x06013300 RID: 78592 RVA: 0x0075E998 File Offset: 0x0075CB98
		public string StrWebUrl
		{
			get
			{
				return this.m_cbap.Web.Url;
			}
		}

		// Token: 0x17005CE8 RID: 23784
		// (get) Token: 0x06013301 RID: 78593 RVA: 0x0075E9AC File Offset: 0x0075CBAC
		public string StrUrl
		{
			get
			{
				SPListItem splistItem = this.m_cbap.Securable as SPListItem;
				string text = this.m_cbap.Web.Url + "/" + splistItem.Url;
				return SPHttpUtility.UrlPathEncode(text, false);
			}
		}

		// Token: 0x17005CE9 RID: 23785
		// (get) Token: 0x06013302 RID: 78594 RVA: 0x0075E9F4 File Offset: 0x0075CBF4
		public virtual string StrMailUrl
		{
			get
			{
				SPListItem splistItem = this.m_cbap.Securable as SPListItem;
				return string.Concat(new object[]
				{
					this.m_cbap.Web.Url,
					"/",
					splistItem.ParentList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url,
					"?ID=",
					splistItem.ID
				});
			}
		}

		// Token: 0x17005CEA RID: 23786
		// (get) Token: 0x06013303 RID: 78595 RVA: 0x0075EA6C File Offset: 0x0075CC6C
		public virtual string StrMailSubject
		{
			get
			{
				return SPResource.GetString("ACLAddItemSubject", new object[] { this.StrName });
			}
		}

		// Token: 0x17005CEB RID: 23787
		// (get) Token: 0x06013304 RID: 78596 RVA: 0x0075EA94 File Offset: 0x0075CC94
		public virtual string StrMailBody
		{
			get
			{
				return SPResource.GetString("ACLAddItemBody", new object[]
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

		// Token: 0x17005CEC RID: 23788
		// (get) Token: 0x06013305 RID: 78597 RVA: 0x0075EB48 File Offset: 0x0075CD48
		public virtual string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningItem_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CED RID: 23789
		// (get) Token: 0x06013306 RID: 78598 RVA: 0x0075EB60 File Offset: 0x0075CD60
		public virtual string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningItem_HasUniqueColumns_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CEE RID: 23790
		// (get) Token: 0x06013307 RID: 78599 RVA: 0x0075EB78 File Offset: 0x0075CD78
		public virtual string StrWarningToInherit
		{
			get
			{
				return this.m_cbap.GetResourceString("user_InheritWarningItem_TEXT", new object[0]);
			}
		}

		// Token: 0x17005CEF RID: 23791
		// (get) Token: 0x06013308 RID: 78600 RVA: 0x0075EB90 File Offset: 0x0075CD90
		public virtual string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionListItemUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionListItemUnique_V4", new object[0]);
			}
		}

		// Token: 0x17005CF0 RID: 23792
		// (get) Token: 0x06013309 RID: 78601 RVA: 0x0075EBDD File Offset: 0x0075CDDD
		public virtual string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionListItemInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005CF1 RID: 23793
		// (get) Token: 0x0601330A RID: 78602 RVA: 0x0075EC0E File Offset: 0x0075CE0E
		public virtual string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusListItemInherit", new object[0]);
			}
		}

		// Token: 0x17005CF2 RID: 23794
		// (get) Token: 0x0601330B RID: 78603 RVA: 0x0075EC26 File Offset: 0x0075CE26
		public virtual string StrUniquePermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusListItemUnique", new object[0]);
			}
		}

		// Token: 0x17005CF3 RID: 23795
		// (get) Token: 0x0601330C RID: 78604 RVA: 0x0075EC3E File Offset: 0x0075CE3E
		public virtual string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_item", new object[0]);
			}
		}

		// Token: 0x17005CF4 RID: 23796
		// (get) Token: 0x0601330D RID: 78605 RVA: 0x0075EC58 File Offset: 0x0075CE58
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

		// Token: 0x17005CF5 RID: 23797
		// (get) Token: 0x0601330E RID: 78606 RVA: 0x0075EC94 File Offset: 0x0075CE94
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

		// Token: 0x17005CF6 RID: 23798
		// (get) Token: 0x0601330F RID: 78607 RVA: 0x0075ECBA File Offset: 0x0075CEBA
		public virtual bool CanManageSharingLink
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005CF7 RID: 23799
		// (get) Token: 0x06013310 RID: 78608 RVA: 0x0075ECC0 File Offset: 0x0075CEC0
		public string StrItemID
		{
			get
			{
				string text = null;
				SPListItem splistItem = this.m_cbap.Securable as SPListItem;
				if (splistItem != null)
				{
					text = splistItem.ID.ToString(CultureInfo.InvariantCulture);
				}
				return text;
			}
		}
	}
}
