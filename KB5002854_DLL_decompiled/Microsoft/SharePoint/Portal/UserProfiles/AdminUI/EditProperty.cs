using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditProperty : ProfileAdminPage
{
	private enum EditPropError
	{
		PropNotFound,
		InvalidValue,
		InvalidName,
		InvalidDisplayName,
		DuplicateProp,
		UpdateSystemField,
		MappingNotFound,
		DuplicateMapping,
		ImportFailedTooLong,
		ImportFailedInvalidFile,
		BDCMetadataDeleted
	}

	private const int DEFAULT_LENGTH = 25;

	private const int DEFAULT_LENGTH_HTML = 2000;

	internal const string QueryString_PropName = "Name";

	internal const string QueryString_IsSection = "IsSection";

	private const string csReferrer = "Referrer";

	internal const string c_PropertyDisplayNamesHiddenFieldId = "PropDisplayNamesXml";

	internal const string c_PropertyDescriptionHiddenFieldId = "PropDescriptionsXml";

	protected InputFormSection Desc;

	protected InputFormSection Section3;

	protected InputFormSection Section4;

	protected InputFormSection Section5;

	protected InputFormDropDownList drpMaxShown;

	protected InputForm InputForm1;

	protected InputFormTextBox txtboxName;

	protected InputFormTextBox txtboxDescription;

	protected InputFormTextBox txtboxDisplayName;

	protected InputFormButton btnDisplayNames;

	protected InputFormButton btnDescription;

	protected InputFormTextBox txtboxLength;

	protected CheckBoxList subTypesList;

	protected InputFormTextBox txtboxUPUsage;

	protected InputFormDropDownList drpType;

	protected InputFormCheckBox chkboxIsTaxonomic;

	protected InputFormDropDownList drpSeparator;

	protected InputFormTextBox txtDSMapping;

	protected InputFormDropDownList drpDSMapping;

	protected InputFormDropDownList drpDSList;

	protected InputFormDropDownList drpDSMappingDirection;

	protected InputFormButton btnAddNewMapping;

	protected InputFormSection ifsUsage;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected PageLevelError PageLevelError1;

	protected SPGridView gridViewMappings;

	protected PageLevelError TypeChangedMappingError;

	protected InputFormRequiredFieldValidator Name_RequiredFieldValidator;

	protected InputFormRequiredFieldValidator DisplayName_RequiredFieldValidator;

	protected InputFormRangeValidator vdtLength;

	protected InputFormSectionHelpText hlpPropSetHelp5_1;

	protected InputFormSectionHelpText hlpPropSetHelp6_1B;

	protected InputFormSectionHelpText hlpPropSetHelp6_2;

	protected InputFormDropDownList drpPolicy;

	protected InputFormDropDownList drpDefaultPrivacy;

	protected InputFormDropDownList drpTaxonomyTermSetPicker;

	protected InputFormCheckBox chkboxUserOverridePrivacy;

	protected InputFormCheckBox chkboxReplicable;

	protected InputFormCheckBox chkboxUserEditable;

	protected InputFormCheckBox chkboxIsVisibleOnEditor;

	protected InputFormCheckBox chkboxIsVisibleOnViewer;

	protected InputFormCheckBox chkboxIsAlias;

	protected InputFormCheckBox chkboxIsSearchable;

	protected InputFormCheckBox chkboxIsColleagueEventLog;

	protected InputFormSection ImportMappingSection;

	protected InputFormSection NewMappingsSection;

	private Hashtable htDataTypes;

	private SortedList slAttributes;

	private Hashtable htLdapAttributes;

	private UserProfileConfigManager m_upcm;

	private ConnectionManager m_connectionManager;

	private ProfilePropertyManager m_propManager;

	private ProfileTypeProperty m_propProfileType;

	private ProfileSubtypeProperty m_propProfileSubtype;

	private CoreProperty m_propCore;

	private PropertyDataTypeCollection m_DataTypes;

	private PropertyMapCollection m_PropertyMapping;

	private List<ConnectionPropertyMapping> m_gridViewMapping;

	private bool m_fIsConfigObjectsLoaded;

	private bool m_fIsPropertyLoaded;

	private bool m_fIsPolicyMode;

	private bool m_fIsMultiValueMode;

	private bool m_fProfileTypeUser;

	private bool m_fProfileTypeOrg;

	private ProfileType m_profTypeInitial;

	private IMetadataCatalog metadataCatalog;

	private bool m_fIsNew
	{
		get
		{
			return (bool)((Control)(object)this).ViewState["IsNew"];
		}
		set
		{
			((Control)(object)this).ViewState["IsNew"] = value;
		}
	}

	private bool m_fHasMappingChanged
	{
		get
		{
			return (bool)((Control)(object)this).ViewState["HasMappingChanged"];
		}
		set
		{
			((Control)(object)this).ViewState["HasMappingChanged"] = value;
		}
	}

	private string m_strReferrer
	{
		get
		{
			return (string)((Control)(object)this).ViewState["Referrer"];
		}
		set
		{
			((Control)(object)this).ViewState["Referrer"] = value;
		}
	}

	private string SerializedMappingInfo
	{
		get
		{
			if (((Control)(object)this).ViewState["MappingInfo"] == null)
			{
				SerializedMappingInfo = string.Empty;
			}
			return (string)((Control)(object)this).ViewState["MappingInfo"];
		}
		set
		{
			((Control)(object)this).ViewState["MappingInfo"] = value;
		}
	}

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	private ConnectionManager _connectionManager
	{
		get
		{
			if (m_connectionManager == null)
			{
				_EnsureConfigObjects();
				using (DS.getRevertedSecurityContextIfUnderWebContext())
				{
					m_connectionManager = m_upcm.ConnectionManager;
				}
			}
			return m_connectionManager;
		}
	}

	private string MultivalueAnnotation => StringResourceManager.GetString((LocStringId)3807);

	public EditProperty()
	{
		htDataTypes = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		slAttributes = new SortedList(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		htLdapAttributes = new Hashtable(StringComparer.Create(CultureInfo.InvariantCulture, ignoreCase: true));
		m_upcm = null;
		m_propManager = null;
		m_DataTypes = null;
		m_PropertyMapping = null;
		m_propProfileType = null;
		m_propProfileSubtype = null;
		m_propCore = null;
		m_fIsConfigObjectsLoaded = false;
		m_fIsPropertyLoaded = false;
	}

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
	}

	private void InitializeComponent()
	{
		txtboxName.MaxLength = 50;
		txtboxDisplayName.MaxLength = 75;
		txtboxDescription.MaxLength = 256;
		chkboxIsTaxonomic.CheckedChanged += Taxonomic_OptionChanged;
		_ = ImportMappingSection;
		string text = "\r\n                var currentMode = 0;\r\n                function EditLanguageTextHandleReturnVal(dialogResult, retval) {\r\n                \tvar formField;\r\n                    if (retval && retval != '')\r\n                    {\r\n                \t    if (currentMode == 0) { // display names\r\n                \t\t    formField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDisplayNamesXml") + "');\r\n                \t    }\r\n                \t    else { // descriptions\r\n                \t\t    formField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDescriptionsXml") + "');\r\n                \t    }\r\n                        formField.value = retval;\r\n                    }\r\n                }\r\n                function EditLanguageText(mode) {\r\n                \tvar formField;\r\n                \tvar txbDisplayName;\r\n                \tif (mode == 0) { // display names\r\n                \t\tformField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDisplayNamesXml") + "');\r\n                \t\ttxbDisplayName = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDisplayName.ClientID) + "');\r\n                \t}\r\n                \telse { // descriptions\r\n                \t\tformField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDescriptionsXml") + "');\r\n                \t\ttxbDisplayName = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDescription.ClientID) + "');\r\n                \t}\r\n                \tvar args = new Array();\r\n                \targs[0] = formField.value;\r\n                \targs[1] = txbDisplayName.value;\r\n\r\n                \tvar qry = window.location.search;\r\n                \tif (qry == null || qry == '' || qry.substring(0,1) != '?')\r\n                \t\tqry = '?';\r\n                \tqry += '&Mode=' + mode;\r\n\r\n                \tcurrentMode = mode;\r\n                        \r\n                    EnsureScriptFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog', function () {\r\n                        var features = {width:680, height:600};\r\n\t                    SP.UI.ModalDialog.commonModalDialogOpen('EditPropertyNames.aspx' + qry, features, EditLanguageTextHandleReturnVal, args);\r\n                    });\r\n                }";
		btnDisplayNames.UseSubmitBehavior = false;
		btnDisplayNames.OnClientClick = "EditLanguageText(0);return false;";
		btnDescription.UseSubmitBehavior = false;
		btnDescription.OnClientClick = "EditLanguageText(1);return false;";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__PropDisplayNamesScript__", text);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "PropDisplayNamesXml", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDisplayNamesXml", (SPRequestParameterSource)1));
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "PropDescriptionsXml", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDescriptionsXml", (SPRequestParameterSource)1));
		if (ProfileAdminPage.IsProfileSynchronizationRunning() || ProfileAdminPage.IsProfileSynchronizationExternal())
		{
			btnAddNewMapping.Enabled = false;
			((WebControl)(object)gridViewMappings).Enabled = false;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "PolicyMode");
		m_fIsPolicyMode = !string.IsNullOrEmpty(value);
		if (m_fIsPolicyMode)
		{
			Desc.Visible = false;
			Section3.Visible = false;
			Section5.Visible = false;
			ifsUsage.Visible = false;
			Section4.Visible = false;
		}
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		drpType.SelectedIndexChanged += _TypeSelectionChanged;
		if (ImportMappingSection != null)
		{
			drpDSList.SelectedIndexChanged += _DSSelectionChanged;
			btnAddNewMapping.Click += ButtonNewMapping_Click;
			((GridView)(object)gridViewMappings).RowDeleting += RemoveMapping_Click;
		}
		Name_RequiredFieldValidator.ErrorMessageLocId = (LocStringId)3735;
		m_profTypeInitial = ProfileType.User;
		string value2 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
		if (value2 == "Organization")
		{
			m_profTypeInitial = ProfileType.Organization;
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			m_fHasMappingChanged = false;
			if (m_strReferrer == null || m_strReferrer.Length == 0)
			{
				string urlReferer = PageInfo.GetUrlReferer();
				if (urlReferer != null && urlReferer.Length > 0)
				{
					m_strReferrer = urlReferer;
				}
				else
				{
					m_strReferrer = null;
				}
			}
			_EnsurePropertyObject();
			_FillSeparatorDropDownList();
			_FillMaxShownDropDownList();
			_LoadPropertyTypes(fPreserveFocus: false);
			_FillMappingInfoFromConnections();
			_LoadConnectionsDropDown();
			_FillForm();
			_LoadDSUserAttributes();
			if (!m_fIsNew)
			{
				if (m_profTypeInitial == ProfileType.User)
				{
					PageTitle1.LocId = (LocStringId)3725;
					PageHeader1.LocId = (LocStringId)3725;
				}
				else
				{
					PageTitle1.LocId = (LocStringId)3727;
					PageHeader1.LocId = (LocStringId)3727;
				}
				InputForm1.DescriptionLocId = (LocStringId)3729;
				txtboxName.Enabled = false;
				m_fIsMultiValueMode = false;
				drpType.Enabled = false;
				txtboxLength.Enabled = false;
				chkboxIsTaxonomic.Enabled = false;
			}
			else if (m_profTypeInitial == ProfileType.Organization)
			{
				PageTitle1.LocId = (LocStringId)3726;
				PageHeader1.LocId = (LocStringId)3726;
			}
			if (hlpPropSetHelp6_1B != null)
			{
				hlpPropSetHelp6_1B.Text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3809), new object[1] { MultivalueAnnotation });
			}
		}
		else
		{
			_InitType(fIsPostBack: true);
			m_gridViewMapping = ConnectionPropertyMapping.DeserializeMappingInfo(SerializedMappingInfo);
		}
		_FillGridFromMappingInfo();
		if (ProfileAdminPage.IsProfileSynchronizationExternal() || drpDSList.Items.Count < 1 || (drpDSMapping.Items.Count < 1 && !txtboxDescription.Enabled))
		{
			btnAddNewMapping.Enabled = false;
		}
		if (PeopleSetup.OnlyBasicFeaturesInstalled())
		{
			hlpPropSetHelp5_1.Text = StringResourceManager.GetString((LocStringId)3791);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void RegisterJavascript()
	{
		string script = "\r\n\t\t<Script language=\"javascript\">\r\n\t\t\tvar UserUpdateIsVisibleOnViewer = false;\r\n\r\n\t\t\tvar DefaultPrivacyDisabled = false;\r\n                        function _spBodyOnLoad()\r\n                        {\r\n\t\t\t    var drpDefaultPrivacy = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(drpDefaultPrivacy.ClientID) + "');\r\n\t\t\t    DefaultPrivacyDisabled = drpDefaultPrivacy.disabled;\r\n                        }\r\n                        \r\n\t\t\tfunction ReplicableClick()\r\n\t\t\t{\r\n\t\t\t\tchkboxReplicable = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxReplicable.ClientID) + "');\r\n\t\t\t\tif (chkboxReplicable.checked)\r\n\t\t\t\t{\r\n\t\t\t\t\twindow.alert(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("sps", "ProfileAdmin_EditProperty_ReplicableOn_Alert", CultureInfo.CurrentUICulture)) + "\");\r\n\t\t\t\t}\r\n\t\t\t\telse\r\n\t\t\t\t{\r\n\t\t\t\t\twindow.alert(\"" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)HttpContext.GetGlobalResourceObject("sps", "ProfileAdmin_EditProperty_ReplicableOff_Alert", CultureInfo.CurrentUICulture)) + "\");\r\n\t\t\t\t}\r\n\t\t\t\tUpdateControlStatus();\r\n\t\t\t}\r\n\t\t\t\r\n\t\t\tfunction UpdateControlStatus()\r\n\t\t\t{\r\n\t\t\t\tchkboxIsVisibleOnViewer = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxIsVisibleOnViewer.ClientID) + "');\r\n\t\t\t\tchkboxIsAlias = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxIsAlias.ClientID) + "');\r\n\t\t\t\tchkboxIsVisibleOnEditor = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxIsVisibleOnEditor.ClientID) + "');\r\n\t\t\t\tdrpDSMapping = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(drpDSMapping.ClientID) + "');\r\n\t\t\t\tdrpPolicy =  document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(drpPolicy.ClientID) + "');\r\n\t\t\t\tdrpDefaultPrivacy = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(drpDefaultPrivacy.ClientID) + "');\r\n\t\t\t\tchkboxUserOverridePrivacy =  document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxUserOverridePrivacy.ClientID) + "');\r\n\t\t\t\tchkboxReplicable = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxReplicable.ClientID) + "');\r\n\t\t\t\tdrpType = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(drpType.ClientID) + "');\r\n\r\n\t\t\t\tchkboxReplicable.disabled = chkboxUserOverridePrivacy.checked || drpDefaultPrivacy.value != ReplicablePrivacySetting || drpType.value == 'binary';\r\n\t\t\t\tchkboxUserOverridePrivacy.disabled = chkboxReplicable.checked;\r\n\t\t\t\tdrpDefaultPrivacy.disabled = DefaultPrivacyDisabled || chkboxReplicable.checked;\r\n\r\n\t\t\t\tvar fIsPrivate = (!chkboxUserOverridePrivacy.checked && 0 == drpDefaultPrivacy.selectedIndex);\r\n\t\t\t\tif (fIsPrivate)\r\n\t\t\t\t{\r\n\t\t\t\t\tchkboxIsVisibleOnViewer.checked=false;\r\n\t\t\t\t\tif(chkboxIsAlias!=null)\r\n\t\t\t\t\t\tchkboxIsAlias.checked=false;\r\n\t\t\t\t}\r\n\t\t\t\telse if  (!UserUpdateIsVisibleOnViewer && !chkboxUserOverridePrivacy.checked && 4 == drpDefaultPrivacy.selectedIndex)\r\n\t\t\t\t{ \r\n\t\t\t\t\tUserUpdateIsVisibleOnViewer = true;\r\n\t\t\t\t}\r\n\r\n\t\t\t\tif(chkboxIsVisibleOnViewer!=null)\r\n\t\t\t\t\tchkboxIsVisibleOnViewer.disabled = fIsPrivate || !AllowInProfileUI;\r\n\t\t\t\tif(chkboxIsAlias!=null)\r\n\t\t\t\t\tchkboxIsAlias.disabled = fIsPrivate;\r\n\t\t\t\tif(chkboxIsVisibleOnEditor!=null)\r\n\t\t\t\t\tchkboxIsVisibleOnEditor.disabled = !AllowInProfileUI;\r\n\r\n\t\t\t\tif (!AllowInProfileUI)\r\n\t\t\t\t{\r\n\t\t\t\t\tif(chkboxIsVisibleOnEditor!=null)\r\n\t\t\t\t\t\tchkboxIsVisibleOnEditor.checked = false;\r\n\t\t\t\t\tif(chkboxIsVisibleOnViewer!=null)\r\n\t\t\t\t\t\tchkboxIsVisibleOnViewer.checked = false;\r\n\t\t\t\t}\r\n\r\n\t\t\t\tif(window.CheckGrid)\r\n\t\t\t\t\tCheckGrid();\r\n\t\t\t}\r\n\t\t\r\n\t\t</Script>\r\n";
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "__PageScript__", script);
	}

	protected override void OnPreRender(EventArgs e)
	{
		RegisterJavascript();
		string text = string.Format(CultureInfo.CurrentCulture, "var ReplicablePrivacySetting={0}; var AllowInProfileUI = {1}; UpdateControlStatus();", new object[2]
		{
			1.ToString(CultureInfo.InvariantCulture.NumberFormat),
			_AllowInProfileUI() ? "true" : "false"
		});
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "__UpdateControlStatus__", text);
		base.OnPreRender(e);
	}

	protected void CustomValidatorDSField(object source, ServerValidateEventArgs args)
	{
		if (ImportMappingSection != null)
		{
			if (_IsNonMasterDSSelected() && drpDSMapping.SelectedIndex > 0)
			{
				args.IsValid = IsDSFieldTypeAllowed();
			}
			else
			{
				args.IsValid = true;
			}
		}
	}

	private bool IsDSFieldTypeAllowed()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (ImportMappingSection == null)
		{
			return false;
		}
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			Connection connection = _connectionManager[drpDSList.SelectedValue];
			BusinessDataCatalogConnection businessDataCatalogConnection = connection as BusinessDataCatalogConnection;
			IEntity val = null;
			try
			{
				val = BdcUtility.GetEntity(MetadataCatalog, businessDataCatalogConnection.EntityNamespace, businessDataCatalogConnection.EntityName);
			}
			catch (MetadataObjectNotFoundException)
			{
				throw new UIException(StringResourceManager.GetString((LocStringId)3651), 10);
			}
			MethodInstanceType methodInstanceType = (MethodInstanceType)((!string.IsNullOrEmpty(businessDataCatalogConnection.FilterName)) ? 1 : 2);
			IView defaultView = BdcUtility.GetDefaultView(val, methodInstanceType);
			string bdcTypeName = string.Empty;
			foreach (IField item in (IEnumerable<IField>)defaultView.Fields)
			{
				if (item.Name == drpDSMapping.SelectedValue)
				{
					bdcTypeName = item.TypeDescriptor.InterpretedTypeName;
					break;
				}
			}
			return isAllowedMapping(drpType.SelectedValue, bdcTypeName);
		}
	}

	internal static bool isAllowedMapping(string profileTypeName, string bdcTypeName)
	{
		bool result = false;
		switch (profileTypeName)
		{
		case "boolean":
			if (bdcTypeName.StartsWith("System.Boolean", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "string":
		case "string (Single Value)":
		case "string (Multi Value)":
		case "HTML":
		case "Email":
		case "URL":
		case "Person":
			if (bdcTypeName.StartsWith("System.String", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "date":
			if (bdcTypeName.StartsWith("System.DateTime", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "big integer":
			if (bdcTypeName.StartsWith("System.Int64", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Int32", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Int16", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.SByte", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.UInt64", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.UInt32", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.UInt16", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Byte", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "integer":
			if (bdcTypeName.StartsWith("System.Int32", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Int16", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.SByte", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.UInt32", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.UInt16", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Byte", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "float":
			if (bdcTypeName.StartsWith("System.Single", StringComparison.InvariantCulture) || bdcTypeName.StartsWith("System.Double", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		case "date time":
			if (bdcTypeName.StartsWith("System.DateTime", StringComparison.InvariantCulture))
			{
				result = true;
			}
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		try
		{
			if (vdtLength.Enabled && !vdtLength.IsValid)
			{
				vdtLength.ErrorMessage = StringResourceManager.GetString((LocStringId)3749) + " (" + vdtLength.MinimumValue + "-" + vdtLength.MaximumValue + ").";
			}
			if (((Page)(object)this).IsValid)
			{
				bool flag = true;
				if (subTypesList.Items.Count > 0)
				{
					foreach (ListItem item in subTypesList.Items)
					{
						if (item.Selected)
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					PageLevelError1.ErrorTextLocId = (LocStringId)3563;
					return;
				}
				if (m_fIsNew)
				{
					_CommitNewProperty();
				}
				else
				{
					_CommitUpdatedProperty();
				}
				if (m_propCore != null)
				{
					_CommitMapping();
				}
				SPUtility.Redirect(GetRedirectUrl(), (SPRedirectFlags)64, HttpContext.Current);
			}
			else
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			}
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3572;
		}
		catch (NoJobServerException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3571;
		}
		catch (ImportInProgressException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3564;
		}
		catch (PropertyNotEditableException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3836;
		}
		catch (UIException uie)
		{
			_ProcessUIException(uie);
		}
		catch (Exception ex5)
		{
			if (!(ex5 is ThreadAbortException))
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)(m_fIsNew ? 3834 : 3835);
				ULS.SendTraceTag(929593649u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditProperty.ButtonOK_Click(): {0}.", ex5);
			}
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(GetRedirectUrl(), (SPRedirectFlags)64, HttpContext.Current);
	}

	private string GetRedirectUrl()
	{
		string text = "";
		if (m_strReferrer == null || m_strReferrer.Length == 0)
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
			return Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPageUrl("MgrProperty.aspx") + "?FocusOn=" + SPHttpUtility.UrlKeyValueEncode(ManageProfileProperty.GeneratePropCtlID(txtboxName.Text, fIsSection: false)) + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		}
		return m_strReferrer;
	}

	private void Taxonomic_OptionChanged(object sender, EventArgs e)
	{
		_LoadPropertyTypes(fPreserveFocus: true);
	}

	private void UseAssociation_OptionChanged(object sender, EventArgs e)
	{
		_LoadDSUserAttributes();
	}

	private void _LoadPropertyTypes(bool fPreserveFocus)
	{
		_EnsureConfigObjects();
		int num = 0;
		string key = string.Empty;
		if (fPreserveFocus && drpType.SelectedItem != null)
		{
			key = drpType.SelectedItem.Value;
		}
		drpType.Items.Clear();
		htDataTypes.Clear();
		foreach (PropertyDataType dataType in m_DataTypes)
		{
			htDataTypes.Add(dataType.Name, num);
			drpType.Items.Add(new ListItem(PersonalSpaceGlobal.EmbedLTR(dataType.DisplayName), dataType.Name));
			num = checked(num + 1);
		}
		if (fPreserveFocus)
		{
			drpType.SelectedIndex = (htDataTypes.Contains(key) ? ((int)htDataTypes[key]) : 0);
			_InitType(fIsPostBack: true);
		}
	}

	private bool _AllowInProfileUI()
	{
		if (!m_fIsConfigObjectsLoaded)
		{
			return false;
		}
		string value = drpType.SelectedItem.Value;
		bool flag = 0 == StringSupport.StringCompareInvariantCulture(value, "HTML", ignoreCase: false);
		bool flag2 = 0 == StringSupport.StringCompareInvariantCulture(value, "binary", ignoreCase: false);
		bool fIsMultiValueMode = m_fIsMultiValueMode;
		if (!flag2)
		{
			if (fIsMultiValueMode)
			{
				return !flag;
			}
			return true;
		}
		return false;
	}

	private void _FillSeparatorDropDownList()
	{
		if (drpSeparator.Items.Count > 0)
		{
			drpSeparator.Items.Clear();
		}
		drpSeparator.Items.Add(StringResourceManager.GetString((LocStringId)3744));
		drpSeparator.Items.Add(StringResourceManager.GetString((LocStringId)3745));
	}

	private void _FillMaxShownDropDownList()
	{
		if (drpMaxShown.Items.Count > 0)
		{
			drpMaxShown.Items.Clear();
		}
		for (int i = 1; i < 26; i = checked(i + 1))
		{
			drpMaxShown.Items.Add(i.ToString(CultureInfo.InvariantCulture));
		}
	}

	private void _FillGridFromMappingInfo()
	{
		if (m_gridViewMapping == null)
		{
			return;
		}
		int num = 0;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Source", typeof(string));
		dataTable.Columns.Add("Attribute", typeof(string));
		dataTable.Columns.Add("Direction", typeof(string));
		checked
		{
			foreach (ConnectionPropertyMapping item in m_gridViewMapping)
			{
				if (item.m_htImportMap != null)
				{
					DataRow dataRow = dataTable.NewRow();
					dataRow["Source"] = item.m_connectionName;
					dataRow["Attribute"] = item.m_htImportMap.m_AttributeName;
					dataRow["Direction"] = StringResourceManager.GetString((LocStringId)8024);
					dataTable.Rows.Add(dataRow);
					item.m_htImportMap.m_gridRowIndex = num;
					num++;
					if (drpDSMapping.Enabled && drpDSList.SelectedValue.Equals(item.m_connectionName))
					{
						drpDSMapping.Items.Remove(item.m_htImportMap.m_AttributeName);
					}
				}
				List<ImportExportPropertyMap> htExportMaps = item.m_htExportMaps;
				if (htExportMaps == null)
				{
					continue;
				}
				foreach (ImportExportPropertyMap item2 in htExportMaps)
				{
					DataRow dataRow2 = dataTable.NewRow();
					dataRow2["Source"] = item.m_connectionName;
					dataRow2["Attribute"] = item2.m_AttributeName;
					dataRow2["Direction"] = StringResourceManager.GetString((LocStringId)8025);
					dataTable.Rows.Add(dataRow2);
					item2.m_gridRowIndex = num;
					num++;
					if (drpDSMapping.Enabled && drpDSList.SelectedValue.Equals(item.m_connectionName))
					{
						drpDSMapping.Items.Remove(item2.m_AttributeName);
					}
				}
			}
			DataView dataSource = new DataView(dataTable);
			((BaseDataBoundControl)(object)gridViewMappings).DataSource = dataSource;
			((Control)(object)gridViewMappings).DataBind();
			gridViewMappings.DataBoundHasBeenRaised = true;
		}
	}

	private void _FillMappingInfoFromConnections()
	{
		string text = m_propCore.Name;
		if (string.IsNullOrEmpty(text))
		{
			text = txtboxName.Text;
		}
		bool showBDCOnly = false;
		_ShouldShowBDCConnections(out showBDCOnly);
		m_gridViewMapping = new List<ConnectionPropertyMapping>();
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			foreach (Connection item in _connectionManager)
			{
				if (showBDCOnly && item is DirectoryServiceConnection)
				{
					continue;
				}
				if (item.PropertyMapping != null)
				{
					ConnectionPropertyMapping connectionPropertyMapping = new ConnectionPropertyMapping();
					connectionPropertyMapping.m_connectionName = item.DisplayName;
					connectionPropertyMapping.m_htExportMaps = new List<ImportExportPropertyMap>();
					PropertyMap propertyMap = item.PropertyMapping[text];
					if (propertyMap != null)
					{
						ImportExportPropertyMap importExportPropertyMap = new ImportExportPropertyMap();
						importExportPropertyMap.m_AttributeName = propertyMap.DataSourcePropertyName;
						importExportPropertyMap.m_fImport = true;
						connectionPropertyMapping.m_htImportMap = importExportPropertyMap;
					}
					List<PropertyMap> exportPropertyMaps = item.PropertyMapping.GetExportPropertyMaps(text);
					if (exportPropertyMaps != null)
					{
						foreach (PropertyMap item2 in exportPropertyMaps)
						{
							ImportExportPropertyMap importExportPropertyMap2 = new ImportExportPropertyMap();
							importExportPropertyMap2.m_AttributeName = item2.DataSourcePropertyName;
							importExportPropertyMap2.m_fImport = false;
							connectionPropertyMapping.m_htExportMaps.Add(importExportPropertyMap2);
						}
					}
					m_gridViewMapping.Add(connectionPropertyMapping);
				}
				else if (item is ActiveDirectoryImportConnection activeDirectoryImportConnection)
				{
					ConnectionPropertyMapping connectionPropertyMapping2 = new ConnectionPropertyMapping();
					connectionPropertyMapping2.m_connectionName = item.DisplayName;
					connectionPropertyMapping2.m_htExportMaps = new List<ImportExportPropertyMap>();
					UserProfileADImportPropertyMappingCollection userProfileADImportPropertyMappingCollection = activeDirectoryImportConnection.ADImportPropertyMappings();
					UserProfileADImportPropertyMapping userProfileADImportPropertyMapping = userProfileADImportPropertyMappingCollection[text];
					if (userProfileADImportPropertyMapping != null)
					{
						ImportExportPropertyMap importExportPropertyMap3 = new ImportExportPropertyMap();
						importExportPropertyMap3.m_AttributeName = userProfileADImportPropertyMapping.ADAttribute;
						importExportPropertyMap3.m_fImport = true;
						connectionPropertyMapping2.m_htImportMap = importExportPropertyMap3;
					}
					m_gridViewMapping.Add(connectionPropertyMapping2);
				}
			}
		}
		SerializedMappingInfo = ConnectionPropertyMapping.SerializeMappingInfo(m_gridViewMapping);
	}

	private void _LoadDirectionDropDown(bool fHasImport, bool fHasExport, bool fHasImportFromSelectedConnection)
	{
		drpDSMappingDirection.Items.Clear();
		string text = StringResourceManager.GetString((LocStringId)8024);
		string text2 = StringResourceManager.GetString((LocStringId)8025);
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			Connection connection = _connectionManager[drpDSList.SelectedValue];
			bool flag = connection is BusinessDataCatalogConnection;
			bool flag2 = connection is ActiveDirectoryImportConnection;
			bool flag3 = !fHasImport && !flag && !flag2;
			bool flag4 = !fHasImportFromSelectedConnection && !fHasExport;
			if (flag && fHasImport)
			{
				flag4 = false;
			}
			if (!ProfileAdminPage.IsProfileSynchronizationExternal() && (flag4 || flag3))
			{
				drpDSMappingDirection.Enabled = true;
				btnAddNewMapping.Enabled = true;
				if (flag4)
				{
					drpDSMappingDirection.Items.Add(new ListItem(text, text));
				}
				if (flag3)
				{
					drpDSMappingDirection.Items.Add(new ListItem(text2, text2));
				}
			}
			else
			{
				drpDSMappingDirection.Enabled = false;
				btnAddNewMapping.Enabled = false;
			}
		}
	}

	private void _LoadConnectionsDropDown()
	{
		if (ImportMappingSection == null)
		{
			return;
		}
		drpDSList.Items.Clear();
		_EnsureConfigObjects();
		_EnsurePropertyObject();
		try
		{
			bool showBDCOnly = false;
			bool flag = _ShouldShowBDCConnections(out showBDCOnly);
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				foreach (Connection item in _connectionManager)
				{
					if (!showBDCOnly)
					{
						if (item is DirectoryServiceConnection directoryServiceConnection)
						{
							drpDSList.Items.Add(new ListItem(directoryServiceConnection.DisplayName));
						}
						else if (item is ActiveDirectoryImportConnection activeDirectoryImportConnection)
						{
							drpDSList.Items.Add(new ListItem(activeDirectoryImportConnection.DisplayName));
						}
					}
					if (flag && item is BusinessDataCatalogConnection businessDataCatalogConnection)
					{
						drpDSList.Items.Add(new ListItem(businessDataCatalogConnection.DisplayName));
					}
				}
			}
			if (drpDSList.Items.Count > 0)
			{
				drpDSList.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1630763317u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditProperty.aspx: Exception loading connections: {0}.", ex);
		}
	}

	private bool _ShouldShowBDCConnections(out bool showBDCOnly)
	{
		showBDCOnly = false;
		bool result = true;
		if (ImportMappingSection == null)
		{
			return false;
		}
		SPPartitionOptions partitionOptions = SPServiceApplicationProxyUtilities.GetPartitionOptions((SPServiceApplicationProxy)(object)ProfileAdminPage.CurrentApplicationProxy);
		if (SPPartitionOptions.UniquePartitionPerSubscription == partitionOptions)
		{
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				result = false;
				showBDCOnly = false;
			}
			else
			{
				result = true;
				showBDCOnly = true;
			}
		}
		return result;
	}

	private void _DSSelectionChanged(object sender, EventArgs e)
	{
		if (ImportMappingSection != null)
		{
			_EnsurePropertyObject();
			_MakeSurePropertyMapCollectionIsCurrent();
			_LoadDSUserAttributes();
		}
	}

	private void _TypeSelectionChanged(object sender, EventArgs e)
	{
		if (ImportMappingSection == null)
		{
			return;
		}
		if (m_propCore != null && drpType.SelectedItem.Value == m_propCore.Type)
		{
			_FillMappingInfoFromConnections();
			TypeChangedMappingError.Visible = false;
			TypeChangedMappingError.ErrorText = string.Empty;
		}
		else if (m_gridViewMapping != null && m_gridViewMapping.Count > 0)
		{
			m_gridViewMapping.Clear();
			if (!m_fIsNew)
			{
				TypeChangedMappingError.Visible = true;
				TypeChangedMappingError.ErrorText = StringResourceManager.GetString((LocStringId)8041);
			}
		}
		_LoadDSUserAttributes();
	}

	private void ButtonNewMapping_Click(object sender, EventArgs e)
	{
		if (((!drpDSMapping.Enabled || drpDSMapping.SelectedIndex < 0) && (txtDSMapping == null || !txtDSMapping.Enabled)) || ImportMappingSection == null)
		{
			return;
		}
		m_fHasMappingChanged = true;
		bool flag = false;
		ConnectionPropertyMapping connectionPropertyMapping = null;
		foreach (ConnectionPropertyMapping item in m_gridViewMapping)
		{
			if (item.m_connectionName.Equals(drpDSList.SelectedValue))
			{
				connectionPropertyMapping = item;
				break;
			}
		}
		if (connectionPropertyMapping == null)
		{
			connectionPropertyMapping = new ConnectionPropertyMapping();
			connectionPropertyMapping.m_connectionName = drpDSList.SelectedValue;
			flag = true;
		}
		if (connectionPropertyMapping != null)
		{
			string value = StringResourceManager.GetString((LocStringId)8024);
			string value2 = StringResourceManager.GetString((LocStringId)8025);
			if (drpDSMappingDirection.SelectedValue.Equals(value))
			{
				if (connectionPropertyMapping.m_htImportMap == null)
				{
					connectionPropertyMapping.m_htImportMap = new ImportExportPropertyMap();
				}
				if (drpDSMapping.Enabled)
				{
					connectionPropertyMapping.m_htImportMap.m_AttributeName = drpDSMapping.SelectedValue;
				}
				else
				{
					connectionPropertyMapping.m_htImportMap.m_AttributeName = ((txtDSMapping != null) ? txtDSMapping.Text : "");
				}
				connectionPropertyMapping.m_htImportMap.m_fImport = true;
			}
			else if (drpDSMappingDirection.SelectedValue.Equals(value2))
			{
				if (connectionPropertyMapping.m_htExportMaps == null)
				{
					connectionPropertyMapping.m_htExportMaps = new List<ImportExportPropertyMap>();
				}
				if (connectionPropertyMapping.m_htExportMaps != null && drpDSMapping.Enabled)
				{
					ImportExportPropertyMap importExportPropertyMap = new ImportExportPropertyMap();
					importExportPropertyMap.m_AttributeName = drpDSMapping.SelectedValue;
					importExportPropertyMap.m_fImport = false;
					connectionPropertyMapping.m_htExportMaps.Add(importExportPropertyMap);
				}
			}
			if (flag)
			{
				m_gridViewMapping.Add(connectionPropertyMapping);
			}
		}
		SerializedMappingInfo = ConnectionPropertyMapping.SerializeMappingInfo(m_gridViewMapping);
		_LoadDSUserAttributes();
		_FillGridFromMappingInfo();
	}

	private void RemoveMapping_Click(object sender, GridViewDeleteEventArgs e)
	{
		if (ImportMappingSection == null)
		{
			return;
		}
		m_fHasMappingChanged = true;
		foreach (ConnectionPropertyMapping item in m_gridViewMapping)
		{
			if (item.m_htImportMap != null && item.m_htImportMap.m_gridRowIndex == e.RowIndex)
			{
				item.m_htImportMap = null;
				break;
			}
			bool flag = false;
			List<ImportExportPropertyMap> htExportMaps = item.m_htExportMaps;
			if (htExportMaps != null)
			{
				foreach (ImportExportPropertyMap item2 in htExportMaps)
				{
					if (item2.m_gridRowIndex == e.RowIndex)
					{
						item.m_htExportMaps.Remove(item2);
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		SerializedMappingInfo = ConnectionPropertyMapping.SerializeMappingInfo(m_gridViewMapping);
		_LoadDSUserAttributes();
		_FillGridFromMappingInfo();
	}

	private void _DSAssociationChanged(object sender, EventArgs e)
	{
		if (ImportMappingSection != null)
		{
			_EnsurePropertyObject();
			_LoadDSUserAttributes();
		}
	}

	private bool _IsNonMasterDSSelected()
	{
		if (ImportMappingSection == null)
		{
			return false;
		}
		return drpDSList.SelectedIndex > 0;
	}

	private bool _IsAssociationDSSelected()
	{
		return false;
	}

	private void _LoadDSUserAttributes()
	{
		if (ImportMappingSection == null)
		{
			return;
		}
		drpDSMapping.Items.Clear();
		_EnsureConfigObjects();
		_EnsurePropertyObject();
		try
		{
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				Connection connection = _connectionManager[drpDSList.SelectedValue];
				bool flag = connection is ActiveDirectoryImportConnection;
				bool fHasImports = false;
				bool fHasImportFromSelectedConnection = false;
				bool fHasExports = false;
				if (flag)
				{
					drpDSMapping.Enabled = false;
					if (m_gridViewMapping != null)
					{
						foreach (ConnectionPropertyMapping item in m_gridViewMapping)
						{
							if (item.m_htImportMap != null)
							{
								fHasImports = true;
								if (item.m_connectionName.Equals(drpDSList.SelectedValue))
								{
									fHasImportFromSelectedConnection = true;
								}
							}
						}
					}
				}
				else
				{
					if (txtDSMapping != null)
					{
						txtDSMapping.Enabled = false;
					}
					_BuildDSMappingList(ref slAttributes, ref htLdapAttributes, ref fHasImports, ref fHasExports, ref fHasImportFromSelectedConnection);
					foreach (string key in slAttributes.Keys)
					{
						drpDSMapping.Items.Add(new ListItem(FormatMappingPropertyDisplayName(key), key));
					}
				}
				_LoadDirectionDropDown(fHasImports, fHasExports, fHasImportFromSelectedConnection);
			}
		}
		catch (Exception)
		{
		}
	}

	private void _MakeSurePropertyMapCollectionIsCurrent()
	{
		if (m_PropertyMapping != null && m_PropertyMapping.Connection.DisplayName.Equals(drpDSList.SelectedValue))
		{
			return;
		}
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			Connection connection = _connectionManager[drpDSList.SelectedValue];
			if (connection != null && (connection is DirectoryServiceConnection || connection is BusinessDataCatalogConnection))
			{
				m_PropertyMapping = connection.PropertyMapping;
			}
		}
	}

	private void _GetApplicationRegistryEntityAttributes(BusinessDataCatalogConnection conn, ref SortedList attributes, ref Hashtable propertyDefinitions)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		if (conn == null)
		{
			throw new ArgumentNullException("conn");
		}
		if (attributes == null)
		{
			throw new ArgumentNullException("attributes");
		}
		if (propertyDefinitions == null)
		{
			throw new ArgumentNullException("propertyDefinitions");
		}
		IEntity val = null;
		try
		{
			val = BdcUtility.GetEntity(MetadataCatalog, conn.EntityNamespace, conn.EntityName);
		}
		catch (MetadataObjectNotFoundException)
		{
			throw new UIException(StringResourceManager.GetString((LocStringId)3651), 10);
		}
		MethodInstanceType methodInstanceType = (MethodInstanceType)((!string.IsNullOrEmpty(conn.FilterName)) ? 1 : 2);
		IView defaultView = BdcUtility.GetDefaultView(val, methodInstanceType);
		if (defaultView == null)
		{
			return;
		}
		foreach (IField item in (IEnumerable<IField>)defaultView.Fields)
		{
			if (!attributes.Contains(item.Name))
			{
				attributes.Add(item.ContainsLocalizedDisplayName ? item.LocalizedDisplayName : item.DefaultDisplayName, item.Name);
				if (!propertyDefinitions.ContainsKey(item.Name))
				{
					ImportAttribute importAttribute = new ImportAttribute
					{
						Name = item.Name,
						MultiValued = false
					};
					propertyDefinitions.Add(item.Name, importAttribute);
				}
			}
		}
	}

	private void _EnableMappingEditControl(bool fEnable)
	{
		if (ImportMappingSection != null)
		{
			drpDSMapping.Enabled = fEnable;
			if (txtDSMapping != null)
			{
				txtDSMapping.Enabled = fEnable;
			}
			drpDSMapping.Visible = fEnable;
			if (txtDSMapping != null)
			{
				txtDSMapping.Visible = fEnable;
			}
			hlpPropSetHelp6_1B.Visible = fEnable;
			if (fEnable)
			{
				drpDSMapping.LabelText = StringResourceManager.GetString((LocStringId)3812);
			}
		}
	}

	private void _EnsurePropertyObject()
	{
		if (m_fIsPropertyLoaded)
		{
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "IsSection");
		bool flag = false;
		if (value != null && value.Trim().Length > 0 && value.Equals(bool.TrueString))
		{
			flag = true;
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name");
		if (value2 != null)
		{
			value2 = value2.Trim();
			if (value2.Length > 0)
			{
				if (flag)
				{
					string text = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("EditSection.aspx") + "?Name=" + SPHttpUtility.UrlKeyValueEncode(value2));
					string value3 = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
					if (!string.IsNullOrEmpty(value3))
					{
						text = text + "&" + SPHttpUtility.UrlKeyValueEncode("ProfileType", value3);
					}
					Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.Redirect((Page)(object)this, text);
				}
				_LoadProperty(value2);
			}
		}
		else
		{
			if (flag)
			{
				string strFileName = ProfileAdminPage.AppendApplicationIdToUri(HttpEncodingUtility.UrlPathEncode("EditSection.aspx"));
				Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.Redirect((Page)(object)this, strFileName);
			}
			_InitNewProperty();
		}
		m_fIsPropertyLoaded = true;
	}

	private void _LoadProperty(string strName)
	{
		m_fIsNew = false;
		_EnsureConfigObjects();
		m_propProfileType = m_propManager.GetProfileTypeProperties(m_profTypeInitial).GetPropertyByName(strName);
		m_propCore = m_propManager.GetCoreProperties().GetPropertyByName(strName);
		m_propProfileSubtype = _FindRequestedSubtype();
		if (m_propCore != null)
		{
			m_fIsMultiValueMode = m_propCore.IsMultivalued;
		}
		if (m_propCore == null)
		{
			_InitNewProperty();
			PageLevelError1.ErrorTextLocId = (LocStringId)3823;
		}
	}

	private ProfileSubtypeProperty _FindRequestedSubtype()
	{
		ProfileSubtypeProperty result = null;
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileSubtypeType");
		if (value != null)
		{
			if (m_userSubtypeCollection == null || m_orgSubtypeCollection == null)
			{
				_FillSubtypeCollections();
			}
			ICollection collection = ((m_profTypeInitial == ProfileType.User) ? m_userSubtypeCollection : m_orgSubtypeCollection);
			if (collection != null && m_propCore != null)
			{
				foreach (ProfileSubtype item in collection)
				{
					if (!item.Name.Equals(value, StringComparison.CurrentCultureIgnoreCase))
					{
						continue;
					}
					foreach (ProfileSubtypeProperty property in item.Properties)
					{
						if (property.Name.Equals(m_propCore.Name, StringComparison.CurrentCultureIgnoreCase))
						{
							result = property;
							break;
						}
					}
					break;
				}
			}
		}
		return result;
	}

	private void _InitNewProperty()
	{
		m_fIsNew = true;
		_EnsureConfigObjects();
		m_propCore = m_propManager.GetCoreProperties().Create(isSection: false);
		m_propCore.Type = m_DataTypes.Default.Name;
	}

	private void _FillForm()
	{
		_EnsureConfigObjects();
		_InitPrivacy();
		_InitPolicy();
		_FillCorePropertyForm();
		_FillProfileTypePropertyForm();
		_FillProfileTypeSubPropertyForm();
	}

	private void _FillCorePropertyForm()
	{
		if (m_propCore == null)
		{
			return;
		}
		txtboxName.Text = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.GetString(m_propCore.Name, fHttpEncode: false);
		if (!m_fIsNew && !m_fIsPolicyMode)
		{
			ifsUsage.Visible = true;
			txtboxUPUsage.Text = m_upcm.CountProfilesWithProperty(m_propCore.Name).ToString(CultureInfo.InvariantCulture.NumberFormat);
		}
		txtboxDisplayName.Text = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.GetString(m_propCore.DisplayName, fHttpEncode: false);
		txtboxDescription.Text = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.GetString(m_propCore.Description, fHttpEncode: false);
		_SetProfileTypeStatesForLoad();
		_FillSubtypesCheckBoxList();
		_FillTaxonomyTermSetPicker();
		m_fIsMultiValueMode = m_propCore.IsMultivalued;
		chkboxIsTaxonomic.Checked = m_propCore.TermSetId.HasValue;
		drpSeparator.SelectedIndex = (int)(((int)m_propCore.Separator < drpSeparator.Items.Count) ? m_propCore.Separator : MultiValueSeparator.Comma);
		drpSeparator.Visible = m_fIsMultiValueMode;
		drpMaxShown.Visible = m_fIsMultiValueMode;
		drpType.SelectedIndex = (int)htDataTypes[m_propCore.Type];
		chkboxIsAlias.Checked = m_propCore.IsAlias;
		chkboxIsSearchable.Checked = m_propCore.IsSearchable;
		_InitType(fIsPostBack: false);
		if (m_propCore.URI != null && (m_propCore.URI.Equals("urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName") || m_propCore.URI.Equals("urn:schemas-microsoft-com:sharepoint:portal:profile:Manager")))
		{
			_InitUserFormat(m_propCore);
		}
		if (ImportMappingSection == null || m_propCore == null || m_propCore.URI == null)
		{
			return;
		}
		switch (m_propCore.URI)
		{
		case "urn:schemas-microsoft-com:sharepoint:portal:profile:AccountName":
		case "ADGuid":
		case "urn:schemas-microsoft-com:sharepoint:portal:profile:SID":
		case "urn:schemas-microsoft-com:sharepoint:portal:profile:UserProfile_GUID":
		case "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceAccountName":
		case "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-ResourceSID":
			drpDSMapping.Enabled = false;
			if (txtDSMapping != null)
			{
				txtDSMapping.Enabled = false;
			}
			drpDSList.Enabled = false;
			_EnableMappingEditControl(fEnable: false);
			break;
		}
	}

	private void _FillProfileTypePropertyForm()
	{
		if (m_propProfileType != null)
		{
			chkboxReplicable.Checked = m_propProfileType.IsReplicable;
			chkboxIsColleagueEventLog.Checked = m_propProfileType.IsEventLog;
			drpMaxShown.SelectedValue = m_propProfileType.MaximumShown.ToString(CultureInfo.InvariantCulture);
			chkboxIsVisibleOnEditor.Checked = m_propProfileType.IsVisibleOnEditor;
			chkboxIsVisibleOnViewer.Checked = m_propProfileType.IsVisibleOnViewer;
		}
		else
		{
			chkboxReplicable.Enabled = m_fIsNew;
			chkboxIsColleagueEventLog.Enabled = m_fIsNew;
			drpMaxShown.Enabled = m_fIsNew;
			chkboxIsVisibleOnEditor.Enabled = m_fIsNew;
			chkboxIsVisibleOnViewer.Enabled = m_fIsNew;
			chkboxIsAlias.Enabled = m_fIsNew;
		}
	}

	private void _FillProfileTypeSubPropertyForm()
	{
		IList<ProfileSubtypeProperty> list = new List<ProfileSubtypeProperty>();
		if (m_propProfileSubtype == null)
		{
			m_propProfileSubtype = _FindRequestedSubtype();
		}
		if (m_propProfileSubtype == null)
		{
			if (m_userSubtypeCollection == null || m_orgSubtypeCollection == null)
			{
				_FillSubtypeCollections();
			}
			ICollection collection = ((m_profTypeInitial == ProfileType.User) ? m_userSubtypeCollection : m_orgSubtypeCollection);
			if (collection != null)
			{
				foreach (ProfileSubtype item in collection)
				{
					foreach (ProfileSubtypeProperty property in item.Properties)
					{
						if (property.Name.Equals(txtboxName.Text, StringComparison.CurrentCultureIgnoreCase))
						{
							list.Add(property);
						}
					}
				}
			}
		}
		else
		{
			list.Add(m_propProfileSubtype);
		}
		if (list.Count < 1)
		{
			chkboxUserEditable.Enabled = m_fIsNew;
			drpPolicy.Enabled = m_fIsNew;
			drpDefaultPrivacy.Enabled = m_fIsNew;
			chkboxUserOverridePrivacy.Enabled = m_fIsNew;
		}
		else if (list.Count == 1)
		{
			chkboxUserEditable.Checked = list[0].IsUserEditable;
			chkboxUserEditable.Enabled = list[0].IsUserEditable || list[0].IsAdminEditable;
			PrivacyPolicy privacyPolicy = ((PrivacyPolicy.OptOut == list[0].PrivacyPolicy) ? PrivacyPolicy.OptIn : list[0].PrivacyPolicy);
			InputFormDropDownList inputFormDropDownList = drpPolicy;
			int num = (int)privacyPolicy;
			inputFormDropDownList.SelectedValue = num.ToString(CultureInfo.InvariantCulture.NumberFormat);
			drpPolicy.Enabled = list[0].AllowPolicyOverride;
			drpDefaultPrivacy.SelectedValue = UserProfileGlobal.GetPublicOrPrivateAsString(list[0].DefaultPrivacy);
			chkboxUserOverridePrivacy.Checked = list[0].UserOverridePrivacy;
			chkboxUserOverridePrivacy.Enabled = list[0].AllowPolicyOverride;
			drpDefaultPrivacy.Enabled = list[0].AllowPolicyOverride;
		}
		else
		{
			chkboxUserEditable.Checked = list[0].IsUserEditable;
			foreach (ProfileSubtypeProperty item2 in list)
			{
				if (list[0].IsUserEditable != item2.IsUserEditable)
				{
					chkboxUserEditable.Enabled = false;
					break;
				}
			}
			PrivacyPolicy privacyPolicy2 = ((PrivacyPolicy.OptOut == list[0].PrivacyPolicy) ? PrivacyPolicy.OptIn : list[0].PrivacyPolicy);
			InputFormDropDownList inputFormDropDownList2 = drpPolicy;
			int num2 = (int)privacyPolicy2;
			inputFormDropDownList2.SelectedValue = num2.ToString(CultureInfo.InvariantCulture.NumberFormat);
			foreach (ProfileSubtypeProperty item3 in list)
			{
				if (list[0].PrivacyPolicy != item3.PrivacyPolicy)
				{
					drpPolicy.Enabled = false;
					break;
				}
			}
			drpPolicy.Enabled = list[0].AllowPolicyOverride;
			foreach (ProfileSubtypeProperty item4 in list)
			{
				if (list[0].AllowPolicyOverride != item4.AllowPolicyOverride)
				{
					drpPolicy.Enabled = false;
					break;
				}
			}
			drpDefaultPrivacy.SelectedValue = UserProfileGlobal.GetPublicOrPrivateAsString(list[0].DefaultPrivacy);
			foreach (ProfileSubtypeProperty item5 in list)
			{
				if (list[0].DefaultPrivacy != item5.DefaultPrivacy)
				{
					drpDefaultPrivacy.Enabled = false;
					break;
				}
			}
			chkboxUserOverridePrivacy.Checked = list[0].UserOverridePrivacy;
			foreach (ProfileSubtypeProperty item6 in list)
			{
				if (list[0].UserOverridePrivacy != item6.UserOverridePrivacy)
				{
					chkboxUserOverridePrivacy.Enabled = false;
					break;
				}
			}
			chkboxUserOverridePrivacy.Enabled = list[0].AllowPolicyOverride;
			foreach (ProfileSubtypeProperty item7 in list)
			{
				if (list[0].AllowPolicyOverride != item7.AllowPolicyOverride)
				{
					chkboxUserOverridePrivacy.Enabled = false;
					break;
				}
			}
			drpDefaultPrivacy.Enabled = list[0].AllowPolicyOverride;
			foreach (ProfileSubtypeProperty item8 in list)
			{
				if (list[0].AllowPolicyOverride != item8.AllowPolicyOverride)
				{
					drpDefaultPrivacy.Enabled = false;
					break;
				}
			}
		}
		if (m_fProfileTypeOrg && !m_fProfileTypeUser)
		{
			drpPolicy.Enabled = false;
			drpDefaultPrivacy.Enabled = false;
			chkboxUserOverridePrivacy.Enabled = false;
		}
	}

	private void _FillTaxonomyTermSetPicker()
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		TaxonomySession taxonomySession = currentApplicationProxy.GetTaxonomySession(ProfileAdminPage.CurrentPartitionId);
		drpTaxonomyTermSetPicker.Items.Add(new ListItem("", Guid.Empty.ToString()));
		if (taxonomySession == null)
		{
			return;
		}
		TermStore defaultSiteCollectionTermStore = taxonomySession.DefaultSiteCollectionTermStore;
		if (defaultSiteCollectionTermStore == null)
		{
			return;
		}
		foreach (Group group in defaultSiteCollectionTermStore.Groups)
		{
			if (group.IsSystemGroup || group.IsSiteCollectionGroup)
			{
				continue;
			}
			foreach (TermSet termSet in group.TermSets)
			{
				ListItem listItem = new ListItem(termSet.Name, termSet.Id.ToString());
				if (m_propCore.TermSetId == termSet.Id)
				{
					listItem.Selected = true;
				}
				else
				{
					listItem.Selected = false;
				}
				drpTaxonomyTermSetPicker.Items.Add(listItem);
			}
		}
		if (m_propCore.Name.Equals("SPS-HashTags", StringComparison.OrdinalIgnoreCase))
		{
			ListItem listItem2 = new ListItem(defaultSiteCollectionTermStore.HashTagsTermSet.Name, defaultSiteCollectionTermStore.HashTagsTermSet.Id.ToString());
			drpTaxonomyTermSetPicker.Items.Add(listItem2);
			listItem2.Selected = true;
			drpTaxonomyTermSetPicker.Enabled = false;
		}
	}

	private void _SetProfileTypeStatesForChange()
	{
		m_fProfileTypeUser = false;
		m_fProfileTypeOrg = false;
		if (m_propProfileType != null)
		{
			if (m_propProfileType.ProfileType == ProfileType.User)
			{
				m_fProfileTypeUser = true;
			}
			if (m_propProfileType.ProfileType == ProfileType.Organization)
			{
				m_fProfileTypeOrg = true;
			}
		}
		else
		{
			if (m_profTypeInitial == ProfileType.User)
			{
				m_fProfileTypeUser = true;
			}
			if (m_profTypeInitial == ProfileType.Organization)
			{
				m_fProfileTypeOrg = true;
			}
		}
	}

	private void _FillSubtypesCheckBoxList()
	{
		subTypesList.Items.Clear();
		if (m_userSubtypeCollection == null || m_orgSubtypeCollection == null)
		{
			_FillSubtypeCollections();
		}
		if (m_fProfileTypeUser)
		{
			_FillSubtypesCheckBoxListFromCollection(m_userSubtypeCollection, ProfileType.User);
		}
		if (m_fProfileTypeOrg)
		{
			_FillSubtypesCheckBoxListFromCollection(m_orgSubtypeCollection, ProfileType.Organization);
		}
		if (m_fIsNew && subTypesList.Items.Count > 0)
		{
			subTypesList.Items[0].Selected = true;
		}
	}

	private void _FillSubtypesCheckBoxListFromCollection(ICollection collProfileType, ProfileType type)
	{
		if (collProfileType == null || m_propCore == null)
		{
			return;
		}
		bool flag = false;
		ProfileTypeProperty profileTypeProperty = null;
		if (!string.IsNullOrEmpty(txtboxName.Text.Trim()))
		{
			profileTypeProperty = m_propManager.GetProfileTypeProperties(type).GetPropertyByName(txtboxName.Text);
		}
		if (profileTypeProperty != null && profileTypeProperty.IsSystem)
		{
			_ = 1;
			flag = true;
		}
		foreach (ProfileSubtype item in collProfileType)
		{
			ListItem listItem = new ListItem(item.DisplayName, item.Name.ToString(CultureInfo.InvariantCulture));
			listItem.Selected = false;
			foreach (ProfileSubtypeProperty property in item.Properties)
			{
				if (property.Name.Equals(m_propCore.Name, StringComparison.CurrentCultureIgnoreCase))
				{
					listItem.Selected = true;
					break;
				}
			}
			if (flag)
			{
				listItem.Enabled = false;
			}
			subTypesList.Items.Add(listItem);
		}
	}

	private bool _IsPropInTypeCollection(string strPropName, ProfileType profType)
	{
		ProfileTypePropertyManager profileTypeProperties = m_propManager.GetProfileTypeProperties(profType);
		if (profileTypeProperties != null)
		{
			foreach (ProfileTypeProperty item in profileTypeProperties)
			{
				if (item.Name.Equals(strPropName, StringComparison.CurrentCultureIgnoreCase))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void _SetProfileTypeStatesForLoad()
	{
		m_fProfileTypeUser = false;
		m_fProfileTypeOrg = false;
		if (m_fIsNew)
		{
			if (m_profTypeInitial == ProfileType.User)
			{
				m_fProfileTypeUser = true;
			}
			else
			{
				m_fProfileTypeOrg = true;
			}
			return;
		}
		if (_IsPropInTypeCollection(m_propCore.Name, ProfileType.User))
		{
			m_fProfileTypeUser = true;
		}
		if (_IsPropInTypeCollection(m_propCore.Name, ProfileType.Organization))
		{
			m_fProfileTypeOrg = true;
		}
	}

	private void _InitUserFormat(CoreProperty prop)
	{
		bool flag = false;
		_EnsureConfigObjects();
		string uRI;
		if ((uRI = prop.URI) == null || !(uRI == "urn:schemas-microsoft-com:sharepoint:portal:profile:Manager"))
		{
			return;
		}
		UserFormat userFormat = UserFormat.DistinguishedName;
		flag = true;
		ListItem listItem = new ListItem(StringResourceManager.GetString((LocStringId)3820), UserFormat.NTAccountName.ToString());
		if (userFormat == UserFormat.NTAccountName)
		{
			listItem.Selected = true;
		}
		if (flag)
		{
			listItem = new ListItem(StringResourceManager.GetString((LocStringId)3821), UserFormat.DistinguishedName.ToString());
			if (userFormat == UserFormat.DistinguishedName)
			{
				listItem.Selected = true;
			}
		}
		listItem = new ListItem(StringResourceManager.GetString((LocStringId)3822), UserFormat.UserPrincipalName.ToString());
		if (userFormat == UserFormat.UserPrincipalName)
		{
			listItem.Selected = true;
		}
	}

	private void _InitPrivacy()
	{
		drpDefaultPrivacy.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Private), 16.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		drpDefaultPrivacy.Items.Add(new ListItem(UserProfileGlobal.GetPublicOrPrivateLocalizedString(Privacy.Public), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
	}

	private void _InitPolicy()
	{
		drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPropertyPrivacyPolicyLocalizedString(PrivacyPolicy.Mandatory), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPropertyPrivacyPolicyLocalizedString(PrivacyPolicy.OptIn), 2.ToString(CultureInfo.InvariantCulture.NumberFormat)));
		drpPolicy.Items.Add(new ListItem(Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPropertyPrivacyPolicyLocalizedString(PrivacyPolicy.Disabled), 8.ToString(CultureInfo.InvariantCulture.NumberFormat)));
	}

	private void _InitType(bool fIsPostBack)
	{
		_EnsureConfigObjects();
		PropertyDataType propertyDataType = m_DataTypes[fIsPostBack ? drpType.SelectedItem.Value : m_propCore.Type];
		chkboxIsTaxonomic.Visible = propertyDataType.AllowTaxonomic && !propertyDataType.AllowMultiValue;
		drpTaxonomyTermSetPicker.Visible = false;
		if (propertyDataType.AllowMultiValue || (propertyDataType.AllowTaxonomic && chkboxIsTaxonomic.Checked))
		{
			drpTaxonomyTermSetPicker.Visible = true;
			txtboxLength.Visible = false;
			vdtLength.Enabled = false;
		}
		m_fIsMultiValueMode = propertyDataType.AllowMultiValue;
		drpSeparator.Visible = m_fIsMultiValueMode;
		drpMaxShown.Visible = m_fIsMultiValueMode;
		_InitLengths(propertyDataType, fIsPostBack);
		if (propertyDataType.SqlType == "varbinary")
		{
			chkboxIsColleagueEventLog.Checked = false;
			chkboxIsColleagueEventLog.Enabled = false;
		}
		else
		{
			chkboxIsColleagueEventLog.Enabled = true;
		}
	}

	private void _InitLengths(PropertyDataType pdt, bool fIsPostBack)
	{
		if (pdt.MaxCharCount == 0 || pdt.IsEmail || pdt.IsPerson || pdt.IsURL)
		{
			txtboxLength.Visible = false;
			vdtLength.Enabled = false;
			return;
		}
		txtboxLength.Visible = true;
		vdtLength.Enabled = true;
		if (!fIsPostBack)
		{
			txtboxLength.Text = ((m_propCore.Length == 0) ? 25 : m_propCore.Length).ToString(NumberFormatInfo.CurrentInfo);
		}
		vdtLength.MaximumValue = pdt.MaxCharCount.ToString(NumberFormatInfo.CurrentInfo);
	}

	private void _CommitNewProperty()
	{
		_EnsureConfigObjects();
		try
		{
			if (m_fProfileTypeUser)
			{
				m_profTypeInitial = ProfileType.User;
			}
			else if (m_fProfileTypeOrg)
			{
				m_profTypeInitial = ProfileType.Organization;
			}
			if (m_profTypeInitial != 0)
			{
				m_propCore = m_propManager.GetCoreProperties().Create(isSection: false);
				m_propProfileType = m_propManager.GetProfileTypeProperties(m_profTypeInitial).Create(m_propCore);
				_LoadValueFromForm(IsNew: true, bCommit: false);
				m_propManager.GetCoreProperties().Add(m_propCore);
				m_propManager.GetProfileTypeProperties(m_profTypeInitial).Add(m_propProfileType);
				_MakeTypeChangesToProperty();
			}
		}
		catch (DuplicateEntryException e)
		{
			throw new UIException("The property you try to add is duplicate of another property at profile.", 4, e);
		}
		catch (InvalidValueException e2)
		{
			throw new UIException("Invalid input detected. Please check your inputs, such as the property name which should be able to compse URI string.", 1, e2);
		}
	}

	private void _CommitUpdatedProperty()
	{
		_EnsureConfigObjects();
		try
		{
			if (m_propCore == null)
			{
				m_propCore = m_propManager.GetCoreProperties().GetPropertyByName(txtboxName.Text);
			}
			if (m_propCore != null)
			{
				_LoadValueFromForm(IsNew: false, bCommit: true);
				_MakeTypeChangesToProperty();
			}
		}
		catch (UpdateSystemFieldException e)
		{
			throw new UIException("Attempt to update system reserved property!", 5, e);
		}
	}

	private void _CommitMapping()
	{
		if (!m_fHasMappingChanged || ImportMappingSection == null || m_gridViewMapping == null)
		{
			return;
		}
		ULS.SendTraceTag(1680895073u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Call _EnsureConfigObjects ");
		_EnsureConfigObjects();
		try
		{
			ULS.SendTraceTag(1680895074u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Now iterating through the mappings ");
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				foreach (Connection item in _connectionManager)
				{
					bool flag = item is ActiveDirectoryImportConnection;
					ConnectionPropertyMapping connectionPropertyMapping = null;
					foreach (ConnectionPropertyMapping item2 in m_gridViewMapping)
					{
						if (item2.m_connectionName.Equals(item.DisplayName))
						{
							connectionPropertyMapping = item2;
							break;
						}
					}
					if (connectionPropertyMapping != null && !flag)
					{
						ULS.SendTraceTag(1680895075u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Found teh connection to use ");
						PropertyMap propertyMap = item.PropertyMapping[m_propCore.Name];
						if (connectionPropertyMapping.m_htImportMap == null && propertyMap != null)
						{
							ULS.SendTraceTag(1680895078u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Delete Import mapping ");
							propertyMap.Delete();
						}
						item.PropertyMapping.RemoveAllExportMappingsForAttribute(m_propCore.Name);
					}
				}
				foreach (Connection item3 in _connectionManager)
				{
					ConnectionPropertyMapping connectionPropertyMapping2 = null;
					foreach (ConnectionPropertyMapping item4 in m_gridViewMapping)
					{
						if (item4.m_connectionName.Equals(item3.DisplayName))
						{
							connectionPropertyMapping2 = item4;
							break;
						}
					}
					if (connectionPropertyMapping2 == null)
					{
						continue;
					}
					if (item3 is ActiveDirectoryImportConnection activeDirectoryImportConnection)
					{
						if (activeDirectoryImportConnection != null)
						{
							ConnectionPropertyMapping connectionPropertyMapping3 = new ConnectionPropertyMapping();
							connectionPropertyMapping3.m_connectionName = item3.DisplayName;
							connectionPropertyMapping3.m_htExportMaps = new List<ImportExportPropertyMap>();
							UserProfileADImportPropertyMappingCollection userProfileADImportPropertyMappingCollection = activeDirectoryImportConnection.ADImportPropertyMappings();
							UserProfileADImportPropertyMapping userProfileADImportPropertyMapping = userProfileADImportPropertyMappingCollection[m_propCore.Name];
							if (userProfileADImportPropertyMapping != null)
							{
								userProfileADImportPropertyMappingCollection.Remove(m_propCore.Name);
							}
							if (connectionPropertyMapping2.m_htImportMap != null)
							{
								userProfileADImportPropertyMappingCollection.Add(connectionPropertyMapping2.m_htImportMap.m_AttributeName, m_propCore.Name, ProfileAdminPage.CurrentPartitionId);
							}
						}
						continue;
					}
					ULS.SendTraceTag(1719038769u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Found teh connection to use ");
					PropertyMap propertyMap2 = item3.PropertyMapping[m_propCore.Name];
					if (connectionPropertyMapping2.m_htImportMap != null)
					{
						if (propertyMap2 == null)
						{
							ULS.SendTraceTag(1680895076u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Adding new Import mapping ");
							item3.PropertyMapping.AddNewMapping(m_profTypeInitial, m_propCore.Name, connectionPropertyMapping2.m_htImportMap.m_AttributeName);
						}
						else if (propertyMap2.DataSourcePropertyName != connectionPropertyMapping2.m_htImportMap.m_AttributeName)
						{
							ULS.SendTraceTag(1680895077u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Updating existing mapping ");
							propertyMap2.OriginalDataSourcePropertyName = propertyMap2.DataSourcePropertyName;
							propertyMap2.DataSourcePropertyName = connectionPropertyMapping2.m_htImportMap.m_AttributeName;
							propertyMap2.Update();
						}
					}
					List<ImportExportPropertyMap> htExportMaps = connectionPropertyMapping2.m_htExportMaps;
					if (htExportMaps == null)
					{
						continue;
					}
					foreach (ImportExportPropertyMap item5 in htExportMaps)
					{
						ULS.SendTraceTag(1680895079u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProperty::_CommitMapping  - Adding new Export mapping ");
						item3.PropertyMapping.AddNewExportMapping(m_profTypeInitial, m_propCore.Name, item5.m_AttributeName);
					}
				}
			}
		}
		catch (PropertyMappingNotDefinedException e)
		{
			throw new UIException("Specifed property mapping is not found. Remove action failed.", 6, e);
		}
		catch (DuplicateEntryException e2)
		{
			throw new UIException("Property Mapping for this property has been defined.", 7, e2);
		}
	}

	private void _MakeTypeChangesToProperty()
	{
		if (m_propProfileType == null)
		{
			m_propProfileType = m_propManager.GetProfileTypeProperties(m_profTypeInitial).GetPropertyByName(txtboxName.Text);
		}
		_SetProfileTypeStatesForChange();
		_FillSubtypeCollections();
		if (m_fProfileTypeUser)
		{
			_AddPropertyToType(ProfileType.User);
		}
		if (m_fProfileTypeOrg)
		{
			_AddPropertyToType(ProfileType.Organization);
		}
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager == null)
		{
			return;
		}
		IList<string> list = new List<string>();
		for (int i = 0; i < subTypesList.Items.Count; i = checked(i + 1))
		{
			if (subTypesList.Items[i].Selected)
			{
				_AddPropertyToSubtype(subTypesList.Items[i].Value, m_userSubtypeCollection);
				_AddPropertyToSubtype(subTypesList.Items[i].Value, m_orgSubtypeCollection);
			}
			else
			{
				list.Add(subTypesList.Items[i].Value);
			}
		}
		foreach (string item in list)
		{
			_RemovePropertyFromSubtype(item, m_userSubtypeCollection);
			_RemovePropertyFromSubtype(item, m_orgSubtypeCollection);
		}
	}

	private void _RemovePropertyFromSubtype(string strSubTypeName, ICollection collProfileType)
	{
		if (collProfileType == null || m_propCore == null)
		{
			return;
		}
		foreach (ProfileSubtype item in collProfileType)
		{
			if (!item.Name.Equals(strSubTypeName, StringComparison.CurrentCultureIgnoreCase))
			{
				continue;
			}
			{
				foreach (ProfileSubtypeProperty property in item.Properties)
				{
					if (property.Name.Equals(m_propCore.Name, StringComparison.CurrentCultureIgnoreCase))
					{
						item.Properties.RemoveByName(m_propCore.Name, m_propCore.IsSection);
						break;
					}
				}
				break;
			}
		}
	}

	private void _AddPropertyToSubtype(string strSubTypeName, ICollection collProfileType)
	{
		if (collProfileType == null && (m_propCore == null || m_propProfileType == null))
		{
			return;
		}
		foreach (ProfileSubtype item in collProfileType)
		{
			if (!item.Name.Equals(strSubTypeName, StringComparison.CurrentCultureIgnoreCase))
			{
				continue;
			}
			bool flag = false;
			foreach (ProfileSubtypeProperty property in item.Properties)
			{
				if (property.Name.Equals(m_propCore.Name, StringComparison.CurrentCultureIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ProfileSubtypeProperty profileSubtypeProperty = item.Properties.Create(m_propProfileType);
				_LoadSubTypePropertyValueFromForm(profileSubtypeProperty);
				item.Properties.Add(profileSubtypeProperty);
			}
			break;
		}
	}

	private void _AddPropertyToType(ProfileType profType)
	{
		if (m_propCore == null)
		{
			return;
		}
		ProfileTypePropertyManager profileTypeProperties = m_propManager.GetProfileTypeProperties(profType);
		if (profileTypeProperties == null)
		{
			return;
		}
		ProfileTypeProperty profileTypeProperty = profileTypeProperties.Create(m_propCore);
		if (profileTypeProperty == null)
		{
			return;
		}
		bool flag = false;
		foreach (ProfileTypeProperty item in profileTypeProperties)
		{
			if (item.Name.Equals(m_propCore.Name, StringComparison.CurrentCultureIgnoreCase))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			profileTypeProperties.Add(profileTypeProperty);
		}
	}

	private void _LoadValueFromForm(bool IsNew, bool bCommit)
	{
		if (IsNew)
		{
			try
			{
				m_propCore.Name = txtboxName.Text.Trim();
			}
			catch (InvalidValueException e)
			{
				throw new UIException("Invalid property name. Property name will be used to compose Property URI, so it has to be a valid URI schema name.", 2, e);
			}
			if (vdtLength.Enabled)
			{
				m_propCore.Length = Convert.ToInt32(txtboxLength.Text, NumberFormatInfo.CurrentInfo);
			}
			m_propCore.Type = drpType.SelectedItem.Value;
			m_propCore.IsMultivalued = m_fIsMultiValueMode;
		}
		if (!m_fIsPolicyMode)
		{
			m_propCore.Separator = (MultiValueSeparator)drpSeparator.SelectedIndex;
			m_propCore.DisplayName = txtboxDisplayName.Text.Trim();
			m_propCore.Description = txtboxDescription.Text.Trim();
			m_propCore.IsAlias = chkboxIsAlias.Checked;
			m_propCore.IsSearchable = chkboxIsSearchable.Checked;
		}
		string text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDisplayNamesXml", (SPRequestParameterSource)1);
		if (text != null && text.Equals("undefined", StringComparison.OrdinalIgnoreCase))
		{
			text = null;
		}
		try
		{
			if (!string.IsNullOrEmpty(text))
			{
				Dictionary<int, string> dictionary = LocalizedStringManager.DeserializeLocalizedStrings(text);
				m_propCore.DisplayNameLocalized.ClearAllButDefaultLanguage();
				foreach (KeyValuePair<int, string> item in dictionary)
				{
					m_propCore.DisplayNameLocalized[item.Key] = item.Value;
				}
			}
			m_propCore.DisplayName = txtboxDisplayName.Text.Trim();
			m_propCore.ValidateDisplayNames();
		}
		catch (InvalidValueException e2)
		{
			throw new UIException("Invalid property display name.", 3, e2);
		}
		if (m_propCore.IsMultivalued || chkboxIsTaxonomic.Checked)
		{
			Guid? termSetId = null;
			if (!string.IsNullOrEmpty(drpTaxonomyTermSetPicker.SelectedValue))
			{
				termSetId = new Guid(drpTaxonomyTermSetPicker.SelectedValue);
			}
			if (!termSetId.HasValue && !m_propCore.IsMultivalued)
			{
				m_propCore.TermSetId = Guid.Empty;
			}
			else
			{
				m_propCore.TermSetId = termSetId;
			}
		}
		string text2 = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDescriptionsXml", (SPRequestParameterSource)1);
		if (text2 != null && text2.Equals("undefined", StringComparison.OrdinalIgnoreCase))
		{
			text2 = null;
		}
		if (!string.IsNullOrEmpty(text2))
		{
			Dictionary<int, string> dictionary2 = LocalizedStringManager.DeserializeLocalizedStrings(text2);
			m_propCore.DescriptionLocalized.ClearAllButDefaultLanguage();
			foreach (KeyValuePair<int, string> item2 in dictionary2)
			{
				m_propCore.DescriptionLocalized[item2.Key] = item2.Value;
			}
		}
		m_propCore.Description = txtboxDescription.Text.Trim();
		if (bCommit)
		{
			m_propCore.Commit();
		}
		_LoadAndCommitTypePropertyValueFromForm(bCommit);
		_LoadAndCommitSubTypePropertyValueFromForm(bCommit);
	}

	private void _LoadAndCommitTypePropertyValueFromForm(bool bCommit)
	{
		if (m_propProfileType == null)
		{
			m_propProfileType = m_propManager.GetProfileTypeProperties(m_profTypeInitial).GetPropertyByName(txtboxName.Text);
		}
		if (m_propProfileType != null)
		{
			if (!m_fIsPolicyMode)
			{
				m_propProfileType.MaximumShown = int.Parse(drpMaxShown.SelectedValue, CultureInfo.InvariantCulture);
			}
			if (!chkboxReplicable.Checked)
			{
				m_propProfileType.IsReplicable = chkboxReplicable.Checked;
			}
			m_propProfileType.IsReplicable = chkboxReplicable.Checked;
			m_propProfileType.IsVisibleOnEditor = chkboxIsVisibleOnEditor.Checked;
			m_propProfileType.IsVisibleOnViewer = chkboxIsVisibleOnViewer.Checked;
			m_propProfileType.IsEventLog = chkboxIsColleagueEventLog.Checked;
			if (bCommit)
			{
				m_propProfileType.Commit();
			}
		}
	}

	private void _LoadAndCommitSubTypePropertyValueFromForm(bool bCommit)
	{
		IList<ProfileSubtypeProperty> list = new List<ProfileSubtypeProperty>();
		if (m_propProfileSubtype == null)
		{
			m_propProfileSubtype = _FindRequestedSubtype();
		}
		if (m_propProfileSubtype == null)
		{
			if (m_userSubtypeCollection == null || m_orgSubtypeCollection == null)
			{
				_FillSubtypeCollections();
			}
			ICollection collection = ((m_profTypeInitial == ProfileType.User) ? m_userSubtypeCollection : m_orgSubtypeCollection);
			if (collection != null)
			{
				foreach (ProfileSubtype item in collection)
				{
					foreach (ProfileSubtypeProperty property in item.Properties)
					{
						if (property.Name.Equals(txtboxName.Text, StringComparison.CurrentCultureIgnoreCase))
						{
							list.Add(property);
						}
					}
				}
			}
		}
		else
		{
			list.Add(m_propProfileSubtype);
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (ProfileSubtypeProperty item2 in list)
		{
			_LoadSubTypePropertyValueFromForm(item2);
			if (bCommit)
			{
				item2.Commit();
			}
		}
	}

	private void _LoadSubTypePropertyValueFromForm(ProfileSubtypeProperty subtype)
	{
		if (!m_fIsPolicyMode)
		{
			subtype.IsUserEditable = chkboxUserEditable.Checked;
		}
		if (subtype.AllowPolicyOverride)
		{
			subtype.PrivacyPolicy = (PrivacyPolicy)int.Parse(drpPolicy.SelectedValue, CultureInfo.InvariantCulture.NumberFormat);
		}
		subtype.DefaultPrivacy = (Privacy)int.Parse(drpDefaultPrivacy.SelectedValue, CultureInfo.InvariantCulture.NumberFormat);
		subtype.UserOverridePrivacy = chkboxUserOverridePrivacy.Checked;
	}

	private void _ProcessUIException(UIException uie)
	{
		switch (uie.ErrorCode)
		{
		case 0:
			PageLevelError1.ErrorTextLocId = (LocStringId)3823;
			break;
		case 1:
			PageLevelError1.ErrorTextLocId = (LocStringId)3825;
			break;
		case 2:
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			Name_RequiredFieldValidator.IsValid = false;
			Name_RequiredFieldValidator.ErrorMessageLocId = (LocStringId)3829;
			break;
		case 3:
			PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			DisplayName_RequiredFieldValidator.IsValid = false;
			DisplayName_RequiredFieldValidator.ErrorMessageLocId = (LocStringId)3830;
			break;
		case 4:
			PageLevelError1.ErrorTextLocId = (LocStringId)3828;
			break;
		case 5:
			PageLevelError1.ErrorTextLocId = (LocStringId)3826;
			break;
		case 6:
			PageLevelError1.ErrorTextLocId = (LocStringId)3827;
			break;
		case 7:
			PageLevelError1.ErrorTextLocId = (LocStringId)3831;
			break;
		case 8:
			PageLevelError1.ErrorTextLocId = (LocStringId)3832;
			break;
		case 9:
			PageLevelError1.ErrorTextLocId = (LocStringId)3833;
			break;
		case 10:
			PageLevelError1.ErrorTextLocId = (LocStringId)3651;
			break;
		}
	}

	private void _EnsureConfigObjects()
	{
		if (!m_fIsConfigObjectsLoaded)
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			using (DS.getRevertedSecurityContextIfUnderWebContext())
			{
				m_upcm = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
				m_propManager = m_upcm.ProfilePropertyManager;
				m_DataTypes = m_upcm.GetPropertyDataTypes();
			}
			m_fIsConfigObjectsLoaded = true;
		}
	}

	private void _AdjustMappingList()
	{
		if (ImportMappingSection == null)
		{
			return;
		}
		_MakeSurePropertyMapCollectionIsCurrent();
		if (m_PropertyMapping == null)
		{
			return;
		}
		PropertyMap propertyMap = null;
		_EnsureConfigObjects();
		if (m_propCore != null && !string.IsNullOrEmpty(m_propCore.Name))
		{
			propertyMap = m_PropertyMapping[m_propCore.Name];
		}
		string selectedValue = drpDSList.SelectedValue;
		foreach (PropertyMap item in m_PropertyMapping)
		{
			if (selectedValue == item.Connection.DisplayName && (propertyMap == null || StringSupport.StringCompareInvariantCulture(propertyMap.DataSourcePropertyName, item.DataSourcePropertyName, ignoreCase: true) != 0))
			{
				slAttributes.Remove(item.DataSourcePropertyName);
			}
		}
	}

	private void _BuildDSMappingList(ref SortedList attributes, ref Hashtable propertyDefinitions, ref bool fHasImports, ref bool fHasExports, ref bool fHasImportFromSelectedConnection)
	{
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		_EnsurePropertyObject();
		if (ImportMappingSection == null)
		{
			return;
		}
		if (attributes == null)
		{
			throw new ArgumentNullException("attributes");
		}
		if (propertyDefinitions == null)
		{
			throw new ArgumentNullException("propertyDefinitions");
		}
		fHasImportFromSelectedConnection = false;
		fHasImports = false;
		fHasExports = false;
		attributes.Clear();
		propertyDefinitions.Clear();
		_MakeSurePropertyMapCollectionIsCurrent();
		if (m_PropertyMapping == null)
		{
			return;
		}
		_EnsureConfigObjects();
		Hashtable hashtable = null;
		if (m_profTypeInitial == ProfileType.User)
		{
			hashtable = m_PropertyMapping.AvailableUserAttributes;
		}
		else if (m_profTypeInitial == ProfileType.Group)
		{
			hashtable = m_PropertyMapping.AvailableGroupAttributes;
		}
		List<string> list = new List<string>();
		if (m_propCore != null && !string.IsNullOrEmpty(m_propCore.Name))
		{
			PropertyMap propertyMap = m_PropertyMapping[m_propCore.Name];
			if (propertyMap != null)
			{
				list.Add(propertyMap.DataSourcePropertyName);
			}
			List<PropertyMap> exportPropertyMaps = m_PropertyMapping.GetExportPropertyMaps(m_propCore.Name);
			if (exportPropertyMaps != null)
			{
				foreach (PropertyMap item in exportPropertyMaps)
				{
					list.Add(item.DataSourcePropertyName);
				}
			}
		}
		if (m_gridViewMapping != null)
		{
			foreach (ConnectionPropertyMapping item2 in m_gridViewMapping)
			{
				if (item2.m_htImportMap != null)
				{
					fHasImports = true;
					if (item2.m_connectionName.Equals(drpDSList.SelectedValue))
					{
						fHasImportFromSelectedConnection = true;
						if (hashtable != null && hashtable.Contains(item2.m_htImportMap.m_AttributeName))
						{
							hashtable.Remove(item2.m_htImportMap.m_AttributeName);
						}
						if (list.Contains(item2.m_htImportMap.m_AttributeName))
						{
							list.Remove(item2.m_htImportMap.m_AttributeName);
						}
					}
				}
				else
				{
					if (item2.m_htExportMaps == null)
					{
						continue;
					}
					if (item2.m_htExportMaps.Count > 0)
					{
						fHasExports = true;
					}
					if (!item2.m_connectionName.Equals(drpDSList.SelectedValue))
					{
						continue;
					}
					foreach (ImportExportPropertyMap htExportMap in item2.m_htExportMaps)
					{
						if (hashtable != null && hashtable.Contains(htExportMap.m_AttributeName))
						{
							hashtable.Remove(htExportMap.m_AttributeName);
						}
						if (list.Contains(htExportMap.m_AttributeName))
						{
							list.Remove(htExportMap.m_AttributeName);
						}
					}
				}
			}
		}
		if (hashtable != null && m_upcm != null)
		{
			bool flag = m_propCore != null && !string.IsNullOrEmpty(m_propCore.Type);
			PropertyDataType pdt = m_DataTypes[flag ? drpType.SelectedItem.Value : m_propCore.Type];
			string propertyName = string.Empty;
			if (m_propCore != null)
			{
				propertyName = m_propCore.Name;
			}
			List<DSMLSyntax> supportedDsmlSyntaxesFromProfilePropertyDataType = UserProfileConfigManager.GetSupportedDsmlSyntaxesFromProfilePropertyDataType(pdt, propertyName);
			foreach (string key in hashtable.Keys)
			{
				if (string.IsNullOrEmpty(key))
				{
					continue;
				}
				DSMLAttribute val = (DSMLAttribute)hashtable[key];
				try
				{
					string value = drpType.SelectedItem.Value;
					bool flag2 = true;
					if (value.Contains(" (Multi Value)"))
					{
						flag2 = false;
					}
					if (supportedDsmlSyntaxesFromProfilePropertyDataType.Contains(val.Syntax) && val.SingleValued == flag2)
					{
						attributes.Add(key, key);
						if (!propertyDefinitions.ContainsKey(key))
						{
							ImportAttribute importAttribute = new ImportAttribute
							{
								Name = key,
								MultiValued = !flag2
							};
							propertyDefinitions.Add(key, importAttribute);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1680895080u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "EditProprty::_BuilDSMappingList threw exception : {0}", ex);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (string item3 in list)
		{
			if (!attributes.ContainsKey(item3))
			{
				attributes.Add(item3, item3);
			}
		}
	}

	private string FormatMappingPropertyDisplayName(string property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		if (htLdapAttributes.ContainsKey(property) && ((ImportAttribute)htLdapAttributes[property]).MultiValued)
		{
			property = MultivalueAnnotation + property;
		}
		return property;
	}
}
