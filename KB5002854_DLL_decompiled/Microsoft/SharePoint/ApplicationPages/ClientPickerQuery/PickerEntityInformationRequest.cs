using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;

[ClientCallableType(Name = "PickerEntityInformationRequest", ServerTypeId = "{892C6B6A-8E53-4E91-8957-67846F7545E8}", ValueObject = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PickerEntityInformationRequest
{
	[ClientCallableProperty]
	public SPPrincipalType PrincipalType { get; set; }

	[ClientCallableProperty]
	public int GroupId { get; set; }

	[ClientCallableProperty]
	public string EmailAddress { get; set; }

	[ClientCallableProperty]
	public string Key { get; set; }
}
