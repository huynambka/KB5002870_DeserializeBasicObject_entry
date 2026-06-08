using System;
using System.Collections;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class SearchAWS : SearchResultTable
{
	internal class AWSResult : SearchResult
	{
		protected string _assetId;

		protected string _url;

		protected string _eulaAssetId;

		private string _eulaUrl;

		private string _eulaVersion;

		private XmlNode resultNode;

		public string AssetID
		{
			get
			{
				return _assetId;
			}
			set
			{
				_assetId = value;
			}
		}

		public string URL => LibraryUrl + "?CTT=1&AssetID=" + AssetID;

		public string EulaAssetID
		{
			get
			{
				return _eulaAssetId;
			}
			set
			{
				_eulaAssetId = value;
			}
		}

		public string EulaUrl
		{
			get
			{
				return _eulaUrl;
			}
			set
			{
				_eulaUrl = value;
			}
		}

		public string EulaVersion
		{
			get
			{
				return _eulaVersion;
			}
			set
			{
				_eulaVersion = value;
			}
		}

		public AWSResult(XmlNode node)
		{
			ParseAndSetProperties(node);
		}

		public AWSResult(string str)
		{
			char[] array = new char[1];
			char[] separator = array;
			string[] array2 = str.Split(separator);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(array2[0])))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			ParseAndSetProperties(xmlDocument.ChildNodes.Item(0));
		}

		public override bool EulaAccepted()
		{
			HttpCookieCollection cookies = Page.Request.Cookies;
			HttpCookie httpCookie = cookies["MSStsOnlCat"];
			if (!string.IsNullOrEmpty(EulaUrl))
			{
				if (httpCookie != null)
				{
					return httpCookie.Values[Page.Server.UrlEncode(EulaUrl)] == EulaVersion;
				}
				return false;
			}
			return true;
		}

		protected void ParseAndSetProperties(XmlNode node)
		{
			resultNode = node;
			foreach (XmlNode childNode in resultNode.ChildNodes)
			{
				if (childNode.NamespaceURI != "urn:schemas-microsoft-com:office:AWS")
				{
					continue;
				}
				switch (childNode.LocalName.ToLower())
				{
				case "assetid":
					AssetID = childNode.InnerXml;
					break;
				case "title":
					base.Title = childNode.InnerXml;
					break;
				case "eulaurl":
					EulaAssetID = childNode.InnerXml;
					EulaUrl = LibraryUrl + "?AssetID=" + childNode.InnerXml;
					break;
				case "eulaversion":
				{
					string text = childNode.InnerXml;
					int startIndex;
					while ((startIndex = text.IndexOf(' ')) != -1)
					{
						text = text.Remove(startIndex, 1);
					}
					EulaVersion = text;
					break;
				}
				case "assetdescription":
					base.Description = childNode.InnerXml;
					break;
				}
			}
			_resultType = SearchResultType.GlobalLibraryPart;
		}

		public override string Serialize()
		{
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			resultNode.WriteTo(w);
			return stringWriter.ToString();
		}
	}

	internal const string AWSNamespace = "urn:schemas-microsoft-com:office:AWS";

	private const int MaxRedirections = 5;

	protected static string _libraryUrl;

	protected string _searchAssetType = "WP";

	internal static string LibraryUrl
	{
		get
		{
			if (_libraryUrl == null)
			{
				IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/OnlineLibrary");
				Utility.InitializeFromDictionary(dictionary, "Url", ref _libraryUrl);
			}
			return _libraryUrl;
		}
	}

	public override int BrowseWebParts(int maxResults, int startAt)
	{
		base.Browse = true;
		return FindWebParts(null, maxResults, startAt);
	}

	public override int FindWebParts(string keywords, int maxResults, int startAt)
	{
		int result = 0;
		SearchResult[] array = null;
		XmlDataDocument xmlDataDocument = null;
		base.Keywords = keywords;
		base.FirstResultIndex = startAt;
		if ((keywords == null || keywords.Length < 1) && !base.Browse)
		{
			return 0;
		}
		try
		{
			base.SearchLCID = (int)(Utility.CurrentWeb()?.Language ?? 1033);
			HttpWebResponse httpWebResponse = null;
			int num = 0;
			while (httpWebResponse == null || httpWebResponse.StatusCode == HttpStatusCode.MultipleChoices || httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found || httpWebResponse.StatusCode == HttpStatusCode.SeeOther || httpWebResponse.StatusCode == HttpStatusCode.TemporaryRedirect)
			{
				if (num >= 5)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("AWSMaximumRedirections"));
				}
				string requestUriString = ((httpWebResponse == null) ? LibraryUrl : httpWebResponse.Headers["Location"]);
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUriString);
				httpWebRequest.AllowAutoRedirect = false;
				httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
				httpWebRequest.Timeout = 30000;
				string value = "keywords=" + keywords + "&LCID=" + base.SearchLCID + "&maxResults=" + maxResults + "&startAt=" + startAt;
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				Stream requestStream = httpWebRequest.GetRequestStream();
				StreamWriter streamWriter = new StreamWriter(requestStream);
				streamWriter.Write(value);
				streamWriter.Close();
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				num++;
			}
			StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
			string s = streamReader.ReadToEnd();
			if (maxResults == 0)
			{
				try
				{
					return int.Parse(s);
				}
				catch (Exception)
				{
					return 0;
				}
			}
			xmlDataDocument = new XmlDataDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDataDocument.Load(xmlTextReader);
			}
			httpWebResponse.GetResponseStream().Close();
		}
		catch (WebException ex2)
		{
			if (ex2.Status != WebExceptionStatus.Timeout)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("OnlineLibraryFailure", WebPartPageResource.GetString("AWSCatalog")));
			}
			base.Error = WebPartPageResource.GetString("AWSSearchTimeout");
		}
		catch (WebPartPageUserException)
		{
			throw;
		}
		catch (Exception)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("OnlineLibraryFailure", WebPartPageResource.GetString("AWSCatalog")));
		}
		if (xmlDataDocument != null)
		{
			try
			{
				result = int.Parse(xmlDataDocument.DocumentElement.Attributes["count"].Value);
			}
			catch (Exception)
			{
				result = 0;
			}
			XmlNodeList elementsByTagName = xmlDataDocument.GetElementsByTagName("Details", "urn:schemas-microsoft-com:office:AWS");
			ulong num2 = 0uL;
			base.MoreResults = elementsByTagName.Count > maxResults;
			if (elementsByTagName.Count > 0)
			{
				array = new SearchResult[Math.Min(elementsByTagName.Count, maxResults)];
				foreach (XmlNode item in elementsByTagName)
				{
					AWSResult aWSResult = new AWSResult(item);
					array[num2++] = aWSResult;
					if (num2 == (ulong)maxResults)
					{
						break;
					}
				}
			}
		}
		EnsureChildControls();
		SetResults(array);
		return result;
	}

	protected override SearchResult CreateResult(string str)
	{
		return new AWSResult(str);
	}

	public override System.Web.UI.WebControls.WebParts.WebPart LoadWebPart(SearchResult result)
	{
		try
		{
			AWSResult aWSResult = (AWSResult)result;
			string s = LoadWebPartXMLFromURL(aWSResult.URL);
			using StringReader input = new StringReader(s);
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			WebPartImporter webPartImporter = WebPartImporter.Import(null, xmlTextReader, clearConnections: true, Utility.CurrentWeb());
			return webPartImporter.ImportedWebPart;
		}
		catch (Exception)
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddPart"));
		}
	}

	internal static string LoadWebPartXMLFromURL(string url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
		HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
		using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	protected override void OnPreRender(object sender, EventArgs e)
	{
		base.OnPreRender(sender, e);
		CreateEulaScript();
	}

	private void CreateEulaScript()
	{
		string scriptLiteralToEncode = SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("wpeula.aspx"), allowHashParameter: true);
		if (SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(SearchAWS), "MSOGallery_CheckEULAScript"))
		{
			return;
		}
		ScriptBuilder scriptBuilder = new ScriptBuilder(includeScriptTags: false);
		ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSOTlPn_EulaDisplay");
		if (Context != null && Utility.BrowserIsIE55OrAbove(Context.Request.Browser))
		{
			scriptFunction.AddStatement("if (document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula != null && document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula != '')");
			scriptFunction.AddStatement("{if (showModalDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "?assetId='+document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula+'&eulaVersion='+document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].eulaversion,'','dialogHeight:500px;dialogWidth:700px;center:yes;status:no;help:no;') != 'agreed')");
			scriptFunction.AddStatement("{window.event.returnValue = false;");
			if (!SPWebPartManager.IsDownLevelRender(Context))
			{
				scriptFunction.AddStatement("if (MSOLayout_zoneDragOver != 0 && MSOLayout_zoneDragOver.className == 'ms-SPZoneSelected')");
				scriptFunction.AddStatement("{MSOLayout_zoneDragOver.className = 'ms-SPZone';}");
				scriptFunction.AddStatement("MSOLayout_iBar.style.display = 'none';");
			}
			scriptFunction.AddStatement("}}");
		}
		else
		{
			scriptFunction.AddStatement("var radio = document.forms[0].elements['MSOGallery_SelectButtons'];");
			scriptFunction.AddStatement("var needEulaValue = null;");
			scriptFunction.AddStatement("for (i=0; i < radio.length; i++)");
			scriptFunction.AddStatement("{if (radio[i].checked == true) ");
			scriptFunction.AddStatement("{needEulaValue = document.getElementById(radio[i].getAttribute('parentrow')).getAttribute('needeula');");
			scriptFunction.AddStatement("if (needEulaValue != null && needEulaValue != '')");
			scriptFunction.AddStatement("{var eulaCookie = MSOGallery_GetCookie('MSStsOnlCat');");
			scriptFunction.AddStatement("if (eulaCookie == null || eulaCookie.indexOf(needEulaValue+'='+document.getElementById(radio[i].getAttribute('parentrow')).getAttribute('eulaversion'))<0)");
			scriptFunction.AddStatement("{window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(scriptLiteralToEncode) + "?assetId='+needEulaValue+'&eulaVersion='+document.getElementById(radio[i].getAttribute('parentrow')).getAttribute('eulaversion'),'','toolbar=no,menubar=no,location=no,scrollbars=no,resizable=yes,width=700,height=500,left='+(window.screen.width-700)/2+',top='+(window.screen.height-500)/2);");
			scriptFunction.AddStatement("this.onclick = false; if (window.event){window.event.returnValue = false;} return false;}}}}return true;");
		}
		ScriptManager.RegisterClientScriptBlock(Page, typeof(SearchAWS), "MSOGallery_CheckEULAScript", scriptBuilder.ScriptText, addScriptTags: true);
		if (SPWebPartManager.IsIE50UpRender(Context))
		{
			ParentToolPane._addButtonPostBack = "javascript: MSOTlPn_EulaDisplay();";
		}
	}
}
