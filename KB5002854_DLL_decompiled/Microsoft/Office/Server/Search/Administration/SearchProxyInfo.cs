using System;
using System.Net;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
public sealed class SearchProxyInfo
{
	private bool _UseCrawlProxyForFederation;

	private WebProxy _CrawlProxy;

	private Uri _Address;

	private bool _BypassProxyOnLocal = true;

	private string[] _BypassList = new string[0];

	[DataMember]
	public bool UseCrawlProxyForFederation
	{
		get
		{
			return _UseCrawlProxyForFederation;
		}
		internal set
		{
			_UseCrawlProxyForFederation = value;
		}
	}

	public WebProxy CrawlProxy
	{
		get
		{
			if (_CrawlProxy == null)
			{
				_CrawlProxy = new WebProxy(Address, BypassProxyOnLocal, BypassList);
			}
			return _CrawlProxy;
		}
		internal set
		{
			_CrawlProxy = value;
			if (_CrawlProxy != null)
			{
				Address = _CrawlProxy.Address;
				BypassProxyOnLocal = _CrawlProxy.BypassProxyOnLocal;
				BypassList = _CrawlProxy.BypassList;
			}
		}
	}

	[DataMember]
	internal Uri Address
	{
		get
		{
			return _Address;
		}
		set
		{
			_Address = value;
		}
	}

	[DataMember]
	internal bool BypassProxyOnLocal
	{
		get
		{
			return _BypassProxyOnLocal;
		}
		set
		{
			_BypassProxyOnLocal = value;
		}
	}

	[DataMember]
	internal string[] BypassList
	{
		get
		{
			if (_BypassList == null)
			{
				_BypassList = new string[0];
			}
			return _BypassList;
		}
		set
		{
			_BypassList = value;
		}
	}

	public SearchProxyInfo(bool useCrawlProxyForFederation, WebProxy crawlProxy)
	{
		_UseCrawlProxyForFederation = useCrawlProxyForFederation;
		CrawlProxy = crawlProxy;
	}
}
