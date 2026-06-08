using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RoleAssignmentXImport : SqlImport
{
	private string m_parentWebUrl;

	public RoleAssignmentXImport(ImportStreamingContext context, SPSite site, SPWeb web, string parentWebUrl, XmlReader xr)
		: base(context, site, web, xr, "RoleAssignmentX")
	{
		m_parentWebUrl = parentWebUrl;
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		if (base.ShouldRun(settings, context))
		{
			return SecurityCheck.OnRoleImport(context, base.Web);
		}
		return false;
	}

	public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
		ReadAttribute.String(xr, "Operation", out var str, bRequired: true, null, "ImportRolesError");
		ReadAttribute.Int32(xr, "OperationCode", out var i, bRequired: true, 0, "ImportRolesError");
		ReadAttribute.Guid(xr, "ObjectId", out var g, bRequired: true, Guid.Empty, "ImportRoleAssignmentsError");
		ReadAttribute.String(xr, "ObjectUrl", out var str2, bRequired: true, null, "ImportRoleAssignmentsError");
		ReadAttribute.Int32(xr, "ObjectType", out var i2, bRequired: true, 0, "ImportRoleAssignmentsError");
		ReadAttribute.Ulong(xr, "AnonymousPermMask", out var _, bRequired: true, 0uL, "ImportRoleAssignmentsError");
		ReadAttribute.String(xr, "UserLogin", out var str3, bRequired: false, null, "ImportRoleAssignmentsError");
		ReadAttribute.String(xr, "RoleName", out var str4, bRequired: false, null, "ImportRoleAssignmentsError");
		ReadAttribute.String(xr, "GroupTitle", out var str5, bRequired: false, null, "ImportRoleAssignmentsError");
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", SPResource.GetString("Importing"), string.IsNullOrEmpty(str2) ? "/" : str2));
		g = SecurityObjectSerializer.ResolveScopeObject(context, session, g, base.Web, (Microsoft.SharePoint.SPObjectType)i2, str2, m_parentWebUrl);
		if (!g.Equals(Guid.Empty))
		{
			int num = SecurityObjectSerializer.EventTypeCodeFromEventTypeName(str);
			SPSecurableObject sPSecurableObject = SecurityObjectSerializer.SecurableObjectFromGuid(base.Web, g, (Microsoft.SharePoint.SPObjectType)i2);
			switch (num)
			{
			case 524288:
				if (i == 0)
				{
					UpdateAssignment(base.Web, sPSecurableObject, bAdd: true, str3, str5, str4);
				}
				else if ((i & 4) != 0)
				{
					bool copyRoleAssignments = (i & 0x10) != 0;
					sPSecurableObject.BreakRoleInheritance(copyRoleAssignments);
				}
				break;
			case 41943040:
				if (i == 1)
				{
					sPSecurableObject.ResetRoleInheritance();
				}
				break;
			case 33554432:
				switch (i)
				{
				case 0:
					UpdateAssignment(base.Web, sPSecurableObject, bAdd: false, str3, str5, str4);
					break;
				case 1:
					sPSecurableObject.ResetRoleInheritance();
					break;
				}
				break;
			default:
				context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", string.IsNullOrEmpty(str2) ? "/" : str2));
				break;
			}
		}
		else
		{
			context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", string.IsNullOrEmpty(str2) ? "/" : str2));
		}
	}

	private static void UpdateAssignment(SPWeb web, SPSecurableObject obj, bool bAdd, string strUser, string strGroup, string strRole)
	{
		SPRoleAssignment sPRoleAssignment = null;
		SPRoleDefinition sPRoleDefinition = null;
		if (string.IsNullOrEmpty(strUser) && string.IsNullOrEmpty(strGroup))
		{
			return;
		}
		SPPrincipal sPPrincipal;
		if (strUser != null)
		{
			SPUser byLoginNoThrow = web.SiteUsers.GetByLoginNoThrow(strUser);
			if (byLoginNoThrow == null)
			{
				return;
			}
			sPPrincipal = byLoginNoThrow;
		}
		else
		{
			SPGroup sPGroup = web.SiteGroups[strGroup];
			sPPrincipal = sPGroup;
		}
		try
		{
			sPRoleAssignment = obj.RoleAssignments.GetAssignmentByPrincipal(sPPrincipal);
		}
		catch (ArgumentException)
		{
			sPRoleAssignment = null;
		}
		if (strRole != null)
		{
			try
			{
				foreach (SPRoleDefinition roleDefinition in web.RoleDefinitions)
				{
					if (roleDefinition.NameInternal == strRole)
					{
						sPRoleDefinition = roleDefinition;
					}
				}
			}
			catch (SPException)
			{
				sPRoleDefinition = null;
			}
		}
		if (bAdd)
		{
			if (sPRoleDefinition == null)
			{
				return;
			}
			if (sPRoleAssignment != null)
			{
				if (!sPRoleAssignment.RoleDefinitionBindings.Contains(sPRoleDefinition))
				{
					sPRoleAssignment.RoleDefinitionBindings.Add(sPRoleDefinition);
					sPRoleAssignment.Update();
				}
			}
			else
			{
				sPRoleAssignment = new SPRoleAssignment(sPPrincipal);
				sPRoleAssignment.RoleDefinitionBindings.Add(sPRoleDefinition);
				obj.RoleAssignments.Add(sPRoleAssignment);
			}
		}
		else if (sPRoleAssignment != null)
		{
			if (sPRoleDefinition != null)
			{
				sPRoleAssignment.RoleDefinitionBindings.Remove(sPRoleDefinition);
				sPRoleAssignment.Update();
			}
			else
			{
				obj.RoleAssignments.Remove(sPPrincipal);
			}
		}
	}
}
