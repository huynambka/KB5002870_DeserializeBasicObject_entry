using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "RelevantResults", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{755270DF-820C-430A-A609-1A6C415E88F1}")]
internal sealed class RelevantResults
{
	[ClientCallable]
	public int RowCount { get; set; }

	[ClientCallable]
	public int TotalRows { get; set; }

	[ClientCallable]
	public int TotalRowsIncludingDuplicates { get; set; }

	[ClientCallable]
	public Dictionary<string, object> Properties { get; set; }

	[ClientCallable]
	public string ResultTitle { get; set; }

	[ClientCallable]
	public string ResultTitleUrl { get; set; }

	[ClientCallable]
	public string GroupTemplateId { get; set; }

	[ClientCallable]
	public string ItemTemplateId { get; set; }

	[ClientCallable]
	public DataTable Table { get; set; }
}
