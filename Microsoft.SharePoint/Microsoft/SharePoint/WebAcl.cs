using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E53 RID: 7763
	internal class WebAcl : AclBase, IAcl
	{
		// Token: 0x060132D1 RID: 78545 RVA: 0x0075E23E File Offset: 0x0075C43E
		internal WebAcl(SharingBase cbap)
			: base(cbap)
		{
		}

		// Token: 0x17005CBC RID: 23740
		// (get) Token: 0x060132D2 RID: 78546 RVA: 0x0075E248 File Offset: 0x0075C448
		public string StrName
		{
			get
			{
				SPWeb spweb = this.m_cbap.Securable as SPWeb;
				return spweb.Title;
			}
		}

		// Token: 0x17005CBD RID: 23741
		// (get) Token: 0x060132D3 RID: 78547 RVA: 0x0075E26C File Offset: 0x0075C46C
		public string StrWebUrl
		{
			get
			{
				return this.m_cbap.Web.Url;
			}
		}

		// Token: 0x17005CBE RID: 23742
		// (get) Token: 0x060132D4 RID: 78548 RVA: 0x0075E27E File Offset: 0x0075C47E
		public string StrUrl
		{
			get
			{
				return this.m_cbap.Web.Url;
			}
		}

		// Token: 0x17005CBF RID: 23743
		// (get) Token: 0x060132D5 RID: 78549 RVA: 0x0075E290 File Offset: 0x0075C490
		public string StrMailUrl
		{
			get
			{
				return this.m_cbap.Web.Url;
			}
		}

		// Token: 0x17005CC0 RID: 23744
		// (get) Token: 0x060132D6 RID: 78550 RVA: 0x0075E2A4 File Offset: 0x0075C4A4
		public string StrMailSubject
		{
			get
			{
				return SPResource.GetString("ACLAddWebSubject", new object[] { this.StrName });
			}
		}

		// Token: 0x17005CC1 RID: 23745
		// (get) Token: 0x060132D7 RID: 78551 RVA: 0x0075E2CC File Offset: 0x0075C4CC
		public string StrMailBody
		{
			get
			{
				return SPResource.GetString("ACLAddWebBody", new object[]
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

		// Token: 0x17005CC2 RID: 23746
		// (get) Token: 0x060132D8 RID: 78552 RVA: 0x0075E380 File Offset: 0x0075C580
		public string StrWarningToUnique
		{
			get
			{
				return this.m_cbap.GetResourceString("user_UniqueWarningWeb_Text", new object[0]);
			}
		}

		// Token: 0x17005CC3 RID: 23747
		// (get) Token: 0x060132D9 RID: 78553 RVA: 0x0075E398 File Offset: 0x0075C598
		public string StrWarningToUniqueHasUniqueColumns
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17005CC4 RID: 23748
		// (get) Token: 0x060132DA RID: 78554 RVA: 0x0075E39F File Offset: 0x0075C59F
		public string StrWarningToInherit
		{
			get
			{
				return this.m_cbap.GetVersionedResourceString15("user_InheritWarningWeb_Text", new object[0]);
			}
		}

		// Token: 0x17005CC5 RID: 23749
		// (get) Token: 0x060132DB RID: 78555 RVA: 0x0075E3B8 File Offset: 0x0075C5B8
		public string StrUniquePermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion >= 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionWebUnique_V4", new object[0]);
				}
				if (!this.m_cbap.Web.IsRootWeb)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionWebUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagedescriptionWebRoot", new object[0]);
			}
		}

		// Token: 0x17005CC6 RID: 23750
		// (get) Token: 0x060132DC RID: 78556 RVA: 0x0075E42E File Offset: 0x0075C62E
		public string StrInheritedPermPageDescription
		{
			get
			{
				if (this.m_cbap.Web.UIVersion < 4)
				{
					return this.m_cbap.GetResourceString("user_pagedescriptionWebInherit", new object[0]);
				}
				return string.Empty;
			}
		}

		// Token: 0x17005CC7 RID: 23751
		// (get) Token: 0x060132DD RID: 78557 RVA: 0x0075E45F File Offset: 0x0075C65F
		public string StrInheritedPermPageStatus
		{
			get
			{
				return this.m_cbap.GetResourceString("user_pagestatusWebInherit", new object[0]);
			}
		}

		// Token: 0x17005CC8 RID: 23752
		// (get) Token: 0x060132DE RID: 78558 RVA: 0x0075E478 File Offset: 0x0075C678
		public string StrUniquePermPageStatus
		{
			get
			{
				if (!this.m_cbap.Web.IsRootWeb)
				{
					return this.m_cbap.GetResourceString("user_pagestatusWebUnique", new object[0]);
				}
				return this.m_cbap.GetResourceString("user_pagestatusWebRoot", new object[0]);
			}
		}

		// Token: 0x17005CC9 RID: 23753
		// (get) Token: 0x060132DF RID: 78559 RVA: 0x0075E4C4 File Offset: 0x0075C6C4
		public string StrObjectType
		{
			get
			{
				return this.m_cbap.GetResourceString("user_object_type_web", new object[0]);
			}
		}

		// Token: 0x17005CCA RID: 23754
		// (get) Token: 0x060132E0 RID: 78560 RVA: 0x0075E4DC File Offset: 0x0075C6DC
		public bool IrmEnabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005CCB RID: 23755
		// (get) Token: 0x060132E1 RID: 78561 RVA: 0x0075E4DF File Offset: 0x0075C6DF
		public bool CanManageSharingLink
		{
			get
			{
				return false;
			}
		}
	}
}
