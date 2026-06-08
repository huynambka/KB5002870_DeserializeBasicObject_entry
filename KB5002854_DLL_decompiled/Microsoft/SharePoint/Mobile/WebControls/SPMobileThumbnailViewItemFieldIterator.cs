using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileThumbnailViewItemFieldIterator : SPMobileItemFieldIterator
{
	public override string DefaultTemplateName => "Adv_MobileThumbnailViewItemFieldIterator";

	protected override void CreateChildControlsForListView()
	{
		SPField fieldByInternalName = List.Fields.GetFieldByInternalName("EncodedAbsThumbnailUrl", bThrowException: false);
		InstantiateFormField(fieldByInternalName);
	}
}
