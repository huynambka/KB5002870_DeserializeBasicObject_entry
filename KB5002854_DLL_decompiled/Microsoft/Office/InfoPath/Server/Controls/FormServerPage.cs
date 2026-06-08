using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Dialogs;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FormServerPage : Page, IRequiresCultureInfo, IXmlFormViewHost, IRequestResources
{
	private HtmlForm _hostingForm;

	private XmlFormView _formControl;

	private RichXmlFormViewer _richFormControl;

	protected XmlFormView FormControl
	{
		get
		{
			return _formControl;
		}
		set
		{
			_formControl = value;
		}
	}

	protected HtmlForm HostingForm
	{
		get
		{
			return _hostingForm;
		}
		set
		{
			_hostingForm = value;
		}
	}

	internal RichXmlFormViewer RichFormControl
	{
		get
		{
			return _richFormControl;
		}
		set
		{
			_richFormControl = value;
		}
	}

	public bool RequiresCultureInfo
	{
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		get
		{
			return true;
		}
	}

	public RequestResources RequestResources => (RequestResources)4;

	public Guid RequestViewGuid => Guid.Empty;

	private void Initialize()
	{
		FormServerPageQueryParameters formServerPageQueryParameters;
		try
		{
			formServerPageQueryParameters = new FormServerPageQueryParameters(Context.Request);
		}
		catch (InfoPathFatalException)
		{
			throw;
		}
		catch (InfoPathLocalizedException ex2)
		{
			ex2.BypassWatson = true;
			if (!FormControl.SetEditingError(ex2))
			{
				throw;
			}
			return;
		}
		if ((base.Request.Browser.IsMobileDevice && formServerPageQueryParameters.OpenIn != OpenIn.Browser) || formServerPageQueryParameters.OpenIn == OpenIn.Mobile)
		{
			SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(val.Url);
			stringBuilder.Append("/");
			stringBuilder.Append(SPUtility.GetLayoutsFolder(val));
			stringBuilder.Append("/Mobile/MobileFormServer.aspx");
			Dictionary<string, string> dictionary = formServerPageQueryParameters.BuildQueryParameterCollection();
			if (dictionary.Count > 0)
			{
				stringBuilder.Append("?");
				bool flag = true;
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(item.Key));
					stringBuilder.Append("=");
					stringBuilder.Append(HttpEncodingUtility.UrlPathEncode(item.Value));
				}
			}
			FormControl.DisableControl();
			SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)98, Context);
		}
		else
		{
			GlobalStorage.SetItem(GlobalItems.IsConversionInProgress, value: false);
			FormControl.NewEditingSession += NewEditingSession;
			SPWeb val2 = SiteAndWebCache.Fetch().EnsureRequestWeb();
			if (!Page.IsCallback && !string.IsNullOrEmpty(val2.Url) && val2.UIVersion >= 4)
			{
				Context.Response.Write("<!DOCTYPE html PUBLIC '-//W3C//DTD XHTML 1.0 Strict//EN' 'http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd'>");
			}
			FormControl.RenderWaitUI += RenderWaitUI;
			FormControl.QueryParameters = formServerPageQueryParameters;
			FormControl.DataBind();
		}
	}

	private Document NewEditingSession(SPSite contextSite, FormServerPageQueryParameters queryParameters, bool isFormServerProperlyConfigured, out bool renderSessionsStateError)
	{
		Document document = null;
		renderSessionsStateError = false;
		EnsureChildControls();
		using (RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.FormLoad, queryParameters.XsnLocation))
		{
			FormInvocation formInvocation = new FormInvocation();
			string absoluteLocation2;
			DocumentMetaInformation documentMetaInformation;
			SolutionMetaInformation solutionMetaInformation;
			InfoPathException error;
			bool isClientOnlyCrossServer;
			if (FormInvocation.IsExemptUserAgent(Context.Request.UserAgent))
			{
				string absoluteLocation = null;
				SiteAndWebCache.TryCreateAbsoluteUrl(contextSite, queryParameters.XmlLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation);
				SiteAndWebCache.TryCreateAbsoluteUrl(contextSite, queryParameters.XsnLocation, SiteAndWebCache.UrlSyntaxType.PrefixSyntax, out absoluteLocation2);
				RedirectToContentStream(queryParameters, absoluteLocation2, absoluteLocation);
			}
			else if (!formInvocation.TryFetchMetaInformation(contextSite, queryParameters.XmlLocation, queryParameters.XsnLocation, queryParameters.SaveLocation, null, out documentMetaInformation, out solutionMetaInformation, out absoluteLocation2, out error, out isClientOnlyCrossServer))
			{
				error.BypassWatson = true;
				InitializeRenderErrorMessage(error);
			}
			else
			{
				FormInvocation.OpenAction openAction = FormInvocation.OpenAction.ErrorMessage;
				if (Context.Request.Form["DetectInfoPath"] == "1" && !isClientOnlyCrossServer)
				{
					InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSINVOCOPENINFAILSP1);
					openAction = FormInvocation.OpenAction.FallbackToBrowserRendering;
				}
				else if (!isClientOnlyCrossServer)
				{
					openAction = formInvocation.DetectOpenAction(Context, queryParameters, solutionMetaInformation, out error);
				}
				if (!isClientOnlyCrossServer && openAction == FormInvocation.OpenAction.FallbackToBrowserRendering)
				{
					openAction = formInvocation.DetectOpenActionForFallbackToBrowserRendering(Context, queryParameters, solutionMetaInformation, out error);
				}
				if (isClientOnlyCrossServer)
				{
					openAction = FormInvocation.OpenAction.RedirectToContentStream;
				}
				switch (openAction)
				{
				case FormInvocation.OpenAction.ErrorMessage:
					InitializeRenderErrorMessage(error);
					break;
				case FormInvocation.OpenAction.RenderInline:
					if (!isFormServerProperlyConfigured)
					{
						renderSessionsStateError = true;
						return null;
					}
					document = InitializeRenderInLine(solutionMetaInformation, documentMetaInformation, absoluteLocation2);
					break;
				case FormInvocation.OpenAction.RenderClientDetection:
					InitializeRenderClientDetection(contextSite, documentMetaInformation, absoluteLocation2, queryParameters);
					break;
				case FormInvocation.OpenAction.RedirectToContentStream:
				{
					string absoluteDocumentLocation = null;
					if (documentMetaInformation != null)
					{
						absoluteDocumentLocation = documentMetaInformation.AbsoluteDocumentLocation;
					}
					RedirectToContentStream(queryParameters, absoluteLocation2, absoluteDocumentLocation);
					break;
				}
				}
			}
			if (document != null && document.Solution != null)
			{
				roundTripTimeMonitoredScope.Solution = document.Solution;
			}
		}
		return document;
	}

	private void RedirectToContentStream(FormServerPageQueryParameters queryParameters, string absoluteSolutionLocation, string absoluteDocumentLocation)
	{
		RichFormControl.Visible = false;
		string text = queryParameters.ConstructRedirectUrl(absoluteSolutionLocation, absoluteDocumentLocation);
		if (string.IsNullOrEmpty(text))
		{
			FormControl.Visible = true;
			InitializeRenderErrorMessage(new InfoPathLocalizedException(FormInvocation.NotifyCantFindXsn()));
			return;
		}
		bool flag = false;
		FormControl.DisableControl();
		if (Uri.TryCreate(text, UriKind.Absolute, out var result) && HttpContext.Current != null && HttpContext.Current.Request != null && SPAlternateUrl.ContextUri != null && SiteAndWebCache.ValidateDomainCompatibility(SPAlternateUrl.ContextUri, result))
		{
			flag = SPUtility.Redirect(text, (SPRedirectFlags)96, Context);
		}
		if (!flag)
		{
			InitializeRenderErrorMessage(new InfoPathLocalizedException(InfoPathResourceManager.Ids.FormInvocationCrossSiteCollectionError, text));
		}
	}

	private void InitializeRenderErrorMessage(InfoPathException error)
	{
		if (RichFormControl != null)
		{
			RichFormControl.Visible = false;
		}
		FormControl.Visible = true;
		error.BypassWatson = true;
		if (!FormControl.SetEditingError(error))
		{
			throw error;
		}
	}

	private Document InitializeRenderInLine(SolutionMetaInformation solutionMetaInformation, DocumentMetaInformation documentMetaInformation, string absoluteSolutionLocation)
	{
		if (RichFormControl != null)
		{
			RichFormControl.Visible = false;
		}
		FormControl.Visible = true;
		FormControl.DataBindInternal(solutionMetaInformation, documentMetaInformation, absoluteSolutionLocation, hasCloseHandler: false, out var document);
		return document;
	}

	private void InitializeRenderClientDetection(SPSite contextSite, DocumentMetaInformation documentMetaInformation, string absoluteSolutionLocation, FormServerPageQueryParameters queryParameters)
	{
		string xmlLocation = string.Empty;
		string xsnLocation = string.Empty;
		string empty = string.Empty;
		string sourceLocation = string.Empty;
		FormControl.DisableControl();
		RichFormControl.Visible = true;
		if (!string.IsNullOrEmpty(queryParameters.XmlLocation) && documentMetaInformation != null)
		{
			xmlLocation = documentMetaInformation.AbsoluteDocumentLocation;
		}
		if (!string.IsNullOrEmpty(queryParameters.XsnLocation))
		{
			xsnLocation = absoluteSolutionLocation;
		}
		empty = (string.IsNullOrEmpty(queryParameters.SaveLocation) ? contextSite.Url : queryParameters.SaveLocation);
		if (!string.IsNullOrEmpty(queryParameters.Source))
		{
			sourceLocation = queryParameters.Source;
		}
		RichFormControl.EnableEditing(xmlLocation, xsnLocation, empty, sourceLocation);
	}

	private void RenderWaitUI(SPSite contextSite, string pageLanguage, string pageTitle)
	{
		Context.Response.Write(BaseDialog.BuildWaitUIDialog(pageLanguage, pageTitle));
		try
		{
			Context.Response.Flush();
		}
		catch (HttpException ex)
		{
			if (Context.Response.IsClientConnected)
			{
				ULS.SendExceptionTag(1831874870u, ULSCat.msoulscat_formservices_runtime, ex, "HttpException when rendering Form Loading UI");
			}
		}
	}

	protected override void OnInit(EventArgs e)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874871u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage OnInit Enter: {0}", Context.Request.Url.ToString());
		}
		if (!FormServer.IsPremium)
		{
			throw new UnsupportedFeatureException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.AdminOMErrorRequiresPremium));
		}
		Initialize();
		if (!SPKillSwitch.IsActivated(XmlFormView.InfoPathTelemetryKillSwitch, "7/25/2017", "Log telemetry for rendering InfoPath server pages"))
		{
			Microsoft.SharePoint.Utilities.SPReliabilityMonitorBase.WriteStartTag(TaggingUtilities.ReserveTag(23978263u), "InfoPath form server page render", null, default(Guid), (SPLogType)0);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874872u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage OnInit Leave: {0}", Context.Request.Url.ToString());
		}
	}

	protected override void OnUnload(EventArgs e)
	{
		using (new GlobalStorageContext("FormControl"))
		{
			GlobalStorage.RemoveAll();
		}
	}

	protected override void CreateChildControls()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874873u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage CreateChildControls Enter: {0}", Context.Request.Url.ToString());
		}
		base.CreateChildControls();
		if (HostingForm != null)
		{
			_richFormControl = new RichXmlFormViewer();
			HostingForm.Controls.Add(_richFormControl);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874913u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage CreateChildControls Leave: {0}", Context.Request.Url.ToString());
		}
	}

	public override void ProcessRequest(HttpContext context)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874914u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage BeginProcessRequest: {0}", Context.Request.Url.ToString());
		}
		base.ProcessRequest(context);
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831874915u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "FormServerPage EndProcessRequest: {0}", Context.Request.Url.ToString());
		}
	}
}
