using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Dsp.XmlUrl;

[Obsolete("Use the Lists web service instead.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class XMLUrlDataAdapter : DspAdapter, IDspAdapter
{
	private class SOAPPTKeys
	{
		internal const string Proxy = "Proxy";

		internal const string SVCNAME = "dspXMLURL";

		internal const string PassThrough = "PassThrough";

		internal const string SOAP = "SOAP";

		internal const string Url = "Url";

		internal const string soapAction = "soapAction";

		internal const string Envelope = "Envelope";
	}

	private class SOAPPTErrors
	{
		internal const string ONLYSUPPORTBASICAUTH = "Only basic authentication method is supported.";

		internal const string STSINWEBERROR = "Exception attempting to access file in SharePoint Web site";

		internal const string NOTPASSTHROUGHQUERY = "This query is not a passthrough query";
	}

	public const string c_szMyNamespace = "http://schemas.microsoft.com/sharepoint/dsp/xmlurl";

	public const string c_szVersionEncodingScheme = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n";

	public const string c_szVersionEncodingStart = "<?xml";

	public const string c_szVersionEncodingEnd = "?>";

	private SPWeb m_spweb;

	private static string s_szVersion = "1.0";

	[Obsolete("Use the Lists web service instead.")]
	public XMLUrlDataAdapter()
	{
		InitializeComponent();
	}

	private void InitializeComponent()
	{
	}

	protected override void Dispose(bool fDisposing)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	public QueryResponse Query(QueryRequest Request)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b5: Expected O, but got Unknown
		//IL_09b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c1: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Expected O, but got Unknown
		//IL_0605: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Expected O, but got Unknown
		DspAdapter.CheckDspEnabled(ref m_spweb, ref m_adminSettings, m_szDefaultWebUrl);
		if ((int)m_rqhdrRequestHeader.Document == 1)
		{
			QueryResponse val = new QueryResponse();
			if (Request == null || Request.DSQuery == null)
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "dsQuery"));
			}
			if (Request.DSQuery.DspQuery != null)
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "The data retrieval service does not support projection, filtering, or ordering for system queries.");
			}
			ProcessSystemQuery(Request.DSQuery.Select);
			val.DSResponse = new Response();
			val.DSResponse.Status = (ResponseStatus)0;
			val.DSResponse.DataXml = GetResultXmlFromStream();
			return val;
		}
		ProcessAuthHeader(bRejectUnAuthenticatedUser: false);
		if (Request == null || Request.PTQuery == null)
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "This query is not a passthrough query", fPassThrough: true);
		}
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Request.PTQuery.Any[0].OuterXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
		string text = string.Empty;
		string text2 = string.Empty;
		int port = 80;
		string text3 = "HTTP Get";
		string text4 = null;
		string text5 = null;
		bool bypassOnLocal = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		StringCollection stringCollection = new StringCollection();
		try
		{
			while (flag4 || xmlTextReader.Read())
			{
				flag4 = false;
				if (xmlTextReader.NodeType == XmlNodeType.Element)
				{
					if (!xmlTextReader.IsStartElement())
					{
						continue;
					}
					if (xmlTextReader.LocalName == "Url" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						if (xmlTextReader.MoveToAttribute("href"))
						{
							text = xmlTextReader.Value;
							xmlTextReader.MoveToElement();
						}
						if (xmlTextReader.MoveToAttribute("Method"))
						{
							text3 = ((!(xmlTextReader.Value == "HTTP Post")) ? "GET" : "POST");
							xmlTextReader.MoveToElement();
						}
					}
					else if (xmlTextReader.LocalName == "Proxy" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag = true;
					}
					else if (xmlTextReader.LocalName == "Headers" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag3 = true;
					}
					else if (xmlTextReader.LocalName == "PostData" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						string text6 = string.Empty;
						if (xmlTextReader.MoveToAttribute("Encoding"))
						{
							text6 = xmlTextReader.Value;
							xmlTextReader.MoveToElement();
						}
						text4 = ((text6 == "Encode") ? HttpUtility.HtmlEncode(xmlTextReader.ReadInnerXml()) : ((!(text6 == "Decode")) ? xmlTextReader.ReadInnerXml() : HttpUtility.HtmlDecode(xmlTextReader.ReadInnerXml())));
						flag4 = true;
					}
					else if (xmlTextReader.LocalName == "Arguments" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag2 = true;
					}
					else if (xmlTextReader.LocalName == "ContentType" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						text5 = xmlTextReader.ReadElementString();
						flag4 = true;
					}
					else if (flag)
					{
						if (xmlTextReader.LocalName == "Server" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
						{
							text2 = xmlTextReader.ReadElementString();
							flag4 = true;
						}
						else if (xmlTextReader.LocalName == "Port" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
						{
							port = (int)TypeDescriptor.GetConverter(typeof(int)).ConvertFromString(null, CultureInfo.InvariantCulture, xmlTextReader.ReadElementString());
							flag4 = true;
						}
						else if (xmlTextReader.LocalName == "BypassLocal" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
						{
							bypassOnLocal = (bool)TypeDescriptor.GetConverter(typeof(bool)).ConvertFromString(null, CultureInfo.InvariantCulture, xmlTextReader.ReadElementString());
							flag4 = true;
						}
					}
					else if (flag2)
					{
						if (xmlTextReader.LocalName == "Argument" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
						{
							string text7 = null;
							string empty = string.Empty;
							if (xmlTextReader.MoveToAttribute("Name"))
							{
								text7 = xmlTextReader.Value;
								xmlTextReader.MoveToElement();
							}
							empty = xmlTextReader.ReadElementString();
							flag4 = true;
							if (text7 != null)
							{
								text4 = ((text4 != null) ? (text4 + "&") : string.Empty);
								text4 += HttpUtility.UrlEncode(text7);
								text4 += "=";
								text4 += HttpUtility.UrlEncode(empty);
							}
						}
					}
					else if (flag3 && xmlTextReader.LocalName == "Header" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						string text8 = null;
						string empty2 = string.Empty;
						if (xmlTextReader.MoveToAttribute("name"))
						{
							text8 = xmlTextReader.Value;
							xmlTextReader.MoveToElement();
						}
						empty2 = xmlTextReader.ReadElementString();
						flag4 = true;
						if (text8 != null)
						{
							stringCollection.Add(text8 + ": " + empty2);
						}
					}
				}
				else if (xmlTextReader.NodeType == XmlNodeType.EndElement)
				{
					if (xmlTextReader.LocalName == "Proxy" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag = false;
					}
					if (xmlTextReader.LocalName == "Arguments" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag2 = false;
					}
					if (xmlTextReader.LocalName == "Headers" && xmlTextReader.NamespaceURI == "http://schemas.microsoft.com/sharepoint/dsp/xmlurl")
					{
						flag3 = false;
					}
				}
			}
		}
		finally
		{
			xmlTextReader.Close();
		}
		string text9 = null;
		bool flag5 = false;
		SPWeb val2 = null;
		SPSite val3 = null;
		try
		{
			try
			{
				val2 = (SPWeb)base.Context.Items["HttpHandlerSPWeb"];
				if (text3 == "GET" && text4 == null && val2 == null)
				{
					val3 = new SPSite(text);
					if (val3 != null)
					{
						val2 = val3.OpenWeb();
					}
				}
				if (val2 != null && !SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, text))
				{
					val2 = null;
				}
			}
			catch (Exception)
			{
				val2 = null;
			}
			if (text3 == "GET" && text4 == null && val2 != null)
			{
				try
				{
					_ = val2.ServerRelativeUrl;
					text9 = val2.GetFileAsString(text);
					flag5 = true;
				}
				catch (Exception)
				{
				}
			}
			if (!flag5)
			{
				if (text3 == "GET" && text4 != null)
				{
					text += "?";
					text += text4;
				}
				try
				{
					HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(text), SPContext.GetContext(HttpContext.Current));
					httpWebRequest.Timeout = m_adminSettings.RequestTimeout * 1000;
					if (text2.Length != 0)
					{
						httpWebRequest.Proxy = new WebProxy(new UriBuilder("http", text2, port, "", "").Uri, bypassOnLocal);
					}
					else
					{
						httpWebRequest.Proxy = GetWebConfigProxySetting();
					}
					if (m_alAuthMethod == null || m_alAuthMethod.Count == 0)
					{
						httpWebRequest.UseDefaultCredentials = false;
					}
					else
					{
						if ((AuthenticationMethod)m_alAuthMethod[0] != AuthenticationMethod.Explicit)
						{
							DspExceptionHandler.ThrowSoapException("Client.Dsp.Authentication", "Only basic authentication method is supported.", fPassThrough: true);
						}
						string text10 = null;
						string userName = m_basicAuth.szUserId;
						if (m_basicAuth.szUserId.IndexOf('\\') != -1)
						{
							string[] array = m_basicAuth.szUserId.Split('\\');
							text10 = array[0];
							userName = array[1];
						}
						NetworkCredential credentials = ((text10 != null) ? new NetworkCredential(userName, m_basicAuth.szPassword, text10) : new NetworkCredential(userName, m_basicAuth.szPassword));
						httpWebRequest.Credentials = credentials;
					}
					httpWebRequest.Method = text3;
					StringEnumerator enumerator = stringCollection.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							httpWebRequest.Headers.Add(current);
						}
					}
					finally
					{
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
					}
					if (text3 == "POST")
					{
						if (text5 == null)
						{
							httpWebRequest.ContentType = "application/x-www-form-urlencoded";
						}
						else
						{
							httpWebRequest.ContentType = text5;
						}
						if (text4 == null)
						{
							text4 = string.Empty;
						}
						byte[] bytes = Encoding.UTF8.GetBytes(text4);
						httpWebRequest.ContentLength = bytes.Length;
						Stream requestStream = httpWebRequest.GetRequestStream();
						requestStream.Write(bytes, 0, bytes.Length);
						requestStream.Close();
					}
					WebResponse response = httpWebRequest.GetResponse();
					Stream responseStream = response.GetResponseStream();
					int num = 4096;
					byte[] array2 = new byte[num];
					int num2 = 0;
					while (true)
					{
						int num3 = responseStream.Read(array2, num2, num - num2);
						if (num3 == 0)
						{
							break;
						}
						num2 += num3;
						if (num2 == num)
						{
							num *= 2;
							byte[] array3 = new byte[num];
							array2.CopyTo(array3, 0);
							array2 = array3;
						}
					}
					responseStream.Close();
					MemoryStream input = new MemoryStream(array2, 0, num2);
					XmlTextReader xmlTextReader2 = new XmlTextReader(input);
					xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader2.Read();
					Encoding encoding = xmlTextReader2.Encoding;
					xmlTextReader2.Close();
					input = new MemoryStream(array2, 0, num2);
					StreamReader streamReader = ((encoding != null) ? new StreamReader(input, encoding) : new StreamReader(input));
					text9 = streamReader.ReadToEnd();
					streamReader.Close();
				}
				catch (WebException ex3)
				{
					if (ex3.Status == WebExceptionStatus.NameResolutionFailure)
					{
						DspExceptionHandler.ThrowSoapException("Server.Dsp.Configuration", ex3.Message);
					}
					else
					{
						DspExceptionHandler.ThrowSoapException("Server.Dsp.QueryExecution", ex3.Message);
					}
				}
			}
			DspAdapter.DspAssert(text9 != null);
			QueryResponse val4 = new QueryResponse();
			val4.PTResponse = new Response();
			val4.PTResponse.DataXml = text9;
			if (flag5)
			{
				XmlTextReader xmlTextReader3 = new XmlTextReader(new StringReader(text9));
				xmlTextReader3.DtdProcessing = DtdProcessing.Prohibit;
				try
				{
					xmlTextReader3.Read();
				}
				catch (XmlException)
				{
					throw new Exception("<xmlurlerror>The data source you have selected is not a valid XML file.</xmlurlerror>");
				}
			}
			return val4;
		}
		finally
		{
			if (val3 != null)
			{
				val3.Close();
			}
		}
	}

	private void ProcessSystemQuery(string szSelect)
	{
		if (szSelect == null || szSelect.Length == 0 || szSelect[0] != '/')
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
		}
		string[] array = szSelect.Split('/');
		if (array.Length != 2 || array[0].Length != 0)
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "The system document supports only four elements: versions, querySupport, dataRoot and authentication.");
		}
		if (array[1] == "versions")
		{
			GetSystemInfo("dspXMLURL", "versions", "version", new string[1] { s_szVersion }, fOptional: false);
		}
		else if (array[1] == "querySupport")
		{
			GetSystemInfo("dspXMLURL", "querySupport", "queryType", new string[1] { "PassThrough:SOAP" }, fOptional: false);
		}
		else if (array[1] == "dataRoot")
		{
			GetSystemInfo("dspXMLURL", "dataRoot", "rootFormat", null, fOptional: true);
		}
		else if (array[1] == "authentication")
		{
			GetSystemInfo("dspXMLURL", "authentication", "authMethod", new string[2] { "windows", "basic" }, fOptional: true);
		}
		else if (array[1].Length == 0)
		{
			GetAllSystemInfo("dspXMLURL", new string[1] { s_szVersion }, new string[1] { "PassThrough:SOAP" }, null, new string[2] { "windows", "basic" });
		}
		else
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "The system document supports only four elements: versions, querySupport, dataRoot and authentication.");
		}
	}
}
