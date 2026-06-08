using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ClientSideWebPart : WebPart
{
	private const string fabricLinks = "<link rel='stylesheet' type='text/css' href='https://appsforoffice.microsoft.com/fabric/2.0.1/fabric.min.css'>";

	private const string scriptLinks = "<script type='text/javascript' src='{0}'></script>";

	private const string CSWPHostHTMLBodyWrapperHeader = "<div data-sp-cs-webpartid='{0}'>\r\n                <script>";

	private const string CSWPHostHTMLBodyWrapperFooter = "</script>\r\n              </div>";

	private const string CSWPHostHTMLFailureBody = "<div data-sp-cs-webpartid='{0}'>\r\n                <script>\r\n                    (function cswp_{1}()\r\n                    {{\r\n                        if (typeof global !== 'undefined' && typeof global.moduleLoaderPromise !== 'undefined') {{\r\n                            global.moduleLoaderPromise.then(function(application) {{\r\n                                application.logClientSideWebPartLoadError('{0}', '{2}');\r\n                            }});\r\n                        }} else {{\r\n                            console.error('{2}');\r\n                            console.error('{3}');\r\n                        }}\r\n                      }})();\r\n                </script>\r\n            </div>";

	private const string CSWPRenderedContextKey = "CSWPHostHtmlRendered";

	private SPClientSideApplicationManifest _cswpAppManifest;

	private string _cswpAppManifestJson;

	private static Regex IdRegex = new Regex("^\\w+$", RegexOptions.Compiled);

	private SPClientSideWebPartManifest _cswpManifest;

	private string _cswpManifestJson;

	private Guid _clientSideWebPartId;

	private string _clientSideWebPartData;

	private bool _clientSideWebPartDataProcessed;

	private List<string> _links = new List<string>();

	private bool _isEditing;

	private SPClientSideDevCookie devCookie;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public Guid ClientSideWebPartId
	{
		get
		{
			return _clientSideWebPartId;
		}
		set
		{
			_clientSideWebPartId = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	[WebPartStorage(Storage.Shared)]
	public string ClientSideWebPartData
	{
		get
		{
			if (!_clientSideWebPartDataProcessed)
			{
				bool processLinksForFixup = !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatServerLinkFixupOnClassicPagesDisabled);
				string clientSideWebPartData = ProcessWebPartData(_clientSideWebPartData, Links, processLinksForFixup, reInstateLinks: true);
				_clientSideWebPartData = clientSideWebPartData;
				_clientSideWebPartDataProcessed = true;
			}
			return _clientSideWebPartData;
		}
		set
		{
			_clientSideWebPartData = value;
			_clientSideWebPartDataProcessed = false;
		}
	}

	[ManagedLink(Fixup = true)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public List<string> Links
	{
		get
		{
			return _links;
		}
		set
		{
			_links = value;
		}
	}

	private bool IsInEditMode
	{
		get
		{
			if (_isEditing && base.WebPartManager != null)
			{
				return base.WebPartManager.toolPane != null;
			}
			return false;
		}
	}

	private bool IsFirstWebPartRendered
	{
		get
		{
			bool result = false;
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains("CSWPHostHtmlRendered"))
			{
				result = (bool)HttpContext.Current.Items["CSWPHostHtmlRendered"];
			}
			return result;
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["CSWPHostHtmlRendered"] = value;
			}
		}
	}

	public ClientSideWebPart()
	{
		if (!SPClientSideFrameworkFlights.IsWebPartsOnClassicPageEnabled())
		{
			throw new SPExperimentalFeatureException();
		}
		devCookie = new SPClientSideDevCookie();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		_isEditing = true;
		ClientSideToolPart clientSideToolPart = new ClientSideToolPart();
		WebPartToolPart webPartToolPart = new WebPartToolPart();
		return new ToolPart[2] { clientSideToolPart, webPartToolPart };
	}

	protected override void Render(HtmlTextWriter writer)
	{
		uint expectedFailureTag = TaggingUtilities.ReserveTag(18416345u);
		using SPReliabilityMonitor monitor = new SPReliabilityMonitor("ClientSideWebPartRender", TaggingUtilities.ReserveTag(9302675u), TaggingUtilities.ReserveTag(9302676u), TaggingUtilities.ReserveTag(9302677u));
		SPClientSideFrameworkReliabilityHelper.ExecuteInReliabilityMonitoredScope<SPClientSideFrameworkException>(delegate
		{
			GetClassicPageClientSideAppManifest();
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
			{
				RenderMandatoryResources(writer);
			}
			if (!IdRegex.IsMatch(ID))
			{
				throw new InvalidOperationException(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorInvalidIdFormat"), ID));
			}
			GetCSWPManifest(_clientSideWebPartId);
			if (_cswpManifest != null)
			{
				WriteCSWPHostHTMLBody(writer);
			}
			else
			{
				FormatLogAndRenderError(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestIsNull"), ClientSideWebPartId), writer);
			}
		}, monitor, expectedFailureTag, delegate(Exception ex)
		{
			FormatLogAndRenderError(ex, writer);
		}, reThrow: false);
	}

	internal void SetClientSideWebPartDataFromClient(string clientSideWebPartData)
	{
		ULS.SendTraceTag(21291796u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[ClientSideWebPart::SetClientSideWebPartDataFromClient] Setting client side web part data from client side toolpart postback. web part id = {0}", ClientSideWebPartId);
		if (!string.IsNullOrWhiteSpace(clientSideWebPartData))
		{
			List<string> links = new List<string>();
			string text = ProcessWebPartData(clientSideWebPartData, links, processLinksForFixup: true, reInstateLinks: false);
			if (!string.IsNullOrWhiteSpace(text))
			{
				_clientSideWebPartData = text;
				Links = links;
				_clientSideWebPartDataProcessed = true;
				ULS.SendTraceTag(21291797u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[ClientSideWebPart::SetClientSideWebPartDataFromClient] Sucessfully updated the client side web part data. web part id = {0}", ClientSideWebPartId);
			}
		}
	}

	private string ProcessWebPartData(string inWebPartData, List<string> links, bool processLinksForFixup, bool reInstateLinks)
	{
		if (!string.IsNullOrWhiteSpace(inWebPartData) && inWebPartData.IndexOf("<div") == 0 && inWebPartData.IndexOf("data-sp-webpartdata") != -1)
		{
			return ClientSideWebPartHtmlDataProcessor.ProcessData(inWebPartData, links, processLinksForFixup, reInstateLinks);
		}
		return inWebPartData;
	}

	private void WriteCSWPHostHTMLBody(HtmlTextWriter writer)
	{
		writer.Write($"<div data-sp-cs-webpartid='{ID}'>\r\n                <script>");
		if (!IsFirstWebPartRendered)
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
			{
				writer.Write(SPClientSideJavaScriptGenerator.ClientSideWebPartsStaticData(_cswpAppManifest));
			}
			IsFirstWebPartRendered = true;
		}
		bool isPageEditing = false;
		if (SPContext.Current != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode == SPControlMode.Edit)
		{
			isPageEditing = true;
		}
		writer.Write(SPClientSideJavaScriptGenerator.ClientSideWebPartsPerInstanceData(_wpq, ID, _cswpManifest, ClientSideWebPartData, IsInEditMode, isPageEditing, base.Version == 0, Links));
		writer.Write("</script>\r\n              </div>");
	}

	[Obsolete("Replaced with ClientSidePageGenerator.RenderScript()")]
	internal void RenderMandatoryResources(HtmlTextWriter writer)
	{
		string moduleLoaderPath = devCookie.ModuleLoaderPath;
		if (string.IsNullOrWhiteSpace(moduleLoaderPath))
		{
			moduleLoaderPath = SPClientSideHtmlGenerator.GetModuleLoaderPath(CultureInfo.CurrentUICulture, useDebugScript: false);
		}
		string value = $"<script type='text/javascript' src='{moduleLoaderPath}'></script>";
		writer.Write(value);
	}

	private void GetClassicPageClientSideAppManifest()
	{
		if (_cswpAppManifest == null)
		{
			_cswpAppManifest = GetManifest<SPClientSideApplicationManifest>(SPWellKnownComponentIds.ClassicPagesComponentId, out _cswpAppManifestJson);
			if (_cswpAppManifest == null)
			{
				throw new SPClientSideFrameworkException(string.Format(WebPartPageResource.GetString("ClientsideWebPartErrorClassicPageAppManifestIsNull"), SPWellKnownComponentIds.ClassicPagesComponentId), SPClientSideFrameworkExceptionType.ClassicPageCSWPManifestNotFound);
			}
		}
	}

	private void GetCSWPManifest(Guid id)
	{
		_cswpManifest = GetManifest<SPClientSideWebPartManifest>(id, out _cswpManifestJson);
	}

	private TManifest GetManifest<TManifest>(Guid componentId, out string manifestJson) where TManifest : SPClientSideComponentManifest
	{
		SPClientSideComponentManifest sPClientSideComponentManifest = null;
		manifestJson = null;
		CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
		SPClientSideComponentQueryResult sPClientSideComponentQueryResult = null;
		try
		{
			IClientSideComponentManifestReader clientSideComponentManifestReader = null;
			clientSideComponentManifestReader = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestReader() : RacerUtility.Instantiate<IClientSideComponentManifestReader>("SPClientSideComponentManifestReader", "ClientSideWebPart.GetManifest"));
			sPClientSideComponentQueryResult = clientSideComponentManifestReader.GetClientSideComponentQueryResult(componentId);
		}
		catch (Exception innerEx)
		{
			throw new SPClientSideFrameworkException(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId), innerEx);
		}
		if (sPClientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
		{
			bool isExpectedFailure = false;
			string exceptionData;
			SPClientSideFrameworkExceptionType exceptionType;
			switch (sPClientSideComponentQueryResult.Status)
			{
			case SPClientSideQueryStatus.ErrorNotFound:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageCSWPManifestNotFound;
				isExpectedFailure = true;
				break;
			case SPClientSideQueryStatus.ErrorDisabled:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartComponentDisabled;
				isExpectedFailure = true;
				break;
			case SPClientSideQueryStatus.ErrorInvalidManifest:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestParsingFailed"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartManifestParsingFailed;
				break;
			case SPClientSideQueryStatus.ErrorCustomScriptDisabled:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartNoScriptEnabled;
				isExpectedFailure = true;
				break;
			case SPClientSideQueryStatus.ErrorFeatureNotEnabled:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartFeatureNotEnabled;
				isExpectedFailure = true;
				break;
			default:
				exceptionData = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), ClientSideWebPartId);
				exceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartUnknownError;
				break;
			}
			throw new SPClientSideFrameworkException(exceptionData, exceptionType, isExpectedFailure);
		}
		if (sPClientSideComponentQueryResult.ManifestObject == null)
		{
			throw new SPClientSideFrameworkException($"Client side component manifest object for web part id {ClientSideWebPartId} is null.", SPClientSideFrameworkExceptionType.ClassicPageWebPartUnknownError);
		}
		if (sPClientSideComponentQueryResult.ManifestObject.ComponentType == SPClientSideComponentType.Application)
		{
			sPClientSideComponentManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(sPClientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentUICulture, useDebugScript: false);
		}
		else if (sPClientSideComponentQueryResult.ManifestObject.ComponentType == SPClientSideComponentType.WebPart)
		{
			sPClientSideComponentManifest = LocalizedManifestHelper.GetLocalizedWebPartManifest(sPClientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest, currentUICulture, useDebugScript: false);
		}
		if (sPClientSideComponentManifest != null)
		{
			manifestJson = JsonConvert.SerializeObject((object)sPClientSideComponentManifest);
		}
		return sPClientSideComponentManifest as TManifest;
	}

	private void FormatLogAndRenderError(Exception exception, HtmlTextWriter writer)
	{
		FormatLogAndRenderError(exception.ToString(), writer);
	}

	private void FormatLogAndRenderError(string error, HtmlTextWriter writer)
	{
		string text = WebPartPageResource.GetString("ClientSideWebPartErrorFrameworkNotLoaded");
		string text2 = WebPartPageResource.GetString("ClientSideWebPartRenderError");
		string text3 = WebPartPageResource.GetString("ClientSideWebPartId");
		string text4 = WebPartPageResource.GetString("ClientSideWebPartManifest");
		string text5 = string.Format("{0}. {1}: [{2}], {3}: [{4}], {5}: [{6}]", text2, text3, ClientSideWebPartId, text4, (!string.IsNullOrEmpty(_cswpManifestJson)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(_cswpManifestJson) : "<NULL>", WebPartPageResource.GetString("WebPartErrorDetails"), error);
		ULS.SendTraceTag(9302678u, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, text5);
		writer.Write("<div data-sp-cs-webpartid='{0}'>\r\n                <script>\r\n                    (function cswp_{1}()\r\n                    {{\r\n                        if (typeof global !== 'undefined' && typeof global.moduleLoaderPromise !== 'undefined') {{\r\n                            global.moduleLoaderPromise.then(function(application) {{\r\n                                application.logClientSideWebPartLoadError('{0}', '{2}');\r\n                            }});\r\n                        }} else {{\r\n                            console.error('{2}');\r\n                            console.error('{3}');\r\n                        }}\r\n                      }})();\r\n                </script>\r\n            </div>", ID, _wpq, SPHttpUtility.EcmaScriptStringLiteralEncode(text5), text);
	}
}
