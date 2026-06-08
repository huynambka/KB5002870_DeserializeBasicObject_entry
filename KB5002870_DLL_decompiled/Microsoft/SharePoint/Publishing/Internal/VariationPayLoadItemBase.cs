using System;

namespace Microsoft.SharePoint.Publishing.Internal;

public class VariationPayLoadItemBase
{
	public VariationJobType jobType { get; set; }

	public string sourceUrl { get; set; }

	public Guid groupID { get; set; }

	public string targetVariationLabels { get; set; }

	public bool isCreateHierarchies { get; set; }
}
