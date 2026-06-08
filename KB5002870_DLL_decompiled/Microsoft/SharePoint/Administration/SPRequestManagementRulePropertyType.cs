using System;

namespace Microsoft.SharePoint.Administration;

[Serializable]
public enum SPRequestManagementRulePropertyType
{
	Url,
	UrlReferrer,
	UserAgent,
	Host,
	IP,
	HttpMethod,
	SoapAction,
	CustomHeader,
	AppId,
	AppTitle
}
