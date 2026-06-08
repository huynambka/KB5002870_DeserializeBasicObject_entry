using System;

namespace Microsoft.SharePoint.MobileMessage;

internal interface IXmsService
{
	string ServiceUrl { get; set; }

	string RawCookies { get; set; }

	string GetServiceInfo();

	string GetUserInfo(string xmsUser);

	string DeliverXms(string xmsData);

	string DeliverXmsBatch(string packageXml);

	IAsyncResult BeginDeliverXmsBatch(string xmsData, AsyncCallback callback, object asyncState);

	string EndDeliverXmsBatch(IAsyncResult asyncResult);
}
