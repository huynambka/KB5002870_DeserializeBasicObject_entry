using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileCompositeField : SPMobileFieldMetaData
{
	public override string DefaultTemplateName
	{
		get
		{
			if (Field is SPFieldLookup { AllowMultipleValues: not false } && IsForm && PageType != PAGETYPE.PAGE_DISPLAYFORM)
			{
				return "Adv_MobileMultiValueCompositeField";
			}
			return "Adv_MobileCompositeField";
		}
	}
}
