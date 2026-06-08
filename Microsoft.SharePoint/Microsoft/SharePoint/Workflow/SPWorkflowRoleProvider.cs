using System;
using System.Collections.Generic;
using System.Globalization;
using System.Workflow.Activities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200250C RID: 9484
	[Serializable]
	internal class SPWorkflowRoleProvider : WorkflowRole, IDisposable
	{
		// Token: 0x060173B3 RID: 95155 RVA: 0x008E1AD8 File Offset: 0x008DFCD8
		public SPWorkflowRoleProvider(SPWeb web, string Name, SPWorkflowRoleProviderType wftype)
		{
			this.m_name = Name;
			this.m_web_url = web.Url;
			this.m_web = web;
			this.m_wftype = wftype;
			if (wftype == SPWorkflowRoleProviderType.Group && this.FindGroup() == null)
			{
				throw new ArgumentException();
			}
		}

		// Token: 0x060173B4 RID: 95156 RVA: 0x008E1B14 File Offset: 0x008DFD14
		public SPWorkflowRoleProvider(object obj, SPBasePermissions perm, SPWorkflowRoleProviderType wftype)
		{
			this.m_perm = perm;
			this.m_wftype = wftype;
			this.m_name = string.Format(CultureInfo.InvariantCulture, "Permission_{0:X}", new object[] { perm });
			if (obj is SPWeb)
			{
				SPWeb spweb = obj as SPWeb;
				this.m_web_url = spweb.Url;
				this.m_spobjtype = SPObjectType.Web;
				this.m_web = spweb;
				return;
			}
			if (obj is SPList)
			{
				SPList splist = obj as SPList;
				this.list_id = splist.ID;
				this.m_web_url = splist.ParentWeb.Url;
				this.m_spobjtype = SPObjectType.List;
				this.m_web = splist.ParentWeb;
				return;
			}
			if (obj is SPListItem)
			{
				SPListItem splistItem = obj as SPListItem;
				this.item_id = splistItem.UniqueId;
				this.list_id = splistItem.ParentList.ID;
				this.m_web_url = splistItem.ParentList.ParentWeb.Url;
				this.m_spobjtype = SPObjectType.Item;
				this.m_web = splistItem.Web;
				return;
			}
			throw new SPException(SPResource.GetString("SPWorkflowRoleProviderException", new object[0]));
		}

		// Token: 0x060173B5 RID: 95157 RVA: 0x008E1C30 File Offset: 0x008DFE30
		public void Dispose()
		{
			if (this.m_site != null)
			{
				this.m_web.Close();
				this.m_web = null;
				this.m_site.Close();
				this.m_site = null;
			}
		}

		// Token: 0x060173B6 RID: 95158 RVA: 0x008E1C5E File Offset: 0x008DFE5E
		private void EnsureM_Web()
		{
			if (this.m_web != null)
			{
				return;
			}
			this.m_site = new SPSite(this.m_web_url);
			this.m_web = this.m_site.OpenWeb();
		}

		// Token: 0x17006EF4 RID: 28404
		// (get) Token: 0x060173B7 RID: 95159 RVA: 0x008E1C8B File Offset: 0x008DFE8B
		// (set) Token: 0x060173B8 RID: 95160 RVA: 0x008E1C93 File Offset: 0x008DFE93
		public override string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x060173B9 RID: 95161 RVA: 0x008E1C9C File Offset: 0x008DFE9C
		private SPGroup FindGroup()
		{
			foreach (object obj in this.m_web.SiteGroups)
			{
				SPGroup spgroup = (SPGroup)obj;
				if (string.Compare(this.m_name, spgroup.Name, true, CultureInfo.InvariantCulture) == 0)
				{
					return spgroup;
				}
			}
			return null;
		}

		// Token: 0x060173BA RID: 95162 RVA: 0x008E1D14 File Offset: 0x008DFF14
		private IList<string> Group_GetIdentityReferences()
		{
			if (this.irs != null)
			{
				return this.irs;
			}
			this.EnsureM_Web();
			this.irs = new List<string>(0);
			SPGroup spgroup = this.FindGroup();
			if (spgroup == null)
			{
				return this.irs;
			}
			foreach (object obj in spgroup.Users)
			{
				SPUser spuser = (SPUser)obj;
				this.irs.Add(spuser.LoginName);
			}
			return this.irs;
		}

		// Token: 0x060173BB RID: 95163 RVA: 0x008E1DB0 File Offset: 0x008DFFB0
		private bool Group_IncludesIdentity(string identity)
		{
			if (this.irs != null)
			{
				foreach (string text in this.irs)
				{
					if (string.Compare(text, identity, true, CultureInfo.InvariantCulture) == 0)
					{
						return true;
					}
				}
			}
			this.EnsureM_Web();
			SPGroup spgroup = this.FindGroup();
			return spgroup != null && this.GetUserForIdentity(spgroup.Users, identity) != null;
		}

		// Token: 0x060173BC RID: 95164 RVA: 0x008E1E40 File Offset: 0x008E0040
		private IList<string> Perm_GetIdentityReferences()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060173BD RID: 95165 RVA: 0x008E1E48 File Offset: 0x008E0048
		private bool Perm_IncludesIdentity(string identity)
		{
			this.EnsureM_Web();
			SPUser spuser = this.GetUserForIdentity(this.m_web.Users, identity);
			if (spuser == null)
			{
				spuser = this.GetUserForIdentity(this.m_web.SiteUsers, identity);
			}
			if (spuser == null)
			{
				return false;
			}
			if (this.m_spobjtype == SPObjectType.Web)
			{
				return SPUtility.DoesUserHavePermissions(spuser, this.m_perm, this.m_web);
			}
			if (this.m_spobjtype == SPObjectType.List)
			{
				return SPUtility.DoesUserHavePermissions(spuser, this.m_perm, this.m_web.Lists[this.list_id]);
			}
			return this.m_spobjtype == SPObjectType.Item && SPUtility.DoesUserHavePermissions(spuser, this.m_perm, this.m_web.Lists[this.list_id].GetItemByUniqueId(this.item_id));
		}

		// Token: 0x060173BE RID: 95166 RVA: 0x008E1F0C File Offset: 0x008E010C
		private SPUser GetUserForIdentity(SPUserCollection users, string identity)
		{
			SPUser spuser = null;
			spuser = users.GetByLoginNoThrow(identity);
			if (spuser == null)
			{
				try
				{
					spuser = users.GetBySID(identity);
				}
				catch
				{
				}
			}
			return spuser;
		}

		// Token: 0x060173BF RID: 95167 RVA: 0x008E1F44 File Offset: 0x008E0144
		public override IList<string> GetIdentities()
		{
			switch (this.m_wftype)
			{
			case SPWorkflowRoleProviderType.BasePermission:
				return this.Perm_GetIdentityReferences();
			case SPWorkflowRoleProviderType.Group:
				return this.Group_GetIdentityReferences();
			default:
				return new string[0];
			}
		}

		// Token: 0x060173C0 RID: 95168 RVA: 0x008E1F7C File Offset: 0x008E017C
		public override bool IncludesIdentity(string identity)
		{
			switch (this.m_wftype)
			{
			case SPWorkflowRoleProviderType.BasePermission:
				return this.Perm_IncludesIdentity(identity);
			case SPWorkflowRoleProviderType.Group:
				return this.Group_IncludesIdentity(identity);
			default:
				return false;
			}
		}

		// Token: 0x0400F070 RID: 61552
		private string m_name;

		// Token: 0x0400F071 RID: 61553
		private string m_web_url;

		// Token: 0x0400F072 RID: 61554
		private SPWorkflowRoleProviderType m_wftype;

		// Token: 0x0400F073 RID: 61555
		private SPBasePermissions m_perm;

		// Token: 0x0400F074 RID: 61556
		private SPObjectType m_spobjtype;

		// Token: 0x0400F075 RID: 61557
		private Guid list_id;

		// Token: 0x0400F076 RID: 61558
		private Guid item_id;

		// Token: 0x0400F077 RID: 61559
		[NonSerialized]
		private SPSite m_site;

		// Token: 0x0400F078 RID: 61560
		[NonSerialized]
		private SPWeb m_web;

		// Token: 0x0400F079 RID: 61561
		[NonSerialized]
		private List<string> irs;
	}
}
