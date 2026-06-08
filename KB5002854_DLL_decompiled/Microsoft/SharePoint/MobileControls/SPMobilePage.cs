using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Mobile;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class SPMobilePage : MobilePage
{
	private MobileCapabilities m_capability;

	public MobileCapabilities Capability
	{
		get
		{
			if (m_capability == null)
			{
				m_capability = base.Request.Browser as MobileCapabilities;
			}
			return m_capability;
		}
	}

	public static string queryStrReturnUrl => SPGlobal.strReturnUrl;

	protected string strReturnUrl => SPGlobal.strReturnUrl;

	protected virtual SPBasePermissions RightsRequired => SPBasePermissions.ViewFormPages;

	public bool IsMicrosoftMobileExplorer(HttpCapabilitiesBase capabilities, string optionalArgument)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.Browser.Equals("Microsoft Mobile Explorer");
	}

	public bool IsHtml32(HttpCapabilitiesBase capabilities, string optionalArgument)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.PreferredRenderingType.Equals("html32");
	}

	public bool IsChtml10(HttpCapabilitiesBase capabilities, string optionalArgument)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.PreferredRenderingType.Equals("chtml10");
	}

	public bool IsXhtmlMp(HttpCapabilitiesBase capabilities, string optionalArgument)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.PreferredRenderingType.Equals("xhtml-mp");
	}

	private void IncrementSQMBrowserType()
	{
		if (Capability != null)
		{
			string browser = Capability.Browser;
			if (browser.Equals("Phone.com"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROPENWAVETOTALHITS);
			}
			else if (browser.Equals("i-mode"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERNETFRONTTOTALHITS);
			}
			else if (browser.Equals("Nokia"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERNOKIATOTALHITS);
			}
			else if (browser.Equals("J-Phone"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERJPHONETOTALHITS);
			}
			else if (browser.Equals("Opera"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROPERATOTALHITS);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROTHERTOTALHITS);
			}
		}
	}

	private void IncrementSQMMarkupLang()
	{
		if (Capability != null)
		{
			string preferredRenderingType = Capability.PreferredRenderingType;
			if (preferredRenderingType.Equals("html32"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALHTML);
			}
			else if (preferredRenderingType.Equals("chtml10"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALCHTML);
			}
			else if (preferredRenderingType.Equals("xhtml-mp"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALXHTML);
			}
			else if (preferredRenderingType.Equals("wml11"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALWML);
			}
			else
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALOTHER);
			}
		}
	}

	private void IncrementSQMViewListType(SPContext context)
	{
		if (context != null)
		{
			switch (context.List.BaseTemplate)
			{
			case SPListTemplateType.Announcements:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEANNOUNCEMENTSVIEWS);
				break;
			case SPListTemplateType.Events:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECALENDARVIEWS);
				break;
			case SPListTemplateType.Contacts:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECONTACTVIEWS);
				break;
			case SPListTemplateType.Links:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILELINKSVIEWS);
				break;
			case SPListTemplateType.Tasks:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILETASKSVIEWS);
				break;
			case SPListTemplateType.IssueTracking:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEISSUESVIEWS);
				break;
			case SPListTemplateType.DiscussionBoard:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDISCUSSIONVIEWS);
				break;
			case SPListTemplateType.DocumentLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDOCLIBVIEWS);
				break;
			case SPListTemplateType.PictureLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEPICLIBVIEWS);
				break;
			default:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEOTHERLISTVIEWS);
				break;
			}
		}
	}

	private void IncrementSQMEditListType(SPContext context)
	{
		if (context != null)
		{
			switch (context.List.BaseTemplate)
			{
			case SPListTemplateType.Announcements:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEANNOUNCEMENTSEDITS);
				break;
			case SPListTemplateType.Events:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECALENDAREDITS);
				break;
			case SPListTemplateType.Contacts:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECONTACTSEDITS);
				break;
			case SPListTemplateType.Links:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILELINKSEDITS);
				break;
			case SPListTemplateType.Tasks:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILETASKSEDITS);
				break;
			case SPListTemplateType.IssueTracking:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEISSUESEDITS);
				break;
			case SPListTemplateType.DiscussionBoard:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDISCUSSIONEDITS);
				break;
			case SPListTemplateType.DocumentLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDOCLIBEDITS);
				break;
			case SPListTemplateType.PictureLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEPICLIBEDITS);
				break;
			default:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEOTHERLISTEDITS);
				break;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (SPMobileUtility.ResponseCacheDisabled(Capability))
		{
			base.Response.CacheControl = "no-cache";
		}
		base.OnInit(e);
		SPContext context = SPContext.GetContext(Context);
		if (context == null || context.MobileContext == null)
		{
			return;
		}
		SPMobileContext mobileContext = context.MobileContext;
		if (string.IsNullOrEmpty(SPMobileUtility.GetErrorMessage(Context)) && (mobileContext.IsView || mobileContext.IsForm))
		{
			if (context.List == null)
			{
				throw new SPException(SPResource.GetString("ListGone"));
			}
			SPView sPView = null;
			if (mobileContext.ViewId != Guid.Empty)
			{
				if (mobileContext.View == null || !SPMobileUtility.IsValidViewForMobile(mobileContext.View))
				{
					throw new SPException(SPResource.GetString("MobileViewNotSupported"));
				}
				sPView = mobileContext.View;
			}
			else
			{
				sPView = SPMobileUtility.GetMobileViewFromList(context.List, context);
			}
			if (sPView == null || !sPView.MobileView)
			{
				throw new SPException(SPResource.GetString("MobileViewNotEnabled"));
			}
		}
		UpdateSqmDatapoints(context);
		mobileContext.RefreshCachedLists(context.Web);
		if (RightsRequired != SPBasePermissions.EmptyMask)
		{
			context.Web.CheckPermissions(RightsRequired);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		if (SPControl.GetContextWeb(Context) == null)
		{
			SPUtilityInternal.Send404(Context);
			return;
		}
		Control control = SPMobileUtility.FindControl("SharePointMobileStyleSheet", this);
		if (control is StyleSheet styleSheet)
		{
			styleSheet.ReferencePath = SPMobileUtility.DefaultStyleSheetTemplatePath;
		}
		foreach (Form form in base.Forms)
		{
			if (form.Adapter is ISPMobileHead iSPMobileHead)
			{
				iSPMobileHead.AddHeadElementMarkup("<meta name=\"viewport\" content=\"width=device-width\">");
				if (SPMobileUtility.TelephoneNumberDetectionDisabled(Capability))
				{
					iSPMobileHead.AddHeadElementMarkup("<meta name=\"format-detection\" content=\"telephone=no\">");
				}
			}
		}
	}

	private void UpdateSqmDatapoints(SPContext context)
	{
		if (context != null && context.MobileContext != null && !base.IsPostBack)
		{
			switch (context.MobileContext.PageType)
			{
			case PAGETYPE.PAGE_VIEW:
				IncrementSQMViewListType(context);
				break;
			case PAGETYPE.PAGE_EDITFORM:
				IncrementSQMEditListType(context);
				break;
			default:
				IncrementSQMMarkupLang();
				IncrementSQMBrowserType();
				break;
			case PAGETYPE.PAGE_DISPLAYFORM:
			case PAGETYPE.PAGE_NEWFORM:
				break;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnError(EventArgs e)
	{
		Exception lastError = base.Server.GetLastError();
		if (lastError == null)
		{
			return;
		}
		HandleAccessDenied(lastError);
		base.Server.ClearError();
		Context.ClearError();
		string errorMessage = SPMobileUtility.GetErrorMessage(Context);
		if (string.IsNullOrEmpty(errorMessage))
		{
			string text = lastError.Message;
			if (lastError is FileNotFoundException || lastError is DirectoryNotFoundException)
			{
				text = SPResource.GetString("FileNotFound");
			}
			SPMobileUtility.SetErrorMessage(Context, text);
			try
			{
				base.Response.Clear();
				base.Server.Transfer("mblerror.aspx");
				return;
			}
			catch (HttpException)
			{
				base.Response.Clear();
				SPHttpUtility.HtmlEncode(text, base.Response.Output);
				Context.ApplicationInstance.CompleteRequest();
				return;
			}
		}
		base.Response.Clear();
		SPHttpUtility.HtmlEncode(errorMessage, base.Response.Output);
		Context.ApplicationInstance.CompleteRequest();
	}

	private void HandleAccessDenied(Exception ex)
	{
		if (ex is COMException { ErrorCode: -2147024891 })
		{
			SPUtility.HandleAccessDenied(ex);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		string text = "__REQUESTDIGEST";
		if (base.HiddenVariables.Contains(text))
		{
			StringBuilder stringBuilder = new StringBuilder();
			HtmlTextWriter writer = base.Adapter.CreateTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			base.Render(writer);
			string oldValue = MobilePage.HiddenVariablePrefix + text;
			string newValue = text;
			stringBuilder.Replace(oldValue, newValue);
			output.Write(stringBuilder.ToString());
		}
		else
		{
			base.Render(output);
		}
	}
}
