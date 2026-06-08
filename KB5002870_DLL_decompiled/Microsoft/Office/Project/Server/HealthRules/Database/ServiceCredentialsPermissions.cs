using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal class ServiceCredentialsPermissions : DatabaseHealthRule
{
	private static readonly string RuleCategory = PrjAdminResourceManager.GetLocalizedString("RuleCategory_DatabaseSecurity");

	private PsiServiceApplication _psiServiceApp;

	private DatabasePermissionsManager _manager;

	public override bool RuleApplies
	{
		get
		{
			if (!_context.Session.IsSqlAzure)
			{
				return _manager != null;
			}
			return false;
		}
	}

	public ServiceCredentialsPermissions(IDatabaseHealthRuleContext context)
		: base(context)
	{
		IProjectDataStorage database = LookupProjectDataStorage(context.DatabaseName, context.DatabaseServer, out _psiServiceApp);
		if ((SPPersistedObject)(object)_psiServiceApp == (SPPersistedObject)null)
		{
			_manager = null;
		}
		else
		{
			_manager = DatabasePermissionsManager.GetInstance(_psiServiceApp, database);
		}
	}

	protected override SPContentDatabaseTestResult PerformCheck()
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		ULS.SendTraceTag(4506252u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Verbose, "Performing ServiceCredentialsPermissions check for database {0} on server {1}.", _context.DatabaseName, _context.DatabaseServer);
		try
		{
			IEnumerable<DatabasePermissionsStatus> source = _manager.CheckDatabaseForServiceCredentials();
			bool flag = source.Any((DatabasePermissionsStatus r) => r.PermissionStatus != PermissionCheckResult.Success);
			string text = (flag ? PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_ErrorMessage") : PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_SuccessMessage"));
			string text2 = (flag ? string.Join(Environment.NewLine, from r in source
				where r.PermissionStatus != PermissionCheckResult.Success
				select r.ToString()) : string.Empty);
			return new SPContentDatabaseTestResult(RuleCategory, flag, false, text, text2);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(4506253u, ULSCat.msoulscat_PS_Database, ex, "Exception running the ServiceCredentialsPermissions check for database '{0}' on server {1}", _context.DatabaseName, _context.DatabaseServer);
			throw;
		}
	}

	private IProjectDataStorage LookupProjectDataStorage(string databaseName, string databaseServer, out PsiServiceApplication psiServiceApp)
	{
		psiServiceApp = null;
		SPServer[] source = ((IEnumerable<SPServer>)SPFarm.Local.Servers).Where((SPServer server) => ((SPPersistedObject)server).Name.Equals(databaseServer, StringComparison.OrdinalIgnoreCase)).ToArray();
		SPContentDatabase val = source.SelectMany((SPServer server) => ((IEnumerable)server.ServiceInstances).OfType<SPDatabaseServiceInstance>().SelectMany((SPDatabaseServiceInstance dbSvcInst) => from db in ((IEnumerable)dbSvcInst.Databases).OfType<SPContentDatabase>()
			where ((SPPersistedObject)db).Name.Equals(databaseName, StringComparison.OrdinalIgnoreCase)
			select db)).FirstOrDefault();
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			psiServiceApp = PsiServiceApplication.GetServiceAppByWebApp(val.WebApplication);
			return ProjectContentDatabase.GetInstance(val);
		}
		return null;
	}
}
