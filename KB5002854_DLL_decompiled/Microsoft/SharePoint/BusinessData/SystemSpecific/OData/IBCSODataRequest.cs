using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal interface IBCSODataRequest : IODataRequestMessage
{
	HttpWebRequest OriginalRequest { get; }

	bool PreAuthenticate { get; set; }

	long ContentLength { get; set; }

	IBCSODataResponse GetResponse();
}
