using System;
using System.Collections.Generic;
using System.Net;

namespace Microsoft.Office.RecordsManagement.SearchAndProcess;

public interface ISearchParameters3 : ISearchParameters2, ISearchParameters
{
	bool FailOnParseException { get; set; }

	bool EnableQueryRules { get; set; }

	bool EnableResultTableStacking { get; set; }

	int? LCID { get; set; }

	HashSet<string> SearchProperties { get; set; }

	int PageSize { get; set; }

	string ClientType { get; set; }

	Guid? SourceId { get; set; }

	ICredentials Credentials { get; set; }
}
