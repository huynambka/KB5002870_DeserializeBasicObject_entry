using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F0 RID: 6128
	internal class RoleAssignmentXImport : SqlImport
	{
		// Token: 0x0600FD67 RID: 64871 RVA: 0x0063C0EF File Offset: 0x0063A2EF
		public RoleAssignmentXImport(ImportStreamingContext context, SPSite site, SPWeb web, string parentWebUrl, XmlReader xr)
			: base(context, site, web, xr, "RoleAssignmentX")
		{
			this.m_parentWebUrl = parentWebUrl;
		}

		// Token: 0x0600FD68 RID: 64872 RVA: 0x0063C109 File Offset: 0x0063A309
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return base.ShouldRun(settings, context) && SecurityCheck.OnRoleImport(context, base.Web);
		}

		// Token: 0x0600FD69 RID: 64873 RVA: 0x0063C124 File Offset: 0x0063A324
		public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			string text;
			ReadAttribute.String(xr, "Operation", out text, true, null, "ImportRolesError");
			int num;
			ReadAttribute.Int32(xr, "OperationCode", out num, true, 0, "ImportRolesError");
			Guid guid;
			ReadAttribute.Guid(xr, "ObjectId", out guid, true, Guid.Empty, "ImportRoleAssignmentsError");
			string text2;
			ReadAttribute.String(xr, "ObjectUrl", out text2, true, null, "ImportRoleAssignmentsError");
			int num2;
			ReadAttribute.Int32(xr, "ObjectType", out num2, true, 0, "ImportRoleAssignmentsError");
			ulong num3;
			ReadAttribute.Ulong(xr, "AnonymousPermMask", out num3, true, 0UL, "ImportRoleAssignmentsError");
			string text3;
			ReadAttribute.String(xr, "UserLogin", out text3, false, null, "ImportRoleAssignmentsError");
			string text4;
			ReadAttribute.String(xr, "RoleName", out text4, false, null, "ImportRoleAssignmentsError");
			string text5;
			ReadAttribute.String(xr, "GroupTitle", out text5, false, null, "ImportRoleAssignmentsError");
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				string.IsNullOrEmpty(text2) ? "/" : text2
			}));
			guid = SecurityObjectSerializer.ResolveScopeObject(context, session, guid, base.Web, (SPObjectType)num2, text2, this.m_parentWebUrl);
			bool flag = !guid.Equals(Guid.Empty);
			if (flag)
			{
				int num4 = SecurityObjectSerializer.EventTypeCodeFromEventTypeName(text);
				SPSecurableObject spsecurableObject = SecurityObjectSerializer.SecurableObjectFromGuid(base.Web, guid, (SPObjectType)num2);
				if (num4 == 524288)
				{
					if (num == 0)
					{
						RoleAssignmentXImport.UpdateAssignment(base.Web, spsecurableObject, true, text3, text5, text4);
						return;
					}
					if ((num & 4) != 0)
					{
						bool flag2 = (num & 16) != 0;
						spsecurableObject.BreakRoleInheritance(flag2);
						return;
					}
				}
				else if (num4 == 41943040)
				{
					if (num == 1)
					{
						spsecurableObject.ResetRoleInheritance();
						return;
					}
				}
				else
				{
					if (num4 != 33554432)
					{
						context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", new object[] { string.IsNullOrEmpty(text2) ? "/" : text2 }));
						return;
					}
					if (num == 0)
					{
						RoleAssignmentXImport.UpdateAssignment(base.Web, spsecurableObject, false, text3, text5, text4);
						return;
					}
					if (num == 1)
					{
						spsecurableObject.ResetRoleInheritance();
						return;
					}
				}
			}
			else
			{
				context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", new object[] { string.IsNullOrEmpty(text2) ? "/" : text2 }));
			}
		}

		// Token: 0x0600FD6A RID: 64874 RVA: 0x0063C37C File Offset: 0x0063A57C
		private static void UpdateAssignment(SPWeb web, SPSecurableObject obj, bool bAdd, string strUser, string strGroup, string strRole)
		{
			SPRoleAssignment sproleAssignment = null;
			SPRoleDefinition sproleDefinition = null;
			if (string.IsNullOrEmpty(strUser) && string.IsNullOrEmpty(strGroup))
			{
				return;
			}
			SPPrincipal spprincipal;
			if (strUser != null)
			{
				SPUser byLoginNoThrow = web.SiteUsers.GetByLoginNoThrow(strUser);
				if (byLoginNoThrow == null)
				{
					return;
				}
				spprincipal = byLoginNoThrow;
			}
			else
			{
				SPGroup spgroup = web.SiteGroups[strGroup];
				spprincipal = spgroup;
			}
			try
			{
				sproleAssignment = obj.RoleAssignments.GetAssignmentByPrincipal(spprincipal);
			}
			catch (ArgumentException)
			{
				sproleAssignment = null;
			}
			if (strRole != null)
			{
				try
				{
					foreach (object obj2 in web.RoleDefinitions)
					{
						SPRoleDefinition sproleDefinition2 = (SPRoleDefinition)obj2;
						if (sproleDefinition2.NameInternal == strRole)
						{
							sproleDefinition = sproleDefinition2;
						}
					}
				}
				catch (SPException)
				{
					sproleDefinition = null;
				}
			}
			if (bAdd)
			{
				if (sproleDefinition != null)
				{
					if (sproleAssignment == null)
					{
						sproleAssignment = new SPRoleAssignment(spprincipal);
						sproleAssignment.RoleDefinitionBindings.Add(sproleDefinition);
						obj.RoleAssignments.Add(sproleAssignment);
						return;
					}
					if (!sproleAssignment.RoleDefinitionBindings.Contains(sproleDefinition))
					{
						sproleAssignment.RoleDefinitionBindings.Add(sproleDefinition);
						sproleAssignment.Update();
						return;
					}
				}
			}
			else if (sproleAssignment != null)
			{
				if (sproleDefinition != null)
				{
					sproleAssignment.RoleDefinitionBindings.Remove(sproleDefinition);
					sproleAssignment.Update();
					return;
				}
				obj.RoleAssignments.Remove(spprincipal);
			}
		}

		// Token: 0x04009C44 RID: 40004
		private string m_parentWebUrl;
	}
}
