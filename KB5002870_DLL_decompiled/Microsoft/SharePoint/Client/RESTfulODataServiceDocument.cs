using System.Collections.Generic;

namespace Microsoft.SharePoint.Client;

public class RESTfulODataServiceDocument
{
	internal IEnumerable<RESTfulODataResourceInfo> EntitySets { get; set; }

	internal IEnumerable<RESTfulODataResourceInfo> Singletons { get; set; }
}
