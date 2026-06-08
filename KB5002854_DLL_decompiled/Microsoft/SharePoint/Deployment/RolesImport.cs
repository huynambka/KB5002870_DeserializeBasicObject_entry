using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RolesImport : SqlBatchImport
{
	private bool m_bImportRole;

	public RolesImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
		: base(context, site, web, xr, bComplexElement: false, iBatchSize, "Roles", "Role")
	{
		m_bImportRole = web.HasUniqueRoleDefinitions;
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		if (base.ShouldRun(settings, context))
		{
			return SecurityCheck.OnRoleImport(context, base.Web);
		}
		return false;
	}

	public override void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
	{
		ReadAttribute.String(xr, "Title", out var str, bRequired: true, null, "ImportRolesError");
		ReadAttribute.String(xr, "Description", out var str2, bRequired: true, null, "ImportRolesError");
		ReadAttribute.Boolean(xr, "Hidden", out var b, bRequired: true, bDefault: false, "ImportRolesError");
		ReadAttribute.Int32(xr, "RoleOrder", out var i, bRequired: false, 0, "ImportRolesError");
		ReadAttribute.Int32(xr, "Type", out var i2, bRequired: false, 0, "ImportRolesError");
		ReadAttribute.Ulong(xr, "PermMask", out var ul, bRequired: true, 0uL, "ImportRolesError");
		ReadAttribute.Int32(xr, "RoleId", out var i3, bRequired: true, 0, "ImportRolesError");
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleImportExport", SPResource.GetString("Importing"), str));
		SPRoleDefinition sPRoleDefinition = null;
		SPRoleDefinition sPRoleDefinition2 = null;
		try
		{
			string localizedString = SPUtility.GetLocalizedString(str, null, base.Web.Language);
			using (new ThreadCultureScope(base.Web))
			{
				sPRoleDefinition = base.Web.RoleDefinitions[localizedString];
			}
		}
		catch (SPException)
		{
			sPRoleDefinition = null;
		}
		try
		{
			sPRoleDefinition2 = base.Web.RoleDefinitions.GetById(i3);
		}
		catch (ArgumentException)
		{
			sPRoleDefinition2 = null;
		}
		catch (SPException)
		{
			sPRoleDefinition2 = null;
		}
		if (!IsValidLimitedAccessRole(i3, str, i2) || !IsValidReaderRole(i3, str, i2) || !IsValidContributorRole(i3, str, i2) || !IsValidWebDesignerRole(i3, str, i2) || !IsValidFullControlRole(i3, str, i2) || !IsValidEditorRole(i3, str, i2))
		{
			throw new InvalidOperationException("Updates to system roles is not allowed.");
		}
		if (m_bImportRole)
		{
			int rid;
			if (sPRoleDefinition == null)
			{
				if (sPRoleDefinition2 == null)
				{
					i2 = SPRoleDefinition.DefaultTypeFromRoleId(i3, (byte)i2);
				}
				rid = base.Web.Request.AddRoleDef(base.Web.Url, str, str2, b, i, ul, (byte)i2, (sPRoleDefinition2 == null) ? i3 : 0);
			}
			else
			{
				rid = sPRoleDefinition.Id;
				i2 = SPRoleDefinition.DefaultTypeFromRoleId(sPRoleDefinition.Id, (byte)i2);
				base.Web.Request.UpdateRoleDef(base.Web.Url, sPRoleDefinition.Id, str, str2, i, (byte)i2, ul, ul != (ulong)sPRoleDefinition.BasePermissions);
			}
			base.Web.RoleDefinitions.ClearAllVars();
			context.ObjectManager.AddRoleMap(base.Web, i3, rid);
		}
		else if (sPRoleDefinition != null)
		{
			context.ObjectManager.AddRoleMap(base.Web, i3, sPRoleDefinition.Id);
		}
	}

	private bool IsValidLimitedAccessRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741825, "$Resources:fpext,0x001C0040u", 1, roleId, title, type);
	}

	private bool IsValidReaderRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741826, "$Resources:fpext,0x001C003Fu", 2, roleId, title, type);
	}

	private bool IsValidContributorRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741827, "$Resources:fpext,0x001C003Du", 3, roleId, title, type);
	}

	private bool IsValidWebDesignerRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741828, "$Resources:fpext,0x001C003Cu", 4, roleId, title, type);
	}

	private bool IsValidFullControlRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741829, "$Resources:fpext,0x001C003Bu", 5, roleId, title, type);
	}

	private bool IsValidEditorRole(int roleId, string title, int type)
	{
		return IsValidSystemRole(1073741830, "$Resources:fpext,0x001C003Eu", 6, roleId, title, type);
	}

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
		if (!flag || !flag2 || !flag3)
		{
			if (!flag && !flag2)
			{
				return !flag3;
			}
			return false;
		}
		return true;
	}
}
