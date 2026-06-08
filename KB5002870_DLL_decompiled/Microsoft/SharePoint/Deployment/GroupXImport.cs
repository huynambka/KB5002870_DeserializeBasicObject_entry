using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class GroupXImport : SqlImport
{
	public GroupXImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr)
		: base(context, site, web, xr, "GroupX")
	{
	}

	public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
	{
		ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
		if (importObjectManager.ShouldImportGroup())
		{
			return SecurityCheck.OnUserGroupImport(context);
		}
		return false;
	}

	public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
		bool bSelfOwner = false;
		bool b = true;
		int idUser = 0;
		int idUser2 = 0;
		int num = 0;
		SPWeb rootWeb = base.Site.RootWeb;
		ReadAttribute.String(xr, "Operation", out var str, bRequired: true, null, "ImportGroupsError");
		ReadAttribute.Int32(xr, "Id", out var i, bRequired: true, 0, "ImportGroupsError");
		ReadAttribute.String(xr, "Name", out var str2, bRequired: true, null, "ImportGroupsError");
		ReadAttribute.String(xr, "Description", out var str3, bRequired: false, string.Empty, "ImportGroupsError");
		ReadAttribute.String(xr, "OwnerLogin", out var str4, bRequired: false, null, "ImportGroupsError");
		ReadAttribute.Boolean(xr, "OwnerIsUser", out b, bRequired: false, bDefault: true, "ImportGroupsError");
		ReadAttribute.String(xr, "UserLogin", out var str5, bRequired: false, null, "ImportGroupsError");
		ReadAttribute.String(xr, "RequestToJoinLeaveEmailSetting", out var str6, bRequired: false, string.Empty, "ImportGroupsError");
		num = SecurityObjectSerializer.XmlAttributesToGroupFlags(xr);
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", SPResource.GetString("Importing"), str2));
		switch (SecurityObjectSerializer.EventTypeCodeFromEventTypeName(str))
		{
		case 4096:
			if (SecurityObjectSerializer.ResolveUser(context, rootWeb, str4, ref idUser))
			{
				int lGroupID = base.Site.Request.AddGroup(base.Site.Url, str2, str3, idUser, b, 0uL, -1, bUseExisting: true, bSelfOwner, bHidden: false);
				base.Site.Request.UpdateGroup(base.Site.Url, lGroupID, str2, str3, idUser, b, idUser, null, null, null, 0, 0, string.Empty, str6, num);
			}
			break;
		case 8192:
			if (SecurityObjectSerializer.ResolveUser(context, rootWeb, str4, ref idUser) && SecurityObjectSerializer.ResolveGroup(context, rootWeb, str2, ref i))
			{
				SPGroup byID = rootWeb.SiteGroups.GetByID(i);
				base.Site.Request.UpdateGroup(base.Site.Url, i, str2, str3, idUser, b, byID.CurrentGroupOwnerId, null, null, null, 0, 0, string.Empty, str6, num);
			}
			break;
		case 16384:
			if (SecurityObjectSerializer.ResolveGroup(context, rootWeb, str2, ref i))
			{
				base.Site.Request.RemoveGroup(base.Site.Url, i);
				context.ObjectManager.InvalidateGroup(str2);
			}
			break;
		case 2097152:
			if (SecurityObjectSerializer.ResolveUser(context, rootWeb, str5, ref idUser2) && SecurityObjectSerializer.ResolveGroup(context, rootWeb, str2, ref i))
			{
				int[] array2 = new int[1];
				object pvarArrayAddIds = array2;
				object pvarArrayAdd2 = null;
				Guid pguidScopeId2 = Guid.Empty;
				array2[0] = idUser2;
				base.Site.Request.UpdateMembers(base.Site.Url, 0u, string.Empty, ref pguidScopeId2, i, -1, ref pvarArrayAdd2, ref pvarArrayAddIds, ref pvarArrayAdd2, ref pvarArrayAdd2, bRemoveFromCurrentScopeOnly: false, bSendEmail: false);
			}
			break;
		case 4194304:
		{
			if (str5 == null || !SecurityObjectSerializer.ResolveGroup(context, rootWeb, str2, ref i))
			{
				break;
			}
			string[] array = new string[1];
			object pvarArrayLoginsRemove = array;
			object pvarArrayAdd = null;
			Guid pguidScopeId = Guid.Empty;
			array[0] = str5;
			try
			{
				base.Site.Request.UpdateMembers(base.Site.Url, 0u, string.Empty, ref pguidScopeId, i, -1, ref pvarArrayAdd, ref pvarArrayAdd, ref pvarArrayLoginsRemove, ref pvarArrayAdd, bRemoveFromCurrentScopeOnly: false, bSendEmail: false);
				break;
			}
			catch (Exception exception)
			{
				if (!context.ObjectManager.IsUserDeleted(str5))
				{
					context.Settings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
				}
				break;
			}
		}
		}
	}
}
