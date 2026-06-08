using System;
using System.Collections.ObjectModel;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "65B9287A-3A7E-4477-A18B-F116BF2716F1", ValueObject = true)]
public class LookupTableCreationInformation
{
	[ClientCallableProperty]
	public Guid Id { get; set; }

	[ClientCallableProperty]
	public string Name { get; set; }

	[ClientCallableProperty]
	public LookupTables.SortOrder SortOrder { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<LookupMask> Masks { get; set; }

	[ClientCallableProperty]
	public ReadOnlyCollection<LookupEntryCreationInformation> Entries { get; set; }

	internal Guid AppAlternateId { get; set; }
}
