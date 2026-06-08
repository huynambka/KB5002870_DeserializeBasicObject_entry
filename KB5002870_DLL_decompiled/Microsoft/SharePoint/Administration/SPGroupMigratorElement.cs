using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPGroupMigratorElement : SPElementDefinition
{
	private const string c_attrAssembly = "Assembly";

	private const string c_attrClass = "Class";

	public string Class => GetRootAttrVal("Class");

	public string Assembly => GetRootAttrVal("Assembly");

	public static string RootTag => "GroupMigrator";
}
