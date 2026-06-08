using System;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ProxyOperationWebRequestArgs : ProxyOperationArgs
{
	private string _soapRequestXml;

	private WebServiceHelper.WebRequestParams _requestParams;

	internal WebServiceHelper.WebRequestParams RequestParams => _requestParams;

	internal string RequestXml => _soapRequestXml;

	internal ProxyOperationWebRequestArgs(Type proxyType, DataAdapterInformation adapterInformation, DataAdapterCredentials credentials, string soapRequestXml, WebServiceHelper.WebRequestParams requestParams)
		: base(proxyType, adapterInformation, credentials)
	{
		_soapRequestXml = soapRequestXml;
		_requestParams = requestParams;
	}
}
