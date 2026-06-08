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

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EC3 RID: 11971
	internal class SearchAWS : SearchResultTable
	{
		// Token: 0x170095D0 RID: 38352
		// (get) Token: 0x0601CF3C RID: 118588 RVA: 0x009E6148 File Offset: 0x009E4348
		internal static string LibraryUrl
		{
			get
			{
				if (SearchAWS._libraryUrl == null)
				{
					IDictionary dictionary = (IDictionary)ConfigurationManager.GetSection("SharePoint/OnlineLibrary");
					Utility.InitializeFromDictionary(dictionary, "Url", ref SearchAWS._libraryUrl);
				}
				return SearchAWS._libraryUrl;
			}
		}

		// Token: 0x0601CF3D RID: 118589 RVA: 0x009E6181 File Offset: 0x009E4381
		public override int BrowseWebParts(int maxResults, int startAt)
		{
			base.Browse = true;
			return this.FindWebParts(null, maxResults, startAt);
		}

		// Token: 0x0601CF3E RID: 118590 RVA: 0x009E6194 File Offset: 0x009E4394
		public override int FindWebParts(string keywords, int maxResults, int startAt)
		{
			int num = 0;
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
				SPWeb spweb = Utility.CurrentWeb();
				base.SearchLCID = (int)((spweb == null) ? 1033U : spweb.Language);
				HttpWebResponse httpWebResponse = null;
				int num2 = 0;
				while (httpWebResponse == null || httpWebResponse.StatusCode == HttpStatusCode.MultipleChoices || httpWebResponse.StatusCode == HttpStatusCode.MovedPermanently || httpWebResponse.StatusCode == HttpStatusCode.Found || httpWebResponse.StatusCode == HttpStatusCode.SeeOther || httpWebResponse.StatusCode == HttpStatusCode.TemporaryRedirect)
				{
					if (num2 >= 5)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("AWSMaximumRedirections"));
					}
					string text = ((httpWebResponse == null) ? SearchAWS.LibraryUrl : httpWebResponse.Headers["Location"]);
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(text);
					httpWebRequest.AllowAutoRedirect = false;
					httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
					httpWebRequest.Timeout = 30000;
					string text2 = string.Concat(new string[]
					{
						"keywords=",
						keywords,
						"&LCID=",
						base.SearchLCID.ToString(),
						"&maxResults=",
						maxResults.ToString(),
						"&startAt=",
						startAt.ToString()
					});
					httpWebRequest.Method = "POST";
					httpWebRequest.ContentType = "application/x-www-form-urlencoded";
					Stream requestStream = httpWebRequest.GetRequestStream();
					StreamWriter streamWriter = new StreamWriter(requestStream);
					streamWriter.Write(text2);
					streamWriter.Close();
					httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
					num2++;
				}
				StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
				string text3 = streamReader.ReadToEnd();
				if (maxResults == 0)
				{
					try
					{
						return int.Parse(text3);
					}
					catch (Exception)
					{
						return 0;
					}
				}
				xmlDataDocument = new XmlDataDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDataDocument.Load(xmlTextReader);
				}
				httpWebResponse.GetResponseStream().Close();
			}
			catch (WebException ex)
			{
				if (ex.Status != WebExceptionStatus.Timeout)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("OnlineLibraryFailure", new object[] { WebPartPageResource.GetString("AWSCatalog") }));
				}
				base.Error = WebPartPageResource.GetString("AWSSearchTimeout");
			}
			catch (WebPartPageUserException)
			{
				throw;
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("OnlineLibraryFailure", new object[] { WebPartPageResource.GetString("AWSCatalog") }));
			}
			if (xmlDataDocument != null)
			{
				try
				{
					num = int.Parse(xmlDataDocument.DocumentElement.Attributes["count"].Value);
				}
				catch (Exception)
				{
					num = 0;
				}
				XmlNodeList elementsByTagName = xmlDataDocument.GetElementsByTagName("Details", "urn:schemas-microsoft-com:office:AWS");
				ulong num3 = 0UL;
				base.MoreResults = elementsByTagName.Count > maxResults;
				if (elementsByTagName.Count > 0)
				{
					array = new SearchResult[Math.Min(elementsByTagName.Count, maxResults)];
					foreach (object obj in elementsByTagName)
					{
						XmlNode xmlNode = (XmlNode)obj;
						SearchAWS.AWSResult awsresult = new SearchAWS.AWSResult(xmlNode);
						SearchResult[] array2 = array;
						ulong num4 = num3;
						num3 = num4 + 1UL;
						array2[(int)(checked((IntPtr)num4))] = awsresult;
						if (num3 == (ulong)((long)maxResults))
						{
							break;
						}
					}
				}
			}
			this.EnsureChildControls();
			base.SetResults(array);
			return num;
		}

		// Token: 0x0601CF3F RID: 118591 RVA: 0x009E65D0 File Offset: 0x009E47D0
		protected override SearchResult CreateResult(string str)
		{
			return new SearchAWS.AWSResult(str);
		}

		// Token: 0x0601CF40 RID: 118592 RVA: 0x009E65D8 File Offset: 0x009E47D8
		public override WebPart LoadWebPart(SearchResult result)
		{
			WebPart importedWebPart;
			try
			{
				SearchAWS.AWSResult awsresult = (SearchAWS.AWSResult)result;
				string text = SearchAWS.LoadWebPartXMLFromURL(awsresult.URL);
				using (StringReader stringReader = new StringReader(text))
				{
					WebPartImporter webPartImporter = WebPartImporter.Import(null, new XmlTextReader(stringReader)
					{
						DtdProcessing = DtdProcessing.Prohibit
					}, true, Utility.CurrentWeb());
					importedWebPart = webPartImporter.ImportedWebPart;
				}
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("CantAddPart"));
			}
			return importedWebPart;
		}

		// Token: 0x0601CF41 RID: 118593 RVA: 0x009E6660 File Offset: 0x009E4860
		internal static string LoadWebPartXMLFromURL(string url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Credentials = CredentialCache.DefaultCredentials;
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			string text;
			using (StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8))
			{
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x0601CF42 RID: 118594 RVA: 0x009E66C8 File Offset: 0x009E48C8
		protected override void OnPreRender(object sender, EventArgs e)
		{
			base.OnPreRender(sender, e);
			this.CreateEulaScript();
		}

		// Token: 0x0601CF43 RID: 118595 RVA: 0x009E66D8 File Offset: 0x009E48D8
		private void CreateEulaScript()
		{
			string text = SPHttpUtility.UrlPathEncodeEx(Utility.MakeLayoutsServerRelative("wpeula.aspx"), true);
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SearchAWS), "MSOGallery_CheckEULAScript"))
			{
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder.AddFunction("MSOTlPn_EulaDisplay");
				if (this.Context != null && Utility.BrowserIsIE55OrAbove(this.Context.Request.Browser))
				{
					scriptFunction.AddStatement("if (document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula != null && document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula != '')");
					scriptFunction.AddStatement("{if (showModalDialog('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "?assetId='+document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].needeula+'&eulaVersion='+document.all[document.forms[MSOWebPartPageFormName].MSOGallery_SelectedPart.value].eulaversion,'','dialogHeight:500px;dialogWidth:700px;center:yes;status:no;help:no;') != 'agreed')");
					scriptFunction.AddStatement("{window.event.returnValue = false;");
					if (!SPWebPartManager.IsDownLevelRender(this.Context))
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
					scriptFunction.AddStatement("{window.open('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "?assetId='+needEulaValue+'&eulaVersion='+document.getElementById(radio[i].getAttribute('parentrow')).getAttribute('eulaversion'),'','toolbar=no,menubar=no,location=no,scrollbars=no,resizable=yes,width=700,height=500,left='+(window.screen.width-700)/2+',top='+(window.screen.height-500)/2);");
					scriptFunction.AddStatement("this.onclick = false; if (window.event){window.event.returnValue = false;} return false;}}}}return true;");
				}
				ScriptManager.RegisterClientScriptBlock(this.Page, typeof(SearchAWS), "MSOGallery_CheckEULAScript", scriptBuilder.ScriptText, true);
				if (SPWebPartManager.IsIE50UpRender(this.Context))
				{
					this.ParentToolPane._addButtonPostBack = "javascript: MSOTlPn_EulaDisplay();";
				}
			}
		}

		// Token: 0x0401819C RID: 98716
		internal const string AWSNamespace = "urn:schemas-microsoft-com:office:AWS";

		// Token: 0x0401819D RID: 98717
		private const int MaxRedirections = 5;

		// Token: 0x0401819E RID: 98718
		protected static string _libraryUrl;

		// Token: 0x0401819F RID: 98719
		protected string _searchAssetType = "WP";

		// Token: 0x02002EC4 RID: 11972
		internal class AWSResult : SearchResult
		{
			// Token: 0x170095D1 RID: 38353
			// (get) Token: 0x0601CF45 RID: 118597 RVA: 0x009E6885 File Offset: 0x009E4A85
			// (set) Token: 0x0601CF46 RID: 118598 RVA: 0x009E688D File Offset: 0x009E4A8D
			public string AssetID
			{
				get
				{
					return this._assetId;
				}
				set
				{
					this._assetId = value;
				}
			}

			// Token: 0x170095D2 RID: 38354
			// (get) Token: 0x0601CF47 RID: 118599 RVA: 0x009E6896 File Offset: 0x009E4A96
			public string URL
			{
				get
				{
					return SearchAWS.LibraryUrl + "?CTT=1&AssetID=" + this.AssetID;
				}
			}

			// Token: 0x170095D3 RID: 38355
			// (get) Token: 0x0601CF48 RID: 118600 RVA: 0x009E68AD File Offset: 0x009E4AAD
			// (set) Token: 0x0601CF49 RID: 118601 RVA: 0x009E68B5 File Offset: 0x009E4AB5
			public string EulaAssetID
			{
				get
				{
					return this._eulaAssetId;
				}
				set
				{
					this._eulaAssetId = value;
				}
			}

			// Token: 0x170095D4 RID: 38356
			// (get) Token: 0x0601CF4A RID: 118602 RVA: 0x009E68BE File Offset: 0x009E4ABE
			// (set) Token: 0x0601CF4B RID: 118603 RVA: 0x009E68C6 File Offset: 0x009E4AC6
			public string EulaUrl
			{
				get
				{
					return this._eulaUrl;
				}
				set
				{
					this._eulaUrl = value;
				}
			}

			// Token: 0x170095D5 RID: 38357
			// (get) Token: 0x0601CF4C RID: 118604 RVA: 0x009E68CF File Offset: 0x009E4ACF
			// (set) Token: 0x0601CF4D RID: 118605 RVA: 0x009E68D7 File Offset: 0x009E4AD7
			public string EulaVersion
			{
				get
				{
					return this._eulaVersion;
				}
				set
				{
					this._eulaVersion = value;
				}
			}

			// Token: 0x0601CF4E RID: 118606 RVA: 0x009E68E0 File Offset: 0x009E4AE0
			public AWSResult(XmlNode node)
			{
				this.ParseAndSetProperties(node);
			}

			// Token: 0x0601CF4F RID: 118607 RVA: 0x009E68F0 File Offset: 0x009E4AF0
			public AWSResult(string str)
			{
				char[] array = new char[1];
				char[] array2 = array;
				string[] array3 = str.Split(array2);
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(array3[0])))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				this.ParseAndSetProperties(xmlDocument.ChildNodes.Item(0));
			}

			// Token: 0x0601CF50 RID: 118608 RVA: 0x009E6968 File Offset: 0x009E4B68
			public override bool EulaAccepted()
			{
				HttpCookieCollection cookies = this.Page.Request.Cookies;
				HttpCookie httpCookie = cookies["MSStsOnlCat"];
				return string.IsNullOrEmpty(this.EulaUrl) || (httpCookie != null && httpCookie.Values[this.Page.Server.UrlEncode(this.EulaUrl)] == this.EulaVersion);
			}

			// Token: 0x0601CF51 RID: 118609 RVA: 0x009E69D4 File Offset: 0x009E4BD4
			protected void ParseAndSetProperties(XmlNode node)
			{
				this.resultNode = node;
				foreach (object obj in this.resultNode.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string text;
					if (!(xmlNode.NamespaceURI != "urn:schemas-microsoft-com:office:AWS") && (text = xmlNode.LocalName.ToLower()) != null)
					{
						if (!(text == "assetid"))
						{
							if (!(text == "title"))
							{
								if (!(text == "eulaurl"))
								{
									if (!(text == "eulaversion"))
									{
										if (text == "assetdescription")
										{
											base.Description = xmlNode.InnerXml;
										}
									}
									else
									{
										string text2 = xmlNode.InnerXml;
										int num;
										while ((num = text2.IndexOf(' ')) != -1)
										{
											text2 = text2.Remove(num, 1);
										}
										this.EulaVersion = text2;
									}
								}
								else
								{
									this.EulaAssetID = xmlNode.InnerXml;
									this.EulaUrl = SearchAWS.LibraryUrl + "?AssetID=" + xmlNode.InnerXml;
								}
							}
							else
							{
								base.Title = xmlNode.InnerXml;
							}
						}
						else
						{
							this.AssetID = xmlNode.InnerXml;
						}
					}
				}
				this._resultType = SearchResultType.GlobalLibraryPart;
			}

			// Token: 0x0601CF52 RID: 118610 RVA: 0x009E6B38 File Offset: 0x009E4D38
			public override string Serialize()
			{
				StringWriter stringWriter = new StringWriter();
				XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter);
				this.resultNode.WriteTo(xmlTextWriter);
				return stringWriter.ToString();
			}

			// Token: 0x040181A0 RID: 98720
			protected string _assetId;

			// Token: 0x040181A1 RID: 98721
			protected string _url;

			// Token: 0x040181A2 RID: 98722
			protected string _eulaAssetId;

			// Token: 0x040181A3 RID: 98723
			private string _eulaUrl;

			// Token: 0x040181A4 RID: 98724
			private string _eulaVersion;

			// Token: 0x040181A5 RID: 98725
			private XmlNode resultNode;
		}
	}
}
