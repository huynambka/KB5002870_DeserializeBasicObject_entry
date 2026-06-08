using System;

namespace Microsoft.SharePoint.WebPartPages.Communication;

[Obsolete("Use ConnectionProvider or ConnectionConsumer attribute to create ConnectionPoint instead.")]
public enum ConnectionRunAt
{
	None,
	Server,
	Client,
	ServerAndClient
}
