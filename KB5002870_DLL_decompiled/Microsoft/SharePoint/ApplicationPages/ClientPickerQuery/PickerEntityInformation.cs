using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;

[ClientCallableType(Name = "PickerEntityInformation", ServerTypeId = "{2285517C-0162-4825-B2DD-87469EAE3085}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerEntityInformation
{
	[ClientCallableProperty(SetProperty = false)]
	public PickerEntityInformationRequest Entity { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public int TotalMemberCount { get; internal set; }
}
