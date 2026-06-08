using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E9 RID: 6121
	internal class RoleXImport : SqlImport
	{
		// Token: 0x0600FD51 RID: 64849 RVA: 0x0063B3C6 File Offset: 0x006395C6
		public RoleXImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr)
			: base(context, site, web, xr, "RoleX")
		{
		}

		// Token: 0x0600FD52 RID: 64850 RVA: 0x0063B3D8 File Offset: 0x006395D8
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return base.ShouldRun(settings, context) && SecurityCheck.OnRoleImport(context, base.Web);
		}

		// Token: 0x0600FD53 RID: 64851 RVA: 0x0063B3F4 File Offset: 0x006395F4
		public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4;
			ReadAttribute.String(xr, "Operation", out text4, true, null, "ImportRolesError");
			int num;
			ReadAttribute.Int32(xr, "OperationCode", out num, true, 0, "ImportRolesError");
			ReadAttribute.String(xr, "Title", out text2, false, null, "ImportRolesError");
			ReadAttribute.String(xr, "Description", out text3, false, null, "ImportRolesError");
			bool flag;
			ReadAttribute.Boolean(xr, "Hidden", out flag, false, false, "ImportRolesError");
			int num2;
			ReadAttribute.Int32(xr, "RoleOrder", out num2, false, 0, "ImportRolesError");
			int num3;
			ReadAttribute.Int32(xr, "Type", out num3, false, 0, "ImportRolesError");
			ulong num4;
			ReadAttribute.Ulong(xr, "PermMask", out num4, false, 0UL, "ImportRolesError");
			int num5;
			ReadAttribute.Int32(xr, "RoleId", out num5, false, 0, "ImportRolesError");
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				text2
			}));
			ReadAttribute.String(xr, "UserLogin", out text, false, null, "ImportRolesError");
			int num6 = SecurityObjectSerializer.EventTypeCodeFromEventTypeName(text4);
			if ((num6 & 262144) != 0)
			{
				if (num == 0)
				{
					this.AddOrUpdateRole(base.Web, text2, text3, flag, num2, (byte)num3, num4, num5);
					return;
				}
				if ((num & 2) != 0)
				{
					bool flag2 = (num & 8) != 0;
					bool flag3 = (num & 16) != 0;
					base.Web.BreakRoleDefinitionsInheritance(flag2, flag3);
					return;
				}
			}
			else if (num6 == 8388608 || num6 == 41943040)
			{
				if (num == 0)
				{
					if (text2 == null)
					{
						return;
					}
					try
					{
						string localizedString = SPUtility.GetLocalizedString(text2, null, base.Web.Language);
						using (new ThreadCultureScope(base.Web))
						{
							base.Web.RoleDefinitions.Delete(localizedString);
						}
						return;
					}
					catch (SPException)
					{
						return;
					}
				}
				if (!base.Web.IsRootWeb && (num & 1) != 0)
				{
					base.Web.ResetRoleInheritance();
					return;
				}
			}
			else
			{
				if (num6 == 16777216)
				{
					this.AddOrUpdateRole(base.Web, text2, text3, flag, num2, (byte)num3, num4, num5);
					return;
				}
				context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", new object[] { string.IsNullOrEmpty(text2) ? "N/A" : text2 }));
			}
		}

		// Token: 0x0600FD54 RID: 64852 RVA: 0x0063B670 File Offset: 0x00639870
		private void AddOrUpdateRole(SPWeb web, string strTitle, string strDesc, bool bHidden, int roleOrder, byte roleType, ulong ulMask, int roleId)
		{
			if (strTitle != null)
			{
				SPRoleDefinition sproleDefinition;
				try
				{
					string localizedString = SPUtility.GetLocalizedString(strTitle, null, web.Language);
					using (new ThreadCultureScope(web))
					{
						sproleDefinition = web.RoleDefinitions[localizedString];
					}
				}
				catch (SPException)
				{
					sproleDefinition = null;
				}
				SPRoleDefinition sproleDefinition2;
				try
				{
					sproleDefinition2 = base.Web.RoleDefinitions.GetById(roleId);
				}
				catch (ArgumentException)
				{
					sproleDefinition2 = null;
				}
				catch (SPException)
				{
					sproleDefinition2 = null;
				}
				if (!this.IsValidLimitedAccessRole(roleId, strTitle, (int)roleType) || !this.IsValidReaderRole(roleId, strTitle, (int)roleType) || !this.IsValidContributorRole(roleId, strTitle, (int)roleType) || !this.IsValidWebDesignerRole(roleId, strTitle, (int)roleType) || !this.IsValidFullControlRole(roleId, strTitle, (int)roleType) || !this.IsValidEditorRole(roleId, strTitle, (int)roleType))
				{
					throw new InvalidOperationException("Updates to system roles is not allowed.");
				}
				if (sproleDefinition == null)
				{
					if (sproleDefinition2 == null)
					{
						roleType = SPRoleDefinition.DefaultTypeFromRoleId(roleId, roleType);
					}
					web.Request.AddRoleDef(web.Url, strTitle, strDesc, bHidden, roleOrder, ulMask, roleType, (sproleDefinition2 == null) ? roleId : 0);
				}
				else
				{
					roleType = SPRoleDefinition.DefaultTypeFromRoleId(sproleDefinition.Id, roleType);
					web.Request.UpdateRoleDef(web.Url, sproleDefinition.Id, strTitle, strDesc, roleOrder, roleType, ulMask, ulMask != (ulong)sproleDefinition.BasePermissions);
				}
				base.Web.RoleDefinitions.ClearAllVars();
			}
		}

		// Token: 0x0600FD55 RID: 64853 RVA: 0x0063B7E8 File Offset: 0x006399E8
		private bool IsValidLimitedAccessRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741825, "$Resources:fpext,0x001C0040u", 1, roleId, title, type);
		}

		// Token: 0x0600FD56 RID: 64854 RVA: 0x0063B7FE File Offset: 0x006399FE
		private bool IsValidReaderRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741826, "$Resources:fpext,0x001C003Fu", 2, roleId, title, type);
		}

		// Token: 0x0600FD57 RID: 64855 RVA: 0x0063B814 File Offset: 0x00639A14
		private bool IsValidContributorRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741827, "$Resources:fpext,0x001C003Du", 3, roleId, title, type);
		}

		// Token: 0x0600FD58 RID: 64856 RVA: 0x0063B82A File Offset: 0x00639A2A
		private bool IsValidWebDesignerRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741828, "$Resources:fpext,0x001C003Cu", 4, roleId, title, type);
		}

		// Token: 0x0600FD59 RID: 64857 RVA: 0x0063B840 File Offset: 0x00639A40
		private bool IsValidFullControlRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741829, "$Resources:fpext,0x001C003Bu", 5, roleId, title, type);
		}

		// Token: 0x0600FD5A RID: 64858 RVA: 0x0063B856 File Offset: 0x00639A56
		private bool IsValidEditorRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741830, "$Resources:fpext,0x001C003Eu", 6, roleId, title, type);
		}

		// Token: 0x0600FD5B RID: 64859 RVA: 0x0063B86C File Offset: 0x00639A6C
		private bool IsValidSystemRole(int systemRoleId, string systemTitle, int systemType, int targetRoleId, string targetTitle, int targetType)
		{
			bool flag = systemRoleId == targetRoleId;
			bool flag2 = systemTitle == targetTitle;
			bool flag3 = systemType == targetType;
			return (flag && flag2 && flag3) || (!flag && !flag2 && !flag3);
		}
	}
}
