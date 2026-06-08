using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class ItemReferenceListState
{
	[JsonProperty]
	internal Guid Id { get; set; }

	[JsonProperty]
	internal bool IsOrphan { get; set; }

	[JsonProperty]
	internal DateTime Created { get; set; }

	private Dictionary<string, string> Items { get; set; }
}
