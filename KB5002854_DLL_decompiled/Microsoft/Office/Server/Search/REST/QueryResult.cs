using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryResult", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{5DA4B313-CA4A-4BC7-B9DE-98EA5F4E727B}")]
internal sealed class QueryResult
{
	[ClientCallable]
	public string QueryId { get; set; }

	[ClientCallable]
	public Guid QueryRuleId { get; set; }

	[ClientCallable]
	public RelevantResults RelevantResults { get; set; }

	[ClientCallable]
	public RefinementResults RefinementResults { get; set; }

	[ClientCallable]
	public SpecialTermResults SpecialTermResults { get; set; }

	[ClientCallable]
	public List<CustomResult> CustomResults { get; set; }
}
