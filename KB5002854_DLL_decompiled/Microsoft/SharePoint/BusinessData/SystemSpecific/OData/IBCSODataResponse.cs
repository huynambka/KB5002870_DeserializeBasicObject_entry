using System;
using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal interface IBCSODataResponse : IODataResponseMessage, IDisposable
{
	HttpWebResponse OriginalResponse { get; }

	string StatusDescription { get; }

	long ContentLength { get; }

	WebHeaderCollection OriginalHeaders { get; }

	int MaxResponseSize { get; set; }
}
