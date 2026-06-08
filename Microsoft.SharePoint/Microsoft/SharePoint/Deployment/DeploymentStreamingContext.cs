using System;
using Microsoft.SharePoint.Administration.Backup;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017B9 RID: 6073
	internal class DeploymentStreamingContext
	{
		// Token: 0x0600FC8C RID: 64652 RVA: 0x00636C7F File Offset: 0x00634E7F
		public DeploymentStreamingContext()
		{
		}

		// Token: 0x0600FC8D RID: 64653 RVA: 0x00636C88 File Offset: 0x00634E88
		public DeploymentStreamingContext(ObjectManager objectManager, DataFileManager fileManager, ViewFormsList viewForms)
		{
			this.m_fileManager = fileManager;
			this.m_objectManager = objectManager;
			this.m_viewFormsList = viewForms;
			using (SPSite spsite = new SPSite(this.Site.ID))
			{
				if (spsite.RootWeb.CurrentUser == null)
				{
					throw new SPException(SPResource.GetString("UserCouldNotBeFound", new object[] { SPBackupRestore.GetRequestedBy() }));
				}
				this.m_defaultUserId = spsite.RootWeb.CurrentUser.ID;
				this.m_isSiteAdmin = spsite.RootWeb.CurrentUser.IsSiteAdmin;
				this.m_isSiteAdminOrAuditor = spsite.RootWeb.CurrentUser.IsSiteAdmin || spsite.RootWeb.CurrentUser.IsSiteAuditor;
				this.m_hasAddAndCustomizePagesPermission = spsite.RootWeb.DoesUserHavePermissions(SPBasePermissions.AddAndCustomizePages);
			}
		}

		// Token: 0x17004D96 RID: 19862
		// (get) Token: 0x0600FC8E RID: 64654 RVA: 0x00636D78 File Offset: 0x00634F78
		internal SPSite Site
		{
			get
			{
				return this.m_objectManager.Site;
			}
		}

		// Token: 0x17004D97 RID: 19863
		// (get) Token: 0x0600FC8F RID: 64655 RVA: 0x00636D85 File Offset: 0x00634F85
		internal ViewFormsList ViewForms
		{
			get
			{
				return this.m_viewFormsList;
			}
		}

		// Token: 0x17004D98 RID: 19864
		// (get) Token: 0x0600FC90 RID: 64656 RVA: 0x00636D8D File Offset: 0x00634F8D
		internal DataFileManager FileManager
		{
			get
			{
				return this.m_fileManager;
			}
		}

		// Token: 0x17004D99 RID: 19865
		// (get) Token: 0x0600FC91 RID: 64657 RVA: 0x00636D95 File Offset: 0x00634F95
		internal ObjectManager ObjectManager
		{
			get
			{
				return this.m_objectManager;
			}
		}

		// Token: 0x17004D9A RID: 19866
		// (get) Token: 0x0600FC92 RID: 64658 RVA: 0x00636D9D File Offset: 0x00634F9D
		internal int CurrentUserId
		{
			get
			{
				return this.m_defaultUserId;
			}
		}

		// Token: 0x17004D9B RID: 19867
		// (get) Token: 0x0600FC93 RID: 64659 RVA: 0x00636DA5 File Offset: 0x00634FA5
		internal bool IsCurrentUserSiteAdmin
		{
			get
			{
				return this.m_isSiteAdmin;
			}
		}

		// Token: 0x17004D9C RID: 19868
		// (get) Token: 0x0600FC94 RID: 64660 RVA: 0x00636DAD File Offset: 0x00634FAD
		internal bool IsCurrentUserSiteAdminOrAuditor
		{
			get
			{
				return this.m_isSiteAdminOrAuditor;
			}
		}

		// Token: 0x17004D9D RID: 19869
		// (get) Token: 0x0600FC95 RID: 64661 RVA: 0x00636DB5 File Offset: 0x00634FB5
		internal bool HasAddAndCustomizePagesPermission
		{
			get
			{
				return this.m_hasAddAndCustomizePagesPermission;
			}
		}

		// Token: 0x04009BA8 RID: 39848
		private DataFileManager m_fileManager;

		// Token: 0x04009BA9 RID: 39849
		private ObjectManager m_objectManager;

		// Token: 0x04009BAA RID: 39850
		private ViewFormsList m_viewFormsList;

		// Token: 0x04009BAB RID: 39851
		private int m_defaultUserId;

		// Token: 0x04009BAC RID: 39852
		private bool m_isSiteAdmin;

		// Token: 0x04009BAD RID: 39853
		private bool m_isSiteAdminOrAuditor;

		// Token: 0x04009BAE RID: 39854
		private bool m_hasAddAndCustomizePagesPermission;
	}
}
