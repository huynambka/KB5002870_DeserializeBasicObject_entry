using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FE4 RID: 12260
	[SupportsAttributeMarkup(false)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Xml")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class XmlWebPart : WebPart
	{
		// Token: 0x0601DAA4 RID: 121508 RVA: 0x00A3B36C File Offset: 0x00A3956C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		public XmlWebPart()
		{
			base.PreRender += this.OnPreRender;
			if (this.Title.Length == 0)
			{
				this.Title = WebPartPageResource.GetString("DefaultXmlWebPartTitle");
			}
			if (this.Description.Length == 0)
			{
				this.Description = WebPartPageResource.GetString("DefaultXmlWebPartDescription");
			}
		}

		// Token: 0x17009874 RID: 39028
		// (get) Token: 0x0601DAA5 RID: 121509 RVA: 0x00A3B3CB File Offset: 0x00A395CB
		internal new XmlWebPart WebPartDefault
		{
			get
			{
				return (XmlWebPart)base.WebPartDefault;
			}
		}

		// Token: 0x17009875 RID: 39029
		// (get) Token: 0x0601DAA7 RID: 121511 RVA: 0x00A3B45C File Offset: 0x00A3965C
		// (set) Token: 0x0601DAA6 RID: 121510 RVA: 0x00A3B3D8 File Offset: 0x00A395D8
		[XmlElement("XMLLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		[RequiresDesignerPermission]
		[Resources("XmlLinkLiteral", "Advanced", "XmlLink")]
		public string XmlLink
		{
			get
			{
				string memberString = Utility.GetMemberString(this._xmlLink);
				if (!string.IsNullOrEmpty(memberString) && Utility.CheckPath(memberString, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					return string.Empty;
				}
				return memberString;
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", new object[] { WebPartPageResource.GetString("XmlLinkLiteral") }));
				}
				if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, base.Web);
					if (text != null)
					{
						value = text;
					}
				}
				Utility.SetMemberString(ref this._xmlLink, value);
			}
		}

		// Token: 0x0601DAA8 RID: 121512 RVA: 0x00A3B48E File Offset: 0x00A3968E
		public bool ShouldSerializeXmlLink()
		{
			return base.SerializeAll || this.WebPartDefault._xmlLink != this._xmlLink;
		}

		// Token: 0x17009876 RID: 39030
		// (get) Token: 0x0601DAAA RID: 121514 RVA: 0x00A3B4C9 File Offset: 0x00A396C9
		// (set) Token: 0x0601DAA9 RID: 121513 RVA: 0x00A3B4B0 File Offset: 0x00A396B0
		[RequiresDesignerPermission]
		[Resources("", "Advanced", "Xml")]
		[WebPartStorage(Storage.Shared)]
		[XmlAnyElement("XML")]
		public XmlElement Xml
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", this._xml);
			}
			set
			{
				Utility.SetMemberString(ref this._xml, (value == null) ? null : value.InnerText);
			}
		}

		// Token: 0x0601DAAB RID: 121515 RVA: 0x00A3B4E0 File Offset: 0x00A396E0
		public bool ShouldSerializeXml()
		{
			return base.SerializeAll || this.WebPartDefault._xml != this._xml;
		}

		// Token: 0x17009877 RID: 39031
		// (get) Token: 0x0601DAAD RID: 121517 RVA: 0x00A3B568 File Offset: 0x00A39768
		// (set) Token: 0x0601DAAC RID: 121516 RVA: 0x00A3B504 File Offset: 0x00A39704
		[RequiresDesignerPermission]
		[Resources("XslLinkLiteral", "Advanced", "XslLink")]
		[XmlElement("XSLLink", IsNullable = false)]
		[WebPartStorage(Storage.Shared)]
		public string XslLink
		{
			get
			{
				return Utility.GetMemberString(this._xslLink);
			}
			set
			{
				if (!string.IsNullOrEmpty(value) && base.ShouldValidate && Utility.CheckPath(value, PathPattern.URL | PathPattern.RelativeURL) == PathPattern.None)
				{
					throw new ApplicationException();
				}
				if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
				{
					string text = Utility.ConvertServerLinksToRelative(value, base.Web);
					if (text != null)
					{
						value = text;
					}
				}
				Utility.SetMemberString(ref this._xslLink, value);
			}
		}

		// Token: 0x0601DAAE RID: 121518 RVA: 0x00A3B575 File Offset: 0x00A39775
		public bool ShouldSerializeXslLink()
		{
			return base.SerializeAll || this.WebPartDefault._xslLink != this._xslLink;
		}

		// Token: 0x17009878 RID: 39032
		// (get) Token: 0x0601DAB0 RID: 121520 RVA: 0x00A3B5B0 File Offset: 0x00A397B0
		// (set) Token: 0x0601DAAF RID: 121519 RVA: 0x00A3B597 File Offset: 0x00A39797
		[RequiresDesignerPermission]
		[Resources("", "Advanced", "Xsl")]
		[XmlAnyElement("XSL")]
		[WebPartStorage(Storage.Shared)]
		public XmlElement Xsl
		{
			get
			{
				return FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", this._xsl);
			}
			set
			{
				Utility.SetMemberString(ref this._xsl, (value == null) ? null : value.InnerText);
			}
		}

		// Token: 0x0601DAB1 RID: 121521 RVA: 0x00A3B5C7 File Offset: 0x00A397C7
		public bool ShouldSerializeXsl()
		{
			return base.SerializeAll || this.WebPartDefault._xsl != this._xsl;
		}

		// Token: 0x17009879 RID: 39033
		// (get) Token: 0x0601DAB3 RID: 121523 RVA: 0x00A3B5F7 File Offset: 0x00A397F7
		// (set) Token: 0x0601DAB2 RID: 121522 RVA: 0x00A3B5E9 File Offset: 0x00A397E9
		[XmlElement("PartStorage", IsNullable = false)]
		[Resources("PartStorageLiteral", "Advanced", "PartStorage")]
		[WebPartStorage(Storage.Personal)]
		public string PartStorage
		{
			get
			{
				return Utility.GetMemberString(this._partStorage);
			}
			set
			{
				Utility.SetMemberString(ref this._partStorage, value);
			}
		}

		// Token: 0x0601DAB4 RID: 121524 RVA: 0x00A3B604 File Offset: 0x00A39804
		public bool ShouldSerializePartStorage()
		{
			return base.SerializeAll || this.WebPartDefault._partStorage != this._partStorage;
		}

		// Token: 0x1700987A RID: 39034
		// (get) Token: 0x0601DAB5 RID: 121525 RVA: 0x00A3B626 File Offset: 0x00A39826
		private bool ShouldRenderDefaultPreview
		{
			get
			{
				return base.RenderMode == RenderMode.Preview && this._xml == null && this._xmlLink == null;
			}
		}

		// Token: 0x1700987B RID: 39035
		// (get) Token: 0x0601DAB6 RID: 121526 RVA: 0x00A3B644 File Offset: 0x00A39844
		private Evidence AssemblyEvidence
		{
			get
			{
				if (XmlWebPart._assemblyEvidence == null)
				{
					XmlWebPart._assemblyEvidence = Assembly.GetExecutingAssembly().Evidence;
				}
				return XmlWebPart._assemblyEvidence;
			}
		}

		// Token: 0x0601DAB7 RID: 121527 RVA: 0x00A3B664 File Offset: 0x00A39864
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter writer)
		{
			if (this.ShouldRenderDefaultPreview)
			{
				writer.WriteLine(string.Concat(new string[]
				{
					"<img alt=\"",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")),
					"\" src=\"",
					SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/xpvwRTL.gif" : "images/xpvw.gif")),
					"\"/>"
				}));
				return;
			}
			if (!this._inDesign && FrameworkClassesToolPart.HasInvalidContent(this._partContent))
			{
				writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("InvalidXMLContentError")));
				return;
			}
			writer.Write(SPHttpUtility.NoEncode(base.ReplaceTokens(this._partContent)));
		}

		// Token: 0x0601DAB8 RID: 121528 RVA: 0x00A3B75C File Offset: 0x00A3995C
		private void OnPreRender(object sender, EventArgs e)
		{
			if (this.ShouldRenderDefaultPreview)
			{
				return;
			}
			Uri fullURLPath = base.GetFullURLPath(this._xmlLink);
			if (fullURLPath != null)
			{
				if (!base.TryToGetFileFromDatabase(fullURLPath, out this._partContent))
				{
					ULS.SendTraceTag(943287396U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "ASYNC: Begin Fetch: UniqueID=" + this.UniqueID.ToString() });
					if (this._xslLink != null || this._xsl != null)
					{
						base.TryToGetFileFromDatabase(base.GetFullURLPath(this._xslLink), out this._xslLinkContent);
					}
					SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
					Guid guid = ((spmonitoredScope == null) ? Guid.Empty : spmonitoredScope.Id);
					bool flag = spmonitoredScope != null && spmonitoredScope.IsDeveloperDashboardEnabled;
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Unexpected;
					ULS.GetOverrideTraceLevel(ref ulstraceLevel);
					object state2 = new Tuple<Guid, ULSTraceLevel, bool, SPContext>(guid, ulstraceLevel, flag, SPContext.Current);
					base.RegisterWebPartLoadTask(delegate
					{
						this.HttpAsyncCallback(state2);
					});
					return;
				}
			}
			else
			{
				if (this._xml == null)
				{
					if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
					{
						this._partContent = FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsIE(this.Context.Request.Browser) ? "XmlPartDefaultMessage" : "XmlPartDefaultMessageDL");
					}
					return;
				}
				this._partContent = this._xml;
			}
			if (this._partContent != null && (this._xslLink != null || this._xsl != null))
			{
				base.TryToGetFileFromDatabase(base.GetFullURLPath(this._xslLink), out this._xslLinkContent);
				object state = SPContext.Current;
				base.RegisterWebPartLoadTask(delegate
				{
					this.ProcessXml(state);
				});
			}
		}

		// Token: 0x0601DAB9 RID: 121529 RVA: 0x00A3B914 File Offset: 0x00A39B14
		private void ProcessXml(object state)
		{
			Verify.ArgumentNotNullTag(2367702U, ULSCat.msoulscat_WSS_General, state, "state");
			try
			{
				if (this._xslLinkContent == null)
				{
					if (this._xslLink != null)
					{
						base.GetHttpWebResponse(base.ReplaceTokens(this._xslLink), state as SPContext, out this._xslLinkContent);
					}
					else
					{
						this._xslLinkContent = this._xsl;
					}
				}
				this._partContent = this.ApplyXslt(ref this._partContent, this._xslLinkContent);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1622784U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception applying Xsl for XmlWebPart {0}. Exception {1}.", new object[]
				{
					base.StorageKey,
					ex.ToString()
				});
				this._partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ApplyXSLTError")) + "</p>";
			}
		}

		// Token: 0x0601DABA RID: 121530 RVA: 0x00A3B9FC File Offset: 0x00A39BFC
		private void HttpAsyncCallback(object state)
		{
			Verify.ArgumentNotNullTag(2367703U, ULSCat.msoulscat_WSS_General, state, "state");
			Tuple<Guid, ULSTraceLevel, bool, SPContext> tuple = state as Tuple<Guid, ULSTraceLevel, bool, SPContext>;
			Guid item = tuple.Item1;
			ULSTraceLevel item2 = tuple.Item2;
			bool item3 = tuple.Item3;
			SPContext item4 = tuple.Item4;
			using (new SPAsyncThreadDiagnosticsContext(item, item2, item3))
			{
				ULS.SendTraceTag(943287397U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", new object[] { "ASYNC: Http Callback: UniqueID=" + this.UniqueID.ToString() });
				if (HttpStatusCode.OK != base.GetHttpWebResponse(base.ReplaceTokens(this._xmlLink), item4, out this._partContent))
				{
					if (this._xml == null)
					{
						this._partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CannotRetrieveContent", new object[] { WebPartPageResource.GetString("XmlLinkLiteral") })) + "</p>";
						return;
					}
					this._partContent = this._xml;
				}
				if (this._partContent != null && (this._xslLink != null || this._xsl != null))
				{
					this.ProcessXml(item4);
				}
			}
		}

		// Token: 0x0601DABB RID: 121531 RVA: 0x00A3BB38 File Offset: 0x00A39D38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x0601DABC RID: 121532 RVA: 0x00A3BB54 File Offset: 0x00A39D54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			bool flag = false;
			if (base.WebPartManager != null)
			{
				flag = base.WebPartManager.CustomizationMode;
			}
			if ((flag || Utility.CheckForCustomToolpane(this.Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
			{
				XmlToolpart xmlToolpart = new XmlToolpart();
				return new ToolPart[] { xmlToolpart, webPartToolPart };
			}
			MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("XmlToolPartCaption"), WebPartPageResource.GetString("XMLToolPartNoRights"));
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { messageToolPart, webPartToolPart };
		}

		// Token: 0x1700987C RID: 39036
		// (get) Token: 0x0601DABD RID: 121533 RVA: 0x00A3BC04 File Offset: 0x00A39E04
		private string FailedToLoadXSLError
		{
			get
			{
				return "<p class=\"UserGeneric\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("FailedtoLoadXSLTError")), new object[] { string.Concat(new string[]
				{
					"<a id=\"",
					this.ID,
					"HelpLink\" href=\"javascript:HelpWindowUrl('",
					SPHttpUtility.NoEncode("sts/html/dtsframe.htm"),
					"');\">",
					SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FailedtoLoadXSLTErrorHelpLink")),
					"</a>"
				}) }) + "</p>";
			}
		}

		// Token: 0x0601DABE RID: 121534 RVA: 0x00A3BC9C File Offset: 0x00A39E9C
		private string ApplyXslt(ref string contents, string transform)
		{
			Verify.ArgumentNotNullTag(2367704U, ULSCat.msoulscat_WSS_General, contents, "contents");
			Verify.ArgumentNotNullTag(2367705U, ULSCat.msoulscat_WSS_General, transform, "transform");
			XslCompiledTransform xslCompiledTransform = this.LoadXslCompiledTransform(transform, (base.Web != null) ? base.Web.Url : null);
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(contents)))
			{
				xmlDocument.Load(xmlReader);
			}
			XPathNavigator xpathNavigator = xmlDocument.CreateNavigator();
			return DataFormWebPart.ApplyXslTransform(xpathNavigator, xslCompiledTransform, null);
		}

		// Token: 0x0601DABF RID: 121535 RVA: 0x00A3BD38 File Offset: 0x00A39F38
		internal XslCompiledTransform LoadXslCompiledTransform(string xsl, string webUrl)
		{
			XslCompiledTransform xslCompiledTransform = null;
			BaseXsltInfo baseXsltInfo = DataFormWebPart.GetBaseXsltInfo(DataFormWebPart.s_EmptyStyleSheet, DataFormWebPart.s_EmptyStyleSheetHashKey);
			DeltaCompilationResult deltaCompilationResult = DataFormWebPart.GenerateCustomizedXsl(xsl, baseXsltInfo, webUrl, null);
			if (deltaCompilationResult != null)
			{
				STransform stransform = baseXsltInfo.DeserializeCustomXsl(deltaCompilationResult._customXslBinary);
				xslCompiledTransform = stransform.GetCompiledTransform();
			}
			return xslCompiledTransform;
		}

		// Token: 0x04018D80 RID: 101760
		private string _partContent;

		// Token: 0x04018D81 RID: 101761
		private string _xslLinkContent;

		// Token: 0x04018D82 RID: 101762
		private string _xmlLink;

		// Token: 0x04018D83 RID: 101763
		private string _xml;

		// Token: 0x04018D84 RID: 101764
		private string _xslLink;

		// Token: 0x04018D85 RID: 101765
		private string _xsl;

		// Token: 0x04018D86 RID: 101766
		private string _partStorage;

		// Token: 0x04018D87 RID: 101767
		private static Evidence _assemblyEvidence;
	}
}
