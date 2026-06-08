using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal class SqlSecurityRolesArePresent : DatabaseHealthRule
{
	private static readonly string RuleCategory = PrjAdminResourceManager.GetLocalizedString("RuleCategory_DatabaseSecurity");

	public override bool RuleApplies => true;

	public SqlSecurityRolesArePresent(IDatabaseHealthRuleContext context)
		: base(context)
	{
	}

	protected override SPContentDatabaseTestResult PerformCheck()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		string message;
		bool flag = !CheckExistingRoles(SqlPermissionCheckUtils.GetExistingRoles(_context), out message);
		return new SPContentDatabaseTestResult(RuleCategory, flag, false, message, string.Empty);
	}

	private bool CheckExistingRoles(HashSet<string> existingRoles, out string message)
	{
		HashSet<string> hashSet = new HashSet<string>(SqlPermissionCheckUtils.RoleNames.Where((string roleName) => !existingRoles.Contains(roleName)));
		if (hashSet.Count == 0)
		{
			message = PrjAdminResourceManager.GetLocalizedString("Rule_NoRoleMissing");
			return true;
		}
		message = PrjAdminResourceManager.GetLocalizedString("Rule_MissingRoles", string.Join(", ", hashSet.Select((string roleName) => string.Format(Utils.GetUserLanguageCulture(), "'{0}'", new object[1] { roleName })).ToArray()));
		return false;
	}
}
