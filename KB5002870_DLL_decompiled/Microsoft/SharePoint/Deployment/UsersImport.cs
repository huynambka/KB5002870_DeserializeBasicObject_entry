using System.Data.SqlClient;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class UsersImport : SqlBatchImport
{
	public UsersImport(ImportStreamingContext context, SPSite site, SPWeb web, XmlReader xr, int iBatchSize)
		: base(context, site, web, xr, bComplexElement: false, iBatchSize, "Users", "User")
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

	public override void ProcessSimpleElement(ImportStreamingContext context, XmlReader xr, SqlSession session, SqlCommand comm, int iRow)
	{
		ReadAttribute.Int32(xr, "Id", out var i, bRequired: true, 0, "ImportUsersError");
		ReadAttribute.String(xr, "Login", out var str, bRequired: true, null, "ImportUsersError");
		ReadAttribute.String(xr, "Name", out var str2, bRequired: true, null, "ImportUsersError");
		ReadAttribute.String(xr, "Email", out var str3, bRequired: false, null, "ImportUsersError");
		ReadAttribute.Boolean(xr, "IsDomainGroup", out var b, bRequired: false, bDefault: false, "ImportUsersError");
		ReadAttribute.Boolean(xr, "IsSiteAdmin", out var b2, bRequired: false, bDefault: false, "ImportUsersError");
		ReadAttribute.Bytes(xr, "SystemId", out var bData, bRequired: true, null, "ImportUsersError");
		ReadAttribute.Boolean(xr, "IsDeleted", out var b3, bRequired: true, bDefault: false, "ImportUsersError");
		ReadAttribute.String(xr, "MobilePhone", out var str4, bRequired: false, null, "ImportUsersError");
		ReadAttribute.Int32(xr, "Flags", out var i2, bRequired: false, 0, "ImportUsersError");
		bool bResolve = context.ObjectManager.ShouldResolveUserObjectsNow();
		context.ObjectManager.AddUser(i, bData, str, b, b2, str2, str3, null, str4, i2, b3, bResolve);
	}
}
