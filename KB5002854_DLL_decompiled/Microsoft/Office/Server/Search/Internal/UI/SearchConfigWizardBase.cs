using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI.CentralAdmin;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class SearchConfigWizardBase : Base
{
	internal const string QueryStringKeyForFrom = "from";

	internal const string QueryStringValueForFromServiceApplicationsPage = "serviceapplications";

	internal const string SearchConfigWizardFinishPageUrl = "/_admin/search/SearchConfigWizardFinish.aspx";

	internal const string SearchConfigWizardTopologyConfigPageUrl = "/_admin/search/SearchConfigWizardTopologyConfig.aspx";

	internal const string TopologyAppSettingsPageUrl = "/_admin/search/TopologyAppSettings.aspx";

	internal const string TopologyScaleEstimatePageUrl = "/_admin/search/TopologyScaleEstimate.aspx";

	internal const string TopologyConfigFinishPageUrl = "/_admin/search/TopologyConfigFinish.aspx";

	internal const string SearchAdministrationPageUrl = "/searchadministration.aspx";

	internal const string SearchFarmDashBoardPageUrl = "/searchfarmdashboard.aspx";

	private const int PageSessionTimeOutMinutes = 2880;

	internal static readonly string AppIdQueryKey = "appid";

	protected EncodedLiteral pageTitle;

	protected EncodedLiteral pageDescriptiveText;

	protected PageLevelError pageLevelWarning;

	protected Button BtnOkBottom;

	protected Button BtnCancelBottom;

	protected string nextScenarioPageUrl;

	private SearchServiceApplication currentSearchApplication;

	private Guid currentSearchApplicationGuid;

	private SearchConfigWizard searchConfigWizard;

	private SearchConfigWizard farmSearchConfigWizard;

	internal bool IsNewSSA => CurrentSearchApplicationGuid == Guid.Empty;

	internal SearchConfigWizard CurrentSearchConfigWizard
	{
		get
		{
			if (searchConfigWizard == null)
			{
				Interlocked.CompareExchange(ref searchConfigWizard, new SearchConfigWizard(CurrentSearchApplicationGuid), null);
			}
			return searchConfigWizard;
		}
	}

	internal SearchConfigWizard FarmSearchConfigWizard
	{
		get
		{
			if (farmSearchConfigWizard == null)
			{
				Interlocked.CompareExchange(ref farmSearchConfigWizard, SearchConfigWizard.FarmSearchConfigWizard, null);
			}
			return farmSearchConfigWizard;
		}
	}

	protected static string NextButtonText => StringResourceManager.GetString(LocStringId.SearchConfigWizard_Next_Button_Text);

	protected static string OKButtonText => StringResourceManager.GetString(LocStringId.SearchConfigWizard_OK_Button_Text);

	protected static string FinishButtonText => StringResourceManager.GetString(LocStringId.SearchConfigWizard_Finish_Button_Text);

	protected static string CancelButtonText => StringResourceManager.GetString(LocStringId.SearchConfigWizard_Cancel_Button_Text);

	protected SearchServiceApplication CurrentSearchApplication
	{
		get
		{
			if ((SPPersistedObject)(object)currentSearchApplication == (SPPersistedObject)null)
			{
				Interlocked.CompareExchange(ref currentSearchApplication, GetSearchApplication(this), null);
			}
			return currentSearchApplication;
		}
		set
		{
			currentSearchApplication = value;
		}
	}

	protected Guid CurrentSearchApplicationGuid
	{
		get
		{
			if (currentSearchApplicationGuid != Guid.Empty)
			{
				return currentSearchApplicationGuid;
			}
			currentSearchApplicationGuid = SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(base.Request);
			return currentSearchApplicationGuid;
		}
	}

	internal static SearchServiceApplication GetSearchApplication(Page page)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		Guid currentSearchApplicationId = SearchApplicationAdminPageBase.GetCurrentSearchApplicationId(page.Request);
		if (currentSearchApplicationId == Guid.Empty)
		{
			return null;
		}
		return ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications).GetValue<SearchServiceApplication>(currentSearchApplicationId);
	}

	internal void SetNextPageUrl(string url)
	{
		if (SearchAdminUtils.IsNullOrEmptyString(url))
		{
			ArgumentNullException ex = new ArgumentNullException("url");
			ULS.SendExceptionTag(1684891952u, ULSCat.msoulscat_SEARCH_Admin, ex);
			throw ex;
		}
		if (!url.Contains(AppIdQueryKey))
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(url);
			if (url.Contains("?"))
			{
				stringBuilder.Append("&");
			}
			else
			{
				stringBuilder.Append("?");
			}
			stringBuilder.Append(AppIdQueryKey);
			stringBuilder.Append("=");
			stringBuilder.Append(CurrentSearchApplicationGuid.ToString());
			ULS.SendTraceTag(1684891953u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizardBase.SetNextPageUrl() appends the appid to url:{0}. Updated url:<name>{1}</name>.", url, stringBuilder.ToString());
			nextScenarioPageUrl = stringBuilder.ToString();
		}
		else
		{
			nextScenarioPageUrl = url;
		}
	}

	internal void MoveToNextPage(bool isOkButtonClicked)
	{
		if (isOkButtonClicked)
		{
			OnOkButtonClicked();
			if (!base.IsValid)
			{
				return;
			}
		}
		SPUtility.Redirect(GetNextPageUrl(), (SPRedirectFlags)1, HttpContext.Current);
	}

	protected bool ValidateCredentials(BaseValidator validator, string oldUsername, string account, string password)
	{
		if (validator == null)
		{
			throw new ArgumentNullException("validator");
		}
		validator.ErrorMessage = SearchConfigWizard.ValidateCredentials(oldUsername, account, password);
		return SearchAdminUtils.IsNullOrEmptyString(validator.ErrorMessage);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Page.Session.Timeout = 2880;
		if (BtnCancelBottom != null)
		{
			BtnCancelBottom.Text = CancelButtonText;
		}
		RedirectToFinishPageIfTimerJobIsRunning();
		InitControls();
		OnInit();
	}

	protected void RedirectToFinishPageIfTimerJobIsRunning()
	{
		if (this is SearchConfigWizardFinish)
		{
			return;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			throw new ArgumentNullException("web");
		}
		bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
		SearchConfigurationJobDefinition job;
		try
		{
			if (!contextWeb.AllowUnsafeUpdates)
			{
				contextWeb.AllowUnsafeUpdates = true;
			}
			job = SearchConfigurationJobDefinition.GetJob(CurrentSearchConfigWizard);
		}
		finally
		{
			if (allowUnsafeUpdates != contextWeb.AllowUnsafeUpdates)
			{
				contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		if (!((SPPersistedObject)(object)job == (SPPersistedObject)null) && job.JobStatus == SearchConfigurationTimerJobStatus.Running)
		{
			if (SPContext.Current.IsPopUI)
			{
				SetNextPageUrl("/_admin/search/TopologyConfigFinish.aspx");
			}
			else
			{
				SetNextPageUrl("/_admin/search/SearchConfigWizardFinish.aspx");
			}
			MoveToNextPage(isOkButtonClicked: false);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		base.SmartNavigation = true;
		if (this is SearchConfigWizardFinish)
		{
			base.SmartNavigation = false;
		}
		if (!base.IsPostBack)
		{
			OnGetPage();
		}
	}

	protected override void OnPreLoad(EventArgs e)
	{
		ULS.SendTraceTag(1684891954u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizardBase.OnPreLoad: Entering OnPreLoad...");
		base.OnPreLoad(e);
		if (SPContext.Current.IsPopUI)
		{
			ULS.SendTraceTag(1684891955u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizardBase.OnPreLoad: Current page is being show in a dialog. Removing navigation links.");
			CssRegistration.Register("/_layouts/styles/dlgframe.css");
		}
		ULS.SendTraceTag(1684891956u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchConfigWizardBase.OnPreLoad: Leaving OnPreLoad...");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (pageLevelWarning != null && StringSupport.StringCompareInvariantCulture(Page.Request.Url.Scheme, "https", ignoreCase: true) != 0)
		{
			pageLevelWarning.ErrorText = Microsoft.SharePoint.Portal.WebControls.StringResourceManager.GetString(Microsoft.SharePoint.Portal.WebControls.LocStringId.SvrAdminGeneral_SSL_Not_Used_Warning);
		}
	}

	protected virtual void BtnOk_Click(object sender, EventArgs args)
	{
		if (base.IsValid)
		{
			if (this is SearchConfigWizardFinish && SPContext.Current.IsPopUI)
			{
				CloseDialog();
			}
			MoveToNextPage(isOkButtonClicked: true);
		}
	}

	protected void CloseDialog()
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), "__OKBUTTON__", "<script type=\"text/javascript\">if(null!=window.frameElement) window.frameElement.commonModalDialogClose(1, null);</script>", addScriptTags: false);
		}
	}

	protected void BtnCancel_Click(object sender, EventArgs args)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript(this, GetType(), "__CANCELBUTTON__", "<script type=\"text/javascript\">if(null!=window.frameElement) window.frameElement.cancelPopUp();</script>", addScriptTags: false);
		}
		else
		{
			OnCancelButtonClicked();
		}
	}

	protected virtual string GetNextPageUrl()
	{
		return nextScenarioPageUrl;
	}

	protected virtual void OnGetPage()
	{
	}

	protected virtual void OnOkButtonClicked()
	{
	}

	protected virtual void OnCancelButtonClicked()
	{
		string text = ((base.Request.QueryString["fwd"] != null) ? "/searchfarmdashboard.aspx" : ((!(CurrentSearchApplicationGuid == Guid.Empty)) ? string.Format(CultureInfo.InvariantCulture, "{0}?{1}={2}", new object[3]
		{
			"/searchadministration.aspx",
			AppIdQueryKey,
			CurrentSearchApplicationGuid.ToString()
		}) : "/searchfarmdashboard.aspx"));
		SPUtility.Redirect(text, (SPRedirectFlags)1, HttpContext.Current);
	}

	protected virtual void OnInit()
	{
	}

	private void InitControls()
	{
		if (BtnCancelBottom != null)
		{
			BtnCancelBottom.AccessKey = StringResourceManager.GetString(LocStringId.SearchAdmin_Cancel_AccessKey);
		}
		if (BtnOkBottom != null)
		{
			BtnOkBottom.AccessKey = StringResourceManager.GetString(LocStringId.SearchAdmin_Ok_AccessKey);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("if (typeof(Page_ClientValidate) == 'function') { ");
			stringBuilder.Append("if (Page_ClientValidate() == false) { return false; }} ");
			stringBuilder.Append("this.value = '");
			stringBuilder.Append(StringResourceManager.GetString(LocStringId.SearchConfigWizard_DisabledButton_Progressing_Text));
			stringBuilder.Append("';");
			stringBuilder.Append("this.disabled = true;");
			stringBuilder.Append(Page.GetPostBackEventReference(BtnOkBottom));
			stringBuilder.Append(";");
			BtnOkBottom.Attributes.Add("onclick", stringBuilder.ToString());
		}
	}
}
