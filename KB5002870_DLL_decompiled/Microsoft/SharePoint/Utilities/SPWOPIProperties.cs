using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(ServerTypeId = "690C6ECD-195F-4ED8-B282-04DFDA883845", Name = "WopiProperties")]
public class SPWOPIProperties
{
	[ClientCallableProperty(SetProperty = false)]
	public string WebApplicationUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AppIconUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string AccessToken { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public long AccessTokenTtl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string RedirectUrl { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string ErrorMessageToDisplay { get; set; }
}
