using System;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.SharePoint.UserCode;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class ProxyOperationArgs : SPProxyOperationArgs
{
	private Type _proxyType;

	private string _requestSiteLocation;

	private DataAdapterInformation _adapterInfo;

	private DataAdapterCredentials _credentials;

	internal Type ProxyType => _proxyType;

	internal DataAdapterInformation AdapterInfo => _adapterInfo;

	internal DataAdapterCredentials Credentials
	{
		get
		{
			return _credentials;
		}
		set
		{
			_credentials = value;
		}
	}

	internal string RequestSiteLocation => _requestSiteLocation;

	internal ProxyOperationArgs(Type proxyType, DataAdapterInformation adapterInformation, DataAdapterCredentials credentials)
	{
		_proxyType = proxyType;
		_requestSiteLocation = SiteAndWebCache.Fetch().EnsureRequestSite().Url;
		_adapterInfo = adapterInformation;
		_credentials = credentials;
	}
}
