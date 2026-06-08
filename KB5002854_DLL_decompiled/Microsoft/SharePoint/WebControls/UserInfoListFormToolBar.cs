using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserInfoListFormToolBar : FormComponent
{
	protected override ITemplate ControlTemplate => base.ControlMode switch
	{
		SPControlMode.Display => SPControlTemplateManager.GetTemplateByName("UserInfoListDisplayFormToolBar"), 
		SPControlMode.Edit => SPControlTemplateManager.GetTemplateByName("UserInfoListEditFormToolBar"), 
		_ => null, 
	};

	public override bool ComponentRequiresPostback => false;
}
