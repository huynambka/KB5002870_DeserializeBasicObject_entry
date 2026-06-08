using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "Refiner", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{63EEBA68-040C-4B26-8590-EB2E4153163F}")]
internal sealed class Refiner
{
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallable]
	public List<RefinerEntry> Entries { get; set; }
}
