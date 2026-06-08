using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Translation;

internal class ListTranslatableColumns
{
	internal Guid ListId { get; set; }

	internal bool InheritSite { get; set; }

	internal Dictionary<SPField, bool> SiteColumnState { get; set; }

	internal Dictionary<SPField, bool> ListColumnState { get; set; }

	internal ListTranslatableColumns()
	{
		ListId = Guid.Empty;
		InheritSite = true;
		SiteColumnState = new Dictionary<SPField, bool>();
		ListColumnState = new Dictionary<SPField, bool>();
	}
}
