using System;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

public class ExchangeSystemUtility : StructuredRepositorySystemUtility<ExchangeProxy>
{
	private static bool ValidateCertificates(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	static ExchangeSystemUtility()
	{
		ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(ValidateCertificates));
	}

	protected override ExchangeProxy CreateProxy()
	{
		return new ExchangeProxy();
	}

	protected override void DisposeProxy(ExchangeProxy proxy)
	{
		proxy.Dispose();
	}

	protected override void SetConnectionString(ExchangeProxy proxy, string connectionString)
	{
		proxy.Url = connectionString;
	}

	protected override void SetCredentials(ExchangeProxy proxy, string userName, string passWord)
	{
		string[] array = userName.Split(new char[1] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 2)
		{
			proxy.Credential = new NetworkCredential(array[1], passWord, array[0]);
		}
		else
		{
			proxy.Credential = new NetworkCredential(userName, passWord);
		}
	}

	protected override void SetCookies(ExchangeProxy proxy, CookieContainer cookies)
	{
		proxy.Cookies = cookies;
	}

	protected override void SetCertificates(ExchangeProxy proxy, X509CertificateCollection certificates)
	{
		proxy.Certificates = certificates;
	}

	protected override void SetProxyServerInfo(ExchangeProxy proxy, string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
		proxy.SetProxyServerInfo(proxyServerName, bypassList, bypassProxyForLocalAddress);
	}
}
