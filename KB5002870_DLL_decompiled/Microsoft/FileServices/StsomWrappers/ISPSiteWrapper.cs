using System;
using System.Collections.Generic;

namespace Microsoft.FileServices.StsomWrappers;

internal interface ISPSiteWrapper : IDisposable
{
	IEnumerable<ISPWebWrapper> AllWebs { get; }

	Guid GroupId { get; }

	string HostName { get; }

	Guid ID { get; }

	ISPWebWrapper RootWeb { get; }

	string Url { get; }

	string RedirectUrl { get; }

	string SiteSubscriptionName { get; }

	ISPWebWrapper GetWeb();

	ISPWebWrapper GetWeb(Guid id);
}
