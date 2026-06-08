using System;
using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017D6 RID: 6102
	internal class UsersImport : SqlBatchImport
	{
		// Token: 0x0600FD1A RID: 64794 RVA: 0x00639AA4 File Offset: 0x00637CA4
		public UsersImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
			: base(context, site, web, xr, false, iBatchSize, "Users", "User")
		{
		}

		// Token: 0x0600FD1B RID: 64795 RVA: 0x00639ACC File Offset: 0x00637CCC
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
			return importObjectManager.ShouldImportUser() && SecurityCheck.OnUserGroupImport(context);
		}

		// Token: 0x0600FD1C RID: 64796 RVA: 0x00639AF8 File Offset: 0x00637CF8
		public override void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
		{
			int num;
			ReadAttribute.Int32(xr, "Id", out num, true, 0, "ImportUsersError");
			string text;
			ReadAttribute.String(xr, "Login", out text, true, null, "ImportUsersError");
			string text2;
			ReadAttribute.String(xr, "Name", out text2, true, null, "ImportUsersError");
			string text3;
			ReadAttribute.String(xr, "Email", out text3, false, null, "ImportUsersError");
			bool flag;
			ReadAttribute.Boolean(xr, "IsDomainGroup", out flag, false, false, "ImportUsersError");
			bool flag2;
			ReadAttribute.Boolean(xr, "IsSiteAdmin", out flag2, false, false, "ImportUsersError");
			byte[] array;
			ReadAttribute.Bytes(xr, "SystemId", out array, true, null, "ImportUsersError");
			bool flag3;
			ReadAttribute.Boolean(xr, "IsDeleted", out flag3, true, false, "ImportUsersError");
			string text4;
			ReadAttribute.String(xr, "MobilePhone", out text4, false, null, "ImportUsersError");
			int num2;
			ReadAttribute.Int32(xr, "Flags", out num2, false, 0, "ImportUsersError");
			bool flag4 = context.ObjectManager.ShouldResolveUserObjectsNow();
			context.ObjectManager.AddUser(num, array, text, flag, flag2, text2, text3, null, text4, num2, flag3, flag4);
		}
	}
}
