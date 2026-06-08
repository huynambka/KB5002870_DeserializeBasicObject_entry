using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public interface ISearchComponent
{
	Guid ComponentId { get; }

	Guid TopologyId { get; }

	Guid ServerId { get; }

	string Name { get; }

	string ServerName { get; }

	bool ExperimentalComponent { get; }

	IEnumerable<KeyValuePair<string, string>> GetProperties();
}
