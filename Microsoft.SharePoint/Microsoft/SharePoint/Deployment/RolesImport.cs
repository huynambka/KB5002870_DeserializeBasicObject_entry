using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E6 RID: 6118
	internal class RolesImport : SqlBatchImport
	{
		// Token: 0x0600FD43 RID: 64835 RVA: 0x0063ACBC File Offset: 0x00638EBC
		public RolesImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
			: base(context, site, web, xr, false, iBatchSize, "Roles", "Role")
		{
			this.m_bImportRole = web.HasUniqueRoleDefinitions;
		}

		// Token: 0x0600FD44 RID: 64836 RVA: 0x0063ACED File Offset: 0x00638EED
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			return base.ShouldRun(settings, context) && SecurityCheck.OnRoleImport(context, base.Web);
		}

		// Token: 0x0600FD45 RID: 64837 RVA: 0x0063AD08 File Offset: 0x00638F08
		public override void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
		{
			string text;
			ReadAttribute.String(xr, "Title", out text, true, null, "ImportRolesError");
			string text2;
			ReadAttribute.String(xr, "Description", out text2, true, null, "ImportRolesError");
			bool flag;
			ReadAttribute.Boolean(xr, "Hidden", out flag, true, false, "ImportRolesError");
			int num;
			ReadAttribute.Int32(xr, "RoleOrder", out num, false, 0, "ImportRolesError");
			int num2;
			ReadAttribute.Int32(xr, "Type", out num2, false, 0, "ImportRolesError");
			ulong num3;
			ReadAttribute.Ulong(xr, "PermMask", out num3, true, 0UL, "ImportRolesError");
			int num4;
			ReadAttribute.Int32(xr, "RoleId", out num4, true, 0, "ImportRolesError");
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				text
			}));
			SPRoleDefinition sproleDefinition = null;
			SPRoleDefinition sproleDefinition2 = null;
			try
			{
				string localizedString = SPUtility.GetLocalizedString(text, null, base.Web.Language);
				using (new ThreadCultureScope(base.Web))
				{
					sproleDefinition = base.Web.RoleDefinitions[localizedString];
				}
			}
			catch (SPException)
			{
				sproleDefinition = null;
			}
			try
			{
				sproleDefinition2 = base.Web.RoleDefinitions.GetById(num4);
			}
			catch (ArgumentException)
			{
				sproleDefinition2 = null;
			}
			catch (SPException)
			{
				sproleDefinition2 = null;
			}
			if (!this.IsValidLimitedAccessRole(num4, text, num2) || !this.IsValidReaderRole(num4, text, num2) || !this.IsValidContributorRole(num4, text, num2) || !this.IsValidWebDesignerRole(num4, text, num2) || !this.IsValidFullControlRole(num4, text, num2) || !this.IsValidEditorRole(num4, text, num2))
			{
				throw new InvalidOperationException("Updates to system roles is not allowed.");
			}
			if (this.m_bImportRole)
			{
				int num5;
				if (sproleDefinition == null)
				{
					if (sproleDefinition2 == null)
					{
						num2 = (int)SPRoleDefinition.DefaultTypeFromRoleId(num4, (byte)num2);
					}
					num5 = base.Web.Request.AddRoleDef(base.Web.Url, text, text2, flag, num, num3, (byte)num2, (sproleDefinition2 == null) ? num4 : 0);
				}
				else
				{
					num5 = sproleDefinition.Id;
					num2 = (int)SPRoleDefinition.DefaultTypeFromRoleId(sproleDefinition.Id, (byte)num2);
					base.Web.Request.UpdateRoleDef(base.Web.Url, sproleDefinition.Id, text, text2, num, (byte)num2, num3, num3 != (ulong)sproleDefinition.BasePermissions);
				}
				base.Web.RoleDefinitions.ClearAllVars();
				context.ObjectManager.AddRoleMap(base.Web, num4, num5);
				return;
			}
			if (sproleDefinition != null)
			{
				context.ObjectManager.AddRoleMap(base.Web, num4, sproleDefinition.Id);
			}
		}

		// Token: 0x0600FD46 RID: 64838 RVA: 0x0063AFC0 File Offset: 0x006391C0
		private bool IsValidLimitedAccessRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741825, "$Resources:fpext,0x001C0040u", 1, roleId, title, type);
		}

		// Token: 0x0600FD47 RID: 64839 RVA: 0x0063AFD6 File Offset: 0x006391D6
		private bool IsValidReaderRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741826, "$Resources:fpext,0x001C003Fu", 2, roleId, title, type);
		}

		// Token: 0x0600FD48 RID: 64840 RVA: 0x0063AFEC File Offset: 0x006391EC
		private bool IsValidContributorRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741827, "$Resources:fpext,0x001C003Du", 3, roleId, title, type);
		}

		// Token: 0x0600FD49 RID: 64841 RVA: 0x0063B002 File Offset: 0x00639202
		private bool IsValidWebDesignerRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741828, "$Resources:fpext,0x001C003Cu", 4, roleId, title, type);
		}

		// Token: 0x0600FD4A RID: 64842 RVA: 0x0063B018 File Offset: 0x00639218
		private bool IsValidFullControlRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741829, "$Resources:fpext,0x001C003Bu", 5, roleId, title, type);
		}

		// Token: 0x0600FD4B RID: 64843 RVA: 0x0063B02E File Offset: 0x0063922E
		private bool IsValidEditorRole(int roleId, string title, int type)
		{
			return this.IsValidSystemRole(1073741830, "$Resources:fpext,0x001C003Eu", 6, roleId, title, type);
		}

		// Token: 0x0600FD4C RID: 64844 RVA: 0x0063B044 File Offset: 0x00639244
		private bool IsValidSystemRole(int systemRoleId, string systemTitle, int systemType, int targetRoleId, string targetTitle, int targetType)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(6);
			dictionary.Add("$Resources:fpext,0x001C0040u", "Limited Access");
			dictionary.Add("$Resources:fpext,0x001C003Fu", "Read");
			dictionary.Add("$Resources:fpext,0x001C003Du", "Contribute");
			dictionary.Add("$Resources:fpext,0x001C003Cu", "Design");
			dictionary.Add("$Resources:fpext,0x001C003Bu", "Full Control");
			dictionary.Add("$Resources:fpext,0x001C003Eu", "Edit");
			bool flag = systemRoleId == targetRoleId;
			bool flag2 = systemTitle == targetTitle || (dictionary.ContainsKey(systemTitle) && dictionary[systemTitle] == targetTitle);
			bool flag3 = systemType == targetType;
			return (flag && flag2 && flag3) || (!flag && !flag2 && !flag3);
		}

		// Token: 0x04009C12 RID: 39954
		private bool m_bImportRole;
	}
}
