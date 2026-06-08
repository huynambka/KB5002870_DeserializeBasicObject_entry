using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class ExchangeAutodiscover
{
	internal class Request
	{
		private string m_EMailAddress;

		private string m_AcceptableResponseSchema = "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a";

		public string EMailAddress
		{
			get
			{
				return m_EMailAddress;
			}
			set
			{
				m_EMailAddress = value;
			}
		}

		public string AcceptableResponseSchema
		{
			get
			{
				return m_AcceptableResponseSchema;
			}
			set
			{
				m_AcceptableResponseSchema = value;
			}
		}

		public Request()
		{
		}

		public Request(string email)
		{
			m_EMailAddress = email;
		}
	}

	internal class Autodiscover
	{
		private Request m_Request;

		public Request Request
		{
			get
			{
				return m_Request;
			}
			set
			{
				m_Request = value;
			}
		}

		internal Autodiscover()
		{
			m_Request = new Request();
		}

		internal Autodiscover(string email)
		{
			m_Request = new Request(email);
		}

		public override string ToString()
		{
			string format = "<?xml version=\"1.0\" encoding=\"utf-8\" ?><Autodiscover xmlns=\"http://schemas.microsoft.com/exchange/autodiscover/outlook/requestschema/2006\"><Request><EMailAddress>{0}</EMailAddress><AcceptableResponseSchema>http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a</AcceptableResponseSchema></Request></Autodiscover>";
			return string.Format(CultureInfo.InvariantCulture, format, new object[1] { Request.EMailAddress });
		}
	}

	private string m_Email;

	private string m_Url;

	private string m_FallbackUrl;

	private string m_RedirectAddress;

	internal ExchangeAutodiscover(string email)
	{
		Setup(email);
	}

	private void Setup(string email)
	{
		m_Email = email;
		m_RedirectAddress = null;
		string text = email.Split('@')[1];
		m_Url = string.Format(CultureInfo.InvariantCulture, "https://{0}/AutoDiscover/AutoDiscover.xml", new object[1] { text });
		m_FallbackUrl = string.Format(CultureInfo.InvariantCulture, "https://autodiscover.{0}/AutoDiscover/AutoDiscover.xml", new object[1] { text });
	}

	internal string GetAvailabilityUrl(ICredentials cred)
	{
		try
		{
			XmlDocument autoDiscoverySettings = GetAutoDiscoverySettings(m_Email, cred);
			string providerElement = GetProviderElement(autoDiscoverySettings, "EXCH", "ASUrl");
			if (providerElement == null && m_RedirectAddress != null)
			{
				Setup(m_RedirectAddress);
				autoDiscoverySettings = GetAutoDiscoverySettings(m_Email, cred);
				providerElement = GetProviderElement(autoDiscoverySettings, "EXCH", "ASUrl");
			}
			return providerElement;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929640498u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ExchangeAutodiscover-GetAvailabilityUrl threw an exception: " + ex.ToString());
			return null;
		}
	}

	internal string GetOutlookWebAccessUrl(ICredentials cred)
	{
		try
		{
			XmlDocument autoDiscoverySettings = GetAutoDiscoverySettings(m_Email, cred);
			string providerElement = GetProviderElement(autoDiscoverySettings, "WEB", "Internal", "/out:OWAUrl[contains(translate(@AuthenticationMethod, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'ntlm')]");
			if (providerElement == null && m_RedirectAddress != null)
			{
				Setup(m_RedirectAddress);
				autoDiscoverySettings = GetAutoDiscoverySettings(m_Email, cred);
				providerElement = GetProviderElement(autoDiscoverySettings, "WEB", "Internal", "/out:OWAUrl[contains(translate(@AuthenticationMethod, 'ABCDEFGHIJKLMNOPQRSTUVWXYZ', 'abcdefghijklmnopqrstuvwxyz'), 'ntlm')]");
			}
			return providerElement;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929640499u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Error loading user's OWA URL via autodiscovery: {0}.", ex);
			return null;
		}
	}

	private string GetProviderElement(XmlDocument doc, string providerType, string elementName)
	{
		return GetProviderElement(doc, providerType, elementName, string.Empty);
	}

	private string GetProviderElement(XmlDocument doc, string providerType, string elementName, string additionalXpath)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(doc.NameTable);
		xmlNamespaceManager.AddNamespace("ex", "http://schemas.microsoft.com/exchange/autodiscover/responseschema/2006");
		xmlNamespaceManager.AddNamespace("out", "http://schemas.microsoft.com/exchange/autodiscover/outlook/responseschema/2006a");
		XmlElement xmlElement = (XmlElement)doc.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "ex:Autodiscover/out:Response/out:Account/out:Protocol[out:Type='{0}']/out:{1}{2}", new object[3]
		{
			providerType.ToUpperInvariant(),
			elementName,
			additionalXpath
		}), xmlNamespaceManager);
		if (xmlElement != null)
		{
			return xmlElement.InnerText;
		}
		xmlElement = (XmlElement)doc.SelectSingleNode("ex:Autodiscover/out:Response/out:Account/out:RedirectAddr", xmlNamespaceManager);
		if (xmlElement != null)
		{
			m_RedirectAddress = xmlElement.InnerText;
		}
		return null;
	}

	private void WriteToURL(HttpWebRequest request, string data)
	{
		byte[] array = null;
		array = Encoding.ASCII.GetBytes(data);
		request.ContentLength = array.Length;
		Stream requestStream = request.GetRequestStream();
		requestStream.Write(array, 0, array.Length);
		requestStream.Close();
	}

	private XmlDocument GetAutoDiscoverySettings(string email, ICredentials cred)
	{
		string text = "";
		Autodiscover autodiscover = new Autodiscover(email);
		string autoDiscoveryPost = autodiscover.ToString();
		try
		{
			text = ProcessRequest(m_Url, cred, autoDiscoveryPost);
		}
		catch (WebException)
		{
			text = ProcessRequest(m_FallbackUrl, cred, autoDiscoveryPost);
		}
		XmlDocument xmlDocument = new XmlDocument();
		using XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		return xmlDocument;
	}

	private string ProcessRequest(string url, ICredentials cred, string autoDiscoveryPost)
	{
		WebRequest webRequest = WebRequest.Create(url);
		webRequest.Credentials = cred;
		webRequest.PreAuthenticate = true;
		webRequest.Method = "POST";
		webRequest.ContentType = "text/xml";
		webRequest.Timeout = 10000;
		WriteToURL((HttpWebRequest)webRequest, autoDiscoveryPost);
		return GetDataFromURL(webRequest);
	}

	private string GetDataFromURL(WebRequest request)
	{
		string text = "";
		WebResponse response = request.GetResponse();
		Stream responseStream = response.GetResponseStream();
		StreamReader streamReader = new StreamReader(responseStream);
		text = streamReader.ReadToEnd();
		streamReader.Close();
		return text;
	}
}
