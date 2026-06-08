using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Server.Search.Query;

public sealed class SPSearchContext
{
	internal bool HasMultipleInstances { get; private set; }

	internal Guid SiteId { get; private set; }

	internal Guid SiteSubscriptionId { get; private set; }

	internal Guid WebId { get; private set; }

	internal string WebUrl { get; private set; }

	internal SPIdentityContext IdentityContext { get; private set; }

	internal SPSearchContext()
	{
		if (!SPContext.IsCurrentContextInitialized)
		{
			DataVerification.ThrowIfNull(null, "SPContext.IsCurrentContextInitialized");
		}
		SPContext current = SPContext.Current;
		DataVerification.ThrowIfNull(current, "SPContext");
		DataVerification.ThrowIfNull(current.SiteSubscription, "SPContext.SiteSubscription");
		DataVerification.ThrowIfNull(current.Site, "SPContext.Site");
		DataVerification.ThrowIfNull(current.Web, "SPContext.Web");
	}
}
