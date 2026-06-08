using System;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class NewSubwebPage : WebAdminPageBase
{
	private const string KEY_LANGUAGE = "Language";

	private bool m_bTopNavOverride;

	private bool m_bQuickLaunchOverride;

	protected InputFormSection idUrlSection;

	protected InputFormSection idPermSection;

	protected InputFormSection OnNavSection;

	protected InputFormSection NavInheritSection;

	protected InputFormControl OnQuickLaunchControl;

	protected InputFormControl OnTopNavControl;

	protected TextBox TxtCreateSubwebName;

	protected TextBox TxtCreateSubwebTitle;

	protected TextBox TxtCreateSubwebDescription;

	protected CheckBox ChkWebConfidentialInfo;

	protected HyperLink LnkConfidentialInfoLearnMore;

	protected Button BtnCreateSubweb;

	protected DropDownList DdlCreateSubwebLCID;

	protected HtmlInputRadioButton RadCreateInheritedSubweb;

	protected HtmlInputRadioButton RadCreateUniqueSubweb;

	protected HtmlInputRadioButton RadOnQuickLaunch;

	protected HtmlInputRadioButton RadOffQuickLaunch;

	protected HtmlInputRadioButton RadOnTopNav;

	protected HtmlInputRadioButton RadOffTopNav;

	protected HtmlInputRadioButton RadUniqueNav;

	protected HtmlInputRadioButton RadSharedNav;

	protected HtmlInputHidden HiddenFeatureDependencyErrorBehavior;

	protected PlaceHolder PanelLanguage;

	protected DelegateControl DelctlCreateSitePanel1;

	protected TemplatePicker InputFormTemplatePickerControl;

	protected bool QuickLaunchOverride
	{
		get
		{
			return m_bQuickLaunchOverride;
		}
		set
		{
			m_bQuickLaunchOverride = value;
		}
	}

	public override string PageToRedirectOnCancel => SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Context.Request, KEY_CancelSource);

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)8388608;

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RedirectToOneDrivePageIfDonMTSettingIsOn();
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		if (availableProvider.QueryForTopControlElement(SPControl.GetContextWeb(((Control)(object)this).Context), string.Empty, "TopNavigationDataSource") != null)
		{
			m_bTopNavOverride = true;
		}
		if (availableProvider.QueryForTopControlElement(SPControl.GetContextWeb(((Control)(object)this).Context), string.Empty, "QuickLaunchDataSource") != null)
		{
			m_bQuickLaunchOverride = true;
		}
		try
		{
			SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
			if (contextWeb.AllProperties.ContainsKey("AllowSubwebsOnTopNavigation"))
			{
				if (string.Compare((string)contextWeb.AllProperties["AllowSubwebsOnTopNavigation"], "false", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					m_bTopNavOverride = true;
				}
				else
				{
					m_bTopNavOverride = false;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			SPWeb contextWeb2 = SPControl.GetContextWeb(((Control)(object)this).Context);
			if (contextWeb2.AllProperties.ContainsKey("AllowSubwebsOnQuickLaunch"))
			{
				if (string.Compare((string)contextWeb2.AllProperties["AllowSubwebsOnQuickLaunch"], "false", StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					m_bQuickLaunchOverride = true;
				}
				else
				{
					m_bQuickLaunchOverride = false;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		base.OnLoad(e);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		PanelLanguage.Visible = false;
		if (!((Page)(object)this).IsPostBack)
		{
			((Control)(object)this).EnsureChildControls();
			if (m_bTopNavOverride && m_bQuickLaunchOverride)
			{
				((Control)(object)OnNavSection).Visible = false;
				RadOffTopNav.Checked = true;
				RadOffQuickLaunch.Checked = true;
			}
			else if (m_bTopNavOverride)
			{
				RadOffTopNav.Checked = true;
				((Control)(object)OnTopNavControl).Visible = false;
			}
			else if (m_bQuickLaunchOverride)
			{
				RadOffQuickLaunch.Checked = true;
				((Control)(object)OnQuickLaunchControl).Visible = false;
			}
			bool useShared = contextWeb.Navigation.UseShared;
			bool flag = false;
			flag = ((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)2048);
			if (useShared)
			{
				RadOffTopNav.Checked = true;
				((Control)(object)OnTopNavControl).Visible = false;
			}
			if (!flag)
			{
				RadOffTopNav.Checked = true;
				RadOffQuickLaunch.Checked = true;
				((Control)(object)OnNavSection).Visible = false;
			}
			if (!useShared && !contextWeb.IsRootWeb)
			{
				RadUniqueNav.Checked = true;
			}
			if (!((SPSecurableObject)contextWeb).DoesUserHavePermissions((SPBasePermissions)1073741824))
			{
				RadCreateUniqueSubweb.Checked = true;
				RadCreateInheritedSubweb.Checked = false;
				RadCreateInheritedSubweb.Disabled = true;
			}
			int compatibilityLevel = contextWeb.Site.CompatibilityLevel;
			InputFormTemplatePickerControl.CompatibilityRange = new SPCompatibilityRange(compatibilityLevel, compatibilityLevel);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				if (((UnsecuredLayoutsPageBase)this).Web.ContainsConfidentialInfo)
				{
					ChkWebConfidentialInfo.Checked = true;
				}
				else if (!DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web) || !SPSelfServiceCreateHelper.AllowSiteConfidentiality)
				{
					ChkWebConfidentialInfo.Visible = false;
				}
				SPSelfServiceCreateHelper.InitializeSiteClassificationLearnMoreLink(LnkConfidentialInfoLearnMore, ChkWebConfidentialInfo.Visible);
			}
		}
		SPFeatureActivationManager.ProvisionFieldsAndContentTypes(((Control)(object)this).Context);
	}

	protected void BtnCreateSubweb_Click(object sender, EventArgs e)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Invalid comparison between Unknown and I4
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		if (!((Control)(object)this).Page.IsValid || ((Control)(object)this).Page.IsCallback)
		{
			return;
		}
		ULS.SendTraceTag(3549253u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "NewSubwebPage.BtnCreateSubweb_Click: start");
		string text = ((TxtCreateSubwebName.Text == "") ? null : TxtCreateSubwebName.Text.Trim());
		uint num = uint.Parse(InputFormTemplatePickerControl.SelectedWebLanguage);
		string text2 = SPControl.GetContextWeb(((Control)(object)this).Context).Site.Url + "/" + text;
		string strWebTemplate = null;
		SPWeb val = ((UnsecuredLayoutsPageBase)this).Web.Webs.Add(text2, text, (TxtCreateSubwebTitle.Text == "") ? null : TxtCreateSubwebTitle.Text.Trim(), (TxtCreateSubwebDescription.Text == "") ? null : TxtCreateSubwebDescription.Text.Trim(), num, (string)null, RadCreateUniqueSubweb.Checked, false);
		try
		{
			if (InputFormTemplatePickerControl.SelectedWebTemplate != null && InputFormTemplatePickerControl.SelectedWebTemplate.Length <= 127)
			{
				strWebTemplate = InputFormTemplatePickerControl.SelectedWebTemplate;
			}
			DelctlCreateSitePanel1.CallFormSaveForChildren((object)val);
			SPFeatureDependencyErrorBehavior featureDependencyErrorBehavior = TemplatePickerUtil.GetFeatureDependencyErrorBehavior((LayoutsPageBase)(object)this, HiddenFeatureDependencyErrorBehavior);
			ULS.SendTraceTag(3549254u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)15, "NewSubwebPage.BtnCreateSubweb_Click: success");
			if (val.UIVersion >= 15 && ChkWebConfidentialInfo.Visible && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.DLPLite, SPContext.Current, ((UnsecuredLayoutsPageBase)this).Web))
			{
				val.ContainsConfidentialInfo = ChkWebConfidentialInfo.Checked;
				val.Update();
			}
			TemplatePickerUtil.ApplyWebTemplateAndRedirect(val, strWebTemplate, !RadUniqueNav.Checked, !RadOffTopNav.Checked, !RadOffQuickLaunch.Checked, (Page)(object)this, bDeleteOnError: true, featureDependencyErrorBehavior, out var featureDependencyErrors);
			if ((int)featureDependencyErrorBehavior == 2 && featureDependencyErrors != null)
			{
				if (SPLongOperation.CurrentLongOperation != null)
				{
					ULS.SendTraceTag(3008534u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)10, "There must be no current long operation. Page='newsbweb.aspx', ParentWeb='{0}', SubWeb='{1}', Behavior={2}", new object[3]
					{
						((UnsecuredLayoutsPageBase)this).Web.Url,
						text,
						featureDependencyErrorBehavior
					});
				}
				else
				{
					TemplatePickerUtil.ShowFeatureDependencyErrors((Page)(object)this, HiddenFeatureDependencyErrorBehavior, BtnCreateSubweb, featureDependencyErrors);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
