using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "SpotlightResult", ServerTypeId = "49dc00d0-6338-4c4d-8827-2d82a867cd44", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPSpotlightResult
{
	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal SPSpotlightResultCode ResultCode { get; set; }

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal IEnumerable<int> Order { get; set; }

	internal SPSpotlightResult()
	{
	}

	internal SPSpotlightResult(SPSpotlightResultCode resultCode, IEnumerable<int> order)
	{
		ResultCode = resultCode;
		Order = order;
	}
}
