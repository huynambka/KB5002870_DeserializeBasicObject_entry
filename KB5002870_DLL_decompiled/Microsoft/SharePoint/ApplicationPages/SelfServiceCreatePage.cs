using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SelfServiceCreatePage : WebAdminPageBase
{
	private const string KEY_PREFIX = "SscPrefix";

	private const string UserToken = "[%userid%]";

	private const string RESIZE_DIALOG_SCRIPT = "window.setTimeout('UpdateSSCDialogPageSize()', 0);";

	protected Label LabelSiteNamePrefix;

	protected TextBox TxtTitle;

	protected Label LabelSiteUrl;

	protected Label LabelSuffixSlash;

	protected InputFormCustomValidator CusValTxtTitle;

	protected PlaceHolder PanelPrefix;

	protected DropDownList DdlPrefix;

	protected Button BtnCreate;

	protected Button BtnCancel;

	protected PlaceHolder PanelSecondaryContact;

	protected PlaceHolder PeoplePickerPadding;

	protected InputFormRequiredFieldValidator ReqPickerPeople;

	protected ClientPeoplePicker PickerAdmins;

	protected PlaceHolder PanelProjectPolicy;

	protected DropDownList DropDownListProjectPolicy;

	protected Label LabelProjectPolicyDescription;

	protected CheckBox ChkWebConfidentialInfo;

	protected HyperLink LnkConfidentialInfoLearnMore;

	protected DelegateControl DelctlCreateSiteCollectionPanel;

	protected Label TxtServerError;

	private bool isCheckRootWebPermissionsCalled;

	private bool isCheckRootWebPermissionsPassed;

	private static readonly Guid EncodeTxtServerErrorKillSwitch = new Guid("BE9F15A8-DE97-4AB1-9B5C-7280EF31FE5B");

	private bool isCheckParentSiteCalled;

	private bool isCheckParentSitePassed;

	private string currentParentSiteFullUrl;

	private SPWebApplication webApplication;

	private SPSiteSubscriptionSettings subscriptionSettings;

	private bool? siteHasTenantSettings;

	private string currentParentSiteUrl;

	private ProjectPolicyOption policyOption;

	private bool isPolicyOptionInit;

	private List<ProjectPolicyInfo> projectPolicyInfoList;

	private List<string> projectPolicyDescriptonList;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)4194304;

	private SPWebApplication WebApplication
	{
		get
		{
			if ((SPPersistedObject)(object)webApplication == (SPPersistedObject)null)
			{
				webApplication = ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication;
			}
			return webApplication;
		}
	}

	private SPSiteSubscriptionSettings TenantSubscriptionSettings
	{
		get
		{
			if (!siteHasTenantSettings.HasValue)
			{
				SPSiteSubscription siteSubscription = ((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					subscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					siteHasTenantSettings = subscriptionSettings != null;
				}
			}
			return subscriptionSettings;
		}
	}

	private string SelfServiceCreateBaseUrl
	{
		get
		{
			string text = string.Empty;
			if (TenantSubscriptionSettings == null || !SPSelfServiceCreateHelper.GetPortalUrlForTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref text) || string.IsNullOrEmpty(text))
			{
				text = ((UnsecuredLayoutsPageBase)this).Web.Site.ServerUrl;
			}
			return text.TrimEnd('/');
		}
	}

	private string ParentSiteUrl
	{
		get
		{
			if (string.IsNullOrEmpty(currentParentSiteUrl))
			{
				currentParentSiteUrl = GetParentSiteUrl();
			}
			return currentParentSiteUrl;
		}
	}

	private ProjectPolicyOption PolicyOption
	{
		get
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			if (!isPolicyOptionInit)
			{
				ProjectPolicyOption val = default(ProjectPolicyOption);
				if (((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription != null && SPSelfServiceCreateHelper.GetProjectPolicyFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref val))
				{
					policyOption = val;
				}
				else
				{
					policyOption = ProjectPolicyUtility.GetProjectPolicyOption(WebApplication);
				}
				isPolicyOptionInit = true;
			}
			return policyOption;
		}
	}

	private List<ProjectPolicyInfo> ProjectPolicyInfoList
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected O, but got Unknown
			if (projectPolicyInfoList == null)
			{
				if ((int)PolicyOption != 0)
				{
					if (((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription != null || WebApplication.SelfServiceCreateIndividualSite)
					{
						CheckParentSite();
						if (isCheckParentSitePassed)
						{
							SPSite val = new SPSite(currentParentSiteFullUrl);
							try
							{
								projectPolicyInfoList = ProjectPolicyUtility.GetProjectPolicyInfoListFromParentSite(val);
							}
							finally
							{
								((IDisposable)val)?.Dispose();
							}
						}
					}
					else if (CheckRootWebPermissions())
					{
						SPSite val2 = WebApplication.Sites["/"];
						try
						{
							projectPolicyInfoList = ProjectPolicyUtility.GetProjectPolicyInfoListFromRootSite(val2);
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				}
				if (projectPolicyInfoList != null)
				{
					projectPolicyInfoList.Sort();
				}
			}
			return projectPolicyInfoList;
		}
	}

	protected List<string> ProjectPolicyDescriptonList
	{
		get
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Invalid comparison between Unknown and I4
			if (projectPolicyDescriptonList == null)
			{
				projectPolicyDescriptonList = new List<string>();
				if (ProjectPolicyInfoList != null)
				{
					if ((int)PolicyOption == 1)
					{
						projectPolicyDescriptonList.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "NoProjectPolicyDescriptionForSsc", new object[0]));
					}
					foreach (ProjectPolicyInfo projectPolicyInfo in ProjectPolicyInfoList)
					{
						projectPolicyDescriptonList.Add(projectPolicyInfo.Description);
					}
				}
			}
			return projectPolicyDescriptonList;
		}
	}

	protected string ProjectPolicyDescriptonListAsString
	{
		get
		{
			DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<string>));
			using MemoryStream memoryStream = new MemoryStream();
			dataContractJsonSerializer.WriteObject(memoryStream, ProjectPolicyDescriptonList);
			return Encoding.UTF8.GetString(memoryStream.ToArray());
		}
	}

	private void LoadSiteNamePrefixes()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		StringCollection stringCollection = new StringCollection();
		foreach (SPPrefix item in (SPBaseCollection)WebApplication.Prefixes)
		{
			SPPrefix val = item;
			if ((int)val.PrefixType == 1)
			{
				stringCollection.Add(val.Name);
				text = val.Name;
			}
		}
		if (stringCollection.Count == 0)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoInclusionDefinedForSsc", new object[0]));
		}
		if (stringCollection.Count == 1)
		{
			((Control)(object)this).ViewState["SscPrefix"] = text;
			PanelPrefix.Visible = false;
			LabelSiteNamePrefix.Text += SPHttpUtility.HtmlEncode(text);
			return;
		}
		StringEnumerator enumerator2 = stringCollection.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				string current = enumerator2.Current;
				if (current.Length == 0)
				{
					DdlPrefix.Items.Add(new ListItem(SPResource.GetString(CultureInfo.CurrentUICulture, "RootNone", new object[0]), current));
				}
				else
				{
					DdlPrefix.Items.Add(new ListItem(current, current));
				}
			}
		}
		finally
		{
			if (enumerator2 is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	private void HandleError(string errorName, string errorMessage)
	{
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), errorName, "<script type=\"text/javascript\">if((_spBodyOnLoadFunctionNames != null) && (typeof(_spBodyOnLoadFunctionNames) != \"undefined\")) { g_errMsg = '" + errorMessage + "'; _spBodyOnLoadFunctionNames.push(\"SSC_MakeErrorStatus\"); }</script>");
		TxtTitle.Enabled = false;
		DdlPrefix.Enabled = false;
		BtnCreate.Enabled = false;
		((WebControl)(object)PickerAdmins).Enabled = false;
	}

	private string GetParentSiteUrl()
	{
		string text = null;
		if (((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription == null || !SPSelfServiceCreateHelper.GetParentSiteUrlFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref text) || text == null)
		{
			text = WebApplication.SelfServiceCreationParentSiteUrl;
		}
		if (!string.IsNullOrEmpty(text) && text.Contains("[%userid%]"))
		{
			string text2 = ((((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID != 1073741823) ? ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName : SPUtilityInternal.CurrentUserIdentity.Name);
			if (!string.IsNullOrEmpty(text2))
			{
				int num = text2.LastIndexOf("\\", StringComparison.OrdinalIgnoreCase);
				text2 = text2.Substring(num + 1);
				text = text.Replace("[%userid%]", text2);
			}
		}
		return text;
	}

	private void RegisterClientPermissionErrorScript(string targetUrl)
	{
		HandleError("SSC_StatusBar_NoPermissionsError", SPHttpUtility.EcmaScriptStringLiteralEncode(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "SscDlgErrorNoPermissions", new object[0]), new object[1] { targetUrl })));
	}

	private bool VerifyWebPermissions(SPWeb targetWeb, SPBasePermissions permissionMask, string targetUrl)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		bool flag = targetWeb != null && ((SPSecurableObject)targetWeb).DoesUserHavePermissions(permissionMask);
		if (!flag)
		{
			RegisterClientPermissionErrorScript(targetUrl);
		}
		return flag;
	}

	private bool CheckParentSiteConfiguration(string baseUrl, string parentSiteUrl, out string parentSiteFullUrl)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		bool result = true;
		bool flag = false;
		parentSiteFullUrl = baseUrl + ((parentSiteUrl != null) ? parentSiteUrl : ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl);
		if (parentSiteUrl.Length > 1)
		{
			parentSiteFullUrl = parentSiteFullUrl.TrimEnd('/');
			parentSiteUrl = parentSiteUrl.TrimEnd('/');
		}
		if (parentSiteUrl != null)
		{
			try
			{
				SPSite val = new SPSite(parentSiteFullUrl);
				try
				{
					if (val != null)
					{
						SPWeb val2 = new SPWeb(val, parentSiteFullUrl);
						try
						{
							if (!val2.Exists || !val2.ServerRelativeUrl.Equals(parentSiteUrl, StringComparison.OrdinalIgnoreCase))
							{
								flag = true;
								result = false;
							}
							else
							{
								result = VerifyWebPermissions(val2, (SPBasePermissions)8388608, parentSiteFullUrl);
								if (ChkWebConfidentialInfo != null && ChkWebConfidentialInfo.Visible)
								{
									ChkWebConfidentialInfo.Checked = val2.ContainsConfidentialInfo;
								}
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					else
					{
						flag = true;
						result = false;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch
			{
				flag = true;
				result = false;
			}
		}
		else
		{
			result = VerifyWebPermissions(((UnsecuredLayoutsPageBase)this).Web, (SPBasePermissions)8388608, parentSiteUrl);
		}
		if (flag)
		{
			HandleError("SSC_StatusBar_ParentConfigError", SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "SscDlgErrorParentSite", new object[0])));
		}
		return result;
	}

	private bool CheckRootWebPermissions()
	{
		if (!isCheckRootWebPermissionsCalled)
		{
			SPSite val = WebApplication.Sites["/"];
			SPWeb val2 = null;
			if (val != null)
			{
				val2 = val.RootWeb;
			}
			isCheckRootWebPermissionsPassed = VerifyWebPermissions(val2, (SPBasePermissions)4194304, ((val2 != null) ? val2.Url : "") + "/");
			isCheckRootWebPermissionsCalled = true;
		}
		return isCheckRootWebPermissionsPassed;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		base.OnLoad(e);
		ULS.SendTraceTag(3686730u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SelfServiceCreate:OnLoad: Start");
		if (!WebApplication.SelfServiceSiteCreationEnabled)
		{
			ULS.SendTraceTag(3686731u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SelfServiceCreate:OnLoad: Failure.  SSC is not enabled.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "SscIsNotEnabled", new object[0]));
		}
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)4194304))
		{
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		bool flag = WebApplication.SelfServiceCreateIndividualSite;
		bool flag2 = WebApplication.RequireContactForSelfServiceSiteCreation;
		bool flag3 = WebApplication.ShowStartASiteMenuItem;
		bool flag4 = false;
		string text = WebApplication.SelfServiceSiteCustomFormUrl;
		if (TenantSubscriptionSettings != null)
		{
			bool flag5 = default(bool);
			if (SPSelfServiceCreateHelper.GetShowStartASiteMenuItemFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref flag5))
			{
				flag3 = flag5;
			}
			if (SPSelfServiceCreateHelper.GetRequireSecondaryContactsFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref flag5))
			{
				flag2 = flag5;
			}
			string text2 = default(string);
			if (SPSelfServiceCreateHelper.GetCustomFormUrlFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref text2))
			{
				text = text2;
			}
			flag = true;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web) && SPSelfServiceCreateHelper.AllowSiteConfidentiality)
			{
				flag4 = true;
			}
		}
		if (((Control)(object)this).Page.Request.CurrentExecutionFilePath.Equals("/_layouts/15/SelfServiceCreate.aspx", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text) && !text.Equals("/_layouts/15/SelfServiceCreate.aspx"))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			Uri uri = new Uri(text);
			if (!string.IsNullOrEmpty(contextUri.Query))
			{
				text += (string.IsNullOrEmpty(uri.Query) ? contextUri.Query : contextUri.Query.Replace('?', '&'));
			}
			ULS.SendTraceTag(3686732u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SelfServiceCreate:OnLoad: Success");
			SPUtility.Redirect(text, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
		string parentSiteUrl = ParentSiteUrl;
		string selfServiceCreateBaseUrl = SelfServiceCreateBaseUrl;
		if (!flag3)
		{
			RegisterClientPermissionErrorScript(SPUrlUtility.CombineUrl(selfServiceCreateBaseUrl, parentSiteUrl));
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!flag)
			{
				LabelSiteNamePrefix.Text = SPHttpUtility.HtmlEncode(selfServiceCreateBaseUrl + "/");
				LoadSiteNamePrefixes();
				CheckRootWebPermissions();
			}
			else
			{
				PanelPrefix.Visible = false;
				CheckParentSite();
				if (parentSiteUrl != null)
				{
					((Control)(object)this).ViewState["SscPrefix"] = parentSiteUrl;
					LabelSiteNamePrefix.Text = SPHttpUtility.HtmlEncode(selfServiceCreateBaseUrl + parentSiteUrl);
					if (parentSiteUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						LabelSuffixSlash.Text = "";
					}
				}
				else
				{
					((Control)(object)this).ViewState["SscPrefix"] = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
					LabelSiteNamePrefix.Text = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).Web.Url);
				}
			}
			if (flag2)
			{
				SPPrincipalSource principalSource = PickerAdmins.PrincipalSource;
				PickerAdmins.PrincipalSource = (SPPrincipalSource)(principalSource & -2);
			}
			else
			{
				PanelSecondaryContact.Visible = false;
				PeoplePickerPadding.Visible = false;
			}
			if ((int)PolicyOption == 0 || ProjectPolicyInfoList == null || ProjectPolicyInfoList.Count == 0)
			{
				PanelProjectPolicy.Visible = false;
			}
			else
			{
				PopulateProjectPolicyDropDownList();
				PeoplePickerPadding.Visible = false;
			}
			if (flag4 && flag)
			{
				ChkWebConfidentialInfo.Visible = true;
				SPSelfServiceCreateHelper.InitializeSiteClassificationLearnMoreLink(LnkConfidentialInfoLearnMore, true);
			}
		}
		ULS.SendTraceTag(3686733u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SelfServiceCreate:OnLoad: Success");
	}

	private void PopulateProjectPolicyDropDownList()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		DropDownListProjectPolicy.Items.Clear();
		if ((int)PolicyOption == 1)
		{
			DropDownListProjectPolicy.Items.Add(new ListItem(SPResource.GetString(CultureInfo.CurrentUICulture, "NoProjectPolicyForSsc", new object[0]), string.Empty));
			LabelProjectPolicyDescription.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "NoProjectPolicyDescriptionForSsc", new object[0]));
		}
		else if (ProjectPolicyInfoList != null && ProjectPolicyInfoList.Count > 0)
		{
			LabelProjectPolicyDescription.Text = SPHttpUtility.HtmlEncode(ProjectPolicyInfoList[0].Description);
		}
		foreach (ProjectPolicyInfo projectPolicyInfo in ProjectPolicyInfoList)
		{
			DropDownListProjectPolicy.Items.Add(new ListItem(projectPolicyInfo.Name, ((object)projectPolicyInfo.ContentTypeId/*cast due to .constrained prefix*/).ToString()));
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!string.IsNullOrEmpty(TxtTitle.Text.Trim()))
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "SSC_EnableCreateButton", "<script type=\"text/javascript\">document.getElementById('" + BtnCreate.ClientID + "').disabled = false;</script>");
		}
	}

	protected string GetNewSiteUrl()
	{
		string text = (string)((Control)(object)this).ViewState["SscPrefix"];
		string text2 = ((text == null) ? (DdlPrefix.SelectedItem.Value + "/" + TxtTitle.Text.Trim()) : SPUrlUtility.CombineUrl(text, TxtTitle.Text.Trim()));
		if (text2[0] != '/')
		{
			text2 = "/" + text2;
		}
		if (text2.Length > 1024)
		{
			text2 = text2.Substring(0, 1024);
		}
		return SPUrlUtility.CombineUrl(SelfServiceCreateBaseUrl, text2);
	}

	private void AddUsersAsAdministrators(SPWeb newWeb, SPUserInfo[] userInfos)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		bool flag = true;
		if (WebApplication.ShouldSelfServiceCreateIndividualSite(newWeb))
		{
			bool flag2 = false;
			SPGroup val = null;
			string s = newWeb.AllProperties["vti_associateownergroup"] as string;
			if (int.TryParse(s, out var result) && result > 0)
			{
				val = newWeb.SiteGroups.GetByID(result);
				if (val != null)
				{
					val.Users.AddCollection(userInfos);
					flag2 = true;
				}
			}
			if (!flag2)
			{
				SPRoleAssignmentCollection roleAssignments = ((SPSecurableObject)newWeb).RoleAssignments;
				SPRoleDefinitionBindingCollection val2 = new SPRoleDefinitionBindingCollection();
				val2.Add(newWeb.RoleDefinitions.GetByType((SPRoleType)5));
				for (int i = 0; i < userInfos.Length; i++)
				{
					SPUserInfo val3 = userInfos[i];
					SPRoleAssignment val4 = new SPRoleAssignment(val3.LoginName, val3.Email, val3.Name, val3.Notes);
					val4.ImportRoleDefinitionBindings(val2);
					roleAssignments.Add(val4);
				}
			}
			return;
		}
		newWeb.SiteUsers.AddCollection(userInfos);
		for (int j = 0; j < userInfos.Length; j++)
		{
			SPUserInfo val5 = userInfos[j];
			SPUser byLoginNoThrow = newWeb.SiteUsers.GetByLoginNoThrow(val5.LoginName);
			if (byLoginNoThrow != null && ((SPMember)byLoginNoThrow).ID != 1073741823 && !byLoginNoThrow.IsSiteAdmin)
			{
				byLoginNoThrow.IsSiteAdmin = true;
				byLoginNoThrow.Update();
			}
		}
	}

	protected void BtnCreate_Click(object sender, EventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current != null && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SelfServiceCreateErrors) && TxtServerError != null)
		{
			TxtServerError.Visible = false;
		}
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		ULS.SendTraceTag(3686734u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SelfServiceCreate:OnClick: Start");
		string text = GetNewSiteUrl();
		string text2 = TxtTitle.Text.Trim();
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		val.Begin();
		SPUserInfo[] array = null;
		string text3 = null;
		string text4 = null;
		string text5 = null;
		if (PickerAdmins != null)
		{
			ArrayList resolvedEntities = PickerAdmins.ResolvedEntities;
			int count = resolvedEntities.Count;
			if (count != 0)
			{
				string value = ((((SPMember)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).ID != 1073741823) ? ((SPPrincipal)((UnsecuredLayoutsPageBase)this).Web.CurrentUser).LoginName : SPUtilityInternal.CurrentUserIdentity.Name);
				bool flag = false;
				array = (SPUserInfo[])(object)new SPUserInfo[count];
				count = 0;
				foreach (PickerEntity item in resolvedEntities)
				{
					PickerEntity val2 = item;
					array[count].LoginName = val2.Key;
					if (!flag && !val2.Key.Equals(value, StringComparison.CurrentCultureIgnoreCase))
					{
						flag = true;
					}
					array[count].Email = (string)val2.EntityData[PeopleInfo.Email];
					array[count].Name = val2.DisplayText;
					array[count].Notes = "";
					count++;
				}
				if (!flag)
				{
					ULS.SendTraceTag(3686735u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "SelfServiceCreate:OnClick: Failure!  Secondary admin is not valid.");
					throw new SPException(((UnsecuredLayoutsPageBase)this).GetResourceString("scsignup_admins_error", new object[0]));
				}
				text3 = array[0].LoginName;
				text5 = array[0].Email;
			}
		}
		SPWeb val3;
		try
		{
			bool value2 = SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "CreateFromSiteMaster");
			val3 = WebApplication.SelfServiceCreate(((UnsecuredLayoutsPageBase)this).Web, text, text2, (string)null, text3, text4, text5, WebApplication.CompatibilityRange.DefaultCompatibilityLevel, value2);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3686736u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "SelfServiceCreate:OnClick: Failure!  Exception: " + ex.ToString());
			if (ex is SPException && SPContext.Current != null && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SelfServiceCreateErrors) && TxtServerError != null)
			{
				TxtServerError.Visible = true;
				if (!SPKillSwitch.IsActivated(EncodeTxtServerErrorKillSwitch, "11/21/2017", "SelfServiceCreate_EncodeTxtServerError"))
				{
					TxtServerError.Text = SPHttpUtility.HtmlEncode(ex.Message);
				}
				else
				{
					TxtServerError.Text = ex.Message;
				}
				val.EndScriptAndContinueResponse("window.setTimeout('UpdateSSCDialogPageSize()', 0);");
				return;
			}
			throw;
		}
		bool flag2 = WebApplication.RequireContactForSelfServiceSiteCreation;
		bool flag3 = default(bool);
		if (TenantSubscriptionSettings != null && SPSelfServiceCreateHelper.GetRequireSecondaryContactsFromTenant(((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription, ref flag3))
		{
			flag2 = flag3;
		}
		if (flag2 && array != null)
		{
			val3.AllowUnsafeUpdates = true;
			AddUsersAsAdministrators(val3, array);
		}
		if (!val3.IsRootWeb && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web) && ChkWebConfidentialInfo.Visible)
		{
			bool allowUnsafeUpdates = val3.AllowUnsafeUpdates;
			try
			{
				val3.AllowUnsafeUpdates = true;
				val3.ContainsConfidentialInfo = ChkWebConfidentialInfo.Checked;
				GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					ULS.SendTraceTag(8988194u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "Added Additional Permission AddAndCustomizePages to set web's site confidentiality flag at URL: " + val3.Url);
					val3.Update();
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(5566796u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "SelfServiceCreate:OnClick: Failure while updating ContainsConfidentialInfo subweb flag! Exception: {0}", new object[1] { ex2 });
				throw;
			}
			finally
			{
				val3.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		if (DropDownListProjectPolicy.Items.Count > 0)
		{
			string selectedValue = DropDownListProjectPolicy.SelectedValue;
			if (!string.IsNullOrEmpty(selectedValue))
			{
				((StringDictionary)(object)val3.Properties)["ProjectPolicyId"] = selectedValue;
				val3.Properties.Update();
				ProjectPolicyUtility.MarkAsHavingExpirationPolicy(val3);
			}
		}
		string g = "15A572C6-E545-4D32-897A-BAB6F5846E18";
		string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "Context");
		if (string.Equals(value3, "Feed", StringComparison.OrdinalIgnoreCase) && val3.Features[new Guid(g)] != null)
		{
			text += "/newsfeed.aspx";
		}
		string text6 = "var navurl = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "';\r\n                                if (parent && Boolean(top) && Boolean(top.postMessage))\r\n                                    top.postMessage(\"NavigateParent=\" + navurl, \"*\");\r\n                                else\r\n                                    window.location.href = navurl;";
		ULS.SendTraceTag(3686737u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "SelfServiceCreate:OnClick: Success");
		val.EndScript(text6);
	}

	protected void SiteAlreadyExistsServerValidate(object sender, ServerValidateEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		string newSiteUrl = GetNewSiteUrl();
		try
		{
			SPSite val = new SPSite(newSiteUrl);
			try
			{
				if (val != null)
				{
					SPWeb val2 = new SPWeb(val, newSiteUrl);
					try
					{
						if (val2.Exists && val2.Url.Equals(newSiteUrl, StringComparison.OrdinalIgnoreCase))
						{
							e.IsValid = false;
							return;
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
		}
		e.IsValid = true;
	}

	private void CheckParentSite()
	{
		if (!isCheckParentSiteCalled)
		{
			isCheckParentSitePassed = CheckParentSiteConfiguration(SelfServiceCreateBaseUrl, ParentSiteUrl, out currentParentSiteFullUrl);
			isCheckParentSiteCalled = true;
		}
	}
}
