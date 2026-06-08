using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.ApplicationPages;

public class FormSettings : LayoutsPageBase
{
	private const string MsieIdentifier = "MSIE";

	private const string TridentIdentifier = "Trident";

	private InputFormSection _formSettingsOptionSection;

	private Panel _messagePanel;

	private Panel _contentTypePanel;

	private Panel _formSettingsOptionNewPanel;

	private Panel _formSettingsOptionEditPanel;

	private Panel _formSettingsOptionDisabledPanel;

	private Panel _formSettingsOptionDownloadPanel;

	private Panel _deleteFormOptionPanel;

	private Panel _formSettingsOptionUnlicensed;

	private Panel _formTypesPanel;

	private ButtonSection _customizeButtons;

	private ButtonSection _messageButtons;

	private HtmlInputHidden _clientDataSPListId;

	private HtmlInputHidden _clientDataSiteUrl;

	private HtmlInputHidden _clientDataContentType;

	private HtmlInputHidden _ipfsEnabled;

	private System.Web.UI.WebControls.DropDownList _contentTypeDropDownList;

	private System.Web.UI.WebControls.CheckBox _deleteFormCheckBox;

	private System.Web.UI.WebControls.CheckBox _formSettingsOptionRevertInfoPathEnabledListUnlicensed;

	private HtmlInputRadioButton _infoPathEnableNewRadioButton;

	private HtmlInputRadioButton _infoPathEnableEditRadioButton;

	private HtmlInputRadioButton _revertInfoPathEnabledListRadioButton;

	private EncodedLiteral _formSettingsPageDesc;

	private Label _labelErrorMessage;

	private string _siteUrl;

	private string _listId;

	private SPList _list;

	private bool _isUserLicensed;

	private List<SPContentType> _validContentTypes;

	private bool _isIPFSEnabled;

	private bool? powerAppsFeaturesEnabled = null;

	protected static readonly Guid PowerAppsLicensing = new Guid("43798c79-bc82-4957-9675-ddd66c043e8a");

	private static readonly Guid PowerAppsDependsOnOidcKillSwitch = new Guid("bd274ed6-5ac3-4f8f-a74b-2e3232627da7");

	private static readonly Guid ShowPowerAppsWhenIPFSIsDisabled = new Guid("220ab817-2c29-4c6a-9e4b-271d43cc4fa4");

	protected static readonly Guid AddLinkToAppDetailsKillSwitch = new Guid("4276a615-dc61-493c-a1e2-407f612a46eb");

	private static readonly Guid MustPublishFromPowerAppsKillSwitch = new Guid("35145c6e-dd57-4a72-9fd4-f2af08762f37");

	protected InputFormSection FormSettingsOptionSection
	{
		get
		{
			return _formSettingsOptionSection;
		}
		set
		{
			_formSettingsOptionSection = value;
		}
	}

	protected Panel MessagePanel
	{
		get
		{
			return _messagePanel;
		}
		set
		{
			_messagePanel = value;
		}
	}

	protected Panel FormTypesPanel
	{
		get
		{
			return _formTypesPanel;
		}
		set
		{
			_formTypesPanel = value;
		}
	}

	protected Panel ContentTypePanel
	{
		get
		{
			return _contentTypePanel;
		}
		set
		{
			_contentTypePanel = value;
		}
	}

	protected Panel FormSettingsOptionNewPanel
	{
		get
		{
			return _formSettingsOptionNewPanel;
		}
		set
		{
			_formSettingsOptionNewPanel = value;
		}
	}

	protected Panel FormSettingsOptionEditPanel
	{
		get
		{
			return _formSettingsOptionEditPanel;
		}
		set
		{
			_formSettingsOptionEditPanel = value;
		}
	}

	protected Panel DeleteFormOptionPanel
	{
		get
		{
			return _deleteFormOptionPanel;
		}
		set
		{
			_deleteFormOptionPanel = value;
		}
	}

	protected Panel FormSettingsOptionDisabledPanel
	{
		get
		{
			return _formSettingsOptionDisabledPanel;
		}
		set
		{
			_formSettingsOptionDisabledPanel = value;
		}
	}

	protected Panel FormSettingsOptionDownloadPanel
	{
		get
		{
			return _formSettingsOptionDownloadPanel;
		}
		set
		{
			_formSettingsOptionDownloadPanel = value;
		}
	}

	protected Panel FormSettingsOptionUnlicensed
	{
		get
		{
			return _formSettingsOptionUnlicensed;
		}
		set
		{
			_formSettingsOptionUnlicensed = value;
		}
	}

	protected System.Web.UI.WebControls.DropDownList ContentTypeDropDownList
	{
		get
		{
			return _contentTypeDropDownList;
		}
		set
		{
			_contentTypeDropDownList = value;
		}
	}

	protected HtmlInputRadioButton InfoPathEnableNewRadioButton
	{
		get
		{
			return _infoPathEnableNewRadioButton;
		}
		set
		{
			_infoPathEnableNewRadioButton = value;
		}
	}

	protected HtmlInputRadioButton InfoPathEnableEditRadioButton
	{
		get
		{
			return _infoPathEnableEditRadioButton;
		}
		set
		{
			_infoPathEnableEditRadioButton = value;
		}
	}

	protected HtmlInputRadioButton RevertInfoPathEnabledListRadioButton
	{
		get
		{
			return _revertInfoPathEnabledListRadioButton;
		}
		set
		{
			_revertInfoPathEnabledListRadioButton = value;
		}
	}

	protected HtmlInputRadioButton UseDefaultForms { get; set; }

	protected HtmlInputRadioButton UseInfoPathForms { get; set; }

	protected HtmlInputRadioButton UsePowerAppsForms { get; set; }

	protected HtmlInputRadioButton UseInfoPathFormsCT { get; set; }

	protected HtmlAnchor CreatePowerAppsFormLink { get; set; }

	protected HtmlAnchor ModifyPowerAppsFormLink { get; set; }

	protected HtmlAnchor AppDetailsFormLink { get; set; }

	protected HtmlAnchor DeletePowerAppsFormLink { get; set; }

	protected HtmlGenericControl InfoPathFormsSection { get; set; }

	protected HtmlGenericControl InfoPathFormsCTSection { get; set; }

	protected HtmlAnchor CreateInfoPathFormLink { get; set; }

	protected HtmlAnchor ModifyInfoPathFormLink { get; set; }

	protected HtmlAnchor DeleteInfoPathFormLink { get; set; }

	private bool PowerAppsFeaturesEnabled
	{
		get
		{
			if (!powerAppsFeaturesEnabled.HasValue)
			{
				if (!SPKillSwitch.IsActivated(PowerAppsDependsOnOidcKillSwitch, "08/31/2017", "Check if OIDC is enabled"))
				{
					powerAppsFeaturesEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AuthZenUseOpenIdConnectProtocol);
				}
				else
				{
					powerAppsFeaturesEnabled = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerApps) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppListForms);
				}
				ULS.SendTraceTag(24160074u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "PowerApps enabled: {0}", PowerAppsFeaturesEnabled);
			}
			return powerAppsFeaturesEnabled.Value;
		}
	}

	private string PowerAppDetailsLinkTemplate
	{
		get
		{
			string text = "https://web.powerapps.com/apps/{0}/details";
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleTestEnvironment))
			{
				text = "https://tip1.web.powerapps.com/apps/{0}/details";
			}
			ULS.SendTraceTag(34436673u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "PowerAppDetailsLinkTemplate: {0}", text);
			return text;
		}
	}

	protected System.Web.UI.WebControls.CheckBox DeleteFormCheckBox
	{
		get
		{
			return _deleteFormCheckBox;
		}
		set
		{
			_deleteFormCheckBox = value;
		}
	}

	protected System.Web.UI.WebControls.CheckBox FormSettingsOptionRevertInfoPathEnabledListUnlicensed
	{
		get
		{
			return _formSettingsOptionRevertInfoPathEnabledListUnlicensed;
		}
		set
		{
			_formSettingsOptionRevertInfoPathEnabledListUnlicensed = value;
		}
	}

	protected ButtonSection CustomizeButtons
	{
		get
		{
			return _customizeButtons;
		}
		set
		{
			_customizeButtons = value;
		}
	}

	protected ButtonSection MessageButtons
	{
		get
		{
			return _messageButtons;
		}
		set
		{
			_messageButtons = value;
		}
	}

	protected HtmlInputHidden ClientDataSiteUrl
	{
		get
		{
			return _clientDataSiteUrl;
		}
		set
		{
			_clientDataSiteUrl = value;
		}
	}

	protected HtmlInputHidden ClientDataSPListId
	{
		get
		{
			return _clientDataSPListId;
		}
		set
		{
			_clientDataSPListId = value;
		}
	}

	protected HtmlInputHidden ClientDataContentType
	{
		get
		{
			return _clientDataContentType;
		}
		set
		{
			_clientDataContentType = value;
		}
	}

	protected HtmlInputHidden IPFSEnabled
	{
		get
		{
			return _ipfsEnabled;
		}
		set
		{
			_ipfsEnabled = value;
		}
	}

	protected HtmlInputHidden UserLicensed { get; set; }

	protected HtmlInputHidden DeleteInfoPathForms { get; set; }

	protected HtmlGenericControl PowerAppsData { get; set; }

	protected HtmlGenericControl PowerAppsButtons { get; set; }

	protected HtmlTableRow PowerAppsDataContainer { get; set; }

	protected PlaceHolder FormSettingsDescContainer { get; set; }

	protected PlaceHolder FormSettingsDescContainerPowerApps { get; set; }

	protected ScriptBlock PowerAppsScript { get; set; }

	protected EncodedLiteral FormSettingsPageDesc
	{
		get
		{
			return _formSettingsPageDesc;
		}
		set
		{
			_formSettingsPageDesc = value;
		}
	}

	protected Label LabelErrorMessage
	{
		get
		{
			return _labelErrorMessage;
		}
		set
		{
			_labelErrorMessage = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		GetPageDetails();
		if (!((Page)this).IsPostBack)
		{
			SiteAndWebCache siteAndWebCache = SiteAndWebCache.Fetch();
			_isUserLicensed = siteAndWebCache.IsUserLicensedForIPFS();
			_isIPFSEnabled = GetIPFSEnabled();
			SetPowerAppsVisibility();
			CheckUserPermission();
			GetContentTypes();
			SetVisibilityMode();
			PopulateOptionSection();
			CreateArgumentsForClient();
			if (PowerAppsFeaturesEnabled)
			{
				WritePowerAppsData();
			}
		}
	}

	private static bool GetIPFSEnabled()
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS);
		ULS.SendTraceTag(5641608u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Farm-level IPFS setting: AllowUserFormBrowserEnabling - {0}, AllowUserFormBrowserRendering - {1}.", FormsService.GetLocal().AllowUserFormBrowserEnabling, FormsService.GetLocal().AllowUserFormBrowserRendering);
		if (!flag)
		{
			if (!FormsService.GetLocal().AllowUserFormBrowserEnabling)
			{
				return FormsService.GetLocal().AllowUserFormBrowserRendering;
			}
			return true;
		}
		SPServiceContext current = SPServiceContext.Current;
		ULS.SendTraceTag(5641609u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Tenant-level IPFS setting: AllowUserFormBrowserEnabling - {0}, AllowUserFormBrowserRendering - {1}", SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", current), SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", current));
		if (!FormsService.GetLocal().AllowUserFormBrowserEnabling || !SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Enabling", current))
		{
			if (FormsService.GetLocal().AllowUserFormBrowserRendering)
			{
				return SiteSubscriptionUtils.GetBooleanProperty("InfoPath_AllowUserFormBrowser_Rendering", current);
			}
			return false;
		}
		return true;
	}

	private void SetPowerAppsVisibility()
	{
		PowerAppsButtons.Visible = PowerAppsFeaturesEnabled;
		PowerAppsDataContainer.Visible = PowerAppsFeaturesEnabled;
		FormSettingsDescContainer.Visible = !PowerAppsFeaturesEnabled;
		FormSettingsDescContainerPowerApps.Visible = PowerAppsFeaturesEnabled;
		((Control)(object)PowerAppsScript).Visible = PowerAppsFeaturesEnabled;
	}

	private void GetPageDetails()
	{
		_list = SPContext.Current.List;
		if (_list == null)
		{
			string text = SPWeb.OriginalBaseUrl(HttpContext.Current.Request);
			ULS.SendTraceTag(1832018284u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Medium, "Unable to get the SharePoint List from url {0}", text);
			SPUtility.TransferToErrorPage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSettingsErrorMessageInvalidList));
		}
		_listId = _list.ID.ToString();
		_siteUrl = _list.ParentWeb.Url;
	}

	private void CheckUserPermission()
	{
		if (!SPFormsSettings.CanCustomizeForms(_list))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
	}

	private void GetContentTypes()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		_validContentTypes = new List<SPContentType>();
		SPContentTypeCollection contentTypes = _list.ContentTypes;
		if (contentTypes == null)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		if (_list.ContentTypesEnabled)
		{
			foreach (SPContentType item in (SPBaseCollection)contentTypes)
			{
				SPContentType val = item;
				if (!SkipContentType(val))
				{
					_validContentTypes.Add(val);
				}
			}
			return;
		}
		if (!SkipContentType(contentTypes[0]))
		{
			_validContentTypes.Add(contentTypes[0]);
		}
	}

	private bool SkipContentType(SPContentType contentType)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		if (SPKillSwitch.IsActivated(PowerAppsLicensing, "01/08/2017", "STS_FormSettings_ShowPowerAppsWhenUserNotLicensed") && !_isUserLicensed && !ListItemSolution.DetectIfListInfoPathEnabled(_list, contentType.Id))
		{
			return true;
		}
		if (!contentType.Sealed && !contentType.Hidden && !(contentType.Group == "_Hidden") && !contentType.ReadOnly)
		{
			return ((object)contentType.Parent.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.Folder);
		}
		return true;
	}

	private void PopulateOptionSection()
	{
		if (!SPKillSwitch.IsActivated(PowerAppsLicensing, "01/08/2017", "STS_FormSettings_ShowPowerAppsWhenUserNotLicensed"))
		{
			if (_validContentTypes.Count > 1)
			{
				PopulateContentTypeDropDownList();
			}
			else
			{
				PopulateContentTypeSingleItem();
			}
			if (_ipfsEnabled != null)
			{
				_ipfsEnabled.Value = (_isIPFSEnabled ? "true" : "false");
			}
			if (UserLicensed != null)
			{
				UserLicensed.Value = (_isUserLicensed ? "true" : "false");
			}
		}
		else
		{
			if (_validContentTypes.Count > 1 || !_isUserLicensed)
			{
				PopulateContentTypeDropDownList();
			}
			else
			{
				PopulateContentTypeSingleItem();
			}
			if (_ipfsEnabled != null)
			{
				_ipfsEnabled.Value = (_isIPFSEnabled ? "true" : "false");
			}
		}
	}

	private void PopulateContentTypeDropDownList()
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		_contentTypePanel.Visible = true;
		bool flag = false;
		bool flag2 = false;
		if (PowerAppsFeaturesEnabled)
		{
			InfoPathFormsSection.Visible = false;
			UseInfoPathForms.Disabled = true;
			flag2 = SPFormsSettings.HasPowerAppsFormActivated(_list);
			SetPowerAppsSettings(flag2);
			CreateInfoPathFormLink.Visible = false;
			ModifyInfoPathFormLink.Visible = false;
			DeleteInfoPathFormLink.Visible = false;
		}
		else
		{
			FormTypesPanel.Visible = false;
		}
		foreach (SPContentType validContentType in _validContentTypes)
		{
			string name = validContentType.Name;
			bool flag3 = ListItemSolution.DetectIfListInfoPathEnabled(_list, validContentType.Id);
			bool infoPathSolutionExists = !string.IsNullOrEmpty(ListItemSolution.SolutionName(_list, validContentType.Id));
			string value = CreateContentTypeInfoForClient(validContentType.Id, flag3, infoPathSolutionExists);
			flag = flag || flag3;
			ContentTypeDropDownList.Items.Add(new System.Web.UI.WebControls.ListItem(name, value));
		}
		if (!PowerAppsFeaturesEnabled)
		{
			return;
		}
		if (!flag2 && flag)
		{
			UseInfoPathFormsCT.Checked = true;
		}
		if (flag2 || !flag)
		{
			InfoPathEnableNewRadioButton.Disabled = true;
			InfoPathEnableEditRadioButton.Disabled = true;
			RevertInfoPathEnabledListRadioButton.Disabled = true;
			ContentTypeDropDownList.Enabled = false;
		}
		if (flag)
		{
			UseDefaultForms.Disabled = true;
		}
		if (SPKillSwitch.IsActivated(ShowPowerAppsWhenIPFSIsDisabled, "08/31/2017", "STS_FormSettings_ShowPowerAppsWhenIPFSDisabled"))
		{
			return;
		}
		if (!SPKillSwitch.IsActivated(PowerAppsLicensing, "01/08/2017", "STS_FormSettings_ShowPowerAppsWhenUserNotLicensed"))
		{
			if (!flag && (!_isIPFSEnabled || !_isUserLicensed))
			{
				UseInfoPathFormsCT.Disabled = true;
				InfoPathEnableNewRadioButton.Disabled = true;
				ContentTypeDropDownList.Enabled = false;
			}
			else if (!_isIPFSEnabled || !_isUserLicensed)
			{
				InfoPathEnableNewRadioButton.Disabled = true;
			}
		}
		else if (!_isIPFSEnabled && !flag)
		{
			UseInfoPathFormsCT.Disabled = true;
			InfoPathEnableNewRadioButton.Disabled = true;
			ContentTypeDropDownList.Enabled = false;
		}
		else if (!_isIPFSEnabled)
		{
			InfoPathEnableNewRadioButton.Disabled = true;
		}
	}

	private void PopulateContentTypeSingleItem()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		if (_validContentTypes.Count != 1)
		{
			return;
		}
		SPContentType val = _validContentTypes[0];
		bool flag = ListItemSolution.DetectIfListInfoPathEnabled(_list, val.Id);
		bool flag2 = !string.IsNullOrEmpty(ListItemSolution.SolutionName(_list, val.Id));
		_contentTypePanel.Visible = false;
		if (!SPKillSwitch.IsActivated(PowerAppsLicensing, "01/08/2017", "STS_FormSettings_ShowPowerAppsWhenUserNotLicensed"))
		{
			if (PowerAppsFeaturesEnabled)
			{
				InfoPathFormsCTSection.Visible = false;
				bool flag3 = SPFormsSettings.HasPowerAppsFormActivated(_list);
				SetPowerAppsSettings(flag3);
				CreateInfoPathFormLink.Visible = !flag2 && _isIPFSEnabled && _isUserLicensed;
				ModifyInfoPathFormLink.Visible = flag2;
				DeleteInfoPathFormLink.Visible = flag2;
				if (!flag3 && flag)
				{
					UseInfoPathForms.Checked = true;
					DeleteInfoPathFormLink.Style["display"] = "none";
				}
				else
				{
					UseInfoPathForms.Disabled = true;
				}
				_formSettingsOptionNewPanel.Visible = false;
				_formSettingsOptionEditPanel.Visible = false;
				DisableInfoPathIpfsPanels();
			}
			else if (_isIPFSEnabled)
			{
				FormTypesPanel.Visible = false;
				_formSettingsOptionNewPanel.Visible = !flag && _isUserLicensed;
				_formSettingsOptionEditPanel.Visible = flag;
				if (_formSettingsOptionDisabledPanel != null)
				{
					_formSettingsOptionDisabledPanel.Visible = !flag && !_isUserLicensed;
				}
				if (_formSettingsOptionDownloadPanel != null)
				{
					_formSettingsOptionDownloadPanel.Visible = false;
				}
			}
			else
			{
				FormTypesPanel.Visible = false;
				if (_formSettingsOptionDisabledPanel != null && _formSettingsOptionDownloadPanel != null)
				{
					_formSettingsOptionNewPanel.Visible = false;
					_formSettingsOptionEditPanel.Visible = false;
					_formSettingsOptionDisabledPanel.Visible = !flag2;
					_formSettingsOptionDownloadPanel.Visible = flag2;
				}
				else
				{
					_formSettingsOptionNewPanel.Visible = !flag;
					_formSettingsOptionEditPanel.Visible = flag;
				}
			}
		}
		else if (_isUserLicensed)
		{
			if (!SPKillSwitch.IsActivated(ShowPowerAppsWhenIPFSIsDisabled, "08/31/2017", "STS_FormSettings_ShowPowerAppsWhenIPFSDisabled"))
			{
				if (PowerAppsFeaturesEnabled)
				{
					InfoPathFormsCTSection.Visible = false;
					bool flag4 = SPFormsSettings.HasPowerAppsFormActivated(_list);
					SetPowerAppsSettings(flag4);
					CreateInfoPathFormLink.Visible = !flag2 && _isIPFSEnabled;
					ModifyInfoPathFormLink.Visible = flag2;
					DeleteInfoPathFormLink.Visible = flag2;
					if (!flag4 && flag)
					{
						UseInfoPathForms.Checked = true;
						DeleteInfoPathFormLink.Style["display"] = "none";
					}
					else
					{
						UseInfoPathForms.Disabled = true;
					}
					_formSettingsOptionNewPanel.Visible = false;
					_formSettingsOptionEditPanel.Visible = false;
					DisableInfoPathIpfsPanels();
				}
				else if (_isIPFSEnabled)
				{
					FormTypesPanel.Visible = false;
					_formSettingsOptionNewPanel.Visible = !flag;
					_formSettingsOptionEditPanel.Visible = flag;
					DisableInfoPathIpfsPanels();
				}
				else
				{
					FormTypesPanel.Visible = false;
					if (_formSettingsOptionDisabledPanel != null && _formSettingsOptionDownloadPanel != null)
					{
						_formSettingsOptionNewPanel.Visible = false;
						_formSettingsOptionEditPanel.Visible = false;
						_formSettingsOptionDisabledPanel.Visible = !flag2;
						_formSettingsOptionDownloadPanel.Visible = flag2;
					}
					else
					{
						_formSettingsOptionNewPanel.Visible = !flag;
						_formSettingsOptionEditPanel.Visible = flag;
					}
				}
			}
			else if (_isIPFSEnabled)
			{
				if (PowerAppsFeaturesEnabled)
				{
					InfoPathFormsCTSection.Visible = false;
					bool flag5 = SPFormsSettings.HasPowerAppsFormActivated(_list);
					SetPowerAppsSettings(flag5);
					CreateInfoPathFormLink.Visible = !flag2;
					ModifyInfoPathFormLink.Visible = flag2;
					DeleteInfoPathFormLink.Visible = flag2;
					UseInfoPathForms.Disabled = !flag || flag5;
					if (!flag5 && flag)
					{
						UseInfoPathForms.Checked = true;
						DeleteInfoPathFormLink.Style["display"] = "none";
					}
					_formSettingsOptionNewPanel.Visible = false;
					_formSettingsOptionEditPanel.Visible = false;
				}
				else
				{
					FormTypesPanel.Visible = false;
					_formSettingsOptionNewPanel.Visible = !flag;
					_formSettingsOptionEditPanel.Visible = flag;
				}
				if (_formSettingsOptionDisabledPanel != null)
				{
					_formSettingsOptionDisabledPanel.Visible = false;
				}
				if (_formSettingsOptionDownloadPanel != null)
				{
					_formSettingsOptionDownloadPanel.Visible = false;
				}
			}
			else
			{
				FormTypesPanel.Visible = false;
				if (_formSettingsOptionDisabledPanel != null && _formSettingsOptionDownloadPanel != null)
				{
					_formSettingsOptionNewPanel.Visible = false;
					_formSettingsOptionEditPanel.Visible = false;
					_formSettingsOptionDisabledPanel.Visible = !flag2;
					_formSettingsOptionDownloadPanel.Visible = flag2;
				}
				else
				{
					_formSettingsOptionNewPanel.Visible = !flag;
					_formSettingsOptionEditPanel.Visible = flag;
				}
			}
		}
		_clientDataContentType.Value = CreateContentTypeInfoForClient(val.Id, flag, flag2);
	}

	private void DisableInfoPathIpfsPanels()
	{
		if (_formSettingsOptionDisabledPanel != null)
		{
			_formSettingsOptionDisabledPanel.Visible = false;
		}
		if (_formSettingsOptionDownloadPanel != null)
		{
			_formSettingsOptionDownloadPanel.Visible = false;
		}
	}

	private void SetPowerAppsSettings(bool powerAppsFormActivated)
	{
		bool flag = SPFormsSettings.HasPowerAppsFormSet(_list);
		string powerAppsFormDesignUrl = SPFormsSettings.GetPowerAppsFormDesignUrl(_list);
		CreatePowerAppsFormLink.Visible = !flag;
		ModifyPowerAppsFormLink.Visible = flag;
		DeletePowerAppsFormLink.Visible = flag;
		CreatePowerAppsFormLink.HRef = powerAppsFormDesignUrl;
		ModifyPowerAppsFormLink.HRef = powerAppsFormDesignUrl;
		if (!SPKillSwitch.IsActivated(AddLinkToAppDetailsKillSwitch, "12/22/2017", "STS_FormSettings_AddLinkToAppDetails"))
		{
			AppDetailsFormLink.Visible = flag;
			string powerAppsId = SPFormsSettings.GetPowerAppsId(_list);
			AppDetailsFormLink.HRef = string.Format(PowerAppDetailsLinkTemplate, powerAppsId);
		}
		else
		{
			AppDetailsFormLink.Visible = false;
		}
		if (!flag)
		{
			UsePowerAppsForms.Disabled = true;
		}
		if (powerAppsFormActivated)
		{
			UsePowerAppsForms.Checked = true;
			DeletePowerAppsFormLink.Style["display"] = "none";
		}
	}

	private unsafe static string CreateContentTypeInfoForClient(SPContentTypeId contentTypeId, bool infoPathEnabledState, bool infoPathSolutionExists)
	{
		return ((object)(*(SPContentTypeId*)(&contentTypeId))/*cast due to .constrained prefix*/).ToString() + ";" + infoPathEnabledState + ";" + infoPathSolutionExists;
	}

	private bool IsBrowserSupported()
	{
		return true;
	}

	private bool IsListSupported()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Invalid comparison between Unknown and I4
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Invalid comparison between Unknown and I4
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected I4, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Invalid comparison between Unknown and I4
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected I4, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected I4, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Invalid comparison between Unknown and I4
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected I4, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		if (_list.DataSource != null)
		{
			return false;
		}
		if ((int)_list.BaseType != 0 && (int)_list.BaseType != 5)
		{
			return false;
		}
		SPListTemplateType baseTemplate = _list.BaseTemplate;
		if ((int)baseTemplate <= 303)
		{
			if ((int)baseTemplate <= 140)
			{
				if ((int)baseTemplate != 102)
				{
					switch (baseTemplate - 106)
					{
					default:
						if ((int)baseTemplate == 140)
						{
							break;
						}
						goto IL_016e;
					case 0:
					case 2:
						break;
					case 1:
						goto IL_016e;
					}
				}
			}
			else if ((int)baseTemplate != 170)
			{
				switch (baseTemplate - 200)
				{
				default:
					switch (baseTemplate - 301)
					{
					case 0:
					case 1:
					case 2:
						break;
					default:
						goto IL_016e;
					}
					break;
				case 0:
				case 1:
				case 2:
				case 4:
				case 7:
				case 10:
				case 11:
				case 12:
					break;
				case 3:
				case 5:
				case 6:
				case 8:
				case 9:
					goto IL_016e;
				}
			}
		}
		else if ((int)baseTemplate <= 450)
		{
			switch (baseTemplate - 398)
			{
			default:
				if ((int)baseTemplate == 432 || (int)baseTemplate == 450)
				{
					break;
				}
				goto IL_016e;
			case 0:
			case 1:
			case 4:
			case 5:
			case 6:
			case 7:
				break;
			case 2:
			case 3:
				goto IL_016e;
			}
		}
		else if ((int)baseTemplate != 499 && (int)baseTemplate != 600)
		{
			switch (baseTemplate - 1301)
			{
			case 0:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
				break;
			default:
				goto IL_016e;
			}
		}
		return false;
		IL_016e:
		return true;
	}

	private void SetVisibilityMode()
	{
		bool flag = false;
		bool flag2 = false;
		string text = string.Empty;
		if (!IsBrowserSupported())
		{
			flag = true;
			text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSettingsErrorMessageIncompatibleBrowser);
		}
		else if (!IsListSupported())
		{
			flag = true;
			text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSettingsErrorMessageUnsupportedList);
		}
		else if (!_isUserLicensed)
		{
			flag2 = true;
			flag = true;
			text = XmlFormView.RequiredUserLicenseMissingMessage;
		}
		else if (_validContentTypes.Count == 0)
		{
			flag = true;
			text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormSettingsErrorMessageInvalidContentType);
		}
		if (flag)
		{
			if (!SPKillSwitch.IsActivated(MustPublishFromPowerAppsKillSwitch, "08/31/2017", "STS_FormSettings_MustPublishFromPowerApps"))
			{
				ShowErrorMessage(text, flag2);
				return;
			}
			MessagePanel.Visible = true;
			if (flag2 && _validContentTypes != null && _validContentTypes.Count > 0)
			{
				if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
				{
					FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = true;
				}
				((Control)(object)FormSettingsOptionSection).Visible = true;
				((Control)(object)FormSettingsPageDesc).Visible = true;
				LabelErrorMessage.Text = text;
				LabelErrorMessage.Visible = true;
				((Control)(object)MessageButtons).Visible = false;
				((Control)(object)CustomizeButtons).Visible = true;
				FormSettingsOptionNewPanel.Visible = false;
				FormSettingsOptionEditPanel.Visible = false;
				if (FormSettingsOptionDisabledPanel != null)
				{
					FormSettingsOptionDisabledPanel.Visible = false;
				}
				if (FormSettingsOptionDownloadPanel != null)
				{
					FormSettingsOptionDownloadPanel.Visible = false;
				}
			}
			else
			{
				LabelErrorMessage.Text = text;
				((Control)(object)FormSettingsPageDesc).Visible = false;
				((Control)(object)FormSettingsOptionSection).Visible = false;
				if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
				{
					FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = false;
				}
				((Control)(object)MessageButtons).Visible = true;
				((Control)(object)CustomizeButtons).Visible = false;
			}
		}
		else
		{
			((Control)(object)FormSettingsPageDesc).Visible = true;
			((Control)(object)FormSettingsOptionSection).Visible = true;
			if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
			{
				FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = false;
			}
			MessagePanel.Visible = false;
			((Control)(object)MessageButtons).Visible = false;
			((Control)(object)CustomizeButtons).Visible = true;
		}
	}

	private void ShowErrorMessage(string errorMessage, bool errorUnlicensed)
	{
		MessagePanel.Visible = true;
		if (errorUnlicensed && _validContentTypes != null && _validContentTypes.Count > 0)
		{
			if (!SPKillSwitch.IsActivated(PowerAppsLicensing, "01/08/2017", "STS_FormSettings_ShowPowerAppsWhenUserNotLicensed"))
			{
				if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
				{
					FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = false;
				}
				((Control)(object)FormSettingsOptionSection).Visible = true;
				((Control)(object)FormSettingsPageDesc).Visible = true;
				LabelErrorMessage.Text = errorMessage;
				LabelErrorMessage.Visible = true;
				((Control)(object)MessageButtons).Visible = false;
				((Control)(object)CustomizeButtons).Visible = true;
				return;
			}
			if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
			{
				FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = true;
			}
			((Control)(object)FormSettingsOptionSection).Visible = true;
			((Control)(object)FormSettingsPageDesc).Visible = true;
			LabelErrorMessage.Text = errorMessage;
			LabelErrorMessage.Visible = true;
			((Control)(object)MessageButtons).Visible = false;
			((Control)(object)CustomizeButtons).Visible = true;
			FormSettingsOptionNewPanel.Visible = false;
			FormSettingsOptionEditPanel.Visible = false;
			if (FormSettingsOptionDisabledPanel != null)
			{
				FormSettingsOptionDisabledPanel.Visible = false;
			}
			if (FormSettingsOptionDownloadPanel != null)
			{
				FormSettingsOptionDownloadPanel.Visible = false;
			}
		}
		else
		{
			LabelErrorMessage.Text = errorMessage;
			((Control)(object)FormSettingsPageDesc).Visible = false;
			((Control)(object)FormSettingsOptionSection).Visible = false;
			if (FormSettingsOptionRevertInfoPathEnabledListUnlicensed != null)
			{
				FormSettingsOptionRevertInfoPathEnabledListUnlicensed.Visible = false;
			}
			((Control)(object)MessageButtons).Visible = true;
			((Control)(object)CustomizeButtons).Visible = false;
		}
	}

	private void RevertInfoPathEnabledList()
	{
		string text = (_contentTypeDropDownList.Visible ? _contentTypeDropDownList.SelectedValue : _clientDataContentType.Value);
		string[] array = text.Split(';');
		string contentTypeIdValue = array[0];
		bool flag = false;
		ListItemSolution.RevertInfoPathEnabledList(removeForm: (_deleteFormCheckBox == null || !_deleteFormCheckBox.Visible) ? IsDeleteFormAction() : _deleteFormCheckBox.Checked, list: _list, contentTypeIdValue: contentTypeIdValue);
	}

	private bool IsDeleteFormAction()
	{
		bool result = false;
		if (DeleteInfoPathFormLink.Visible)
		{
			result = !string.IsNullOrEmpty(DeleteInfoPathForms.Value);
		}
		return result;
	}

	private void RedirectToPreviousPage()
	{
		string text = ((_list != null) ? _list.DefaultViewUrl : null);
		SPUtility.Redirect(text, (SPRedirectFlags)17, ((Control)(object)this).Context);
	}

	private void CreateArgumentsForClient()
	{
		_clientDataSiteUrl.Value = _siteUrl;
		_clientDataSPListId.Value = _listId;
	}

	protected void CancelButtonClick(object sender, EventArgs e)
	{
		RedirectToPreviousPage();
	}

	protected void RedirectClick(object sender, EventArgs e)
	{
		RedirectToPreviousPage();
	}

	protected void RevertInfoPathEnabledListClick(object sender, EventArgs e)
	{
		RevertInfoPathEnabledList();
		if (!IsDeleteFormAction())
		{
			DeactivatePowerApps(sender, e);
		}
		RedirectToPreviousPage();
	}

	protected void ActivatePowerApps(object sender, EventArgs e)
	{
		if (!SPKillSwitch.IsActivated(MustPublishFromPowerAppsKillSwitch, "08/31/2017", "STS_FormSettings_MustPublishFromPowerApps"))
		{
			if (SPFormsSettings.CanActivatePowerApp(_list))
			{
				SPFormsSettings.ActivateApp(_list);
				RedirectToPreviousPage();
			}
			else
			{
				ShowErrorMessage(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MustFirstPublishFromPowerApps), errorUnlicensed: false);
			}
		}
		else
		{
			SPFormsSettings.ActivateApp(_list);
			RedirectToPreviousPage();
		}
	}

	protected void DeletePowerApps(object sender, EventArgs e)
	{
		SPFormsSettings.ClearApp(_list);
		RedirectToPreviousPage();
	}

	protected void DeactivatePowerApps(object sender, EventArgs e)
	{
		if (SPFormsSettings.HasPowerAppsFormActivated(_list))
		{
			SPFormsSettings.DeactivateApp(_list);
		}
		RedirectToPreviousPage();
	}

	private void WritePowerAppsData()
	{
		string powerAppsFormData = SPFormsSettings.GetPowerAppsFormData(_list);
		PowerAppsData.InnerText = powerAppsFormData;
	}
}
