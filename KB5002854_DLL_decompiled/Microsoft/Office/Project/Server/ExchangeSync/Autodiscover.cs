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
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.ExchangeSync;

public sealed class Autodiscover
{
	[XmlRoot(ElementName = "Autodiscover", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/requestschema/2006")]
	public class AutodiscoverRequestXml
	{
		[XmlElement(IsNullable = false)]
		private RequestXml request;

		public RequestXml Request
		{
			get
			{
				return request;
			}
			set
			{
				request = value;
			}
		}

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
		private OutlookDataXml outlookData;

		private ErrorResponseXml errorResponse;

		[XmlElement(IsNullable = false, ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a")]
		public OutlookDataXml OutlookData
		{
			get
			{
				return outlookData;
			}
			set
			{
				outlookData = value;
			}
		}

		[XmlElement(IsNullable = false, ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
		public ErrorResponseXml ErrorResponse
		{
			get
			{
				return errorResponse;
			}
			set
			{
				errorResponse = value;
			}
		}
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

		private ProtocolXml[] protocol;

		public string SSL;

		public string AuthPackage;

		[XmlElement]
		public ProtocolXml[] Protocol
		{
			get
			{
				return protocol;
			}
			set
			{
				protocol = value;
			}
		}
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

		private object[] otherXml;

		[XmlAnyElement]
		public object[] OtherXml
		{
			get
			{
				return otherXml;
			}
			set
			{
				otherXml = value;
			}
		}
	}

	[XmlRoot(ElementName = "Response", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
	public class ErrorResponseXml
	{
		public ErrorXml Error;
	}

	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006")]
	public class ErrorXml
	{
		private string time;

		private string id;

		public string ErrorCode;

		public string Message;

		public string DebugData;

		[XmlAttribute]
		public string Time
		{
			get
			{
				return time;
			}
			set
			{
				time = value;
			}
		}

		[XmlAttribute]
		public string Id
		{
			get
			{
				return id;
			}
			set
			{
				id = value;
			}
		}
	}

	private const string ScpUrlGuidString = "77378F46-2C66-4aa9-A6A6-3E7A48B19596";

	private const string ScpPtrGuidString = "67661d7F-8FC4-4fa7-BFAC-E1D7794C1F68";

	private const string AutodiscoverPath = "/autodiscover/autodiscover.xml";

	private const bool EnableLogging = false;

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
		string text2 = "https://" + text + "/autodiscover/autodiscover.xml";
		string text3 = "https://autodiscover." + text + "/autodiscover/autodiscover.xml";
		scpUrlList.Add(text2);
		scpUrlList.Add(text3);
		ULS.SendTraceTag(1752262964u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "No response returned from SCP URLs, trying default URLs: '{0}' '{1}'", text2, text3);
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
		ULS.SendTraceTag(1752262965u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Starting SCP lookup for domainName='{0}', root path='{1}'", domainName, ldapPath);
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
			ULS.SendTraceTag(1752262966u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Searching for SCP entries in {0}", directoryEntry2.Path);
			searchResultCollection = directorySearcher.FindAll();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1752262967u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex, "LDAP call failed");
			return list;
		}
		string text5 = "Domain=" + domainName;
		ULS.SendTraceTag(1752262968u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Scanning for SCP pointers, {0}", text5);
		foreach (SearchResult item in searchResultCollection)
		{
			ResultPropertyValueCollection resultPropertyValueCollection = item.Properties["keywords"];
			if (Contains(resultPropertyValueCollection, "67661d7F-8FC4-4fa7-BFAC-E1D7794C1F68"))
			{
				string text6 = item.Properties["serviceBindingInformation"][0] as string;
				if (Contains(resultPropertyValueCollection, text5))
				{
					ULS.SendTraceTag(1752262969u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "SCP pointer for {0} is found in '{1}', restarting search in '{2}'", text5, item.Path, text6);
					return GetScpUrlList(domainName, text6, ref maxHops);
				}
				if (resultPropertyValueCollection.Count == 1 && string.IsNullOrEmpty(text2))
				{
					text2 = text6;
					ULS.SendTraceTag(1752263216u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Fallback SCP pointer='{0}' for {1} is found in '{2}' and saved", text2, text5, item.Path);
				}
			}
		}
		ULS.SendTraceTag(1752263217u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "No SCP pointers found for {0} in configPath='{1}'", text5, text4);
		string text7 = null;
		try
		{
			text7 = GetSiteName();
		}
		catch (ActiveDirectoryObjectNotFoundException ex2)
		{
			ULS.SendExceptionTag(1752263218u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex2, "Unable to get computer site name, computer does not belong to a site");
		}
		catch (ActiveDirectoryOperationException ex3)
		{
			ULS.SendExceptionTag(1752263219u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex3, "Unable to get computer site name, error code " + ex3.ErrorCode);
		}
		catch (ActiveDirectoryServerDownException ex4)
		{
			ULS.SendExceptionTag(1752263220u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex4, "Unable to get computer site name, directory server is too busy or unavailable");
		}
		catch (Exception ex5)
		{
			ULS.SendExceptionTag(1752263221u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex5, "Unable to get computer site name");
		}
		if (!string.IsNullOrEmpty(text7))
		{
			string text8 = "Site=";
			string text9 = text8 + text7;
			List<string> list2 = new List<string>();
			ULS.SendTraceTag(1752263222u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Scanning for SCP urls for the current computer {0}", text9);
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
						ULS.SendTraceTag(1752263223u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Adding (priority 1) '{0}' for the {1} from '{2}' to the top of the list (exact match)", text, text9, item2.Path);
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
						ULS.SendTraceTag(1752263224u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Adding (priority 2) '{0}' from '{1}'' into the middle of the list (wildcard)", text, item2.Path);
						list2.Insert(0, text);
					}
					else
					{
						ULS.SendTraceTag(1752263225u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Adding (priority 3) '{0}' from '{1}' to the end of the list (site mismatch)", text, item2.Path);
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
			ULS.SendTraceTag(1752263472u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Restarting search for domain:{0} in SCP fallback pointer:{1}", domainName, text2);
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
					ULS.SendTraceTag(1752263473u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Redirect EmailAddress='{0}' is returned, restarting the search", redirectAddr);
					autodiscoverResponseXml = Discover(redirectAddr, nc, ref maxHops, allowSelfSignedCerts);
				}
				break;
			}
			if (IsErrorResponseReturned(autodiscoverResponseXml))
			{
				ULS.SendTraceTag(1752263474u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "ErrorCode='{0}', Message='{1}' is returned by Autodiscover service", autodiscoverResponseXml.ErrorResponse.Error.ErrorCode, autodiscoverResponseXml.ErrorResponse.Error.Message);
			}
		}
		return autodiscoverResponseXml;
	}

	private static AutodiscoverResponseXml DiscoverTryUrl(string emailAddress, NetworkCredential nc, string url, bool authoritative, bool allowSelfSignedCerts)
	{
		AutodiscoverResponseXml result = null;
		ULS.SendTraceTag(1752263475u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Trying to Autodiscover using email at '{0}'", url);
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
				ULS.SendExceptionTag(1752263476u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex, "From LDAP based URL: " + ex.Status);
			}
			else
			{
				ULS.SendExceptionTag(1752263477u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex, ex.Status.ToString());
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
		ULS.SendTraceTag(1752263478u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Trying GET redirect URL on non-SSL URL '{0}'", text);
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
					ULS.SendTraceTag(1752263479u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "'{0}' returns valid redirect url '{1}'", text, text2);
					return text2;
				}
				ULS.SendTraceTag(1752263480u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "'{0}' returns invalid redirect url '{1}'", text, text2);
			}
			else
			{
				ULS.SendTraceTag(1752263481u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "'{0}' is not configured for redirection", text);
			}
		}
		catch (WebException ex)
		{
			ULS.SendExceptionTag(1752263728u, ULSCat.msoulscat_PS_ProjectExchangeSync, ex, ex.Status.ToString());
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
						ULS.SendTraceTag(1752263729u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "Chain Error status='{0}' statusInformation='{1}'", x509ChainStatus.Status, x509ChainStatus.StatusInformation);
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
			ULS.SendTraceTag(1752263730u, ULSCat.msoulscat_PS_ProjectExchangeSync, ULSTraceLevel.Verbose, "The number of hops exceeded the limit");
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
