using System.Collections.Generic;
using System.Data;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "CustomResult", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{B3EB596A-C665-4B31-AFBE-BBF07EB1B70D}")]
internal sealed class CustomResult
{
	[ClientCallable]
	public string TableType { get; set; }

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
