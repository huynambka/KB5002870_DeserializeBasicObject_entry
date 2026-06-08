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

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SupportsAttributeMarkup(false)]
[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/Xml")]
public sealed class XmlWebPart : WebPart
{
	private string _partContent;

	private string _xslLinkContent;

	private string _xmlLink;

	private string _xml;

	private string _xslLink;

	private string _xsl;

	private string _partStorage;

	private static Evidence _assemblyEvidence;

	internal new XmlWebPart WebPartDefault => (XmlWebPart)base.WebPartDefault;

	[RequiresDesignerPermission]
	[Resources("XmlLinkLiteral", "Advanced", "XmlLink")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("XMLLink", IsNullable = false)]
	public string XmlLink
	{
		get
		{
			string memberString = Utility.GetMemberString(_xmlLink);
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
				throw new WebPartPageUserException(WebPartPageResource.GetString("InvalidURLGeneral", WebPartPageResource.GetString("XmlLinkLiteral")));
			}
			if (base.ShouldValidate && !string.IsNullOrEmpty(value) && base.Web != null)
			{
				string text = Utility.ConvertServerLinksToRelative(value, base.Web);
				if (text != null)
				{
					value = text;
				}
			}
			Utility.SetMemberString(ref _xmlLink, value);
		}
	}

	[RequiresDesignerPermission]
	[Resources("", "Advanced", "Xml")]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("XML")]
	public XmlElement Xml
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("XML", "http://schemas.microsoft.com/WebPart/v2/Xml", _xml);
		}
		set
		{
			Utility.SetMemberString(ref _xml, value?.InnerText);
		}
	}

	[RequiresDesignerPermission]
	[Resources("XslLinkLiteral", "Advanced", "XslLink")]
	[WebPartStorage(Storage.Shared)]
	[XmlElement("XSLLink", IsNullable = false)]
	public string XslLink
	{
		get
		{
			return Utility.GetMemberString(_xslLink);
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
			Utility.SetMemberString(ref _xslLink, value);
		}
	}

	[RequiresDesignerPermission]
	[Resources("", "Advanced", "Xsl")]
	[WebPartStorage(Storage.Shared)]
	[XmlAnyElement("XSL")]
	public XmlElement Xsl
	{
		get
		{
			return FrameworkClassesToolPart.GetDataAsXmlElement("XSL", "http://schemas.microsoft.com/WebPart/v2/Xml", _xsl);
		}
		set
		{
			Utility.SetMemberString(ref _xsl, value?.InnerText);
		}
	}

	[Resources("PartStorageLiteral", "Advanced", "PartStorage")]
	[WebPartStorage(Storage.Personal)]
	[XmlElement("PartStorage", IsNullable = false)]
	public string PartStorage
	{
		get
		{
			return Utility.GetMemberString(_partStorage);
		}
		set
		{
			Utility.SetMemberString(ref _partStorage, value);
		}
	}

	private bool ShouldRenderDefaultPreview
	{
		get
		{
			if (base.RenderMode == RenderMode.Preview && _xml == null)
			{
				return _xmlLink == null;
			}
			return false;
		}
	}

	private Evidence AssemblyEvidence
	{
		get
		{
			if (_assemblyEvidence == null)
			{
				_assemblyEvidence = Assembly.GetExecutingAssembly().Evidence;
			}
			return _assemblyEvidence;
		}
	}

	private string FailedToLoadXSLError => "<p class=\"UserGeneric\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(WebPartPageResource.GetString("FailedtoLoadXSLTError")), new object[1] { "<a id=\"" + ID + "HelpLink\" href=\"javascript:HelpWindowUrl('" + SPHttpUtility.NoEncode("sts/html/dtsframe.htm") + "');\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("FailedtoLoadXSLTErrorHelpLink")) + "</a>" }) + "</p>";

	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public XmlWebPart()
	{
		base.PreRender += OnPreRender;
		if (Title.Length == 0)
		{
			Title = WebPartPageResource.GetString("DefaultXmlWebPartTitle");
		}
		if (Description.Length == 0)
		{
			Description = WebPartPageResource.GetString("DefaultXmlWebPartDescription");
		}
	}

	public bool ShouldSerializeXmlLink()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._xmlLink != _xmlLink;
		}
		return true;
	}

	public bool ShouldSerializeXml()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._xml != _xml;
		}
		return true;
	}

	public bool ShouldSerializeXslLink()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._xslLink != _xslLink;
		}
		return true;
	}

	public bool ShouldSerializeXsl()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._xsl != _xsl;
		}
		return true;
	}

	public bool ShouldSerializePartStorage()
	{
		if (!base.SerializeAll)
		{
			return WebPartDefault._partStorage != _partStorage;
		}
		return true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (ShouldRenderDefaultPreview)
		{
			writer.WriteLine("<img alt=\"" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PreviewImageLiteral")) + "\" src=\"" + SPHttpUtility.NoEncode(Utility.MakeLayoutsRootServerRelative(Utility.IsBidiLocale(base.Web.Language) ? "images/xpvwRTL.gif" : "images/xpvw.gif")) + "\"/>");
		}
		else if (!_inDesign && FrameworkClassesToolPart.HasInvalidContent(_partContent))
		{
			writer.Write(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("InvalidXMLContentError")));
		}
		else
		{
			writer.Write(SPHttpUtility.NoEncode(ReplaceTokens(_partContent)));
		}
	}

	private void OnPreRender(object sender, EventArgs e)
	{
		if (ShouldRenderDefaultPreview)
		{
			return;
		}
		Uri fullURLPath = GetFullURLPath(_xmlLink);
		if (fullURLPath != null)
		{
			if (!TryToGetFileFromDatabase(fullURLPath, out _partContent))
			{
				ULS.SendTraceTag(943287396u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "ASYNC: Begin Fetch: UniqueID=" + UniqueID.ToString());
				if (_xslLink != null || _xsl != null)
				{
					TryToGetFileFromDatabase(GetFullURLPath(_xslLink), out _xslLinkContent);
				}
				SPMonitoredScope current = SPMonitoredScope.Current;
				Guid item = current?.Id ?? Guid.Empty;
				bool item2 = current?.IsDeveloperDashboardEnabled ?? false;
				ULSTraceLevel level = ULSTraceLevel.Unexpected;
				ULS.GetOverrideTraceLevel(ref level);
				object state = new Tuple<Guid, ULSTraceLevel, bool, SPContext>(item, level, item2, SPContext.Current);
				RegisterWebPartLoadTask(delegate
				{
					HttpAsyncCallback(state);
				});
				return;
			}
		}
		else
		{
			if (_xml == null)
			{
				if (FrameworkClassesToolPart.ShouldCreateDefaultMessage(this))
				{
					_partContent = FrameworkClassesToolPart.CreateDefaultMessage(this, Utility.BrowserIsIE(Context.Request.Browser) ? "XmlPartDefaultMessage" : "XmlPartDefaultMessageDL");
				}
				return;
			}
			_partContent = _xml;
		}
		if (_partContent != null && (_xslLink != null || _xsl != null))
		{
			TryToGetFileFromDatabase(GetFullURLPath(_xslLink), out _xslLinkContent);
			object state2 = SPContext.Current;
			RegisterWebPartLoadTask(delegate
			{
				ProcessXml(state2);
			});
		}
	}

	private void ProcessXml(object state)
	{
		Verify.ArgumentNotNullTag(2367702u, ULSCat.msoulscat_WSS_General, state, "state");
		try
		{
			if (_xslLinkContent == null)
			{
				if (_xslLink != null)
				{
					GetHttpWebResponse(ReplaceTokens(_xslLink), state as SPContext, out _xslLinkContent);
				}
				else
				{
					_xslLinkContent = _xsl;
				}
			}
			_partContent = ApplyXslt(ref _partContent, _xslLinkContent);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1622784u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Exception applying Xsl for XmlWebPart {0}. Exception {1}.", base.StorageKey, ex.ToString());
			_partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ApplyXSLTError")) + "</p>";
		}
	}

	private void HttpAsyncCallback(object state)
	{
		Verify.ArgumentNotNullTag(2367703u, ULSCat.msoulscat_WSS_General, state, "state");
		Tuple<Guid, ULSTraceLevel, bool, SPContext> tuple = state as Tuple<Guid, ULSTraceLevel, bool, SPContext>;
		Guid item = tuple.Item1;
		ULSTraceLevel item2 = tuple.Item2;
		bool item3 = tuple.Item3;
		SPContext item4 = tuple.Item4;
		using (new SPAsyncThreadDiagnosticsContext(item, item2, item3))
		{
			ULS.SendTraceTag(943287397u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "{0}", "ASYNC: Http Callback: UniqueID=" + UniqueID.ToString());
			if (HttpStatusCode.OK != GetHttpWebResponse(ReplaceTokens(_xmlLink), item4, out _partContent))
			{
				if (_xml == null)
				{
					_partContent = "<p class=\"UserGeneric\">" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("CannotRetrieveContent", WebPartPageResource.GetString("XmlLinkLiteral"))) + "</p>";
					return;
				}
				_partContent = _xml;
			}
			if (_partContent != null && (_xslLink != null || _xsl != null))
			{
				ProcessXml(item4);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string id)
	{
		string text = WebPartPageResource.GetString(id);
		if (text != null)
		{
			return text;
		}
		return id;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		bool flag = false;
		if (base.WebPartManager != null)
		{
			flag = base.WebPartManager.CustomizationMode;
		}
		if ((flag || Utility.CheckForCustomToolpane(Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
		{
			XmlToolpart xmlToolpart = new XmlToolpart();
			return new ToolPart[2] { xmlToolpart, webPartToolPart };
		}
		MessageToolPart messageToolPart = new MessageToolPart(WebPartPageResource.GetString("XmlToolPartCaption"), WebPartPageResource.GetString("XMLToolPartNoRights"));
		webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
		return new ToolPart[2] { messageToolPart, webPartToolPart };
	}

	private string ApplyXslt(ref string contents, string transform)
	{
		Verify.ArgumentNotNullTag(2367704u, ULSCat.msoulscat_WSS_General, contents, "contents");
		Verify.ArgumentNotNullTag(2367705u, ULSCat.msoulscat_WSS_General, transform, "transform");
		XslCompiledTransform xslCompiledTransform = LoadXslCompiledTransform(transform, (base.Web != null) ? base.Web.Url : null);
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(new StringReader(contents)))
		{
			xmlDocument.Load(reader);
		}
		XPathNavigator dataNavigator = xmlDocument.CreateNavigator();
		return DataFormWebPart.ApplyXslTransform(dataNavigator, xslCompiledTransform, null);
	}

	internal XslCompiledTransform LoadXslCompiledTransform(string xsl, string webUrl)
	{
		XslCompiledTransform result = null;
		BaseXsltInfo baseXsltInfo = DataFormWebPart.GetBaseXsltInfo(DataFormWebPart.s_EmptyStyleSheet, DataFormWebPart.s_EmptyStyleSheetHashKey);
		DeltaCompilationResult deltaCompilationResult = DataFormWebPart.GenerateCustomizedXsl(xsl, baseXsltInfo, webUrl);
		if (deltaCompilationResult != null)
		{
			STransform sTransform = baseXsltInfo.DeserializeCustomXsl(deltaCompilationResult._customXslBinary);
			result = sTransform.GetCompiledTransform();
		}
		return result;
	}
}
