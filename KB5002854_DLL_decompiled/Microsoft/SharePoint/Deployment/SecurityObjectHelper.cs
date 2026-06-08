using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class SecurityObjectHelper : ObjectHelper
{
	public SecurityObjectHelper(SPSite site, SqlSession sqlSession)
		: base(site, sqlSession)
	{
	}

	public override void RetrieveData(ExportObject exportObject)
	{
		switch (exportObject.ObjectType)
		{
		case SPObjectType.Users:
			exportObject.Type = typeof(DeploymentUsers);
			break;
		case SPObjectType.Groups:
			exportObject.Type = typeof(DeploymentGroups);
			break;
		case SPObjectType.Roles:
			exportObject.Type = typeof(DeploymentRoles);
			break;
		case SPObjectType.RoleAssignments:
			exportObject.Type = typeof(DeploymentRoleAssignments);
			break;
		case SPObjectType.UserX:
			exportObject.Type = typeof(DeploymentUserX);
			break;
		case SPObjectType.GroupX:
			exportObject.Type = typeof(DeploymentGroupX);
			break;
		case SPObjectType.RoleX:
			exportObject.Type = typeof(DeploymentRoleX);
			break;
		case SPObjectType.RoleAssignmentX:
			exportObject.Type = typeof(DeploymentRoleAssignmentX);
			break;
		}
	}

	protected override SqlCommand GetNextBatchQuery()
	{
		throw new NotImplementedException();
	}
}
