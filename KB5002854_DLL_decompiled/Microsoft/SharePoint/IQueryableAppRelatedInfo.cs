using System;

namespace Microsoft.SharePoint;

internal interface IQueryableAppRelatedInfo
{
	Guid TenantId { get; }

	Guid ProductId { get; }
}
