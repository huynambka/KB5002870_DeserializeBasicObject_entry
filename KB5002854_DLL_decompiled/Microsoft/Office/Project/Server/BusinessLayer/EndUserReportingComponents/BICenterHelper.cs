using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer.EndUserReportingComponents;

internal static class BICenterHelper
{
	private static Dictionary<Guid, SPRoleType> _BIRolesForOOBGroups = new Dictionary<Guid, SPRoleType>
	{
		{
			PSSecurityGroup.Administrators,
			(SPRoleType)5
		},
		{
			PSSecurityGroup.PortfolioViewers,
			(SPRoleType)4
		},
		{
			PSSecurityGroup.PortfolioManagers,
			(SPRoleType)4
		},
		{
			PSSecurityGroup.ProjectManagers,
			(SPRoleType)2
		},
		{
			PSSecurityGroup.ResourceManagers,
			(SPRoleType)2
		}
	};

	public static void CreateRoleAssignmentsForOOBGroupsOnBISite(IPlatformContext context, SPWeb biWeb, IPSError error)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		context.ResetRequestState();
		Security security = new Security(context);
		error.SendTraceTag(2392414u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Medium, "The security mode is {0}", security.SecurityMode.ToString());
		if (!((SPSecurableObject)biWeb).HasUniqueRoleAssignments)
		{
			((SPSecurableObject)biWeb).BreakRoleInheritance(false);
		}
		if (security.SecurityMode != Microsoft.Office.Project.Server.Library.Security.PermissionMode.SharePoint)
		{
			return;
		}
		SecurityGroupsDataSet securityGroupsDataSet = security.ReadGroupSummariesAll();
		IEnumerable<SecurityGroupsDataSet.SecurityGroupsRow> source = securityGroupsDataSet.SecurityGroups.Rows.OfType<SecurityGroupsDataSet.SecurityGroupsRow>();
		foreach (SecurityGroupsDataSet.SecurityGroupsRow item in source.Where((SecurityGroupsDataSet.SecurityGroupsRow dr) => PSSecurityGroup.IsDefault(dr.WSEC_GRP_UID)))
		{
			if (!_BIRolesForOOBGroups.TryGetValue(item.WSEC_GRP_UID, out var value))
			{
				error.SendTraceTag(2392415u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Missing entry in _BIRolesForOOBGroups for PS OOB security group '{0}' ({1})", item.WSEC_GRP_NAME, item.WSEC_GRP_UID);
			}
			else
			{
				AddSPGroupToWeb(context, biWeb, error, item, value);
				biWeb.Update();
			}
		}
	}

	private static void AddSPGroupToWeb(IPlatformContext context, SPWeb biWeb, IPSError error, SecurityGroupsDataSet.SecurityGroupsRow groupRow, SPRoleType roleType)
	{
		//IL_00e9: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		int? num = groupRow.Field<int?>("WSEC_GRP_SPGROUPID");
		if (num.HasValue)
		{
			try
			{
				SPGroup byID = context.Site.RootWeb.SiteGroups.GetByID(num.Value);
				if (byID != null)
				{
					error.SendTraceTag(2392416u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.Verbose, "Adding role assignment {0} for group {1} on BI site {2}", roleType, ((SPPrincipal)byID).Name, biWeb.Url);
					SPRoleDefinition byType = biWeb.RoleDefinitions.GetByType(roleType);
					SPRoleAssignment val = new SPRoleAssignment((SPPrincipal)(object)byID);
					val.RoleDefinitionBindings.Add(byType);
					((SPSecurableObject)biWeb).RoleAssignments.Add(val);
				}
				else
				{
					error.SendTraceTag(2392417u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Failed to Get SPGroupName for Project Server Group {0} with SPGroupId {1}", groupRow.WSEC_GRP_NAME, num.Value);
				}
				return;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				error.SendTraceTag(2392418u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Failed to Get SPGroupName for Project Server Group {0} with SPGroupId {1}. Exception: {2}", groupRow.WSEC_GRP_NAME, num.Value, ((Exception)(object)ex2).Message);
				return;
			}
			catch (UnauthorizedAccessException ex3)
			{
				error.SendTraceTag(2392419u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Failed to Get SPGroupName for Project Server Group {0} with SPGroupId {1}. Exception: {2}", groupRow.WSEC_GRP_NAME, num.Value, ex3.Message);
				return;
			}
			catch (ArgumentException ex4)
			{
				error.SendTraceTag(2392448u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Failed to Get SPGroupName for Project Server Group {0} with SPGroupId {1}. Exception: {2}", groupRow.WSEC_GRP_NAME, num.Value, ex4.Message);
				return;
			}
		}
		error.SendTraceTag(2392449u, ULSCat.msoulscat_PS_ServerBI, ULSTraceLevel.High, "Failed to Get SPGroupID for Project Server Group {0}", groupRow.WSEC_GRP_NAME);
	}
}
