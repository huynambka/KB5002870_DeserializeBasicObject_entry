using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "PickerSettings", ServerTypeId = "8D31357D-328A-45CC-A5AB-B15C9C83EB71", IsBeta = true)]
internal class PickerSettings
{
	internal string SelectionSet;

	internal bool AcceptAnyEmailAddresses;

	[ClientCallableProperty(SetProperty = false)]
	internal SPPrincipalSource PrincipalSource { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string PrincipalAccountType { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool AllowEmailAddresses { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal bool AllowOnlyEmailAddresses { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal int VisibleSuggestions { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	internal PeoplePickerQuerySettings QuerySettings { get; set; }

	internal PickerSettings()
	{
		PrincipalSource = SPPrincipalSource.All;
	}
}
