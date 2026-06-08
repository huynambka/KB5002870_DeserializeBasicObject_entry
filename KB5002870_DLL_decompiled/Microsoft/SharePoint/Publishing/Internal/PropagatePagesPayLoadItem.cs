using System;

namespace Microsoft.SharePoint.Publishing.Internal;

public class PropagatePagesPayLoadItem : VariationPayLoadItemBase
{
	public DateTime timeCreatedUTC { get; set; }

	public string promotedMinorVersion { get; set; }

	public string PageTitle { get; set; }

	public string Description { get; set; }

	public string PageLayoutName { get; set; }

	public string VariationLabel { get; set; }

	public string DestPageName { get; set; }

	public string SourcePageUrl { get; set; }

	public int SourcePageID { get; set; }
}
