using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint;
using Microsoft.Vroom.Application.Logging;

namespace Microsoft.Vroom.Wrappers;

[PerRequestLifetime]
[ServiceImplementation(typeof(ISPSite), Name = "ResourceHandle")]
internal class SPSiteWrapperFromResourceHandle : SPSiteWrapper
{
	public SPSiteWrapperFromResourceHandle(SPSite underlying, ISelma selma, ITracer tracer)
		: base(underlying, selma, tracer)
	{
	}
}
