using System;

namespace Microsoft.Office.Server.Search.Administration.Query;

public interface ISearchProvider
{
	Guid Id { get; }

	string DisplayName { get; }

	string FlowName { get; }

	string Name { get; }
}
