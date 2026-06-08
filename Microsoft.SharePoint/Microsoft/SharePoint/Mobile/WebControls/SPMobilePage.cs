using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A7 RID: 9639
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class SPMobilePage : LayoutsPageBase
	{
		// Token: 0x170070FA RID: 28922
		// (get) Token: 0x060178C7 RID: 96455 RVA: 0x008F7708 File Offset: 0x008F5908
		public IDictionary HiddenVariables
		{
			get
			{
				if (this.m_hiddenVariables == null)
				{
					return this.m_hiddenVariables = new Hashtable();
				}
				return null;
			}
		}

		// Token: 0x170070FB RID: 28923
		// (get) Token: 0x060178C8 RID: 96456 RVA: 0x008F772D File Offset: 0x008F592D
		public override RequestResources RequestResources
		{
			get
			{
				return RequestResources.WebProperties | RequestResources.Features | RequestResources.NavigationStructure | RequestResources.List;
			}
		}

		// Token: 0x060178C9 RID: 96457 RVA: 0x008F7731 File Offset: 0x008F5931
		public SPMobilePage()
		{
			this.m_fccControl = new FCCheckControl("../msp_fcc.js", "mSP_contemp");
		}

		// Token: 0x060178CA RID: 96458 RVA: 0x008F775C File Offset: 0x008F595C
		private static SPMobilePage.StringTable LoadRedirectionTable()
		{
			SPMobilePage.StringTable stringTable = new SPMobilePage.StringTable();
			XmlDocument xmlDocument = SPMobileUtility.LoadMobileDocViewerXml(SPUtility.GetRootSetupPath(SPWebApplication.WEB_CONFIG_PATH) + "\\mredirection.xml");
			foreach (object obj in xmlDocument.DocumentElement)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Attributes != null && xmlNode.Attributes.Count > 0 && xmlNode.Name == "MobilePage")
				{
					string xmlValue = SPMobileUtility.GetXmlValue(xmlNode, "Name");
					string xmlValue2 = SPMobileUtility.GetXmlValue(xmlNode, "FCCNormalName");
					if (!string.IsNullOrEmpty(xmlValue) && !string.IsNullOrEmpty(xmlValue2))
					{
						stringTable.Add(xmlValue, xmlValue2);
					}
				}
			}
			return stringTable;
		}

		// Token: 0x060178CB RID: 96459 RVA: 0x008F7834 File Offset: 0x008F5A34
		public void ActivateScriptOnDemandSupport()
		{
			if (!this.m_IsScriptOnDemandActive)
			{
				this.m_IsScriptOnDemandActive = true;
				CssRegistration.Register("Themable/corev15.css", false);
				base.Header.Controls.Add(new ScriptLink
				{
					Language = "javascript",
					Name = "core.js",
					Localizable = false,
					Defer = true
				});
				base.Header.Controls.Add(new CustomJSUrl());
				base.Header.Controls.Add(new SoapDiscoveryLink());
			}
		}

		// Token: 0x060178CC RID: 96460 RVA: 0x008F78C0 File Offset: 0x008F5AC0
		private void IncrementSQMContempPage()
		{
			string absolutePath = SPAlternateUrl.ContextUri.AbsolutePath;
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(absolutePath);
			string text;
			if (!string.IsNullOrEmpty(fileNameWithoutExtension) && (text = fileNameWithoutExtension.ToUpperInvariant()) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60171bb-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60171bb-1 = new Dictionary<string, int>(6)
					{
						{ "MBLWPA", 0 },
						{ "MBLWIKIA", 1 },
						{ "MBLLISTSA", 2 },
						{ "DISPFORMA", 3 },
						{ "EDITFORMA", 4 },
						{ "NEWFORMA", 5 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x60171bb-1.TryGetValue(text, out num))
				{
					switch (num)
					{
					case 0:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLWPA);
						return;
					case 1:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLWIKIA);
						return;
					case 2:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_MBLLISTSA);
						return;
					case 3:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_DISPFORMA);
						return;
					case 4:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_EDITFORMA);
						return;
					case 5:
						SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_NEWFORMA);
						break;
					default:
						return;
					}
				}
			}
		}

		// Token: 0x060178CD RID: 96461 RVA: 0x008F79C6 File Offset: 0x008F5BC6
		private void IncrementSQMViewListType(SPContext context)
		{
			if (context == null)
			{
				return;
			}
			SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_VIEWA);
			if (context.List.BaseTemplate == SPListTemplateType.DocumentLibrary)
			{
				SQM.DpIncrementOne(SQMDP.DATAID_SPMOBILEBROWSER_DOCLIBVIEWS);
			}
		}

		// Token: 0x060178CE RID: 96462 RVA: 0x008F79F0 File Offset: 0x008F5BF0
		private string GetNormalViewUrl()
		{
			string text = SPAlternateUrl.ContextUri.AbsolutePath;
			int num = text.LastIndexOf('/');
			if (num != -1)
			{
				text = text.Substring(num + 1);
			}
			string text2;
			if (!SPMobilePage.s_redirectionTable.TryGetValue(text, out text2))
			{
				return SPMobileUtility.GetApplicationPath() + "default.aspx";
			}
			if (base.Request.QueryString.Count != 0)
			{
				return SPMobileUtility.GetApplicationPath() + text2 + "?" + base.Request.QueryString.ToString();
			}
			return SPMobileUtility.GetApplicationPath() + text2;
		}

		// Token: 0x060178CF RID: 96463 RVA: 0x008F7A7C File Offset: 0x008F5C7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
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
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ListGone", new object[0]));
				}
				SPView spview = null;
				if (mobileContext.ViewId != Guid.Empty)
				{
					if (mobileContext.View != null && SPMobileUtility.IsValidViewForMobile(mobileContext.View))
					{
						spview = mobileContext.View;
						goto IL_013A;
					}
					base.Server.ClearError();
					this.Context.ClearError();
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewNotSupported", new object[0]);
					SPMobileUtility.SetErrorMessage(this.Context, @string);
					try
					{
						base.Response.Clear();
						base.Server.Transfer("mblnotification.aspx");
						goto IL_013A;
					}
					catch (HttpException)
					{
						base.Response.Clear();
						SPHttpUtility.HtmlEncode(@string, base.Response.Output);
						this.Context.ApplicationInstance.CompleteRequest();
						goto IL_013A;
					}
				}
				spview = SPMobileUtility.GetMobileViewFromList(context.List, context);
				IL_013A:
				if (spview == null || !spview.MobileView)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MobileViewNotEnabled_15", new object[0]));
				}
			}
			this.UpdateSqmDatapoints(context);
			mobileContext.RefreshCachedLists(context.Web);
			if (this.RightsRequired != SPBasePermissions.EmptyMask)
			{
				context.Web.CheckPermissions(this.RightsRequired);
			}
		}

		// Token: 0x060178D0 RID: 96464 RVA: 0x008F7C28 File Offset: 0x008F5E28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoadComplete(EventArgs e)
		{
			if (this.m_fFuncationCapabilityCheck)
			{
				string currentUrl = SPMobileUtility.GetCurrentUrl();
				string normalViewUrl = this.GetNormalViewUrl();
				PageTypes pageTypes = (this.m_fAdvancedView ? PageTypes.AdvancedViewPage : PageTypes.NormalViewPage);
				this.m_fccControl.DoFCCheck(this.Context.Request, this.Context.Response, pageTypes, normalViewUrl, currentUrl, false);
				SPMobileUtility.FCCheckResultProcess(this.m_fccControl, this.Page, this.Context);
			}
		}

		// Token: 0x060178D1 RID: 96465 RVA: 0x008F7C94 File Offset: 0x008F5E94
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.SuppressDelta = true;
			base.RequiresMasterInfo = false;
			base.OnPreInit(e);
			if (SPControl.GetContextWeb(this.Context) == null)
			{
				SPUtilityInternal.Send404(this.Context);
			}
		}

		// Token: 0x060178D2 RID: 96466 RVA: 0x008F7CC4 File Offset: 0x008F5EC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.m_IsScriptOnDemandActive && ScriptManager.GetCurrent(this.Page) == null && this.Page.Form != null)
			{
				this.Page.Form.Controls.Add(new ScriptManager());
			}
			this.Page.Controls.AddAt(0, new LiteralControl("<!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\">"));
			if (SPResource.GetString(CultureInfo.CurrentUICulture, "DirectionDirValue", new object[0]) == "rtl" && this.defaultHtml != null)
			{
				this.defaultHtml.Attributes.Add("dir", "rtl");
			}
			if (this.Page.Header != null)
			{
				base.Header.Controls.Add(new CssLink());
				this.Page.Header.Controls.Add(new LiteralControl("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\">"));
				CssRegistration.Register("/" + SPUtility.ContextLayoutsFolder + "/styles/msp_common.css");
				ScriptLink.RegisterScriptAfterUI(this, this.Page, "msp_common.js", false, false);
				if (!SPMobileUtility.IsMobileShellNavBarEnabled())
				{
					SPMobileUtility.RegisterV1AppBarFiles(this, this.Page);
					ScriptLink.RegisterScriptAfterUI(this, this.Page, "touchappstrings.js", true, false);
				}
				ScriptLink.SharePointClientJs_Register(this.Page);
				SPMobileComponent spmobileComponent = this.Page.FindControl("ID_Adv_MobilePageMenu_SwitchToPCViewLink") as SPMobileComponent;
				if (spmobileComponent != null)
				{
					spmobileComponent.Visible = false;
				}
				SPMobileComponent spmobileComponent2 = this.Page.FindControl("ID_Adv_MobilePageMenu_MobileLogoutLink") as SPMobileComponent;
				if (spmobileComponent2 != null)
				{
					spmobileComponent2.Visible = false;
				}
				this.Page.Header.Controls.Add(new LiteralControl("<style type=\"text/css\">\n<!--\nBody{Font-family:\"Segoe UI\",Helvetica,\"S60 Sans\",\"BBAlpha Sans\",Droid,Tahoma,Arial;}\n-->\n</style>"));
			}
		}

		// Token: 0x060178D3 RID: 96467 RVA: 0x008F7E70 File Offset: 0x008F6070
		private void UpdateSqmDatapoints(SPContext context)
		{
			if (context == null || context.MobileContext == null)
			{
				return;
			}
			if (!base.IsPostBack)
			{
				PAGETYPE pageType = context.MobileContext.PageType;
				if (pageType == PAGETYPE.PAGE_VIEW)
				{
					this.IncrementSQMViewListType(context);
					return;
				}
				this.IncrementSQMContempPage();
			}
		}

		// Token: 0x170070FC RID: 28924
		// (get) Token: 0x060178D4 RID: 96468 RVA: 0x008F7EAF File Offset: 0x008F60AF
		protected override SPBasePermissions RightsRequired
		{
			get
			{
				return SPBasePermissions.ViewFormPages;
			}
		}

		// Token: 0x170070FD RID: 28925
		// (get) Token: 0x060178D5 RID: 96469 RVA: 0x008F7EB7 File Offset: 0x008F60B7
		protected override bool AllowAnonymousAccess
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060178D6 RID: 96470 RVA: 0x008F7EBC File Offset: 0x008F60BC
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
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "FileNotFound", new object[0]);
				}
				SPMobileUtility.SetErrorMessage(this.Context, text);
				try
				{
					base.Response.Clear();
					base.Server.Transfer(SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel));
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

		// Token: 0x060178D7 RID: 96471 RVA: 0x008F7FD4 File Offset: 0x008F61D4
		private void HandleAccessDenied(Exception ex)
		{
			COMException ex2 = ex as COMException;
			if (ex2 != null && ex2.ErrorCode == -2147024891)
			{
				SPUtility.HandleAccessDenied(ex);
			}
		}

		// Token: 0x060178D8 RID: 96472 RVA: 0x008F7FFE File Offset: 0x008F61FE
		protected override void TryToRedirectMobileAccess()
		{
		}

		// Token: 0x0400F247 RID: 62023
		private const string TAG_Mobile = "MobilePage";

		// Token: 0x0400F248 RID: 62024
		private const string ATTR_Name = "Name";

		// Token: 0x0400F249 RID: 62025
		private const string ATTR_FCCNormalPage = "FCCNormalName";

		// Token: 0x0400F24A RID: 62026
		private const string MobilePageSetting = "mredirection.xml";

		// Token: 0x0400F24B RID: 62027
		private const string MobileContempCookieName = "mSP_contemp";

		// Token: 0x0400F24C RID: 62028
		protected HtmlGenericControl defaultHtml;

		// Token: 0x0400F24D RID: 62029
		private IDictionary m_hiddenVariables;

		// Token: 0x0400F24E RID: 62030
		private bool m_fAdvancedView = true;

		// Token: 0x0400F24F RID: 62031
		private bool m_fFuncationCapabilityCheck = true;

		// Token: 0x0400F250 RID: 62032
		private FCCheckControl m_fccControl;

		// Token: 0x0400F251 RID: 62033
		private static readonly SPMobilePage.StringTable s_redirectionTable = SPMobilePage.LoadRedirectionTable();

		// Token: 0x0400F252 RID: 62034
		protected SPMobileForm defaultform;

		// Token: 0x0400F253 RID: 62035
		private bool m_IsScriptOnDemandActive;

		// Token: 0x020025A8 RID: 9640
		private sealed class StringTable
		{
			// Token: 0x060178DA RID: 96474 RVA: 0x008F800C File Offset: 0x008F620C
			public void Add(string key, string value)
			{
				lock (this)
				{
					this.m_table.Add(key.ToUpperInvariant(), value);
				}
			}

			// Token: 0x060178DB RID: 96475 RVA: 0x008F8054 File Offset: 0x008F6254
			public bool TryGetValue(string key, out string value)
			{
				return this.m_table.TryGetValue(key.ToUpperInvariant(), out value);
			}

			// Token: 0x0400F254 RID: 62036
			private readonly Dictionary<string, string> m_table = new Dictionary<string, string>();
		}
	}
}
