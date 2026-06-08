using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MultiLangBaseDocContainer : BaseFieldControl
{
	protected override string DefaultTemplateName => "MultiLangBaseDocField_Input";

	public override string DisplayTemplateName => "MultiLangBaseDocField_Display";
}
