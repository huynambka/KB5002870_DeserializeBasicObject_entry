using System;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017C5 RID: 6085
	internal class SecurityObjectHelper : ObjectHelper
	{
		// Token: 0x0600FCC9 RID: 64713 RVA: 0x00638120 File Offset: 0x00636320
		public SecurityObjectHelper(SPSite site, SqlSession sqlSession)
			: base(site, sqlSession)
		{
		}

		// Token: 0x0600FCCA RID: 64714 RVA: 0x0063812C File Offset: 0x0063632C
		public override void RetrieveData(ExportObject exportObject)
		{
			switch (exportObject.ObjectType)
			{
			case SPObjectType.Users:
				exportObject.Type = typeof(DeploymentUsers);
				return;
			case SPObjectType.UserX:
				exportObject.Type = typeof(DeploymentUserX);
				return;
			case SPObjectType.Groups:
				exportObject.Type = typeof(DeploymentGroups);
				return;
			case SPObjectType.GroupX:
				exportObject.Type = typeof(DeploymentGroupX);
				return;
			case SPObjectType.Roles:
				exportObject.Type = typeof(DeploymentRoles);
				return;
			case SPObjectType.RoleX:
				exportObject.Type = typeof(DeploymentRoleX);
				return;
			case SPObjectType.RoleAssignments:
				exportObject.Type = typeof(DeploymentRoleAssignments);
				return;
			case SPObjectType.RoleAssignmentX:
				exportObject.Type = typeof(DeploymentRoleAssignmentX);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FCCB RID: 64715 RVA: 0x006381F1 File Offset: 0x006363F1
		protected override SqlCommand GetNextBatchQuery()
		{
			throw new NotImplementedException();
		}
	}
}
