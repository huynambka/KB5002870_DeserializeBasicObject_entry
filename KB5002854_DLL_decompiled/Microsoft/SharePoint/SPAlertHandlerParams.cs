using System;
using System.Collections.Specialized;

namespace Microsoft.SharePoint;

public struct SPAlertHandlerParams
{
	public SPAlert a;

	public Guid siteId;

	public Guid webId;

	public string siteUrl;

	public string webUrl;

	public SPAlertEventData[] eventData;

	public string handlerProperties;

	public string body;

	public StringDictionary headers;

	public int lcid;
}
