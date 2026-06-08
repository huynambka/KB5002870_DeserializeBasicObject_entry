using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02001B7A RID: 7034
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class UnsecuredLayoutsPageBase : DeltaPage, IRequestResources
	{
		// Token: 0x170055C1 RID: 21953
		// (get) Token: 0x06011868 RID: 71784 RVA: 0x006CDC20 File Offset: 0x006CBE20
		protected virtual bool AllowAnonymousAccess
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170055C2 RID: 21954
		// (get) Token: 0x06011869 RID: 71785 RVA: 0x006CDC23 File Offset: 0x006CBE23
		// (set) Token: 0x0601186A RID: 71786 RVA: 0x006CDC2B File Offset: 0x006CBE2B
		protected virtual bool AllowDeferRenderModuleLink { get; set; }

		// Token: 0x170055C3 RID: 21955
		// (get) Token: 0x0601186B RID: 71787 RVA: 0x006CDC34 File Offset: 0x006CBE34
		protected virtual bool AllowNullWeb
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170055C4 RID: 21956
		// (get) Token: 0x0601186C RID: 71788 RVA: 0x006CDC37 File Offset: 0x006CBE37
		protected string CurrentRequestUrlAndQuery
		{
			get
			{
				if (this.m_currentRequestUrlAndQuery == null)
				{
					this.m_currentRequestUrlAndQuery = this.Web.Site.MakeFullUrl(SPUtility.OriginalServerRelativeRequestUrl);
				}
				return this.m_currentRequestUrlAndQuery;
			}
		}

		// Token: 0x170055C5 RID: 21957
		// (get) Token: 0x0601186D RID: 71789 RVA: 0x006CDC62 File Offset: 0x006CBE62
		// (set) Token: 0x0601186E RID: 71790 RVA: 0x006CDC6A File Offset: 0x006CBE6A
		public string DynamicMasterPageFile
		{
			get
			{
				return this.m_master;
			}
			set
			{
				this.m_master = value;
			}
		}

		// Token: 0x170055C6 RID: 21958
		// (get) Token: 0x0601186F RID: 71791 RVA: 0x006CDC73 File Offset: 0x006CBE73
		protected override bool IsClientRenderBasedContent
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170055C7 RID: 21959
		// (get) Token: 0x06011870 RID: 71792 RVA: 0x006CDC76 File Offset: 0x006CBE76
		protected internal bool IsDialogMode
		{
			get
			{
				return SPRequestParameterUtility.HasParameter(this.Context.Request, "IsDlg");
			}
		}

		// Token: 0x170055C8 RID: 21960
		// (get) Token: 0x06011871 RID: 71793 RVA: 0x006CDC90 File Offset: 0x006CBE90
		public virtual SPIisSettings IisSettings
		{
			get
			{
				if (this.m_IisSettings == null)
				{
					if (this.Site != null)
					{
						this.m_IisSettings = this.Site.IisSettings;
					}
					else if (this.Context != null)
					{
						this.m_IisSettings = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
					}
					if (this.m_IisSettings == null)
					{
						ULS.SendTraceTag(4510946U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get SPIisSettings for context.");
						throw new InvalidOperationException();
					}
				}
				return this.m_IisSettings;
			}
		}

		// Token: 0x170055C9 RID: 21961
		// (get) Token: 0x06011872 RID: 71794 RVA: 0x006CDD04 File Offset: 0x006CBF04
		private static Regex MasterPageRegex
		{
			get
			{
				if (UnsecuredLayoutsPageBase.s_MasterPageRegex == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (UnsecuredLayoutsPageBase.s_MasterPageRegex == null)
						{
							UnsecuredLayoutsPageBase.s_MasterPageRegex = new Regex("^\\/_layouts\\/(\\d{2}\\/)?(application|simple).master$", RegexOptions.Compiled);
						}
					}
				}
				return UnsecuredLayoutsPageBase.s_MasterPageRegex;
			}
		}

		// Token: 0x170055CA RID: 21962
		// (get) Token: 0x06011873 RID: 71795 RVA: 0x006CDD58 File Offset: 0x006CBF58
		protected virtual string MobilePageUrl
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170055CB RID: 21963
		// (get) Token: 0x06011874 RID: 71796 RVA: 0x006CDD5F File Offset: 0x006CBF5F
		public virtual string PageToRedirectOnCancel
		{
			get
			{
				return "";
			}
		}

		// Token: 0x170055CC RID: 21964
		// (get) Token: 0x06011875 RID: 71797 RVA: 0x006CDD66 File Offset: 0x006CBF66
		public virtual RequestResources RequestResources
		{
			get
			{
				return RequestResources.Features | RequestResources.NavigationStructure | RequestResources.List;
			}
		}

		// Token: 0x170055CD RID: 21965
		// (get) Token: 0x06011876 RID: 71798 RVA: 0x006CDD6A File Offset: 0x006CBF6A
		public virtual Guid RequestViewGuid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x170055CE RID: 21966
		// (get) Token: 0x06011877 RID: 71799 RVA: 0x006CDD71 File Offset: 0x006CBF71
		// (set) Token: 0x06011878 RID: 71800 RVA: 0x006CDD79 File Offset: 0x006CBF79
		public bool RequiresHighReliability
		{
			get
			{
				return this.m_selfHeal;
			}
			set
			{
				this.m_selfHeal = value;
			}
		}

		// Token: 0x170055CF RID: 21967
		// (get) Token: 0x06011879 RID: 71801 RVA: 0x006CDD82 File Offset: 0x006CBF82
		// (set) Token: 0x0601187A RID: 71802 RVA: 0x006CDD8A File Offset: 0x006CBF8A
		protected bool RequiresMasterInfo
		{
			get
			{
				return this.m_requiresMasterInfo;
			}
			set
			{
				this.m_requiresMasterInfo = value;
			}
		}

		// Token: 0x170055D0 RID: 21968
		// (get) Token: 0x0601187B RID: 71803 RVA: 0x006CDD94 File Offset: 0x006CBF94
		internal SPRibbon Ribbon
		{
			get
			{
				if (this.m_bRibbonChecked == null)
				{
					this.m_bRibbonChecked = new bool?(true);
					if (this.RequiresMasterInfo && this.Web.UIVersion > 3)
					{
						this.m_ribbon = SPRibbon.GetCurrent(this);
					}
					else
					{
						this.m_ribbon = null;
					}
				}
				return this.m_ribbon;
			}
		}

		// Token: 0x170055D1 RID: 21969
		// (get) Token: 0x0601187C RID: 71804 RVA: 0x006CDDEC File Offset: 0x006CBFEC
		protected override bool ShouldDeferRenderModuleLink
		{
			get
			{
				return this.ClassicToModernOnePageNavigationEnabled && this.AllowDeferRenderModuleLink && SPUtility.GetThreadContextValue<bool>("ShouldDeferLoadModuleLinkControl", false) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && this.Page != null && !this.Page.IsPostBack && !this.Page.IsCallback && !SPUtility.IsSearchCrawlerRequest(base.Request);
			}
		}

		// Token: 0x170055D2 RID: 21970
		// (get) Token: 0x0601187D RID: 71805 RVA: 0x006CDE63 File Offset: 0x006CC063
		// (set) Token: 0x0601187E RID: 71806 RVA: 0x006CDE6B File Offset: 0x006CC06B
		protected bool ShowStandardControls
		{
			get
			{
				return this.m_showStandardControls;
			}
			set
			{
				this.m_showStandardControls = value;
			}
		}

		// Token: 0x170055D3 RID: 21971
		// (get) Token: 0x0601187F RID: 71807 RVA: 0x006CDE74 File Offset: 0x006CC074
		public new SPSite Site
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_Site == null)
				{
					this.m_Site = SPControl.GetContextSite(this.Context);
				}
				return this.m_Site;
			}
		}

		// Token: 0x170055D4 RID: 21972
		// (get) Token: 0x06011880 RID: 71808 RVA: 0x006CDE95 File Offset: 0x006CC095
		public SPWeb Web
		{
			get
			{
				if (this.m_Web == null)
				{
					this.m_Web = SPControl.GetContextWeb(this.Context);
				}
				return this.m_Web;
			}
		}

		// Token: 0x06011881 RID: 71809 RVA: 0x006CDEB8 File Offset: 0x006CC0B8
		protected void RegisterV4Flag()
		{
			string text = "var _fV4UI = true;";
			if (this.RequiresMasterInfo && this.Web != null && this.Web.UIVersion > 3 && this.Page != null)
			{
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(UnsecuredLayoutsPageBase), "v4flag", text);
			}
		}

		// Token: 0x06011882 RID: 71810 RVA: 0x006CDF0C File Offset: 0x006CC10C
		protected void RedirectToOneDrivePageIfDonMTSettingIsOn()
		{
			if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && this.Web.WebTemplateId == 21 && !this.Web.Site.WebApplication.IsUserLicensedForEntity("MySites"))
			{
				SPUtility.Redirect(SPUrlUtility.CombineUrl(this.Web.Url, "Documents"), SPRedirectFlags.Static, HttpContext.Current);
			}
		}

		// Token: 0x06011883 RID: 71811 RVA: 0x006CDF84 File Offset: 0x006CC184
		protected internal string DetermineMasterPage(int ver)
		{
			string text;
			switch (ver)
			{
			case 1:
			case 2:
			case 3:
				text = "/" + SPUtility.ContextLayoutsFolder + "/layoutsv3.master";
				break;
			case 4:
				text = "/_layouts/v4.master";
				break;
			default:
				if (ver != 15)
				{
				}
				text = "/" + SPUtility.ContextLayoutsFolder + "/seattle.master";
				break;
			}
			return text;
		}

		// Token: 0x06011884 RID: 71812 RVA: 0x006CDFE8 File Offset: 0x006CC1E8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreInit(EventArgs e)
		{
			base.OnPreInit(e);
			this.TryToRedirectMobileAccess();
			if (!this.AllowNullWeb && SPControl.GetContextWeb(this.Context) == null)
			{
				ULS.SendTraceTag(8250371U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get SPWeb from context and AllowNullWeb if set to false for this page.");
				SPUtilityInternal.Send404(this.Context);
				return;
			}
			SPUtility.RedirectToIsolatedDomainForAppWeb();
			if (this.RequiresMasterInfo)
			{
				int num = 15;
				bool flag = false;
				if (SPControl.GetContextWeb(this.Context) != null)
				{
					try
					{
						num = SPControl.GetContextWeb(this.Context).UIVersion;
						flag = SPControl.GetContextWeb(this.Context).MasterPageReferenceEnabled;
					}
					catch
					{
					}
				}
				string text = SPThreadContext.Items["RecoverFromMasterPageErrors"] as string;
				if (text != null)
				{
					if (text == "true" && this.m_selfHeal)
					{
						this.MasterPageFile = this.DetermineMasterPage(num);
						SPThreadContext.Items["RecoverFromMasterPageErrors"] = "false";
						return;
					}
					SPThreadContext.Items["RecoverFromMasterPageErrors"] = null;
				}
				if (this.MasterPageFile != null)
				{
					if (num >= 4)
					{
						if (this.MasterPageFile[0] == '~')
						{
							this.MasterPageFile = this.MasterPageFile.Substring(1);
						}
						string text2 = this.MasterPageFile.ToLowerInvariant();
						if (UnsecuredLayoutsPageBase.MasterPageRegex.Match(text2).Success)
						{
							this.MasterPageFile = text2.Substring(0, text2.Length - ".master".Length) + "v4.master";
						}
					}
				}
				else
				{
					if (this.DynamicMasterPageFile == null)
					{
						return;
					}
					string text3 = null;
					if (num <= 3 || !flag || SPControl.GetContextWeb(this.Context) == null)
					{
						text3 = this.DetermineMasterPage(num);
					}
					else if (this.DynamicMasterPageFile.Length > 1 && this.DynamicMasterPageFile[0] == '~')
					{
						string text4 = null;
						int num2 = this.DynamicMasterPageFile.IndexOf('/');
						if (num2 >= 0)
						{
							text4 = this.DynamicMasterPageFile.Substring(0, num2);
						}
						text4 = text4.ToUpperInvariant();
						string text5;
						if ((text5 = text4) != null && text5 == "~MASTERURL")
						{
							string text6 = this.DynamicMasterPageFile.Substring("~MASTERURL".Length).ToUpperInvariant();
							string text7;
							if ((text7 = text6) != null)
							{
								if (!(text7 == "/DEFAULT.MASTER"))
								{
									if (text7 == "/CUSTOM.MASTER")
									{
										text3 = SPControl.GetContextWeb(this.Context).CustomMasterUrl;
									}
								}
								else
								{
									text3 = SPControl.GetContextWeb(this.Context).MasterUrl;
								}
							}
						}
						else
						{
							text3 = null;
						}
					}
					this.MasterPageFile = text3;
				}
				if (this.m_selfHeal && num >= 4 && flag)
				{
					SPThreadContext.Items["PageNeedsHighReliability"] = "true";
					return;
				}
				SPThreadContext.Items["PageNeedsHighReliability"] = null;
			}
		}

		// Token: 0x06011885 RID: 71813 RVA: 0x006CE2B0 File Offset: 0x006CC4B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.StopRequestIfClientIsNotValid();
			base.OnInit(e);
			if (SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
			{
				this.RegisterDeferredControl();
			}
		}

		// Token: 0x06011886 RID: 71814 RVA: 0x006CE2DC File Offset: 0x006CC4DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			try
			{
				this.StopRequestIfClientIsNotValid();
				if (!this.IsClientRenderBasedContent)
				{
					if (!this.AllowAnonymousAccess)
					{
						SPUtility.EnsureAuthentication();
					}
					if (!this.ShowStandardControls)
					{
						this.HideCommonControls();
					}
				}
				base.OnLoad(e);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17376478U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "OnLoad failed for UnsecuredLayoutsPageBase. Exception: '{0}'.", new object[] { ex });
				throw;
			}
		}

		// Token: 0x06011887 RID: 71815 RVA: 0x006CE350 File Offset: 0x006CC550
		protected virtual void TryToRedirectMobileAccess()
		{
			if (!SPKillSwitch.IsActivated(UnsecuredLayoutsPageBase.LayoutsPageClientRenderMobileSwitchId, "6/8/2016", "LayoutsPageClientRenderMobileHandling") && base.IsClientRender)
			{
				return;
			}
			if (SPMobileUtility.IsMobilePageRequest(this.Context, base.Request.Browser) && !SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest())
			{
				if (!string.IsNullOrEmpty(this.MobilePageUrl))
				{
					this.MobileRedirect();
					return;
				}
				if (!this.AllowAnonymousAccess || !SPMobileUtility.IsMobileMDSNavigationBugFixEnabled())
				{
					SPWeb contextWeb = SPRequestModule.GetContextWeb(this.Context, false, false);
					string filePath = base.Request.FilePath;
					string mobileHomePageUrl = this.GetMobileHomePageUrl(filePath, contextWeb);
					base.Response.Redirect(mobileHomePageUrl);
				}
			}
		}

		// Token: 0x06011888 RID: 71816 RVA: 0x006CE3ED File Offset: 0x006CC5ED
		protected virtual void MobileRedirect()
		{
			base.Response.Redirect(this.MobilePageUrl);
		}

		// Token: 0x06011889 RID: 71817 RVA: 0x006CE400 File Offset: 0x006CC600
		private string GetMobileErrorPageUrl(string filePath, SPWeb web)
		{
			string text = web.Url + filePath;
			if (string.IsNullOrEmpty(text))
			{
				text = web.Url + '/' + web.GetWebRelativeUrlFromUrl(filePath, false, false);
			}
			string pageUrl = SPMobileUtility.GetPageUrl(SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel), web);
			return SPMobileUtility.AppendSourceQueryString(pageUrl, web.GetServerRelativeUrlFromUrl(text));
		}

		// Token: 0x0601188A RID: 71818 RVA: 0x006CE45C File Offset: 0x006CC65C
		private string GetMobileHomePageUrl(string filePath, SPWeb web)
		{
			string text = web.Url + filePath;
			if (string.IsNullOrEmpty(text))
			{
				text = web.Url + '/' + web.GetWebRelativeUrlFromUrl(filePath, false, false);
			}
			string mobileDefaultUrl = SPMobileUtility.GetMobileDefaultUrl(web);
			return SPMobileUtility.AppendSourceQueryString(mobileDefaultUrl, web.GetServerRelativeUrlFromUrl(text));
		}

		// Token: 0x0601188B RID: 71819 RVA: 0x006CE4AE File Offset: 0x006CC6AE
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.StopRequestIfClientIsNotValid();
			base.CreateChildControls();
		}

		// Token: 0x0601188C RID: 71820 RVA: 0x006CE4BC File Offset: 0x006CC6BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.StopRequestIfClientIsNotValid();
			if (this.Page.Form != null)
			{
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "GetFormName");
				if (string.IsNullOrEmpty(value) || string.Equals(value, "1"))
				{
					SPPageContentManager.RegisterClientScriptBlock(this, typeof(LayoutsPageBase), "FormNameVariable", "var MSOWebPartPageFormName = '" + base.Form.Name + "';");
				}
			}
			if (this.RequiresMasterInfo && !DeltaPage.IsStartPage && this.Web != null && this.Web.UIVersion == 4)
			{
				CssRegistration.Register(this, "layouts.css");
			}
			this.RegisterV4Flag();
			base.OnPreRender(e);
		}

		// Token: 0x0601188D RID: 71821 RVA: 0x006CE56E File Offset: 0x006CC76E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderChildren(HtmlTextWriter writer)
		{
			this.StopRequestIfClientIsNotValid();
			base.RenderChildren(writer);
		}

		// Token: 0x0601188E RID: 71822 RVA: 0x006CE57D File Offset: 0x006CC77D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.StopRequestIfClientIsNotValid();
			base.Render(writer);
			if (!SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
			{
				this.RegisterDeferredControl();
			}
			this.RenderDeferredContent(writer);
		}

		// Token: 0x170055D5 RID: 21973
		// (get) Token: 0x0601188F RID: 71823 RVA: 0x006CE5AF File Offset: 0x006CC7AF
		protected new bool ClassicToModernOnePageNavigationEnabled
		{
			get
			{
				return DeltaPage.ClassicToModernOnePageNavigationEnabled;
			}
		}

		// Token: 0x06011890 RID: 71824 RVA: 0x006CE5B8 File Offset: 0x006CC7B8
		protected override void RegisterDeferredControl()
		{
			if (this.ShouldDeferRenderModuleLink)
			{
				this.RegisterDeferredRenderControl(new ModuleLink
				{
					ManifestName = "SPList",
					ScenarioName = "SPList",
					Page = this.Page
				});
			}
			if (SPContext.Current != null && !SPUtility.IsSearchCrawlerRequest(base.Request) && base.IsClientRender && this.ShouldLoadSPFramework)
			{
				Guid listViewHostApplicationId = SPWellKnownComponentIds.ListViewHostApplicationId;
				Guid[] array = base.PageCustomActionClientSideComponentIds;
				if (array == null)
				{
					array = new Guid[0];
				}
				this.RegisterDeferredRenderControl(new SPClientSideScriptRender(listViewHostApplicationId, array, array.Length > 0, true, DeferredRenderPriority.High));
				string text = string.Format(CultureInfo.InvariantCulture, "Loaded SPFramework on LayoutsPageBase, PageCustomActionsCount:{0}. ", new object[] { array.Length });
				ULS.SendTraceTag(22616080U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(37042312U), text, null, default(Guid), null, null);
			}
		}

		// Token: 0x06011891 RID: 71825 RVA: 0x006CE6B4 File Offset: 0x006CC8B4
		public string GetResourceString(string strId, params object[] values)
		{
			string text = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
			return SPUtility.SubstituteArgumentValues(text, values);
		}

		// Token: 0x06011892 RID: 71826 RVA: 0x006CE6DE File Offset: 0x006CC8DE
		public string GetVersionedResourceString15(string strId, params object[] values)
		{
			if (this.Web.Site.CompatibilityLevel >= 15)
			{
				strId += "_15";
			}
			return this.GetResourceString(strId, values);
		}

		// Token: 0x06011893 RID: 71827 RVA: 0x006CE709 File Offset: 0x006CC909
		public virtual void StopRequestIfClientIsNotValid()
		{
			SPUtility.StopRequestIfClientIsNotValid(this);
		}

		// Token: 0x06011894 RID: 71828 RVA: 0x006CE714 File Offset: 0x006CC914
		private void HideCommonControls()
		{
			if (base.Master == null)
			{
				return;
			}
			Control control = base.Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = base.Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Control control3 = base.Master.FindControl("PlaceHolderHelpButton");
			if (control3 != null)
			{
				control3.Visible = false;
			}
		}

		// Token: 0x06011895 RID: 71829 RVA: 0x006CE77C File Offset: 0x006CC97C
		public static ArrayList SortFields(SPFieldCollection spFields, CultureInfo culture)
		{
			ArrayList arrayList = new ArrayList(spFields);
			UnsecuredLayoutsPageBase.SortFieldsArrayList(arrayList, culture);
			return arrayList;
		}

		// Token: 0x06011896 RID: 71830 RVA: 0x006CE798 File Offset: 0x006CC998
		public static ArrayList SortFields2(SPFieldCollection spFields, ArrayList spFields2, CultureInfo culture)
		{
			ArrayList arrayList = new ArrayList(spFields);
			arrayList.AddRange(spFields2);
			UnsecuredLayoutsPageBase.SortFieldsArrayList(arrayList, culture);
			return arrayList;
		}

		// Token: 0x06011897 RID: 71831 RVA: 0x006CE7BC File Offset: 0x006CC9BC
		private static void SortFieldsArrayList(ArrayList spOrderedFields, CultureInfo culture)
		{
			IComparer comparer = new UnsecuredLayoutsPageBase.OrderFieldComparer(new CaseInsensitiveComparer(culture));
			spOrderedFields.Sort(comparer);
		}

		// Token: 0x0400B822 RID: 47138
		private const string MasterPageRegexString = "^\\/_layouts\\/(\\d{2}\\/)?(application|simple).master$";

		// Token: 0x0400B823 RID: 47139
		private const string masterSuffix = ".master";

		// Token: 0x0400B824 RID: 47140
		private const string masterUrlToken = "~MASTERURL";

		// Token: 0x0400B825 RID: 47141
		private const string defaultMasterPageType = "/DEFAULT.MASTER";

		// Token: 0x0400B826 RID: 47142
		private const string customMasterPageType = "/CUSTOM.MASTER";

		// Token: 0x0400B827 RID: 47143
		private static readonly Guid LayoutsPageClientRenderMobileSwitchId = new Guid("e99ac7bd-17f3-4218-8242-b5149046b199");

		// Token: 0x0400B828 RID: 47144
		private SPSite m_Site;

		// Token: 0x0400B829 RID: 47145
		private bool m_selfHeal;

		// Token: 0x0400B82A RID: 47146
		private string m_master;

		// Token: 0x0400B82B RID: 47147
		private bool m_requiresMasterInfo = true;

		// Token: 0x0400B82C RID: 47148
		private SPWeb m_Web;

		// Token: 0x0400B82D RID: 47149
		private bool m_showStandardControls = true;

		// Token: 0x0400B82E RID: 47150
		private SPIisSettings m_IisSettings;

		// Token: 0x0400B82F RID: 47151
		private static Regex s_MasterPageRegex;

		// Token: 0x0400B830 RID: 47152
		private SPRibbon m_ribbon;

		// Token: 0x0400B831 RID: 47153
		private bool? m_bRibbonChecked;

		// Token: 0x0400B832 RID: 47154
		private string m_currentRequestUrlAndQuery;

		// Token: 0x02001B7B RID: 7035
		private class OrderFieldComparer : IComparer
		{
			// Token: 0x0601189A RID: 71834 RVA: 0x006CE803 File Offset: 0x006CCA03
			public OrderFieldComparer(IComparer comparer)
			{
				this.FieldComparer = comparer;
			}

			// Token: 0x0601189B RID: 71835 RVA: 0x006CE814 File Offset: 0x006CCA14
			int IComparer.Compare(object x, object y)
			{
				return this.FieldComparer.Compare(((SPField)x).Title + ((SPField)x).AuthoringInfo, ((SPField)y).Title + ((SPField)y).AuthoringInfo);
			}

			// Token: 0x0400B834 RID: 47156
			private IComparer FieldComparer;
		}
	}
}
