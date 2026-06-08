using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSiteUserCustomAction : SPUserCustomAction
{
	internal override Uri ObjectUrlPath => SPObjectUrlPath.GetUrlPath(this, actionScope, actionSite);

	internal override string CanonicalId => SPObjectFactory.GetUserCustomActionCanonicalId(this, actionScope, actionSite);

	internal SPSiteUserCustomAction(Guid id, SPSite site, string xmlProperties, bool markupIsFromDataBase, string version, SPUserCustomActionCollection parent, Guid solutionWebId)
	{
		InitializeFromMarkup(id, site.ID, site, null, SPUserCustomActionScope.Site, xmlProperties, markupIsFromDataBase, version, parent, solutionWebId);
	}

	internal SPSiteUserCustomAction(SPSite site, SPUserCustomActionCollection parent)
	{
		InitializeNew(site.ID, site, null, SPUserCustomActionScope.Site, parent);
		CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
	}

	public override void Update()
	{
		bool flag = false;
		if (base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565816u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
		flag = base.IsSavedYet;
		base.Update();
		if (!flag && !base.Site.HasSiteScopedUserCustomActions)
		{
			base.Site.Flags = SPSite.BitField.Invalid;
		}
	}

	public override void Delete()
	{
		int scopeRecordsRemaining = 0;
		int parentScopeRecordsRemaining = 0;
		if (base.Site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565879u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		CheckPermissions(SPSecurity.SPOperationCode.ManageSiteUserCustomAction, base.Site);
		Delete(out scopeRecordsRemaining, out parentScopeRecordsRemaining);
		if (scopeRecordsRemaining == 0)
		{
			base.Site.Flags = SPSite.BitField.Invalid;
		}
	}

	internal static void CheckPermissions(SPSecurity.SPOperationCode code, SPSite site)
	{
		SPWeb sPWeb = null;
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(926509674u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
		}
		sPWeb = site.RootWeb;
		if (sPWeb == null)
		{
			string argumentName = string.Format(CultureInfo.InvariantCulture, "RootWeb for Site {0} is null", new object[1] { site.ID });
			SPUtility.ThrowArgumentExceptionWithTraceTag(926509675u, ULSCat.msoulscat_WSS_General, argumentName, typeof(ArgumentException));
		}
		SPSecurity.ValidateSecurityOnOperation(code, sPWeb);
	}

	internal static void UpdateSiteUserCustomActionFlag(SPSite site)
	{
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2365388u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentNullException));
		}
		SqlSession sqlSession = site.SqlSession;
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSiteCustomActionFlag(site.ID);
		sqlSession.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2365389u, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", "proc_UpdateSiteCustomActionFlag");
		}
	}

	internal static void UpdateSiteCustomActionAfterSiteRestore(SqlSession session, Guid newSiteId)
	{
		if (session == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(2433026u, ULSCat.msoulscat_WSS_General, "session", typeof(ArgumentNullException));
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateSiteCustomActionAfterSiteRestore(newSiteId);
		session.ExecuteNonQuery(sPSqlCommand);
		if (sPSqlCommand.ReturnValue != 0)
		{
			SPUtility.ThrowSPExceptionWithTraceTag(2433027u, ULSCat.msoulscat_WSS_General, "InvalidStoredProcedureReturnValue", "proc_UpdateSiteCustomActionAfterSiteRestore");
		}
	}
}
