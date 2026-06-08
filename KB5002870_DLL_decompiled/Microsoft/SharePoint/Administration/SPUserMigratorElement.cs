using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUserMigratorElement : SPElementDefinition
{
	internal const string m_attrAssembly = "Assembly";

	internal const string m_attrClass = "Class";

	public string Class => GetRootAttrVal("Class");

	public string Assembly => GetRootAttrVal("Assembly");

	public static string RootTag => "UserMigrator";
}
