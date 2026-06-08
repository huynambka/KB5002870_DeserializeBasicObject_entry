using System;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class RoleAssignmentsImport : SqlBatchImport
{
	private string m_parentWebUrl;

	public RoleAssignmentsImport(ImportStreamingContext context, SPSite site, SPWeb web, string parentWebUrl, XmlReader xr, int iBatchSize)
		: base(context, site, web, xr, bComplexElement: true, iBatchSize, "RoleAssignments", "RoleAssignment")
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

	public override void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
		Guid g = Guid.Empty;
		Guid pguidScopeId = Guid.Empty;
		string text = "Assignment";
		bool flag = context.Settings.IncludeSecurity == SPIncludeSecurity.WssOnly;
		ReadAttribute.Guid(xr, "ObjectId", out g, bRequired: true, Guid.Empty, "ImportRoleAssignmentsError");
		ReadAttribute.String(xr, "ObjectUrl", out var str, bRequired: true, null, "ImportRoleAssignmentsError");
		ReadAttribute.Int32(xr, "ObjectType", out var i, bRequired: true, 0, "ImportRoleAssignmentsError");
		ReadAttribute.Ulong(xr, "AnonymousPermMask", out var ul, bRequired: true, 0uL, "ImportRoleAssignmentsError");
		context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("RoleAssignmentImportExport", SPResource.GetString("Importing"), string.IsNullOrEmpty(str) ? "/" : str));
		g = SecurityObjectSerializer.ResolveScopeObject(context, session, g, base.Web, (Microsoft.SharePoint.SPObjectType)i, str, m_parentWebUrl);
		bool flag2 = !g.Equals(Guid.Empty);
		bool flag3 = false;
		if (flag2)
		{
			string text2 = ((i == 2) ? null : g.ToString("B").ToUpper(CultureInfo.InvariantCulture));
			try
			{
				base.Web.Request.ResetSecurityScope(base.Web.Url, (uint)i, text2, (i == 2) ? g : Guid.Empty, bUnique: true, bCopyRoleAssignments: false, bClearSubScopes: false, out pguidScopeId, out var _, bDontCopyLimitedPerms: false, bDontCopyLimitedPermsV2: false);
				string serverRelativeUrl = base.Web.ServerRelativeUrl;
				SPSite site = base.Web.Site;
				try
				{
					base.Web.Close();
				}
				catch (NullReferenceException)
				{
				}
				base.Web = site.OpenWeb(serverRelativeUrl);
				context.ObjectManager.SetCurrentWeb(base.Web);
				if (i == 0 || i == 1)
				{
					base.Web.Request.SetAnonymousAccessMask(base.Web.Url, (i == 0) ? null : text2, ul);
				}
			}
			catch
			{
				flag3 = true;
			}
		}
		if (!flag2 || flag3)
		{
			context.Settings.Logger.Log(DeploymentLogSeverity.Warning, SPResource.GetString("RoleAssignmentFailedImportExport", string.IsNullOrEmpty(str) ? "/" : str));
		}
		if (xr.IsEmptyElement)
		{
			return;
		}
		while (true)
		{
			int[] array = new int[1];
			xr.Read();
			if (xr.Name != text)
			{
				break;
			}
			if (!flag2)
			{
				continue;
			}
			bool bIsGroup = false;
			ReadAttribute.Int32(xr, "RoleId", out var i2, bRequired: true, 0, "ImportRoleAssignmentsError");
			ReadAttribute.Int32(xr, "PrincipalId", out var i3, bRequired: true, 0, "ImportRoleAssignmentsError");
			int ridOut = i2;
			if (context.ObjectManager.GetMappedRole(base.Web, i2, out ridOut))
			{
				array[0] = context.ObjectManager.ConvertToDestUserId(i3, bAllowFallback: false, ref bIsGroup);
				if (array[0] != -1 && (!flag || bIsGroup))
				{
					object pvarArrayAddIds = array;
					object pvarArrayAdd = null;
					base.Web.Request.UpdateMembers(base.Web.Url, (uint)i, (i == 1) ? g.ToString("B").ToUpper(CultureInfo.InvariantCulture) : str, ref pguidScopeId, ridOut, -1, ref pvarArrayAdd, ref pvarArrayAddIds, ref pvarArrayAdd, ref pvarArrayAdd, bRemoveFromCurrentScopeOnly: false, bSendEmail: false);
				}
			}
		}
	}
}
