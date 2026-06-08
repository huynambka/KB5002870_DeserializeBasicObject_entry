using System.Collections.ObjectModel;
using Microsoft.OneDrive.ServiceLocation;
using Microsoft.OneDrive.ServiceLocation.Attributes;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Vroom.Wrappers;

[ServiceImplementation(typeof(ISPWebApplication))]
internal class SPWebApplicationWrapper : SPWrapperBase<SPWebApplication>, ISPWebApplication
{
	public uint MaxItemsPerThrottledOperation => Get((SPWebApplication x) => x.MaxItemsPerThrottledOperation, "MaxItemsPerThrottledOperation");

	public Collection<string> WebFileExtensions => Get((SPWebApplication webApplication) => webApplication.WebFileExtensions, "WebFileExtensions");

	public SPWebApplicationWrapper(SPWebApplication underlying, ISelma selma)
		: base(underlying, selma)
	{
	}
}
