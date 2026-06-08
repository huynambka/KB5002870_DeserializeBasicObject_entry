using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200168A RID: 5770
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPSiteUserCustomAction : SPUserCustomAction
	{
		// Token: 0x0600EAA4 RID: 60068 RVA: 0x005BD264 File Offset: 0x005BB464
		internal SPSiteUserCustomAction(Guid id, SPSite site, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid solutionWebId)
		{
			base.InitializeFromMarkup(id, site.ID, site, null, SPUserCustomActionScope.Site, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
		}

		// Token: 0x0600EAA5 RID: 60069 RVA: 0x005BD290 File Offset: 0x005BB490
		internal SPSiteUserCustomAction(SPSite site, SPUserCustomActionCollection parent)
		{
			base.InitializeNew(site.ID, site, null, SPUserCustomActionScope.Site, parent);
			SPSiteUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
		}

		// Token: 0x170047BD RID: 18365
		// (get) Token: 0x0600EAA6 RID: 60070 RVA: 0x005BD2B4 File Offset: 0x005BB4B4
		internal override Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this, this.actionScope, this.actionSite);
			}
		}

		// Token: 0x170047BE RID: 18366
		// (get) Token: 0x0600EAA7 RID: 60071 RVA: 0x005BD2C8 File Offset: 0x005BB4C8
		internal override string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetUserCustomActionCanonicalId(this, this.actionScope, this.actionSite);
			}
		}

		// Token: 0x0600EAA8 RID: 60072 RVA: 0x005BD2DC File Offset: 0x005BB4DC
		public override void Update()
		{
			if (base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565816U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			SPSiteUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
			bool isSavedYet = base.IsSavedYet;
			base.Update();
			if (!isSavedYet && !base.Site.HasSiteScopedUserCustomActions)
			{
				base.Site.Flags = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x0600EAA9 RID: 60073 RVA: 0x005BD348 File Offset: 0x005BB548
		public override void Delete()
		{
			int num = 0;
			int num2 = 0;
			if (base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565879U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			SPSiteUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
			base.Delete(out num, out num2);
			if (num == 0)
			{
				base.Site.Flags = (SPSite.BitField)4294967295U;
			}
		}

		// Token: 0x0600EAAA RID: 60074 RVA: 0x005BD3A4 File Offset: 0x005BB5A4
		internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(926509674U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			SPWeb rootWeb = site.RootWeb;
			if (rootWeb == null)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "RootWeb for Site {0} is null", new object[] { site.ID });
				SPUtility.ThrowArgumentExceptionWithTraceTag(926509675U, ULSCat.msoulscat_WSS_General, text, typeof(ArgumentException));
			}
			SPSecurity.ValidateSecurityOnOperation(code, rootWeb);
		}

		// Token: 0x0600EAAB RID: 60075 RVA: 0x005BD428 File Offset: 0x005BB628
		internal static void UpdateSiteUserCustomActionFlag(SPSite site)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365388U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
			}
			SqlSession sqlSession = site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSiteCustomActionFlag(new Guid?(site.ID)))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2365389U, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", new object[] { "proc_UpdateSiteCustomActionFlag" });
				}
			}
		}

		// Token: 0x0600EAAC RID: 60076 RVA: 0x005BD4C8 File Offset: 0x005BB6C8
		internal static void UpdateSiteCustomActionAfterSiteRestore(SqlSession session, Guid newSiteId)
		{
			if (session == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2433026U, ULSCat.msoulscat_WSS_General, "session", typeof(ArgumentNullException));
			}
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateSiteCustomActionAfterSiteRestore(new Guid?(newSiteId)))
			{
				session.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2433027U, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", new object[] { "proc_UpdateSiteCustomActionAfterSiteRestore" });
				}
			}
		}
	}
}
