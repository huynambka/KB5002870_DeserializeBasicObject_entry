using System;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

public interface IMsodsTenantIdGetter
{
	Guid GetMsodsTenantId(Guid spSiteSubscriptionId);
}
