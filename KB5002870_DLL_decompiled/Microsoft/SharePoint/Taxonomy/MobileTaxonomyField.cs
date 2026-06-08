using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Taxonomy;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ClientCallableType(ServerTypeId = "21743F26-63E3-432d-9093-89973BB23664", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileTaxonomyField : SPMobileLookupField
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool ReadOnly => true;

	protected override MobileControl CreateControlForDisplay()
	{
		return ((SPMobileBaseFieldControl)this).CreateControlForView();
	}
}
