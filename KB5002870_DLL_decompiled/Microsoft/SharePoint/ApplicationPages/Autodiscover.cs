using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ApplicationPages;

public sealed class Autodiscover
{
	[XmlRoot(ElementName = "Autodiscover", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/requestschema/2006")]
	public class AutodiscoverRequestXml
	{
		[XmlElement(IsNullable = false)]
		public RequestXml Request;

		public static AutodiscoverRequestXml NewRequest(string address)
		{
			RequestXml requestXml = new RequestXml();
			requestXml.EMailAddress = address;
			requestXml.AcceptableResponseSchema = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a";
			AutodiscoverRequestXml autodiscoverRequestXml = new AutodiscoverRequestXml();
			autodiscoverRequestXml.Request = requestXml;
			return autodiscoverRequestXml;
		}
	}

	[XmlRoot(ElementName = "Request", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/requestschema/2006")]
	public class RequestXml
	{
		public string EMailAddress;

		public string AcceptableResponseSchema;
	}

	[XmlRoot(ElementName = "Autodiscover", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
	public class AutodiscoverResponseXml
	{
		[XmlElement(IsNullable = false, ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
		public OutlookDataXml OutlookData;

		[XmlElement(IsNullable = false, ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
		public ErrorResponseXml ErrorResponse;
	}

	[XmlRoot(ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
	public class OutlookDataXml
	{
		public UserXml User;

		public AccountXml Account;
	}

	[XmlRoot(ElementName = "User", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
	public class UserXml
	{
		public string DisplayName;

		public string LegacyDN;

		public string DeploymentId;
	}

	[XmlRoot(ElementName = "Account", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
	public class AccountXml
	{
		public string AccountType;

		public string Action;

		public string RedirectAddr;

		[XmlElement]
		public ProtocolXml[] Protocol;

		public string SSL;

		public string AuthPackage;
	}

	[XmlRoot(ElementName = "Protocol", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
	public class ProtocolXml
	{
		public string Type;

		public string Server;

		public string ServerDN;

		public string ServerVersion;

		public string MdbDN;

		public string ASUrl;

		public string OOFUrl;

		public string OABUrl;

		public string UMUrl;

		public int Port;

		public int DirectoryPort;

		public int ReferralPort;

		public string FBPublish;

		public string SSL;

		public string TTL;

		public string AuthPackage;

		public string CertPrincipalName;

		[XmlAnyElement]
		public object[] OtherXml;
	}

	[XmlRoot(ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
	public class ErrorResponseXml
	{
		public ErrorXml Error;
	}

	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
	public class ErrorXml
	{
		[XmlAttribute]
		public string Time;

		[XmlAttribute]
		public string Id;

		public string ErrorCode;

		public string Message;

		public string DebugData;
	}

	private const string ScpUrlGuidString = "77378F46-2C66-4aa9-A6A6-3E7A48B19596";

	private const string ScpPtrGuidString = "67661d7F-8FC4-4fa7-BFAC-E1D7794C1F68";

	private const string AutodiscoverPath = "/autodiscover/autodiscover.xml";

	private const string OutlookRequestNamespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/requestschema/2006";

	private const string OutlookResponseNamespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a";

	private const string AutodiscoverResponseNamespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006";

	public static AutodiscoverResponseXml Discover(string emailAddress, NetworkCredential nc, ref int maxHops, bool allowSelfSignedCerts)
	{
		CheckAndDecrementHops(ref maxHops);
		if (string.IsNullOrEmpty(emailAddress))
		{
			throw new ArgumentNullException("E-mail address should not be null");
		}
		string[] array = emailAddress.Split('@');
		if (array.Length < 2 || string.IsNullOrEmpty(array[1]))
		{
			throw new ArgumentException("Invalid format for e-mail address: domain is not specified");
		}
		string text = array[1];
		List<string> scpUrlList = GetScpUrlList(text, null, ref maxHops);
		AutodiscoverResponseXml autodiscoverResponseXml = null;
		if (scpUrlList.Count > 0)
		{
			autodiscoverResponseXml = DiscoverTryUrls(emailAddress, nc, scpUrlList, authoritative: true, allowSelfSignedCerts, ref maxHops);
			if (IsOutlookDataReturned(autodiscoverResponseXml))
			{
				return autodiscoverResponseXml;
			}
			scpUrlList.Clear();
		}
		scpUrlList.Add("https://" + text + "/autodiscover/autodiscover.xml");
		scpUrlList.Add("https://autodiscover." + text + "/autodiscover/autodiscover.xml");
		LogMessage("\n-- No response returned from SCP URLs, trying default URLs:");
		LogMessage("+=  'https://" + text + "/autodiscover/autodiscover.xml'");
		LogMessage("+=  'https://autodiscover." + text + "/autodiscover/autodiscover.xml'");
		autodiscoverResponseXml = DiscoverTryUrls(emailAddress, nc, scpUrlList, authoritative: false, allowSelfSignedCerts, ref maxHops);
		if (!IsOutlookDataReturned(autodiscoverResponseXml))
		{
			string redirectUrl = GetRedirectUrl(text);
			if (!string.IsNullOrEmpty(redirectUrl))
			{
				scpUrlList.Clear();
				scpUrlList.Add(redirectUrl);
				autodiscoverResponseXml = DiscoverTryUrls(emailAddress, nc, scpUrlList, authoritative: false, allowSelfSignedCerts, ref maxHops);
			}
		}
		return autodiscoverResponseXml;
	}

	private static List<string> GetScpUrlList(string domainName, string ldapPath, ref int maxHops)
	{
		CheckAndDecrementHops(ref maxHops);
		LogMessage("\n?? Starting SCP lookup for domainName='" + domainName + "', root path='" + ldapPath + "'");
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		List<string> list = new List<string>();
		SearchResultCollection searchResultCollection;
		try
		{
			text3 = ((ldapPath == null) ? "LDAP://RootDSE" : (ldapPath + "/RootDSE"));
			DirectoryEntry directoryEntry = new DirectoryEntry(text3);
			text4 = directoryEntry.Properties["configurationNamingContext"].Value as string;
			DirectoryEntry directoryEntry2 = new DirectoryEntry("LDAP://" + text4);
			DirectorySearcher directorySearcher = new DirectorySearcher(directoryEntry2);
			directorySearcher.Filter = "(&(objectClass=serviceConnectionPoint)(|(keywords=67661d7F-8FC4-4fa7-BFAC-E1D7794C1F68)(keywords=77378F46-2C66-4aa9-A6A6-3E7A48B19596)))";
			directorySearcher.PropertiesToLoad.Add("keywords");
			directorySearcher.PropertiesToLoad.Add("serviceBindingInformation");
			LogMessage("?? Searching for SCP entries in " + directoryEntry2.Path);
			searchResultCollection = directorySearcher.FindAll();
		}
		catch (Exception ex)
		{
			LogMessage("!! LDAP call failed with " + ex.ToString());
			return list;
		}
		string text5 = "Domain=" + domainName;
		LogMessage("-? Scanning for SCP pointers, " + text5);
		foreach (SearchResult item in searchResultCollection)
		{
			ResultPropertyValueCollection resultPropertyValueCollection = item.Properties["keywords"];
			if (Contains(resultPropertyValueCollection, "67661d7F-8FC4-4fa7-BFAC-E1D7794C1F68"))
			{
				string text6 = item.Properties["serviceBindingInformation"][0] as string;
				if (Contains(resultPropertyValueCollection, text5))
				{
					LogMessage("== SCP pointer for " + text5 + " is found in '" + item.Path + "'\n== restarting search in '" + text6 + "'");
					return GetScpUrlList(domainName, text6, ref maxHops);
				}
				if (resultPropertyValueCollection.Count == 1 && string.IsNullOrEmpty(text2))
				{
					text2 = text6;
					LogMessage("+= Fallback SCP pointer='" + text2 + "'for " + text5 + " is found in '" + item.Path + "' and saved");
				}
			}
		}
		LogMessage("-- No SCP pointers found for " + text5 + " in configPath='" + text4 + "'");
		string text7 = null;
		try
		{
			text7 = GetSiteName();
		}
		catch (Exception ex2)
		{
			LogMessage("-! Info: unable to get computer site name\n" + ex2.ToString());
		}
		if (!string.IsNullOrEmpty(text7))
		{
			string text8 = "Site=";
			string text9 = text8 + text7;
			List<string> list2 = new List<string>();
			LogMessage("-? Scanning for SCP urls for the current computer " + text9);
			foreach (SearchResult item2 in searchResultCollection)
			{
				ResultPropertyValueCollection resultPropertyValueCollection2 = item2.Properties["keywords"];
				if (!Contains(resultPropertyValueCollection2, "77378F46-2C66-4aa9-A6A6-3E7A48B19596"))
				{
					continue;
				}
				text = item2.Properties["serviceBindingInformation"][0] as string;
				if (Contains(resultPropertyValueCollection2, text9))
				{
					if (!Contains(list, text))
					{
						LogMessage("+=  adding (prio 1) '" + text + "' for the " + text9 + " from '" + item2.Path + "' to the top of the list (exact match)");
						list.Add(text);
					}
					continue;
				}
				bool flag = false;
				foreach (string item3 in resultPropertyValueCollection2)
				{
					flag |= item3.StartsWith(text8, StringComparison.InvariantCultureIgnoreCase);
				}
				if (!Contains(list2, text))
				{
					if (!flag)
					{
						LogMessage("+=  adding (prio 2) '" + text + "' from '" + item2.Path + "' into the middle of the list (wildcard)");
						list2.Insert(0, text);
					}
					else
					{
						LogMessage("+=  adding (prio 3) '" + text + "' from '" + item2.Path + "' to the end of the list (site mismatch)");
						list2.Add(text);
					}
				}
			}
			if (list2.Count > 0)
			{
				foreach (string item4 in list2)
				{
					if (!Contains(list, item4))
					{
						list.Add(item4);
					}
				}
			}
		}
		if (list.Count == 0 && !string.IsNullOrEmpty(text2))
		{
			LogMessage("== Restarting search for domain:" + domainName + " in SCP fallback pointer:" + text2);
			return GetScpUrlList(domainName, text2, ref maxHops);
		}
		return list;
	}

	private static AutodiscoverResponseXml DiscoverTryUrls(string emailAddress, NetworkCredential nc, List<string> urls, bool authoritative, bool allowSelfSignedCerts, ref int maxHops)
	{
		AutodiscoverResponseXml autodiscoverResponseXml = null;
		foreach (string url in urls)
		{
			autodiscoverResponseXml = DiscoverTryUrl(emailAddress, nc, url, authoritative, allowSelfSignedCerts);
			if (IsOutlookDataReturned(autodiscoverResponseXml) && autodiscoverResponseXml.OutlookData.Account != null)
			{
				if (autodiscoverResponseXml.OutlookData.Account.Action == "redirectAddr")
				{
					string redirectAddr = autodiscoverResponseXml.OutlookData.Account.RedirectAddr;
					LogMessage("== Redirect EmailAddress='" + redirectAddr + "' is returned, restarting the search");
					autodiscoverResponseXml = Discover(redirectAddr, nc, ref maxHops, allowSelfSignedCerts);
				}
				break;
			}
			if (IsErrorResponseReturned(autodiscoverResponseXml))
			{
				LogMessage("-! ErrorCode='" + autodiscoverResponseXml.ErrorResponse.Error.ErrorCode + "', Message='" + autodiscoverResponseXml.ErrorResponse.Error.Message + "' is returned by Audiscover service");
			}
		}
		return autodiscoverResponseXml;
	}

	private static AutodiscoverResponseXml DiscoverTryUrl(string emailAddress, NetworkCredential nc, string url, bool authoritative, bool allowSelfSignedCerts)
	{
		AutodiscoverResponseXml result = null;
		LogMessage("\n=? Trying '" + emailAddress + "' at '" + url + "'");
		try
		{
			if (allowSelfSignedCerts)
			{
				ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Combine(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(CertificateValidationCallBack));
			}
			WebRequest webRequest = WebRequest.Create(url);
			if (nc == null)
			{
				webRequest.UseDefaultCredentials = true;
			}
			else
			{
				webRequest.Credentials = nc;
			}
			webRequest.Method = "POST";
			webRequest.ContentType = "text/xml";
			Stream requestStream = webRequest.GetRequestStream();
			SerializeRequest(emailAddress, requestStream);
			requestStream.Close();
			WebResponse response = webRequest.GetResponse();
			result = DeserializeResponse(response.GetResponseStream());
		}
		catch (WebException ex)
		{
			if (authoritative)
			{
				LogMessage("!! Error: " + ex.ToString());
			}
			else
			{
				LogMessage("-! Info: " + ex.ToString());
			}
		}
		finally
		{
			if (allowSelfSignedCerts)
			{
				ServicePointManager.ServerCertificateValidationCallback = (RemoteCertificateValidationCallback)Delegate.Remove(ServicePointManager.ServerCertificateValidationCallback, new RemoteCertificateValidationCallback(CertificateValidationCallBack));
			}
		}
		return result;
	}

	private static string GetRedirectUrl(string domainName)
	{
		string text = "http://autodiscover." + domainName + "/autodiscover/autodiscover.xml";
		LogMessage("\n?? Trying GET redirect URL on non-SSL URL '" + text + "'");
		try
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
			httpWebRequest.Method = "GET";
			httpWebRequest.AuthenticationLevel = AuthenticationLevel.None;
			httpWebRequest.ImpersonationLevel = TokenImpersonationLevel.Anonymous;
			httpWebRequest.AllowAutoRedirect = false;
			httpWebRequest.PreAuthenticate = false;
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			if (httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found)
			{
				string text2 = httpWebResponse.Headers["Location"];
				bool flag = false;
				if (!string.IsNullOrEmpty(text2))
				{
					UriBuilder uriBuilder = new UriBuilder(text2);
					flag = string.Compare(uriBuilder.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(uriBuilder.Path, "/autodiscover/autodiscover.xml", StringComparison.OrdinalIgnoreCase) == 0;
				}
				if (flag)
				{
					LogMessage("+= '" + text + "' returns valid redirect url '" + text2 + "'");
					return text2;
				}
				LogMessage("-! '" + text + "' returns invalid redirect url '" + text2 + "'");
			}
			else
			{
				LogMessage("-! '" + text + "' is not configured for redirection");
			}
		}
		catch (WebException ex)
		{
			LogMessage("!! Exception: " + ex.ToString());
		}
		return null;
	}

	private static bool CertificateValidationCallBack(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		if (sslPolicyErrors == SslPolicyErrors.None)
		{
			return true;
		}
		if ((sslPolicyErrors & SslPolicyErrors.RemoteCertificateChainErrors) != SslPolicyErrors.None)
		{
			if (chain != null && chain.ChainStatus != null)
			{
				X509ChainStatus[] chainStatus = chain.ChainStatus;
				for (int i = 0; i < chainStatus.Length; i++)
				{
					X509ChainStatus x509ChainStatus = chainStatus[i];
					if ((!(certificate.Subject == certificate.Issuer) || x509ChainStatus.Status != X509ChainStatusFlags.UntrustedRoot) && x509ChainStatus.Status != X509ChainStatusFlags.NoError)
					{
						LogMessage("!! Chain Error status='" + x509ChainStatus.Status.ToString() + "', statusInformation='" + x509ChainStatus.StatusInformation + "'");
						return false;
					}
				}
			}
			return true;
		}
		return false;
	}

	private static bool Contains(ICollection collection, string match)
	{
		foreach (object item in collection)
		{
			if (item is string strA && string.Compare(strA, match, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private static void CheckAndDecrementHops(ref int maxHops)
	{
		if (maxHops <= 0)
		{
			LogMessage("!! The number of hops exceeded the limit");
			throw new ArgumentOutOfRangeException("maxHops", "The number of hops exceeded the limit");
		}
		maxHops--;
	}

	private static bool IsOutlookDataReturned(AutodiscoverResponseXml autodiscoverResponse)
	{
		if (autodiscoverResponse != null)
		{
			return autodiscoverResponse.OutlookData != null;
		}
		return false;
	}

	private static bool IsErrorResponseReturned(AutodiscoverResponseXml autodiscoverResponse)
	{
		if (autodiscoverResponse != null)
		{
			return autodiscoverResponse.ErrorResponse != null;
		}
		return false;
	}

	private static void LogMessage(string message)
	{
		ULS.SendTraceTag(1702311802u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "ExchangeAutoDiscover:{0}", new object[1] { message });
	}

	private static void SerializeRequest(string emailAddress, Stream requestStream)
	{
		AutodiscoverRequestXml o = AutodiscoverRequestXml.NewRequest(emailAddress);
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(AutodiscoverRequestXml));
		xmlSerializer.Serialize(requestStream, o);
	}

	private static AutodiscoverResponseXml DeserializeResponse(Stream responseStream)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(AutodiscoverResponseXml));
		return xmlSerializer.Deserialize(responseStream) as AutodiscoverResponseXml;
	}

	private static string GetSiteName()
	{
		ActiveDirectorySite computerSite = ActiveDirectorySite.GetComputerSite();
		return computerSite.Name;
	}
}
