using System;
using Microsoft.Office.Server.Search.Query.Rules;

namespace Microsoft.Office.Server.Search.Administration.Query;

public interface ISource
{
	Guid Id { get; }

	bool Active { get; }

	bool HasPermissionToReadAuthInfo { get; }

	AuthenticationInformation AuthInfo { get; }

	bool BuiltIn { get; }

	int ConnectionTimeout { get; }

	string ConnectionUrlTemplate { get; }

	DateTime CreatedDate { get; }

	string Description { get; }

	int IndexOffset { get; }

	DateTime LastModifiedDate { get; }

	int MaximumResponseLength { get; }

	string Name { get; }

	SearchObjectOwner Owner { get; }

	Guid ProviderId { get; }

	QueryTransform QueryTransform { get; }
}
