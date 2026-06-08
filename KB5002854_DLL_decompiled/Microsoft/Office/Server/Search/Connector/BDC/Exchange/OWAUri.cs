using System;
using System.Globalization;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

internal class OWAUri : ILobUri
{
	internal const string HTTPSSCHEME = "https";

	internal const string HTTPSCHEME = "http";

	internal const string PFROOTSCHEME = "pfroot";

	internal const string FOLDERSCHEME = "pf";

	internal const string MAILSCHEME = "mail";

	internal const string FOLDER = "folder";

	internal const string ITEM = "item";

	internal const string EXCH14 = "exchange";

	internal const string OWAURISEGMENT = "OWA";

	private ILobUri exchangeUri;

	public Guid PartitionId => exchangeUri.PartitionId;

	public IMetadataCatalog Catalog => exchangeUri.Catalog;

	public ILobSystem LobSystem => exchangeUri.LobSystem;

	public ILobSystemInstance LobSystemInstance => exchangeUri.LobSystemInstance;

	public IEntity Entity => exchangeUri.Entity;

	public Identity Identity => exchangeUri.Identity;

	public Uri SourceUri => exchangeUri.SourceUri;

	public void Initialize(IConnectionContext connectionContext)
	{
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected O, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		Util.EnsureNotNull("connectionContext", connectionContext);
		using ExchangeProxy exchangeProxy = new ExchangeProxy();
		UriParser uriParser = new UriParser(connectionContext.Path, decodeQueryStringParameters: true);
		if ("exchange".Equals(uriParser.Scheme, StringComparison.OrdinalIgnoreCase))
		{
			string text = uriParser.QueryStringParameters["s_p"];
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1701589298u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, string.Concat("The exchange url ", connectionContext.Path, " does not have a scheme query string parameter"));
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
			}
			uriParser.Scheme = text;
			uriParser.QueryStringParameters.Remove("s_p");
		}
		Uri uri = uriParser.ToUri(encodeCase: true);
		exchangeProxy.Url = uri.OriginalString;
		AuthType? authType = connectionContext.AuthenticationType;
		if (!authType.HasValue)
		{
			authType = AuthType.Anonymous;
		}
		switch (authType.Value)
		{
		case AuthType.Basic:
		{
			string userName = connectionContext.UserName;
			string password = connectionContext.Password;
			try
			{
				SetCredentials(exchangeProxy, userName, password);
			}
			catch (Exception innerException3)
			{
				throw new InvalidCredentialsException(innerException3);
			}
			break;
		}
		case AuthType.Certificates:
		{
			X509CertificateCollection certificates = connectionContext.Certificates;
			if (certificates == null)
			{
				throw new InvalidCertificatesException();
			}
			try
			{
				SetCertificates(exchangeProxy, certificates);
			}
			catch (Exception innerException2)
			{
				throw new InvalidCertificatesException(innerException2);
			}
			break;
		}
		case AuthType.Cookies:
		{
			CookieContainer cookies = connectionContext.Cookies;
			if (cookies == null)
			{
				throw new InvalidCookiesException();
			}
			try
			{
				SetCookies(exchangeProxy, cookies);
			}
			catch (Exception innerException)
			{
				throw new InvalidCookiesException(innerException);
			}
			break;
		}
		}
		if (connectionContext.ProxyInfo != null && !string.IsNullOrEmpty(connectionContext.ProxyInfo.ProxyServer))
		{
			SetProxyServerInfo(exchangeProxy, connectionContext.ProxyInfo.ProxyServer, connectionContext.ProxyInfo.ProxyBypassList, connectionContext.ProxyInfo.BypassProxyForLocalAddress);
		}
		string text2 = uriParser.QueryStringParameters["ae"];
		string text3 = uriParser.QueryStringParameters["id"];
		string text4 = uriParser.QueryStringParameters["url"];
		if (!uriParser.SegmentsContainString("OWA", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(1701589299u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, string.Concat("The uri ", connectionContext.Path, " is not a valid OWA uri"));
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
		}
		if (string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3) && !string.IsNullOrEmpty(text4))
		{
			string uriString = Uri.UnescapeDataString(text4);
			uriParser = new UriParser(new Uri(uriString));
			text2 = uriParser.QueryStringParameters["ae"];
			text3 = uriParser.QueryStringParameters["id"];
			if (!uriParser.SegmentsContainString("OWA", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(1701589300u, ULSCat.msoulscat_SEARCH_ConnectorFramework, ULSTraceLevel.High, string.Concat("The uri ", connectionContext.Path, " is not a valid OWA uri"));
				throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
			}
		}
		if (string.IsNullOrEmpty(text2) && string.IsNullOrEmpty(text3))
		{
			exchangeUri = new ExchangeServerUri(uri);
			return;
		}
		if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(text3))
		{
			if (string.Equals(text2, "folder", StringComparison.OrdinalIgnoreCase))
			{
				string folderEWSId = exchangeProxy.GetFolderEWSId(text3);
				FolderUri folderUri = new FolderUri(uri);
				folderUri.Identity = new Identity((object)folderEWSId);
				exchangeUri = folderUri;
				return;
			}
			if (string.Equals(text2, "item", StringComparison.OrdinalIgnoreCase))
			{
				string itemEWSId = exchangeProxy.GetItemEWSId(text3);
				MailUri mailUri = new MailUri(uri);
				mailUri.Identity = new Identity((object)itemEWSId);
				exchangeUri = mailUri;
				return;
			}
			throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
		}
		throw new InvalidOperationException(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_IncorrectStartAddress, CultureInfo.InvariantCulture));
	}

	private static void SetCredentials(ExchangeProxy proxy, string userName, string passWord)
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

	private static void SetCookies(ExchangeProxy proxy, CookieContainer cookies)
	{
		proxy.Cookies = cookies;
	}

	private static void SetCertificates(ExchangeProxy proxy, X509CertificateCollection certificates)
	{
		proxy.Certificates = certificates;
	}

	private static void SetProxyServerInfo(ExchangeProxy proxy, string proxyServerName, string bypassList, bool bypassProxyForLocalAddress)
	{
		proxy.SetProxyServerInfo(proxyServerName, bypassList, bypassProxyForLocalAddress);
	}
}
