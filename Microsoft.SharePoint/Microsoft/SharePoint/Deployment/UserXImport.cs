using System;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017DC RID: 6108
	internal class UserXImport : SqlImport
	{
		// Token: 0x0600FD2E RID: 64814 RVA: 0x00639F7F File Offset: 0x0063817F
		public UserXImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr)
			: base(context, site, web, xr, "UserX")
		{
		}

		// Token: 0x0600FD2F RID: 64815 RVA: 0x00639F94 File Offset: 0x00638194
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
			return importObjectManager.ShouldImportUser() && SecurityCheck.OnUserGroupImport(context);
		}

		// Token: 0x0600FD30 RID: 64816 RVA: 0x00639FC0 File Offset: 0x006381C0
		public override void ProcessElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			string text;
			ReadAttribute.String(xr, "Operation", out text, true, null, "ImportUsersError");
			string text2;
			ReadAttribute.String(xr, "Login", out text2, true, null, "ImportUsersError");
			int num;
			ReadAttribute.Int32(xr, "Id", out num, true, 0, "ImportUsersError");
			string text3;
			ReadAttribute.String(xr, "Name", out text3, true, null, "ImportUsersError");
			string text4;
			ReadAttribute.String(xr, "Email", out text4, false, null, "ImportUsersError");
			bool flag;
			ReadAttribute.Boolean(xr, "IsDomainGroup", out flag, false, false, "ImportUsersError");
			bool flag2;
			ReadAttribute.Boolean(xr, "IsSiteAdmin", out flag2, false, false, "ImportUsersError");
			byte[] array;
			ReadAttribute.Bytes(xr, "SystemId", out array, true, null, "ImportUsersError");
			string text5;
			ReadAttribute.String(xr, "MobilePhone", out text5, false, null, "ImportUsersError");
			int num2;
			ReadAttribute.Int32(xr, "Flags", out num2, false, 0, "ImportUsersError");
			int num3 = SecurityObjectSerializer.EventTypeCodeFromEventTypeName(text);
			if (num3 == 4096 || num3 == 8192)
			{
				context.ObjectManager.AddUser(num, array, text2, flag, flag2, text3, text4, null, text5, num2, false, true);
				return;
			}
			if (num3 == 16384)
			{
				string[] array2 = new string[1];
				object obj = array2;
				object obj2 = null;
				Guid empty = Guid.Empty;
				context.ObjectManager.AddUser(num, array, text2, flag, flag2, text3, text4, null, text5, num2, false, true);
				if (num == 1073741823 || num == 1073741822)
				{
					string @string = SPResource.GetString("DeleteSystemAccountError", new object[]
					{
						num,
						base.Site.ID,
						base.Web.ID
					});
					ULS.SendTraceTag(23888283U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, @string);
					throw new SPException(@string);
				}
				array2[0] = text2;
				base.Site.Request.UpdateMembers(base.Site.Url, 0U, string.Empty, ref empty, -1, -1, ref obj2, ref obj2, ref obj, ref obj2, false, false);
			}
		}
	}
}
