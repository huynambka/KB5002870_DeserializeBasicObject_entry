using System;
using System.Collections;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class GroupsImport : SqlBatchImport
{
	public GroupsImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
		: base(context, site, web, xr, bComplexElement: true, iBatchSize, "Groups", "Group")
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

	public override void ProcessComplexElement(ImportStreamingContext context, XmlReader xr, SqlSession session)
	{
		bool b = true;
		string text = "Member";
		_ = Guid.Empty;
		string str = string.Empty;
		int num = 0;
		ReadAttribute.Int32(xr, "Id", out var i, bRequired: true, 0, "ImportGroupsError");
		ReadAttribute.Int32(xr, "Owner", out var i2, bRequired: true, 0, "ImportGroupsError");
		ReadAttribute.String(xr, "Name", out var str2, bRequired: true, null, "ImportGroupsError");
		ReadAttribute.String(xr, "Description", out var str3, bRequired: false, string.Empty, "ImportGroupsError");
		ReadAttribute.Boolean(xr, "OwnerIsUser", out b, bRequired: false, bDefault: true, "ImportGroupsError");
		ReadAttribute.String(xr, "RequestToJoinLeaveEmailSetting", out str, bRequired: false, string.Empty, "ImportGroupsError");
		num = SecurityObjectSerializer.XmlAttributesToGroupFlags(xr);
		ArrayList arrayList = new ArrayList();
		if (!xr.IsEmptyElement)
		{
			while (true)
			{
				xr.Read();
				if (xr.Name != text)
				{
					break;
				}
				ReadAttribute.Int32(xr, "UserId", out var i3, bRequired: true, 0, "ImportGroupsError");
				arrayList.Add(i3);
			}
		}
		int[] array = null;
		if (context.Settings.IncludeSecurity == SPIncludeSecurity.All)
		{
			array = new int[arrayList.Count];
			for (int j = 0; j < arrayList.Count; j++)
			{
				array[j] = (int)arrayList[j];
			}
		}
		bool bResolve = context.ObjectManager.ShouldResolveGroupObjectsNow();
		context.ObjectManager.AddGroup(i, str2, str3, i2, b, str, num, array, bResolve);
	}
}
