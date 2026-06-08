using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002E16 RID: 11798
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class ClientSideWebPart : WebPart
	{
		// Token: 0x1700945D RID: 37981
		// (get) Token: 0x0601C8F9 RID: 116985 RVA: 0x009BFF39 File Offset: 0x009BE139
		// (set) Token: 0x0601C8FA RID: 116986 RVA: 0x009BFF41 File Offset: 0x009BE141
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebPartStorage(Storage.Shared)]
		public Guid ClientSideWebPartId
		{
			get
			{
				return this._clientSideWebPartId;
			}
			set
			{
				this._clientSideWebPartId = value;
			}
		}

		// Token: 0x1700945E RID: 37982
		// (get) Token: 0x0601C8FB RID: 116987 RVA: 0x009BFF4C File Offset: 0x009BE14C
		// (set) Token: 0x0601C8FC RID: 116988 RVA: 0x009BFF98 File Offset: 0x009BE198
		[WebPartStorage(Storage.Shared)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string ClientSideWebPartData
		{
			get
			{
				if (!this._clientSideWebPartDataProcessed)
				{
					bool flag = !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatServerLinkFixupOnClassicPagesDisabled);
					string text = this.ProcessWebPartData(this._clientSideWebPartData, this.Links, flag, true);
					this._clientSideWebPartData = text;
					this._clientSideWebPartDataProcessed = true;
				}
				return this._clientSideWebPartData;
			}
			set
			{
				this._clientSideWebPartData = value;
				this._clientSideWebPartDataProcessed = false;
			}
		}

		// Token: 0x1700945F RID: 37983
		// (get) Token: 0x0601C8FD RID: 116989 RVA: 0x009BFFA8 File Offset: 0x009BE1A8
		// (set) Token: 0x0601C8FE RID: 116990 RVA: 0x009BFFB0 File Offset: 0x009BE1B0
		[ManagedLink(Fixup = true)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public List<string> Links
		{
			get
			{
				return this._links;
			}
			set
			{
				this._links = value;
			}
		}

		// Token: 0x0601C8FF RID: 116991 RVA: 0x009BFFB9 File Offset: 0x009BE1B9
		public ClientSideWebPart()
		{
			if (!SPClientSideFrameworkFlights.IsWebPartsOnClassicPageEnabled())
			{
				throw new SPExperimentalFeatureException();
			}
			this.devCookie = new SPClientSideDevCookie();
		}

		// Token: 0x0601C900 RID: 116992 RVA: 0x009BFFE4 File Offset: 0x009BE1E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			this._isEditing = true;
			ClientSideToolPart clientSideToolPart = new ClientSideToolPart();
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			return new ToolPart[] { clientSideToolPart, webPartToolPart };
		}

		// Token: 0x0601C901 RID: 116993 RVA: 0x009C0104 File Offset: 0x009BE304
		protected override void Render(HtmlTextWriter writer)
		{
			uint num = TaggingUtilities.ReserveTag(18416345U);
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("ClientSideWebPartRender", TaggingUtilities.ReserveTag(9302675U), TaggingUtilities.ReserveTag(9302676U), TaggingUtilities.ReserveTag(9302677U), SPLogType.Engagement, null))
			{
				SPClientSideFrameworkReliabilityHelper.ExecuteInReliabilityMonitoredScope<SPClientSideFrameworkException>(delegate
				{
					this.GetClassicPageClientSideAppManifest();
					if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
					{
						this.RenderMandatoryResources(writer);
					}
					if (!ClientSideWebPart.IdRegex.IsMatch(this.ID))
					{
						throw new InvalidOperationException(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorInvalidIdFormat"), this.ID));
					}
					this.GetCSWPManifest(this._clientSideWebPartId);
					if (this._cswpManifest != null)
					{
						this.WriteCSWPHostHTMLBody(writer);
						return;
					}
					this.FormatLogAndRenderError(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestIsNull"), this.ClientSideWebPartId), writer);
				}, spreliabilityMonitor, num, delegate(Exception ex)
				{
					this.FormatLogAndRenderError(ex, writer);
				}, false);
			}
		}

		// Token: 0x17009460 RID: 37984
		// (get) Token: 0x0601C902 RID: 116994 RVA: 0x009C01AC File Offset: 0x009BE3AC
		private bool IsInEditMode
		{
			get
			{
				return this._isEditing && base.WebPartManager != null && base.WebPartManager.toolPane != null;
			}
		}

		// Token: 0x0601C903 RID: 116995 RVA: 0x009C01D4 File Offset: 0x009BE3D4
		internal void SetClientSideWebPartDataFromClient(string clientSideWebPartData)
		{
			ULS.SendTraceTag(21291796U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[ClientSideWebPart::SetClientSideWebPartDataFromClient] Setting client side web part data from client side toolpart postback. web part id = {0}", new object[] { this.ClientSideWebPartId });
			if (!string.IsNullOrWhiteSpace(clientSideWebPartData))
			{
				List<string> list = new List<string>();
				string text = this.ProcessWebPartData(clientSideWebPartData, list, true, false);
				if (!string.IsNullOrWhiteSpace(text))
				{
					this._clientSideWebPartData = text;
					this.Links = list;
					this._clientSideWebPartDataProcessed = true;
					ULS.SendTraceTag(21291797U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "[ClientSideWebPart::SetClientSideWebPartDataFromClient] Sucessfully updated the client side web part data. web part id = {0}", new object[] { this.ClientSideWebPartId });
				}
			}
		}

		// Token: 0x0601C904 RID: 116996 RVA: 0x009C026F File Offset: 0x009BE46F
		private string ProcessWebPartData(string inWebPartData, List<string> links, bool processLinksForFixup, bool reInstateLinks)
		{
			if (!string.IsNullOrWhiteSpace(inWebPartData) && inWebPartData.IndexOf("<div") == 0 && inWebPartData.IndexOf("data-sp-webpartdata") != -1)
			{
				return ClientSideWebPartHtmlDataProcessor.ProcessData(inWebPartData, links, processLinksForFixup, reInstateLinks);
			}
			return inWebPartData;
		}

		// Token: 0x0601C905 RID: 116997 RVA: 0x009C02A0 File Offset: 0x009BE4A0
		private void WriteCSWPHostHTMLBody(HtmlTextWriter writer)
		{
			writer.Write(string.Format("<div data-sp-cs-webpartid='{0}'>\r\n                <script>", this.ID));
			if (!this.IsFirstWebPartRendered)
			{
				if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClassicPageWebPartManifests))
				{
					writer.Write(SPClientSideJavaScriptGenerator.ClientSideWebPartsStaticData(this._cswpAppManifest, null));
				}
				this.IsFirstWebPartRendered = true;
			}
			bool flag = false;
			if (SPContext.Current != null && SPContext.Current.FormContext != null && SPContext.Current.FormContext.FormMode == SPControlMode.Edit)
			{
				flag = true;
			}
			writer.Write(SPClientSideJavaScriptGenerator.ClientSideWebPartsPerInstanceData(this._wpq, this.ID, this._cswpManifest, this.ClientSideWebPartData, this.IsInEditMode, flag, base.Version == 0, this.Links));
			writer.Write("</script>\r\n              </div>");
		}

		// Token: 0x17009461 RID: 37985
		// (get) Token: 0x0601C906 RID: 116998 RVA: 0x009C0360 File Offset: 0x009BE560
		// (set) Token: 0x0601C907 RID: 116999 RVA: 0x009C03A7 File Offset: 0x009BE5A7
		private bool IsFirstWebPartRendered
		{
			get
			{
				bool flag = false;
				if (HttpContext.Current != null && HttpContext.Current.Items.Contains("CSWPHostHtmlRendered"))
				{
					flag = (bool)HttpContext.Current.Items["CSWPHostHtmlRendered"];
				}
				return flag;
			}
			set
			{
				if (HttpContext.Current != null)
				{
					HttpContext.Current.Items["CSWPHostHtmlRendered"] = value;
				}
			}
		}

		// Token: 0x0601C908 RID: 117000 RVA: 0x009C03CC File Offset: 0x009BE5CC
		[Obsolete("Replaced with ClientSidePageGenerator.RenderScript()")]
		internal void RenderMandatoryResources(HtmlTextWriter writer)
		{
			string text = this.devCookie.ModuleLoaderPath;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = SPClientSideHtmlGenerator.GetModuleLoaderPath(CultureInfo.CurrentUICulture, false, null);
			}
			string text2 = string.Format("<script type='text/javascript' src='{0}'></script>", text);
			writer.Write(text2);
		}

		// Token: 0x0601C909 RID: 117001 RVA: 0x009C0410 File Offset: 0x009BE610
		private void GetClassicPageClientSideAppManifest()
		{
			if (this._cswpAppManifest == null)
			{
				this._cswpAppManifest = this.GetManifest<SPClientSideApplicationManifest>(SPWellKnownComponentIds.ClassicPagesComponentId, out this._cswpAppManifestJson);
				if (this._cswpAppManifest == null)
				{
					throw new SPClientSideFrameworkException(string.Format(WebPartPageResource.GetString("ClientsideWebPartErrorClassicPageAppManifestIsNull"), SPWellKnownComponentIds.ClassicPagesComponentId), SPClientSideFrameworkExceptionType.ClassicPageCSWPManifestNotFound, false);
				}
			}
		}

		// Token: 0x0601C90A RID: 117002 RVA: 0x009C0469 File Offset: 0x009BE669
		private void GetCSWPManifest(Guid id)
		{
			this._cswpManifest = this.GetManifest<SPClientSideWebPartManifest>(id, out this._cswpManifestJson);
		}

		// Token: 0x0601C90B RID: 117003 RVA: 0x009C0480 File Offset: 0x009BE680
		private TManifest GetManifest<TManifest>(Guid componentId, out string manifestJson) where TManifest : SPClientSideComponentManifest
		{
			SPClientSideComponentManifest spclientSideComponentManifest = null;
			manifestJson = null;
			CultureInfo currentUICulture = CultureInfo.CurrentUICulture;
			SPClientSideComponentQueryResult spclientSideComponentQueryResult = null;
			try
			{
				IClientSideComponentManifestReader clientSideComponentManifestReader;
				if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
				{
					clientSideComponentManifestReader = RacerUtility.Instantiate<IClientSideComponentManifestReader>("SPClientSideComponentManifestReader", "ClientSideWebPart.GetManifest");
				}
				else
				{
					clientSideComponentManifestReader = new SPClientSideComponentManifestReader();
				}
				spclientSideComponentQueryResult = clientSideComponentManifestReader.GetClientSideComponentQueryResult(componentId, null);
			}
			catch (Exception ex)
			{
				throw new SPClientSideFrameworkException(string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId), ex, false);
			}
			if (spclientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
			{
				bool flag = false;
				string text;
				SPClientSideFrameworkExceptionType spclientSideFrameworkExceptionType;
				switch (spclientSideComponentQueryResult.Status)
				{
				case SPClientSideQueryStatus.ErrorNotFound:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageCSWPManifestNotFound;
					flag = true;
					break;
				case SPClientSideQueryStatus.ErrorDisabled:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartComponentDisabled;
					flag = true;
					break;
				case SPClientSideQueryStatus.ErrorInvalidManifest:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestParsingFailed"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartManifestParsingFailed;
					break;
				case SPClientSideQueryStatus.ErrorCustomScriptDisabled:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartNoScriptEnabled;
					flag = true;
					break;
				case SPClientSideQueryStatus.ErrorFeatureNotEnabled:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartFeatureNotEnabled;
					flag = true;
					break;
				default:
					text = string.Format(WebPartPageResource.GetString("ClientSideWebPartErrorManifestNotFound"), this.ClientSideWebPartId);
					spclientSideFrameworkExceptionType = SPClientSideFrameworkExceptionType.ClassicPageWebPartUnknownError;
					break;
				}
				throw new SPClientSideFrameworkException(text, spclientSideFrameworkExceptionType, flag);
			}
			if (spclientSideComponentQueryResult.ManifestObject == null)
			{
				throw new SPClientSideFrameworkException(string.Format("Client side component manifest object for web part id {0} is null.", this.ClientSideWebPartId), SPClientSideFrameworkExceptionType.ClassicPageWebPartUnknownError, false);
			}
			if (spclientSideComponentQueryResult.ManifestObject.ComponentType == SPClientSideComponentType.Application)
			{
				spclientSideComponentManifest = LocalizedManifestHelper.GetLocalizedApplicationManifest(spclientSideComponentQueryResult.ManifestObject as SPClientSideApplicationManifest, currentUICulture, false);
			}
			else if (spclientSideComponentQueryResult.ManifestObject.ComponentType == SPClientSideComponentType.WebPart)
			{
				spclientSideComponentManifest = LocalizedManifestHelper.GetLocalizedWebPartManifest(spclientSideComponentQueryResult.ManifestObject as SPClientSideWebPartManifest, currentUICulture, false);
			}
			if (spclientSideComponentManifest != null)
			{
				manifestJson = JsonConvert.SerializeObject(spclientSideComponentManifest);
			}
			return spclientSideComponentManifest as TManifest;
		}

		// Token: 0x0601C90C RID: 117004 RVA: 0x009C06B8 File Offset: 0x009BE8B8
		private void FormatLogAndRenderError(Exception exception, HtmlTextWriter writer)
		{
			this.FormatLogAndRenderError(exception.ToString(), writer);
		}

		// Token: 0x0601C90D RID: 117005 RVA: 0x009C06C8 File Offset: 0x009BE8C8
		private void FormatLogAndRenderError(string error, HtmlTextWriter writer)
		{
			string @string = WebPartPageResource.GetString("ClientSideWebPartErrorFrameworkNotLoaded");
			string string2 = WebPartPageResource.GetString("ClientSideWebPartRenderError");
			string string3 = WebPartPageResource.GetString("ClientSideWebPartId");
			string string4 = WebPartPageResource.GetString("ClientSideWebPartManifest");
			string text = string.Format("{0}. {1}: [{2}], {3}: [{4}], {5}: [{6}]", new object[]
			{
				string2,
				string3,
				this.ClientSideWebPartId,
				string4,
				(!string.IsNullOrEmpty(this._cswpManifestJson)) ? SPHttpUtility.EcmaScriptStringLiteralEncode(this._cswpManifestJson) : "<NULL>",
				WebPartPageResource.GetString("WebPartErrorDetails"),
				error
			});
			ULS.SendTraceTag(9302678U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, text);
			writer.Write("<div data-sp-cs-webpartid='{0}'>\r\n                <script>\r\n                    (function cswp_{1}()\r\n                    {{\r\n                        if (typeof global !== 'undefined' && typeof global.moduleLoaderPromise !== 'undefined') {{\r\n                            global.moduleLoaderPromise.then(function(application) {{\r\n                                application.logClientSideWebPartLoadError('{0}', '{2}');\r\n                            }});\r\n                        }} else {{\r\n                            console.error('{2}');\r\n                            console.error('{3}');\r\n                        }}\r\n                      }})();\r\n                </script>\r\n            </div>", new object[]
			{
				this.ID,
				this._wpq,
				SPHttpUtility.EcmaScriptStringLiteralEncode(text),
				@string
			});
		}

		// Token: 0x04017CB9 RID: 97465
		private const string fabricLinks = "<link rel='stylesheet' type='text/css' href='https://appsforoffice.microsoft.com/fabric/2.0.1/fabric.min.css'>";

		// Token: 0x04017CBA RID: 97466
		private const string scriptLinks = "<script type='text/javascript' src='{0}'></script>";

		// Token: 0x04017CBB RID: 97467
		private const string CSWPHostHTMLBodyWrapperHeader = "<div data-sp-cs-webpartid='{0}'>\r\n                <script>";

		// Token: 0x04017CBC RID: 97468
		private const string CSWPHostHTMLBodyWrapperFooter = "</script>\r\n              </div>";

		// Token: 0x04017CBD RID: 97469
		private const string CSWPHostHTMLFailureBody = "<div data-sp-cs-webpartid='{0}'>\r\n                <script>\r\n                    (function cswp_{1}()\r\n                    {{\r\n                        if (typeof global !== 'undefined' && typeof global.moduleLoaderPromise !== 'undefined') {{\r\n                            global.moduleLoaderPromise.then(function(application) {{\r\n                                application.logClientSideWebPartLoadError('{0}', '{2}');\r\n                            }});\r\n                        }} else {{\r\n                            console.error('{2}');\r\n                            console.error('{3}');\r\n                        }}\r\n                      }})();\r\n                </script>\r\n            </div>";

		// Token: 0x04017CBE RID: 97470
		private const string CSWPRenderedContextKey = "CSWPHostHtmlRendered";

		// Token: 0x04017CBF RID: 97471
		private SPClientSideApplicationManifest _cswpAppManifest;

		// Token: 0x04017CC0 RID: 97472
		private string _cswpAppManifestJson;

		// Token: 0x04017CC1 RID: 97473
		private static Regex IdRegex = new Regex("^\\w+$", RegexOptions.Compiled);

		// Token: 0x04017CC2 RID: 97474
		private SPClientSideWebPartManifest _cswpManifest;

		// Token: 0x04017CC3 RID: 97475
		private string _cswpManifestJson;

		// Token: 0x04017CC4 RID: 97476
		private Guid _clientSideWebPartId;

		// Token: 0x04017CC5 RID: 97477
		private string _clientSideWebPartData;

		// Token: 0x04017CC6 RID: 97478
		private bool _clientSideWebPartDataProcessed;

		// Token: 0x04017CC7 RID: 97479
		private List<string> _links = new List<string>();

		// Token: 0x04017CC8 RID: 97480
		private bool _isEditing;

		// Token: 0x04017CC9 RID: 97481
		private SPClientSideDevCookie devCookie;
	}
}
