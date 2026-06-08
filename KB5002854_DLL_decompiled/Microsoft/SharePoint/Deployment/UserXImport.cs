using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UserXImport : SqlImport
{
	public UserXImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr)
		: base(context, site, web, xr, "UserX")
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
		if (importObjectManager.ShouldImportUser())
		{
			return SecurityCheck.OnUserGroupImport(context);
		}
		return false;
	}

	public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
		ReadAttribute.String(xr, "Operation", out var str, bRequired: true, null, "ImportUsersError");
		ReadAttribute.String(xr, "Login", out var str2, bRequired: true, null, "ImportUsersError");
		ReadAttribute.Int32(xr, "Id", out var i, bRequired: true, 0, "ImportUsersError");
		ReadAttribute.String(xr, "Name", out var str3, bRequired: true, null, "ImportUsersError");
		ReadAttribute.String(xr, "Email", out var str4, bRequired: false, null, "ImportUsersError");
		ReadAttribute.Boolean(xr, "IsDomainGroup", out var b, bRequired: false, bDefault: false, "ImportUsersError");
		ReadAttribute.Boolean(xr, "IsSiteAdmin", out var b2, bRequired: false, bDefault: false, "ImportUsersError");
		ReadAttribute.Bytes(xr, "SystemId", out var bData, bRequired: true, null, "ImportUsersError");
		ReadAttribute.String(xr, "MobilePhone", out var str5, bRequired: false, null, "ImportUsersError");
		ReadAttribute.Int32(xr, "Flags", out var i2, bRequired: false, 0, "ImportUsersError");
		switch (SecurityObjectSerializer.EventTypeCodeFromEventTypeName(str))
		{
		case 4096:
		case 8192:
			context.ObjectManager.AddUser(i, bData, str2, b, b2, str3, str4, null, str5, i2, deleted: false, bResolve: true);
			break;
		case 16384:
		{
			string[] array = new string[1];
			object pvarArrayLoginsRemove = array;
			object pvarArrayAdd = null;
			Guid pguidScopeId = Guid.Empty;
			context.ObjectManager.AddUser(i, bData, str2, b, b2, str3, str4, null, str5, i2, deleted: false, bResolve: true);
			if (i == 1073741823 || i == 1073741822)
			{
				string text = SPResource.GetString("DeleteSystemAccountError", i, base.Site.ID, base.Web.ID);
				ULS.SendTraceTag(23888283u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, text);
				throw new SPException(text);
			}
			array[0] = str2;
			base.Site.Request.UpdateMembers(base.Site.Url, 0u, string.Empty, ref pguidScopeId, -1, -1, ref pvarArrayAdd, ref pvarArrayAdd, ref pvarArrayLoginsRemove, ref pvarArrayAdd, bRemoveFromCurrentScopeOnly: false, bSendEmail: false);
			break;
		}
		}
	}
}
