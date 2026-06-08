using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UrlNameValidator : UrlValidator
{
	protected override string DefaultClientValidationFunction => "UrlLeafNameValidate";

	protected override string DefaultMessagePrefix => SPResource.GetString("URLName");

	protected override int GetIndexOfIllegalChar(string text)
	{
		return SPUtilityInternal.IndexOfIllegalCharInUrlLeafName(text, SPUtilityInternal.DisallowPoundPercentUnsafe());
	}
}
