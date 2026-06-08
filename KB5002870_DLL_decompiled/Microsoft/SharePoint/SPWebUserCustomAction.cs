using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPWebUserCustomAction : SPUserCustomAction
{
	internal override Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(this, actionScope, actionWeb);

	internal override string CanonicalId => SPObjectFactory.GetUserCustomActionCanonicalId(this, actionScope, actionWeb);

	internal SPWebUserCustomAction(Guid id, SPWeb web, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid solutionWebId)
	{
		InitializeFromMarkup(id, web.ID, web.Site, web, SPUserCustomActionScope.Web, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
	}

	internal SPWebUserCustomAction(SPWeb web, SPUserCustomActionCollection parent)
	{
		InitializeNew(web.ID, web.Site, web, SPUserCustomActionScope.Web, parent);
		CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, web);
	}

	public override void Update()
	{
		bool flag = false;
		if (base.Web == null || base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(926509677u, ULSCat.msoulscat_WSS_General, "site | web", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, base.Web);
		flag = base.IsSavedYet;
		base.Update();
		if (!flag && !base.Web.HasWebScopedUserCustomActions)
		{
			base.Web.HasWebScopedUserCustomActions = true;
			base.Web.Update();
		}
	}

	public override void Delete()
	{
		int scopeRecordsRemaining = 0;
		int parentScopeRecordsRemaining = 0;
		if (base.Web == null || base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892613238u, ULSCat.msoulscat_WSS_General, "site | web", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageWebUserCustomAction, base.Web);
		Delete(out scopeRecordsRemaining, out parentScopeRecordsRemaining);
		if (scopeRecordsRemaining == 0)
		{
			base.Web.HasWebScopedUserCustomActions = false;
			base.Web.Update();
		}
	}

	internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPWeb web)
	{
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(926509678u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
		}
		SPSecurity.ValidateSecurityOnOperation(code, web);
	}

	internal static void UpdateWebUserCustomActionFlag(SPSite site, SPWeb web)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365390u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365391u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentNullException));
		}
		SqlSession sqlSession = web.Site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateWebCustomActionFlag(site.ID, web.ID);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2365392u, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", "proc_UpdateWebCustomActionFlag");
		}
	}
}
