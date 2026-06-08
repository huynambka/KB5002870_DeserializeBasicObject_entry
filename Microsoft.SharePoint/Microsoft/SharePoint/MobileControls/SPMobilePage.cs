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

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200264D RID: 9805
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SPMobilePage : MobilePage
	{
		// Token: 0x170072B9 RID: 29369
		// (get) Token: 0x06017C97 RID: 97431 RVA: 0x009055E8 File Offset: 0x009037E8
		public MobileCapabilities Capability
		{
			get
			{
				if (this.m_capability == null)
				{
					this.m_capability = base.Request.Browser as MobileCapabilities;
				}
				return this.m_capability;
			}
		}

		// Token: 0x170072BA RID: 29370
		// (get) Token: 0x06017C98 RID: 97432 RVA: 0x0090560E File Offset: 0x0090380E
		public static string queryStrReturnUrl
		{
			get
			{
				return SPGlobal.strReturnUrl;
			}
		}

		// Token: 0x170072BB RID: 29371
		// (get) Token: 0x06017C99 RID: 97433 RVA: 0x00905615 File Offset: 0x00903815
		protected string strReturnUrl
		{
			get
			{
				return SPGlobal.strReturnUrl;
			}
		}

		// Token: 0x06017C9A RID: 97434 RVA: 0x0090561C File Offset: 0x0090381C
		public bool IsMicrosoftMobileExplorer(HttpCapabilitiesBase capabilities, string optionalArgument)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.Browser.Equals("Microsoft Mobile Explorer");
		}

		// Token: 0x06017C9B RID: 97435 RVA: 0x0090563C File Offset: 0x0090383C
		public bool IsHtml32(HttpCapabilitiesBase capabilities, string optionalArgument)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.PreferredRenderingType.Equals("html32");
		}

		// Token: 0x06017C9C RID: 97436 RVA: 0x0090565C File Offset: 0x0090385C
		public bool IsChtml10(HttpCapabilitiesBase capabilities, string optionalArgument)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.PreferredRenderingType.Equals("chtml10");
		}

		// Token: 0x06017C9D RID: 97437 RVA: 0x0090567C File Offset: 0x0090387C
		public bool IsXhtmlMp(HttpCapabilitiesBase capabilities, string optionalArgument)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.PreferredRenderingType.Equals("xhtml-mp");
		}

		// Token: 0x06017C9E RID: 97438 RVA: 0x0090569C File Offset: 0x0090389C
		private void IncrementSQMBrowserType()
		{
			if (this.Capability == null)
			{
				return;
			}
			string browser = this.Capability.Browser;
			if (browser.Equals("Phone.com"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROPENWAVETOTALHITS);
				return;
			}
			if (browser.Equals("i-mode"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERNETFRONTTOTALHITS);
				return;
			}
			if (browser.Equals("Nokia"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERNOKIATOTALHITS);
				return;
			}
			if (browser.Equals("J-Phone"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSERJPHONETOTALHITS);
				return;
			}
			if (browser.Equals("Opera"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROPERATOTALHITS);
				return;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_MOBILEBROWSEROTHERTOTALHITS);
		}

		// Token: 0x06017C9F RID: 97439 RVA: 0x00905740 File Offset: 0x00903940
		private void IncrementSQMMarkupLang()
		{
			if (this.Capability == null)
			{
				return;
			}
			string preferredRenderingType = this.Capability.PreferredRenderingType;
			if (preferredRenderingType.Equals("html32"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALHTML);
				return;
			}
			if (preferredRenderingType.Equals("chtml10"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALCHTML);
				return;
			}
			if (preferredRenderingType.Equals("xhtml-mp"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALXHTML);
				return;
			}
			if (preferredRenderingType.Equals("wml11"))
			{
				SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALWML);
				return;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_MOBILEMARKUPTOTALOTHER);
		}

		// Token: 0x06017CA0 RID: 97440 RVA: 0x009057CC File Offset: 0x009039CC
		private void IncrementSQMViewListType(SPContext context)
		{
			if (context == null)
			{
				return;
			}
			SPListTemplateType baseTemplate = context.List.BaseTemplate;
			switch (baseTemplate)
			{
			case SPListTemplateType.DocumentLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDOCLIBVIEWS);
				return;
			case SPListTemplateType.Survey:
				break;
			case SPListTemplateType.Links:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILELINKSVIEWS);
				return;
			case SPListTemplateType.Announcements:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEANNOUNCEMENTSVIEWS);
				return;
			case SPListTemplateType.Contacts:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECONTACTVIEWS);
				return;
			case SPListTemplateType.Events:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECALENDARVIEWS);
				return;
			case SPListTemplateType.Tasks:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILETASKSVIEWS);
				return;
			case SPListTemplateType.DiscussionBoard:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDISCUSSIONVIEWS);
				return;
			case SPListTemplateType.PictureLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEPICLIBVIEWS);
				return;
			default:
				if (baseTemplate == SPListTemplateType.IssueTracking)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEISSUESVIEWS);
					return;
				}
				break;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEOTHERLISTVIEWS);
		}

		// Token: 0x06017CA1 RID: 97441 RVA: 0x00905890 File Offset: 0x00903A90
		private void IncrementSQMEditListType(SPContext context)
		{
			if (context == null)
			{
				return;
			}
			SPListTemplateType baseTemplate = context.List.BaseTemplate;
			switch (baseTemplate)
			{
			case SPListTemplateType.DocumentLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDOCLIBEDITS);
				return;
			case SPListTemplateType.Survey:
				break;
			case SPListTemplateType.Links:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILELINKSEDITS);
				return;
			case SPListTemplateType.Announcements:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEANNOUNCEMENTSEDITS);
				return;
			case SPListTemplateType.Contacts:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECONTACTSEDITS);
				return;
			case SPListTemplateType.Events:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILECALENDAREDITS);
				return;
			case SPListTemplateType.Tasks:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILETASKSEDITS);
				return;
			case SPListTemplateType.DiscussionBoard:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEDISCUSSIONEDITS);
				return;
			case SPListTemplateType.PictureLibrary:
				SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEPICLIBEDITS);
				return;
			default:
				if (baseTemplate == SPListTemplateType.IssueTracking)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEISSUESEDITS);
					return;
				}
				break;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_NUMMOBILEOTHERLISTEDITS);
		}

		// Token: 0x06017CA2 RID: 97442 RVA: 0x00905954 File Offset: 0x00903B54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (SPMobileUtility.ResponseCacheDisabled(this.Capability))
			{
				base.Response.CacheControl = "no-cache";
			}
			base.OnInit(e);
			SPContext context = SPContext.GetContext(this.Context);
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			SPMobileContext mobileContext = context.MobileContext;
			if (string.IsNullOrEmpty(SPMobileUtility.GetErrorMessage(this.Context)) && (mobileContext.IsView || mobileContext.IsForm))
			{
				if (context.List == null)
				{
					throw new SPException(SPResource.GetString("ListGone", new object[0]));
				}
				SPView spview;
				if (mobileContext.ViewId != Guid.Empty)
				{
					if (mobileContext.View == null || !SPMobileUtility.IsValidViewForMobile(mobileContext.View))
					{
						throw new SPException(SPResource.GetString("MobileViewNotSupported", new object[0]));
					}
					spview = mobileContext.View;
				}
				else
				{
					spview = SPMobileUtility.GetMobileViewFromList(context.List, context);
				}
				if (spview == null || !spview.MobileView)
				{
					throw new SPException(SPResource.GetString("MobileViewNotEnabled", new object[0]));
				}
			}
			this.UpdateSqmDatapoints(context);
			mobileContext.RefreshCachedLists(context.Web);
			if (this.RightsRequired != SPBasePermissions.EmptyMask)
			{
				context.Web.CheckPermissions(this.RightsRequired);
			}
		}

		// Token: 0x06017CA3 RID: 97443 RVA: 0x00905A90 File Offset: 0x00903C90
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);
			if (SPControl.GetContextWeb(this.Context) == null)
			{
				SPUtilityInternal.Send404(this.Context);
				return;
			}
			Control control = SPMobileUtility.FindControl("SharePointMobileStyleSheet", this);
			StyleSheet styleSheet = control as StyleSheet;
			if (styleSheet != null)
			{
				styleSheet.ReferencePath = SPMobileUtility.DefaultStyleSheetTemplatePath;
			}
			foreach (object obj in base.Forms)
			{
				Form form = (Form)obj;
				ISPMobileHead ispmobileHead = form.Adapter as ISPMobileHead;
				if (ispmobileHead != null)
				{
					ispmobileHead.AddHeadElementMarkup("<meta name=\"viewport\" content=\"width=device-width\">");
					if (SPMobileUtility.TelephoneNumberDetectionDisabled(this.Capability))
					{
						ispmobileHead.AddHeadElementMarkup("<meta name=\"format-detection\" content=\"telephone=no\">");
					}
				}
			}
		}

		// Token: 0x06017CA4 RID: 97444 RVA: 0x00905B5C File Offset: 0x00903D5C
		private void UpdateSqmDatapoints(SPContext context)
		{
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			if (!base.IsPostBack)
			{
				switch (context.MobileContext.PageType)
				{
				case PAGETYPE.PAGE_VIEW:
					this.IncrementSQMViewListType(context);
					return;
				case PAGETYPE.PAGE_DISPLAYFORM:
				case PAGETYPE.PAGE_NEWFORM:
					return;
				case PAGETYPE.PAGE_EDITFORM:
					this.IncrementSQMEditListType(context);
					return;
				}
				this.IncrementSQMMarkupLang();
				this.IncrementSQMBrowserType();
			}
		}

		// Token: 0x170072BC RID: 29372
		// (get) Token: 0x06017CA5 RID: 97445 RVA: 0x00905BC7 File Offset: 0x00903DC7
		protected virtual SPBasePermissions RightsRequired
		{
			get
			{
				return SPBasePermissions.ViewFormPages;
			}
		}

		// Token: 0x06017CA6 RID: 97446 RVA: 0x00905BD0 File Offset: 0x00903DD0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnError(EventArgs e)
		{
			Exception lastError = base.Server.GetLastError();
			if (lastError == null)
			{
				return;
			}
			this.HandleAccessDenied(lastError);
			base.Server.ClearError();
			this.Context.ClearError();
			string errorMessage = SPMobileUtility.GetErrorMessage(this.Context);
			if (string.IsNullOrEmpty(errorMessage))
			{
				string text = lastError.Message;
				if (lastError is FileNotFoundException || lastError is DirectoryNotFoundException)
				{
					text = SPResource.GetString("FileNotFound", new object[0]);
				}
				SPMobileUtility.SetErrorMessage(this.Context, text);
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
					this.Context.ApplicationInstance.CompleteRequest();
					return;
				}
			}
			base.Response.Clear();
			SPHttpUtility.HtmlEncode(errorMessage, base.Response.Output);
			this.Context.ApplicationInstance.CompleteRequest();
		}

		// Token: 0x06017CA7 RID: 97447 RVA: 0x00905CE0 File Offset: 0x00903EE0
		private void HandleAccessDenied(Exception ex)
		{
			COMException ex2 = ex as COMException;
			if (ex2 != null && ex2.ErrorCode == -2147024891)
			{
				SPUtility.HandleAccessDenied(ex);
			}
		}

		// Token: 0x06017CA8 RID: 97448 RVA: 0x00905D0C File Offset: 0x00903F0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string text = "__REQUESTDIGEST";
			if (base.HiddenVariables.Contains(text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				HtmlTextWriter htmlTextWriter = base.Adapter.CreateTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
				base.Render(htmlTextWriter);
				string text2 = MobilePage.HiddenVariablePrefix + text;
				string text3 = text;
				stringBuilder.Replace(text2, text3);
				output.Write(stringBuilder.ToString());
				return;
			}
			base.Render(output);
		}

		// Token: 0x0400F302 RID: 62210
		private MobileCapabilities m_capability;
	}
}
