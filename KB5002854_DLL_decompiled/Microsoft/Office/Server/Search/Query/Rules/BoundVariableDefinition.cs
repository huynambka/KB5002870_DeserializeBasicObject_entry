using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Rules;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class BoundVariableDefinition
{
	public string Name { get; internal set; }

	public BoundVariableType Type { get; internal set; }

	public BoundVariableOrigin Origin { get; internal set; }
}
