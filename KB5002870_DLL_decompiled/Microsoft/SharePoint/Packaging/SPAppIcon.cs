using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Packaging;

[ClientCallableType(ServerTypeId = "A6A203A3-6F7D-4430-B8EB-830D1FDE4AE8", Name = "AppIconInfo")]
public sealed class SPAppIcon
{
	[ClientCallableProperty(SetProperty = false)]
	public byte[] Content { get; set; }

	[ClientCallableProperty(SetProperty = false)]
	public string MimeType { get; set; }
}
