using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.Owin;
using Microsoft.SharePoint;

namespace Microsoft.Vroom;

[PerRequestLifetime]
internal class VroomSPContext
{
	public IOwinRequest Request { get; set; }

	public SPAppRequestContext SPAppRequestContext { get; set; }

	public SPServiceContext SPServiceContext { get; set; }

	public SPSite SPSite { get; set; }

	public SPUserToken SPUserToken { get; set; }
}
