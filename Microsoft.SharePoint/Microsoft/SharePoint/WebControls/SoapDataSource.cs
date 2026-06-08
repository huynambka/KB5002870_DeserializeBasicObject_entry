using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002389 RID: 9097
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SoapDataSource : BaseXmlDataSource, IDataSource, ISSOProcessorProvider
	{
		// Token: 0x06016449 RID: 91209 RVA: 0x00887D20 File Offset: 0x00885F20
		public SoapDataSource()
		{
			ULS.SendTraceTag(588870350U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SoapDataSource: Confirm usage to deprecate SoapDataSource");
		}

		// Token: 0x17006A50 RID: 27216
		// (get) Token: 0x0601644A RID: 91210 RVA: 0x00887D75 File Offset: 0x00885F75
		// (set) Token: 0x0601644B RID: 91211 RVA: 0x00887D82 File Offset: 0x00885F82
		public string SelectUrl
		{
			get
			{
				return this._selectCommand.Url;
			}
			set
			{
				this._selectCommand.Url = value;
			}
		}

		// Token: 0x17006A51 RID: 27217
		// (get) Token: 0x0601644C RID: 91212 RVA: 0x00887D90 File Offset: 0x00885F90
		// (set) Token: 0x0601644D RID: 91213 RVA: 0x00887D9D File Offset: 0x00885F9D
		public string InsertUrl
		{
			get
			{
				return this._insertCommand.Url;
			}
			set
			{
				this._insertCommand.Url = value;
			}
		}

		// Token: 0x17006A52 RID: 27218
		// (get) Token: 0x0601644E RID: 91214 RVA: 0x00887DAB File Offset: 0x00885FAB
		// (set) Token: 0x0601644F RID: 91215 RVA: 0x00887DB8 File Offset: 0x00885FB8
		public string UpdateUrl
		{
			get
			{
				return this._updateCommand.Url;
			}
			set
			{
				this._updateCommand.Url = value;
			}
		}

		// Token: 0x17006A53 RID: 27219
		// (get) Token: 0x06016450 RID: 91216 RVA: 0x00887DC6 File Offset: 0x00885FC6
		// (set) Token: 0x06016451 RID: 91217 RVA: 0x00887DD3 File Offset: 0x00885FD3
		public string DeleteUrl
		{
			get
			{
				return this._deleteCommand.Url;
			}
			set
			{
				this._deleteCommand.Url = value;
			}
		}

		// Token: 0x17006A54 RID: 27220
		// (get) Token: 0x06016452 RID: 91218 RVA: 0x00887DE1 File Offset: 0x00885FE1
		// (set) Token: 0x06016453 RID: 91219 RVA: 0x00887DEE File Offset: 0x00885FEE
		public string SelectAction
		{
			get
			{
				return this._selectCommand.Action;
			}
			set
			{
				this._selectCommand.Action = value;
			}
		}

		// Token: 0x17006A55 RID: 27221
		// (get) Token: 0x06016454 RID: 91220 RVA: 0x00887DFC File Offset: 0x00885FFC
		// (set) Token: 0x06016455 RID: 91221 RVA: 0x00887E09 File Offset: 0x00886009
		public string InsertAction
		{
			get
			{
				return this._insertCommand.Action;
			}
			set
			{
				this._insertCommand.Action = value;
			}
		}

		// Token: 0x17006A56 RID: 27222
		// (get) Token: 0x06016456 RID: 91222 RVA: 0x00887E17 File Offset: 0x00886017
		// (set) Token: 0x06016457 RID: 91223 RVA: 0x00887E24 File Offset: 0x00886024
		public string UpdateAction
		{
			get
			{
				return this._updateCommand.Action;
			}
			set
			{
				this._updateCommand.Action = value;
			}
		}

		// Token: 0x17006A57 RID: 27223
		// (get) Token: 0x06016458 RID: 91224 RVA: 0x00887E32 File Offset: 0x00886032
		// (set) Token: 0x06016459 RID: 91225 RVA: 0x00887E3F File Offset: 0x0088603F
		public string DeleteAction
		{
			get
			{
				return this._deleteCommand.Action;
			}
			set
			{
				this._deleteCommand.Action = value;
			}
		}

		// Token: 0x17006A58 RID: 27224
		// (get) Token: 0x0601645A RID: 91226 RVA: 0x00887E4D File Offset: 0x0088604D
		// (set) Token: 0x0601645B RID: 91227 RVA: 0x00887E5A File Offset: 0x0088605A
		public string SelectPort
		{
			get
			{
				return this._selectCommand.Port;
			}
			set
			{
				this._selectCommand.Port = value;
			}
		}

		// Token: 0x17006A59 RID: 27225
		// (get) Token: 0x0601645C RID: 91228 RVA: 0x00887E68 File Offset: 0x00886068
		// (set) Token: 0x0601645D RID: 91229 RVA: 0x00887E75 File Offset: 0x00886075
		public string InsertPort
		{
			get
			{
				return this._insertCommand.Port;
			}
			set
			{
				this._insertCommand.Port = value;
			}
		}

		// Token: 0x17006A5A RID: 27226
		// (get) Token: 0x0601645E RID: 91230 RVA: 0x00887E83 File Offset: 0x00886083
		// (set) Token: 0x0601645F RID: 91231 RVA: 0x00887E90 File Offset: 0x00886090
		public string UpdatePort
		{
			get
			{
				return this._updateCommand.Port;
			}
			set
			{
				this._updateCommand.Port = value;
			}
		}

		// Token: 0x17006A5B RID: 27227
		// (get) Token: 0x06016460 RID: 91232 RVA: 0x00887E9E File Offset: 0x0088609E
		// (set) Token: 0x06016461 RID: 91233 RVA: 0x00887EAB File Offset: 0x008860AB
		public string DeletePort
		{
			get
			{
				return this._deleteCommand.Port;
			}
			set
			{
				this._deleteCommand.Port = value;
			}
		}

		// Token: 0x17006A5C RID: 27228
		// (get) Token: 0x06016462 RID: 91234 RVA: 0x00887EB9 File Offset: 0x008860B9
		// (set) Token: 0x06016463 RID: 91235 RVA: 0x00887EC6 File Offset: 0x008860C6
		public string SelectServiceName
		{
			get
			{
				return this._selectCommand.ServiceName;
			}
			set
			{
				this._selectCommand.ServiceName = value;
			}
		}

		// Token: 0x17006A5D RID: 27229
		// (get) Token: 0x06016464 RID: 91236 RVA: 0x00887ED4 File Offset: 0x008860D4
		// (set) Token: 0x06016465 RID: 91237 RVA: 0x00887EE1 File Offset: 0x008860E1
		public string InsertServiceName
		{
			get
			{
				return this._insertCommand.ServiceName;
			}
			set
			{
				this._insertCommand.ServiceName = value;
			}
		}

		// Token: 0x17006A5E RID: 27230
		// (get) Token: 0x06016466 RID: 91238 RVA: 0x00887EEF File Offset: 0x008860EF
		// (set) Token: 0x06016467 RID: 91239 RVA: 0x00887EFC File Offset: 0x008860FC
		public string UpdateServiceName
		{
			get
			{
				return this._updateCommand.ServiceName;
			}
			set
			{
				this._updateCommand.ServiceName = value;
			}
		}

		// Token: 0x17006A5F RID: 27231
		// (get) Token: 0x06016468 RID: 91240 RVA: 0x00887F0A File Offset: 0x0088610A
		// (set) Token: 0x06016469 RID: 91241 RVA: 0x00887F17 File Offset: 0x00886117
		public string DeleteServiceName
		{
			get
			{
				return this._deleteCommand.ServiceName;
			}
			set
			{
				this._deleteCommand.ServiceName = value;
			}
		}

		// Token: 0x17006A60 RID: 27232
		// (get) Token: 0x0601646A RID: 91242 RVA: 0x00887F25 File Offset: 0x00886125
		// (set) Token: 0x0601646B RID: 91243 RVA: 0x00887F32 File Offset: 0x00886132
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string SelectCommand
		{
			get
			{
				return this._selectCommand.Envelope;
			}
			set
			{
				this._selectCommand.Envelope = value;
			}
		}

		// Token: 0x17006A61 RID: 27233
		// (get) Token: 0x0601646C RID: 91244 RVA: 0x00887F40 File Offset: 0x00886140
		// (set) Token: 0x0601646D RID: 91245 RVA: 0x00887F4D File Offset: 0x0088614D
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string InsertCommand
		{
			get
			{
				return this._insertCommand.Envelope;
			}
			set
			{
				this._insertCommand.Envelope = value;
			}
		}

		// Token: 0x17006A62 RID: 27234
		// (get) Token: 0x0601646E RID: 91246 RVA: 0x00887F5B File Offset: 0x0088615B
		// (set) Token: 0x0601646F RID: 91247 RVA: 0x00887F68 File Offset: 0x00886168
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string UpdateCommand
		{
			get
			{
				return this._updateCommand.Envelope;
			}
			set
			{
				this._updateCommand.Envelope = value;
			}
		}

		// Token: 0x17006A63 RID: 27235
		// (get) Token: 0x06016470 RID: 91248 RVA: 0x00887F76 File Offset: 0x00886176
		// (set) Token: 0x06016471 RID: 91249 RVA: 0x00887F83 File Offset: 0x00886183
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string DeleteCommand
		{
			get
			{
				return this._deleteCommand.Envelope;
			}
			set
			{
				this._deleteCommand.Envelope = value;
			}
		}

		// Token: 0x17006A64 RID: 27236
		// (get) Token: 0x06016472 RID: 91250 RVA: 0x00887F91 File Offset: 0x00886191
		// (set) Token: 0x06016473 RID: 91251 RVA: 0x00887F99 File Offset: 0x00886199
		public string AuthType
		{
			get
			{
				return this._authType;
			}
			set
			{
				this._authType = value;
			}
		}

		// Token: 0x17006A65 RID: 27237
		// (get) Token: 0x06016474 RID: 91252 RVA: 0x00887FA2 File Offset: 0x008861A2
		// (set) Token: 0x06016475 RID: 91253 RVA: 0x00887FAA File Offset: 0x008861AA
		public string AuthUserName
		{
			get
			{
				return this._authName;
			}
			set
			{
				this._authName = value;
			}
		}

		// Token: 0x17006A66 RID: 27238
		// (get) Token: 0x06016476 RID: 91254 RVA: 0x00887FB3 File Offset: 0x008861B3
		// (set) Token: 0x06016477 RID: 91255 RVA: 0x00887FBB File Offset: 0x008861BB
		public string AuthPassword
		{
			get
			{
				return this._authPassword;
			}
			set
			{
				this._authPassword = value;
			}
		}

		// Token: 0x17006A67 RID: 27239
		// (get) Token: 0x06016478 RID: 91256 RVA: 0x00887FC4 File Offset: 0x008861C4
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this._selectCommand.Parameters == null)
				{
					this._selectCommand.Parameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._selectCommand.Parameters).TrackViewState();
					}
				}
				return this._selectCommand.Parameters;
			}
		}

		// Token: 0x17006A68 RID: 27240
		// (get) Token: 0x06016479 RID: 91257 RVA: 0x00888014 File Offset: 0x00886214
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection UpdateParameters
		{
			get
			{
				if (this._updateCommand.Parameters == null)
				{
					this._updateCommand.Parameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._updateCommand.Parameters).TrackViewState();
					}
				}
				return this._updateCommand.Parameters;
			}
		}

		// Token: 0x17006A69 RID: 27241
		// (get) Token: 0x0601647A RID: 91258 RVA: 0x00888064 File Offset: 0x00886264
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection InsertParameters
		{
			get
			{
				if (this._insertCommand.Parameters == null)
				{
					this._insertCommand.Parameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._insertCommand.Parameters).TrackViewState();
					}
				}
				return this._insertCommand.Parameters;
			}
		}

		// Token: 0x17006A6A RID: 27242
		// (get) Token: 0x0601647B RID: 91259 RVA: 0x008880B4 File Offset: 0x008862B4
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection DeleteParameters
		{
			get
			{
				if (this._deleteCommand.Parameters == null)
				{
					this._deleteCommand.Parameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._deleteCommand.Parameters).TrackViewState();
					}
				}
				return this._deleteCommand.Parameters;
			}
		}

		// Token: 0x17006A6B RID: 27243
		// (get) Token: 0x0601647C RID: 91260 RVA: 0x00888101 File Offset: 0x00886301
		public ParameterCollection AuthenticationParameters
		{
			get
			{
				if (this._authenticationParameters == null)
				{
					this._authenticationParameters = new ParameterCollection();
					if (base.IsTrackingViewState)
					{
						((IStateManager)this._authenticationParameters).TrackViewState();
					}
				}
				return this._authenticationParameters;
			}
		}

		// Token: 0x17006A6C RID: 27244
		// (get) Token: 0x0601647D RID: 91261 RVA: 0x0088812F File Offset: 0x0088632F
		// (set) Token: 0x0601647E RID: 91262 RVA: 0x00888137 File Offset: 0x00886337
		public string WsdlPath
		{
			get
			{
				return this._wsdlPath;
			}
			set
			{
				this._wsdlPath = value;
			}
		}

		// Token: 0x1400005A RID: 90
		// (add) Token: 0x0601647F RID: 91263 RVA: 0x00888140 File Offset: 0x00886340
		// (remove) Token: 0x06016480 RID: 91264 RVA: 0x00888149 File Offset: 0x00886349
		event EventHandler IDataSource.DataSourceChanged
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			add
			{
				((IHierarchicalDataSource)this).DataSourceChanged += value;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			remove
			{
				((IHierarchicalDataSource)this).DataSourceChanged -= value;
			}
		}

		// Token: 0x06016481 RID: 91265 RVA: 0x00888152 File Offset: 0x00886352
		protected override string FetchData(string requestUrl)
		{
			return this.ExecuteInternal(this._selectCommand);
		}

		// Token: 0x06016482 RID: 91266 RVA: 0x00888160 File Offset: 0x00886360
		private string GetResponseString(SoapCommand currentSoapCommand)
		{
			Stream stream = null;
			WebResponse webResponse = null;
			string text = null;
			SPSite spsite = null;
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			StringBuilder stringBuilder = new StringBuilder("");
			stringBuilder.Append("<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n").Append(this.doParamReplacement(currentSoapCommand));
			byte[] bytes = utf8Encoding.GetBytes(stringBuilder.ToString());
			try
			{
				ULS.SendTraceTag(588870349U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SoapDataSource: confirm usage SoapDataSource.GetResponseString");
				HttpWebRequest httpWebRequest = (HttpWebRequest)SPWebRequest.SafeCreate(new Uri(currentSoapCommand.Url), SPContext.Current);
				if (this.AuthType != null && this.AuthType.CompareTo("Basic") == 0)
				{
					string text2 = null;
					string text3 = this.AuthUserName;
					if (this.AuthUserName.IndexOf('\\') != -1)
					{
						string[] array = this.AuthUserName.Split(new char[] { '\\' });
						text2 = array[0];
						text3 = array[1];
					}
					NetworkCredential networkCredential;
					if (text2 == null)
					{
						networkCredential = new NetworkCredential(text3, this.AuthPassword);
					}
					else
					{
						networkCredential = new NetworkCredential(text3, this.AuthPassword, text2);
					}
					httpWebRequest.Credentials = networkCredential;
				}
				else
				{
					bool flag = false;
					if (base.AllowAuthenticatedExternalDataSource())
					{
						flag = true;
					}
					else
					{
						try
						{
							flag = SPSite.ValidateDomainCompatibility(SPAlternateUrl.ContextUri.AbsoluteUri, currentSoapCommand.Url);
						}
						catch
						{
							flag = false;
						}
					}
					httpWebRequest.UseDefaultCredentials = flag;
				}
				httpWebRequest.Method = "POST";
				httpWebRequest.Timeout = BaseXmlDataSource.GetAdminSettings(out spsite).RequestTimeout * 1000;
				httpWebRequest.ContentType = "text/xml; charset=utf-8";
				httpWebRequest.ContentLength = (long)bytes.Length;
				httpWebRequest.Headers.Add("SOAPAction", currentSoapCommand.Action);
				stream = httpWebRequest.GetRequestStream();
				stream.Write(bytes, 0, bytes.Length);
				stream.Close();
				webResponse = httpWebRequest.GetResponse();
				Stream responseStream = webResponse.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream);
				text = streamReader.ReadToEnd();
				webResponse.Close();
			}
			catch (Exception)
			{
				if (stream != null)
				{
					stream.Close();
				}
				if (webResponse != null)
				{
					webResponse.Close();
				}
				throw;
			}
			finally
			{
				if (spsite != null)
				{
					spsite.Close();
				}
			}
			return text;
		}

		// Token: 0x06016483 RID: 91267 RVA: 0x008883BC File Offset: 0x008865BC
		private string ExecuteInternal(SoapCommand currentSoapCommand)
		{
			string text = this.GetResponseString(currentSoapCommand);
			int num = text.IndexOf('<');
			if (num != -1 && text.IndexOf("<?xml", num, "<?xml".Length) == num)
			{
				int num2 = text.IndexOf("?>", 0);
				if (num2 == -1)
				{
					throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "Invalid <?xml ... ?> version string in the response", new object[0]));
				}
				text = text.Remove(0, num2 + "?>".Length);
			}
			return text;
		}

		// Token: 0x06016484 RID: 91268 RVA: 0x0088843C File Offset: 0x0088663C
		private void DecodeAndReplaceParams(XmlNode currNode, ParameterCollection paramList, IOrderedDictionary namesAndValues)
		{
			if (currNode.HasChildNodes)
			{
				for (int i = 0; i < currNode.ChildNodes.Count; i++)
				{
					this.DecodeAndReplaceParams(currNode.ChildNodes[i], paramList, namesAndValues);
				}
				return;
			}
			if (paramList == null)
			{
				currNode.ParentNode.InnerXml = SPStringUtility.DecodeFriendly(currNode.InnerText);
				return;
			}
			string text = currNode.InnerText;
			int num = 0;
			int num2 = text.IndexOf('{', num);
			while (-1 != num2)
			{
				string text2 = text.Substring(0, num) + SPStringUtility.DecodeFriendly(text.Substring(num, num2 - num));
				text = text2 + text.Substring(num2);
				num2 = text2.Length;
				num = text.IndexOf('}', num2);
				if (-1 == num)
				{
					throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "The '{0}' parameter is missing in the passthrough query", new object[] { "}" }));
				}
				string text3 = text.Substring(num2 + 1, num - num2 - 1);
				if (paramList[text3] == null)
				{
					throw new Exception(string.Format(BaseXmlDataSource.FormatProvider, "The '{0}' parameter is missing in the passthrough query", new object[] { text3 }));
				}
				string text4 = namesAndValues[text3].ToString();
				text = text.Substring(0, num2) + text4 + text.Substring(num + 1);
				num = num2 + text4.Length;
				num2 = text.IndexOf('{', num);
			}
			text = text.Substring(0, num) + SPStringUtility.DecodeFriendly(text.Substring(num));
			currNode.ParentNode.InnerXml = text;
		}

		// Token: 0x06016485 RID: 91269 RVA: 0x008885D4 File Offset: 0x008867D4
		private string doParamReplacement(SoapCommand currentSoapCommand)
		{
			string envelope = currentSoapCommand.Envelope;
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(envelope)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			xmlNamespaceManager.AddNamespace("soap", "http://schemas.xmlsoap.org/soap/envelope/");
			XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("//soap:Body", xmlNamespaceManager);
			XmlNode firstChild = xmlNode.FirstChild;
			this.DecodeAndReplaceParams(firstChild, currentSoapCommand.Parameters, (currentSoapCommand.Parameters != null) ? currentSoapCommand.Parameters.GetValues(HttpContext.Current, this) : null);
			return xmlDocument.OuterXml;
		}

		// Token: 0x06016486 RID: 91270 RVA: 0x00888690 File Offset: 0x00886890
		public int Insert()
		{
			this.ExecuteInternal(this._insertCommand);
			return 0;
		}

		// Token: 0x06016487 RID: 91271 RVA: 0x008886A0 File Offset: 0x008868A0
		public int Update()
		{
			this.ExecuteInternal(this._updateCommand);
			return 0;
		}

		// Token: 0x06016488 RID: 91272 RVA: 0x008886B0 File Offset: 0x008868B0
		public int Delete()
		{
			this.ExecuteInternal(this._deleteCommand);
			return 0;
		}

		// Token: 0x06016489 RID: 91273 RVA: 0x008886C0 File Offset: 0x008868C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
		{
			return new SoapDataSourceView(this, viewName);
		}

		// Token: 0x0601648A RID: 91274 RVA: 0x008886CC File Offset: 0x008868CC
		public bool ProcessSSO(ref string domainName, ref string userName, ref string password)
		{
			try
			{
				string authType = this.AuthType;
				if (!string.IsNullOrEmpty(authType) && string.Compare(authType, 0, "sso:", 0, 4, false, CultureInfo.InvariantCulture) == 0)
				{
					string text = authType.Substring(4, authType.Length - 4);
					SsoHelper ssoHelper = new SsoHelper();
					string text2;
					string text3;
					bool ssoCredentials = ssoHelper.GetSsoCredentials(text, out text2, out text3);
					if (!ssoCredentials)
					{
						this.AuthUserName = text2;
						this.AuthPassword = text3;
					}
					else
					{
						string[] array = text2.ToString().Split(new char[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
						if (array.Length != 2)
						{
							return false;
						}
						domainName = array[0];
						userName = array[1];
						password = text3;
					}
					return ssoCredentials;
				}
			}
			catch (NeedSsoCredentialsException)
			{
				throw;
			}
			catch (NeedHybridSsoCredentialsException)
			{
				throw;
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0400E3CC RID: 58316
		public const string SZVersionEncodingScheme = "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n";

		// Token: 0x0400E3CD RID: 58317
		public const string SZVersionEncodingStart = "<?xml";

		// Token: 0x0400E3CE RID: 58318
		public const string SZVersionEncodingEnd = "?>";

		// Token: 0x0400E3CF RID: 58319
		private SoapCommand _selectCommand = new SoapCommand();

		// Token: 0x0400E3D0 RID: 58320
		private SoapCommand _insertCommand = new SoapCommand();

		// Token: 0x0400E3D1 RID: 58321
		private SoapCommand _updateCommand = new SoapCommand();

		// Token: 0x0400E3D2 RID: 58322
		private SoapCommand _deleteCommand = new SoapCommand();

		// Token: 0x0400E3D3 RID: 58323
		private string _authType;

		// Token: 0x0400E3D4 RID: 58324
		private string _authName;

		// Token: 0x0400E3D5 RID: 58325
		private string _authPassword;

		// Token: 0x0400E3D6 RID: 58326
		private ParameterCollection _authenticationParameters;

		// Token: 0x0400E3D7 RID: 58327
		private string _wsdlPath;

		// Token: 0x0200238A RID: 9098
		private class SOAPDDSErrors
		{
			// Token: 0x0400E3D8 RID: 58328
			internal const string ONLYONEAUTH = "Only one authentication element is allowed in the header.";

			// Token: 0x0400E3D9 RID: 58329
			internal const string ONLYSUPPORTBASICAUTH = "Only basic authentication method is supported.";

			// Token: 0x0400E3DA RID: 58330
			internal const string NOTPASSTHROUGHQUERY = "This query is not a passthrough query";

			// Token: 0x0400E3DB RID: 58331
			internal const string NOTPASSTHROUGHUPDATE = "This query is not a passthrough update";

			// Token: 0x0400E3DC RID: 58332
			internal const string PARAMETERMISSING = "Some parameter is missing in the passthrough query";

			// Token: 0x0400E3DD RID: 58333
			internal const string ELMMISSING = "The '{0}' parameter is missing in the passthrough query";

			// Token: 0x0400E3DE RID: 58334
			internal const string INVALIDXMLVERSION = "Invalid <?xml ... ?> version string in the response";

			// Token: 0x0400E3DF RID: 58335
			internal const string ELMDUPLICATE = "Duplicate element '{0}' found in the passthrough query. Only one instance of this element is allowed.";

			// Token: 0x0400E3E0 RID: 58336
			internal const string INVALIDELEM = "{0} is an invalid element in the passthrough query";

			// Token: 0x0400E3E1 RID: 58337
			internal const string INVALIDPROXYELEM = "{0} is an invalid element in the proxy element";
		}
	}
}
