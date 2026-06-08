using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Base;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class StandardCustomProperties
{
	internal const string InvariantValidationContext = "INVARIANT_VALIDATION_CONTEXT";
}
