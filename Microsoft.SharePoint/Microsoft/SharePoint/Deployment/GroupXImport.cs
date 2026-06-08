using System;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E3 RID: 6115
	internal class GroupXImport : SqlImport
	{
		// Token: 0x0600FD3C RID: 64828 RVA: 0x0063A735 File Offset: 0x00638935
		public GroupXImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr)
			: base(context, site, web, xr, "GroupX")
		{
		}

		// Token: 0x0600FD3D RID: 64829 RVA: 0x0063A748 File Offset: 0x00638948
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
			return importObjectManager.ShouldImportGroup() && SecurityCheck.OnUserGroupImport(context);
		}

		// Token: 0x0600FD3E RID: 64830 RVA: 0x0063A774 File Offset: 0x00638974
		public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			bool flag = false;
			bool flag2 = true;
			int num = 0;
			int num2 = 0;
			SPWeb rootWeb = base.Site.RootWeb;
			string text;
			ReadAttribute.String(xr, "Operation", out text, true, null, "ImportGroupsError");
			int num3;
			ReadAttribute.Int32(xr, "Id", out num3, true, 0, "ImportGroupsError");
			string text2;
			ReadAttribute.String(xr, "Name", out text2, true, null, "ImportGroupsError");
			string text3;
			ReadAttribute.String(xr, "Description", out text3, false, string.Empty, "ImportGroupsError");
			string text4;
			ReadAttribute.String(xr, "OwnerLogin", out text4, false, null, "ImportGroupsError");
			ReadAttribute.Boolean(xr, "OwnerIsUser", out flag2, false, true, "ImportGroupsError");
			string text5;
			ReadAttribute.String(xr, "UserLogin", out text5, false, null, "ImportGroupsError");
			string text6;
			ReadAttribute.String(xr, "RequestToJoinLeaveEmailSetting", out text6, false, string.Empty, "ImportGroupsError");
			int num4 = SecurityObjectSerializer.XmlAttributesToGroupFlags(xr);
			context.Settings.Logger.Log(DeploymentLogSeverity.Progress, SPResource.GetString("GroupImportExport", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				text2
			}));
			int num5 = SecurityObjectSerializer.EventTypeCodeFromEventTypeName(text);
			if (num5 == 4096)
			{
				if (SecurityObjectSerializer.ResolveUser(context, rootWeb, text4, ref num))
				{
					int num6 = base.Site.Request.AddGroup(base.Site.Url, text2, text3, num, flag2, 0UL, -1, true, flag, false);
					base.Site.Request.UpdateGroup(base.Site.Url, num6, text2, text3, num, flag2, num, null, null, null, 0, 0, string.Empty, text6, num4);
					return;
				}
			}
			else if (num5 == 8192)
			{
				if (SecurityObjectSerializer.ResolveUser(context, rootWeb, text4, ref num) && SecurityObjectSerializer.ResolveGroup(context, rootWeb, text2, ref num3))
				{
					SPGroup byID = rootWeb.SiteGroups.GetByID(num3);
					base.Site.Request.UpdateGroup(base.Site.Url, num3, text2, text3, num, flag2, byID.CurrentGroupOwnerId, null, null, null, 0, 0, string.Empty, text6, num4);
					return;
				}
			}
			else if (num5 == 16384)
			{
				if (SecurityObjectSerializer.ResolveGroup(context, rootWeb, text2, ref num3))
				{
					base.Site.Request.RemoveGroup(base.Site.Url, num3);
					context.ObjectManager.InvalidateGroup(text2);
					return;
				}
			}
			else if (num5 == 2097152)
			{
				if (SecurityObjectSerializer.ResolveUser(context, rootWeb, text5, ref num2) && SecurityObjectSerializer.ResolveGroup(context, rootWeb, text2, ref num3))
				{
					int[] array = new int[1];
					object obj = array;
					object obj2 = null;
					Guid empty = Guid.Empty;
					array[0] = num2;
					base.Site.Request.UpdateMembers(base.Site.Url, 0U, string.Empty, ref empty, num3, -1, ref obj2, ref obj, ref obj2, ref obj2, false, false);
					return;
				}
			}
			else if (num5 == 4194304 && text5 != null && SecurityObjectSerializer.ResolveGroup(context, rootWeb, text2, ref num3))
			{
				string[] array2 = new string[1];
				object obj3 = array2;
				object obj4 = null;
				Guid empty2 = Guid.Empty;
				array2[0] = text5;
				try
				{
					base.Site.Request.UpdateMembers(base.Site.Url, 0U, string.Empty, ref empty2, num3, -1, ref obj4, ref obj4, ref obj3, ref obj4, false, false);
				}
				catch (Exception ex)
				{
					if (!context.ObjectManager.IsUserDeleted(text5))
					{
						context.Settings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
					}
				}
			}
		}
	}
}
