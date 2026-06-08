using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UrlPathValidator : UrlValidator
{
	protected override string DefaultClientValidationFunction => "UrlPathValidate";

	protected override string DefaultMessagePrefix => SPResource.GetString("URLPath");

	protected override int GetIndexOfIllegalChar(string text)
	{
		return SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, SPUtilityInternal.DisallowPoundPercentUnsafe());
	}
}
