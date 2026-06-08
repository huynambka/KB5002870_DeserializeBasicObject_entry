using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public enum QueryResultsDateTimeFormatType
{
	[Resources("", "", "SearchResult_DateTimeFormat_Standard_PropertyName")]
	Standard,
	[Resources("", "", "SearchResult_DateTimeFormat_Customized_PropertyName")]
	Customized
}
