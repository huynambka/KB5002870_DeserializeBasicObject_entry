using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage;

internal class RpcService : OmsRpcSoapProtocol, IXmsService
{
	private string m_RawCookies;

	private Dictionary<string, string> m_CustomHttpHeaders = new Dictionary<string, string>();

	public string ServiceUrl
	{
		get
		{
			return base.Url;
		}
		set
		{
			base.Url = value;
		}
	}

	public string RawCookies
	{
		get
		{
			return m_RawCookies;
		}
		set
		{
			m_RawCookies = value;
		}
	}

	public Dictionary<string, string> CustomHttpHeaders => m_CustomHttpHeaders;

	public RpcService(string serviceUrl)
	{
		if (string.IsNullOrEmpty(serviceUrl))
		{
			throw new ArgumentException("Could not construct RpcWebServiceProxy with empty URL!");
		}
		base.Url = serviceUrl;
		base.UseDefaultCredentials = true;
		base.AllowAutoRedirect = true;
	}

	protected override WebRequest GetWebRequest(Uri uri)
	{
		if (!(base.GetWebRequest(uri) is HttpWebRequest httpWebRequest))
		{
			return base.GetWebRequest(uri);
		}
		foreach (KeyValuePair<string, string> customHttpHeader in CustomHttpHeaders)
		{
			httpWebRequest.Headers.Add(customHttpHeader.Key, customHttpHeader.Value);
		}
		if (!string.IsNullOrEmpty(RawCookies))
		{
			OmsSoapProtocolUtility omsSoapProtocolUtility = new OmsSoapProtocolUtility();
			omsSoapProtocolUtility.AddCookiesToHttpHeader(httpWebRequest, RawCookies);
		}
		httpWebRequest.ConnectionGroupName = "OmsSoapProtocol";
		return httpWebRequest;
	}

	string IXmsService.GetServiceInfo()
	{
		string result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = GetServiceInfo();
		});
		return result;
	}

	string IXmsService.GetUserInfo(string xmsUser)
	{
		string result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = GetUserInfo(xmsUser);
		});
		return result;
	}

	string IXmsService.DeliverXms(string xmsData)
	{
		string result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = DeliverXms(xmsData);
		});
		return result;
	}

	string IXmsService.DeliverXmsBatch(string packageXml)
	{
		string result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = DeliverXmsBatch(packageXml);
		});
		return result;
	}

	IAsyncResult IXmsService.BeginDeliverXmsBatch(string packageXml, AsyncCallback callback, object asyncState)
	{
		IAsyncResult result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = BeginDeliverXmsBatch(packageXml, callback, asyncState);
		});
		return result;
	}

	string IXmsService.EndDeliverXmsBatch(IAsyncResult asyncResult)
	{
		string result = null;
		SecurityContext.RunAsProcess(delegate
		{
			result = EndDeliverXmsBatch(asyncResult);
		});
		return result;
	}
}
