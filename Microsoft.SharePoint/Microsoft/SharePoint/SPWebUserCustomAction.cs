using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001736 RID: 5942
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPWebUserCustomAction : SPUserCustomAction
	{
		// Token: 0x0600F5CC RID: 62924 RVA: 0x00600944 File Offset: 0x005FEB44
		internal SPWebUserCustomAction(Guid id, SPWeb web, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid solutionWebId)
		{
			base.InitializeFromMarkup(id, web.ID, web.Site, web, SPUserCustomActionScope.Web, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
		}

		// Token: 0x0600F5CD RID: 62925 RVA: 0x00600975 File Offset: 0x005FEB75
		internal SPWebUserCustomAction(SPWeb web, SPUserCustomActionCollection parent)
		{
			base.InitializeNew(web.ID, web.Site, web, SPUserCustomActionScope.Web, parent);
			SPWebUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, web);
		}

		// Token: 0x17004BE8 RID: 19432
		// (get) Token: 0x0600F5CE RID: 62926 RVA: 0x00600999 File Offset: 0x005FEB99
		internal override Uri ObjectUrlPath
		{
			get
			{
				return SPObjectUrlPath.GetUrlPath(this, this.actionScope, this.actionWeb);
			}
		}

		// Token: 0x17004BE9 RID: 19433
		// (get) Token: 0x0600F5CF RID: 62927 RVA: 0x006009AD File Offset: 0x005FEBAD
		internal override string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetUserCustomActionCanonicalId(this, this.actionScope, this.actionWeb);
			}
		}

		// Token: 0x0600F5D0 RID: 62928 RVA: 0x006009C4 File Offset: 0x005FEBC4
		public override void Update()
		{
			if (base.Web == null || base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(926509677U, ULSCat.msoulscat_WSS_General, "site | web", typeof(ArgumentException));
			}
			SPWebUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, base.Web);
			bool isSavedYet = base.IsSavedYet;
			base.Update();
			if (!isSavedYet && !base.Web.HasWebScopedUserCustomActions)
			{
				base.Web.HasWebScopedUserCustomActions = true;
				base.Web.Update();
			}
		}

		// Token: 0x0600F5D1 RID: 62929 RVA: 0x00600A44 File Offset: 0x005FEC44
		public override void Delete()
		{
			int num = 0;
			int num2 = 0;
			if (base.Web == null || base.Site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892613238U, ULSCat.msoulscat_WSS_General, "site | web", typeof(ArgumentException));
			}
			SPWebUserCustomAction.CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, base.Web);
			base.Delete(out num, out num2);
			if (num == 0)
			{
				base.Web.HasWebScopedUserCustomActions = false;
				base.Web.Update();
			}
		}

		// Token: 0x0600F5D2 RID: 62930 RVA: 0x00600AB3 File Offset: 0x005FECB3
		internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPWeb web)
		{
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(926509678U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
			}
			SPSecurity.ValidateSecurityOnOperation(code, web);
		}

		// Token: 0x0600F5D3 RID: 62931 RVA: 0x00600AE0 File Offset: 0x005FECE0
		internal static void UpdateWebUserCustomActionFlag(SPSite site, SPWeb web)
		{
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365390U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
			}
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(2365391U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
			}
			SqlSession sqlSession = web.Site.SqlSession;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_UpdateWebCustomActionFlag(new Guid?(site.ID), new Guid?(web.ID)))
			{
				sqlSession.ExecuteNonQuery(spsqlCommand);
				int returnValue = spsqlCommand.ReturnValue;
				if (returnValue != 0)
				{
					SPUtility.ThrowSPExceptionWithTraceTag(2365392U, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", new object[] { "proc_UpdateWebCustomActionFlag" });
				}
			}
		}
	}
}
