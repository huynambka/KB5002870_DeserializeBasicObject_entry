using System.Collections.Generic;
using System.Text;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal class SqlPermissionsAreGrantedForRoles : DatabaseHealthRule
{
	private static readonly string RuleCategory = PrjAdminResourceManager.GetLocalizedString("RuleCategory_DatabaseSecurity");

	public override bool RuleApplies => _context.IsDatabaseUpgraded;

	public SqlPermissionsAreGrantedForRoles(IDatabaseHealthRuleContext context)
		: base(context)
	{
	}

	protected override SPContentDatabaseTestResult PerformCheck()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		StringBuilder stringBuilder = new StringBuilder();
		HashSet<string> existingRoles = SqlPermissionCheckUtils.GetExistingRoles(_context);
		if (existingRoles.Contains(ProjectServerDatabaseRole.PSDataAccessRole))
		{
			flag2 = true;
			flag |= !VerifyPSDataAccessRolePermissions(stringBuilder) || !VerifyRoleContainsSPDataAccess(stringBuilder, ProjectServerDatabaseRole.PSDataAccessRole.ToString());
		}
		if (existingRoles.Contains(ProjectServerDatabaseRole.PSReportingSchemaAdmin))
		{
			flag3 = true;
			flag |= !VerifyPSReportingSchemaAdminRolePermissions(stringBuilder) || !VerifyRoleContainsSPDataAccess(stringBuilder, ProjectServerDatabaseRole.PSReportingSchemaAdmin.ToString());
		}
		if (!flag2 && !flag3)
		{
			return new SPContentDatabaseTestResult(RuleCategory, false, false, PrjAdminResourceManager.GetLocalizedString("Rule_AllRolesMissingNoCheckPerformed"), string.Empty);
		}
		return new SPContentDatabaseTestResult(RuleCategory, flag, false, flag ? stringBuilder.ToString() : PrjAdminResourceManager.GetLocalizedString("Rule_AllRolePermissionsAreOk"), string.Empty);
	}

	private bool VerifyPSDataAccessRolePermissions(StringBuilder message)
	{
		SqlSchemaPermission[] permissions = new SqlSchemaPermission[7]
		{
			SqlSchemaPermission.Execute,
			SqlSchemaPermission.Select,
			SqlSchemaPermission.Insert,
			SqlSchemaPermission.Update,
			SqlSchemaPermission.Delete,
			SqlSchemaPermission.ViewDefinition,
			SqlSchemaPermission.References
		};
		return VerifySchemaPermissionsGranted(message, ProjectServerDatabaseRole.PSDataAccessRole, new DataStoreEnum[4]
		{
			DataStoreEnum.PublishedStore,
			DataStoreEnum.ReportingStore,
			DataStoreEnum.VersionsStore,
			DataStoreEnum.WorkingStore
		}, permissions);
	}

	private bool VerifyPSReportingSchemaAdminRolePermissions(StringBuilder message)
	{
		if (VerifyDatabaseLevelPermissionsGranted(message, ProjectServerDatabaseRole.PSReportingSchemaAdmin, SqlDatabasePermission.CreateTable, SqlDatabasePermission.CreateView))
		{
			return VerifySchemaPermissionsGranted(message, ProjectServerDatabaseRole.PSReportingSchemaAdmin, new DataStoreEnum[1] { DataStoreEnum.ReportingStore }, SqlSchemaPermission.Alter);
		}
		return false;
	}

	private bool VerifyDatabaseLevelPermissionsGranted(StringBuilder message, string roleName, params SqlDatabasePermission[] permissions)
	{
		bool result = true;
		HashSet<string> databasePermissions = SqlPermissionCheckUtils.GetDatabasePermissions(_context, PermissionOperation.Grant, roleName);
		foreach (SqlDatabasePermission sqlDatabasePermission in permissions)
		{
			if (!databasePermissions.Contains(sqlDatabasePermission.Type))
			{
				message.AppendLine(PrjAdminResourceManager.GetLocalizedString("Rule_PermissionMissingOnDatabase", roleName, sqlDatabasePermission));
				result = false;
			}
		}
		return result;
	}

	private bool VerifySchemaPermissionsGranted(StringBuilder message, string roleName, IEnumerable<DataStoreEnum> schemas, params SqlSchemaPermission[] permissions)
	{
		bool result = true;
		foreach (DataStoreEnum schema in schemas)
		{
			string schemaName = schema.GetSchemaName(_context.Session);
			HashSet<string> databasePermissions = SqlPermissionCheckUtils.GetDatabasePermissions(_context, PermissionOperation.Grant, roleName, schemaName);
			foreach (SqlSchemaPermission sqlSchemaPermission in permissions)
			{
				if (!databasePermissions.Contains(sqlSchemaPermission.Type))
				{
					message.AppendLine(PrjAdminResourceManager.GetLocalizedString("Rule_PermissionMissingOnSchema", roleName, sqlSchemaPermission, schemaName));
					result = false;
				}
			}
		}
		return result;
	}

	private bool VerifyRoleContainsSPDataAccess(StringBuilder message, string roleName)
	{
		bool result = true;
		HashSet<string> roleMembers = SqlPermissionCheckUtils.GetRoleMembers(_context, roleName);
		if (!roleMembers.Contains(ContentDatabaseRole.SPDataAccessRole.ToString()))
		{
			result = false;
			message.AppendLine(PrjAdminResourceManager.GetLocalizedString("Rule_SPDataAccessMembershipMissing"));
		}
		return result;
	}
}
