using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules;

internal class DatabasePermissionsRule : ProjectServiceApplicationHealthRule
{
	private PsiServiceApplication _psiServiceApp;

	private ProjectServiceApplicationHealthResultStatus _resultStatus;

	private DatabasePermissionsManager _manager;

	public DatabasePermissionsRule(IProjectServiceApplicationHealthRuleContext context)
		: base(context, ProjectServiceApplicationHealthRuleName.DatabasePermissions)
	{
		_psiServiceApp = SPFarm.Local.GetObject(_context.PsiServiceApplicationId) as PsiServiceApplication;
		_resultStatus = ProjectServiceApplicationHealthResultStatus.Passed;
	}

	public override ProjectServiceApplicationHealthResult Check()
	{
		if ((SPPersistedObject)(object)_psiServiceApp == (SPPersistedObject)null || _psiServiceApp.DatabaseServers == null || _psiServiceApp.DatabaseServers.Count() == 0)
		{
			ULS.SendTraceTag(4506254u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Medium, "DatabasePermissionsRule: no database servers found for project service application id {0}", _context.PsiServiceApplicationId);
			return null;
		}
		IEnumerable<DatabasePermissionsStatus> enumerable = _psiServiceApp.DatabaseServers.AsParallel().WithDegreeOfParallelism(_psiServiceApp.DatabaseServers.Count()).SelectMany((SPServer server) => CheckForSPServer(server));
		if (enumerable.Any((DatabasePermissionsStatus r) => r.PermissionStatus == PermissionCheckResult.Failed))
		{
			_resultStatus = ProjectServiceApplicationHealthResultStatus.FailedError;
		}
		else if (enumerable.Any((DatabasePermissionsStatus r) => r.PermissionStatus == PermissionCheckResult.Exception))
		{
			_resultStatus = ProjectServiceApplicationHealthResultStatus.FailedWarning;
		}
		string message = string.Empty;
		switch (_resultStatus)
		{
		case ProjectServiceApplicationHealthResultStatus.Passed:
			message = PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_SuccessMessage");
			break;
		case ProjectServiceApplicationHealthResultStatus.FailedWarning:
			message = PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_WarningMessage");
			break;
		case ProjectServiceApplicationHealthResultStatus.FailedError:
			message = PrjAdminResourceManager.GetLocalizedString("RuleDatabasePermissions_ErrorMessage");
			break;
		}
		return new ProjectServiceApplicationHealthResult(base.Name, _resultStatus, message, enumerable);
	}

	private IEnumerable<DatabasePermissionsStatus> CheckForSPServer(SPServer server)
	{
		ULS.SendTraceTag(4506255u, ULSCat.msoulscat_PS_ProjectServerQueue, ULSTraceLevel.Verbose, "Checking all database permissions for server {0}.", ((SPPersistedObject)server).DisplayName);
		List<DatabasePermissionsStatus> _results = new List<DatabasePermissionsStatus>();
		_psiServiceApp.Databases.Where((IProjectDataStorage storage) => storage != null && ((SPPersistedObject)storage.Server).Id == ((SPPersistedObject)server).Id).Apply(delegate(IProjectDataStorage storage)
		{
			_manager = DatabasePermissionsManager.GetInstance(_psiServiceApp, storage);
			_results.AddRange(_manager.CheckDatabaseForServiceCredentials());
		});
		return _results;
	}
}
