using System;
using System.Collections;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017E0 RID: 6112
	internal class GroupsImport : SqlBatchImport
	{
		// Token: 0x0600FD35 RID: 64821 RVA: 0x0063A3A8 File Offset: 0x006385A8
		public GroupsImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
			: base(context, site, web, xr, true, iBatchSize, "Groups", "Group")
		{
		}

		// Token: 0x0600FD36 RID: 64822 RVA: 0x0063A3D0 File Offset: 0x006385D0
		public override bool ShouldRun(SPDeploymentSettings settings, DeploymentStreamingContext context)
		{
			ImportObjectManager importObjectManager = (ImportObjectManager)context.ObjectManager;
			return importObjectManager.ShouldImportGroup() && SecurityCheck.OnUserGroupImport(context);
		}

		// Token: 0x0600FD37 RID: 64823 RVA: 0x0063A3FC File Offset: 0x006385FC
		public override void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
		{
			bool flag = true;
			string text = "Member";
			Guid empty = Guid.Empty;
			string empty2 = string.Empty;
			int num;
			ReadAttribute.Int32(xr, "Id", out num, true, 0, "ImportGroupsError");
			int num2;
			ReadAttribute.Int32(xr, "Owner", out num2, true, 0, "ImportGroupsError");
			string text2;
			ReadAttribute.String(xr, "Name", out text2, true, null, "ImportGroupsError");
			string text3;
			ReadAttribute.String(xr, "Description", out text3, false, string.Empty, "ImportGroupsError");
			ReadAttribute.Boolean(xr, "OwnerIsUser", out flag, false, true, "ImportGroupsError");
			ReadAttribute.String(xr, "RequestToJoinLeaveEmailSetting", out empty2, false, string.Empty, "ImportGroupsError");
			int num3 = SecurityObjectSerializer.XmlAttributesToGroupFlags(xr);
			ArrayList arrayList = new ArrayList();
			if (!xr.IsEmptyElement)
			{
				for (;;)
				{
					xr.Read();
					if (xr.Name != text)
					{
						break;
					}
					int num4;
					ReadAttribute.Int32(xr, "UserId", out num4, true, 0, "ImportGroupsError");
					arrayList.Add(num4);
				}
			}
			int[] array = null;
			if (context.Settings.IncludeSecurity == SPIncludeSecurity.All)
			{
				array = new int[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					array[i] = (int)arrayList[i];
				}
			}
			bool flag2 = context.ObjectManager.ShouldResolveGroupObjectsNow();
			context.ObjectManager.AddGroup(num, text2, text3, num2, flag, empty2, num3, array, flag2);
		}
	}
}
