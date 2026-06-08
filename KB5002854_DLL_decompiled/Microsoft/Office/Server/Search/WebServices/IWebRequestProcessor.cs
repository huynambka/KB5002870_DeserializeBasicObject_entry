using System;
using System.Net;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.WebServices;

public interface IWebRequestProcessor
{
	HttpWebRequest CreateWebRequest(SPServiceContext context, Uri uri, string method, int timeout);

	void SerializeChameleonRequest(HttpWebRequest webRequest, ChameleonRequest request);

	ChameleonResponse DeserializeResponse(ChameleonRequest request, HttpWebResponse response);
}
