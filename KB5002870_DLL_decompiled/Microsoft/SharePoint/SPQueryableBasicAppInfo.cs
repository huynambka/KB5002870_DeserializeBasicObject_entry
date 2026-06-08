using System;

namespace Microsoft.SharePoint;

internal class SPQueryableBasicAppInfo : SPComparableAppInfo, IQueryableAppRelatedInfo
{
	public Guid TenantId { get; private set; }

	public Guid ProductId { get; private set; }

	public SPQueryableBasicAppInfo(string appName, DateTime appearanceDate, Guid tenantId, Guid productId)
		: base(appName, appearanceDate)
	{
		TenantId = tenantId;
		ProductId = productId;
	}
}
