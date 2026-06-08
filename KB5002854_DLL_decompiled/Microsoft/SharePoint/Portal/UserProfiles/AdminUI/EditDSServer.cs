using System;
using System.Collections;
using System.Collections.Generic;
using System.DirectoryServices.Protocols;
using System.Globalization;
using System.Net;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.UserProfiles.ADImport;
using Microsoft.Office.Server.UserProfiles.Synchronization;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditDSServer : ProfileAdminPage
{
	private enum EditDSError
	{
		DCNotFound,
		InvalidDomainName,
		DomainNotFound,
		DomainControllerNotFound,
		ConnectionNotCurrent,
		BDCMetadataDeleted,
		FailtoFindDC,
		FailtoGetSearchBase,
		DSServerUnavailable,
		DSServerEmpty,
		InvalidDNSyntax,
		InvalidUserFilter,
		SearchBaseNotWithinServer,
		FailToValidateSearch,
		NoReturnOnSampleSearch,
		InvalidTrustedProvider,
		NOPAGELEVEERROR
	}

	private const string bdc1to1ImageName = "bdc1to1.gif";

	private const string bdc1tomImageName = "bdc1tom.gif";

	private const string strBogusPassword = "_---------_";

	private const string strWarningMsg = "WrnMsg";

	private const string strBypassValidationAndDiscover = "Bypass";

	private const string strBypassValidationAndDiscover_No = "No";

	private const string strBypassValidationAndDiscover_Yes = "Yes";

	private const string strVSPickedEntity = "ViewStateForPickedEntity";

	private const string filterLDAPOrganizationalUnitChildren = "(objectClass=organizationalUnit)";

	private const string filterLDAPOrganizationalUnitAndPersonChildren = "(|(objectClass=OrganizationalUnit)(objectClass=OrganizationalPerson)(objectClass=container))";

	private const string filterLDAPAllChildren = "(objectClass=*)";

	private const string filterLDAPCrossRefContainer = "(objectClass=crossRefContainer)";

	private const string filterLDAPRootDSE = "(cn=RootDSE)";

	private const string strCredentialChanged = "CredentialChanged";

	private const int kDefaultMaxContainers = 1000;

	protected InputFormDropDownList drpType;

	protected InputFormTextBox txtboxConnName;

	protected EntityPicker entityPicker;

	protected Label labelEntity;

	protected Button populateButton;

	protected Button populateButtonPostback;

	protected InputFormDropDownList drpAppFilter;

	protected InputFormDropDownList drpClaimProviderId;

	protected InputFormDropDownList drpClaimProviderType;

	protected InputFormDropDownList drpUPPropName1;

	protected InputFormDropDownList drpUPPropName2;

	protected InputFormRadioButton rbtnOneToOne;

	protected InputFormRadioButton rbtnOneToMany;

	protected InputFormTextBox txtboxServerForestName;

	protected InputFormRadioButton rbtnAutodetectDC;

	protected InputFormRadioButton rbtnSpecifyDC;

	protected InputFormTextBox txtboxDomainControllerName;

	protected InputFormCustomValidator DC_FieldValidator;

	protected InputFormTextBox txtboxProviderName;

	protected InputFormTextBox txtboxUsernameMap;

	protected InputFormTextBox txtboxPort;

	protected InputFormTextBox txtboxLDAPFilter;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected PageLevelError PageLevelError1;

	protected PageLevelError ContainerTreeError;

	protected InputFormRequiredFieldValidator Conn_RequiredFieldValidator;

	protected InputFormCustomValidator DS_FieldValidator;

	protected InputFormCustomValidator Server_FieldValidator;

	protected InputFormRequiredFieldValidator ProviderName_RequiredFieldValidator;

	protected InputFormRequiredFieldValidator UsernameMap_RequiredFieldValidator;

	protected InputFormRangeValidator Port_RangeValidator;

	protected InputFormCustomValidator AppFilter_FieldValidator;

	protected InputFormCheckBox chkboxUseSSL;

	protected InputFormCheckBox chkboxUseDisabledFilter;

	protected InputFormSectionHelpText Help1;

	protected InputFormSectionHelpText Help2;

	protected InputFormSectionHelpText Help3;

	protected InputFormSectionHelpText Help_ExistingContainers;

	protected DomainListTreeView treeViewDomainList;

	private IView entityViewSpecificFinder;

	private IView entityViewFinder;

	private IIdentifierCollection entityIdentifiers;

	protected InputFormTextBox txtboxUsername;

	protected InputFormTextBox txtboxPassword;

	protected InputFormTextBox txtboxConfirmPassword;

	protected InputFormSection DomainSettingsSection;

	protected InputFormSection ContainersSection;

	protected InputFormSection BDCSettingsSection;

	private string strPageLevelErrorText = string.Empty;

	protected Image bdc1to1image;

	protected Image bdc1tomimage;

	private static readonly Regex regEx = new Regex("[Dd][Cc]=(([^\\x2C]|(\\\\\\x2C))+)", RegexOptions.Compiled | RegexOptions.RightToLeft | RegexOptions.CultureInvariant);

	private List<DirectoryServiceNamingContext> m_namingContexts;

	private IMetadataCatalog metadataCatalog;

	private bool IsUserCredentialChanged
	{
		get
		{
			if (((Control)(object)this).ViewState["CredentialChanged"] == null)
			{
				IsUserCredentialChanged = false;
			}
			return (bool)((Control)(object)this).ViewState["CredentialChanged"];
		}
		set
		{
			((Control)(object)this).ViewState["CredentialChanged"] = value;
		}
	}

	private bool m_fIsNewDomain
	{
		get
		{
			if (((Control)(object)this).ViewState["IsNew"] == null)
			{
				m_fIsNewDomain = false;
			}
			return (bool)((Control)(object)this).ViewState["IsNew"];
		}
		set
		{
			((Control)(object)this).ViewState["IsNew"] = value;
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

	private ConnectionType ConnectionType => (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);

	private bool IsAD
	{
		get
		{
			ConnectionType connectionType = ConnectionType;
			if (connectionType != ConnectionType.ActiveDirectory && connectionType != ConnectionType.ActiveDirectoryLogon && connectionType != ConnectionType.ActiveDirectoryResource)
			{
				return connectionType == ConnectionType.ActiveDirectoryImport;
			}
			return true;
		}
	}

	private bool IsADResource => ConnectionType == ConnectionType.ActiveDirectoryResource;

	protected override void OnInit(EventArgs e)
	{
		InitializeComponent();
		base.OnInit(e);
		ScriptManager current = ScriptManager.GetCurrent(((Control)(object)this).Page);
		if (current != null)
		{
			UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
			current.AsyncPostBackTimeout = currentApplicationProxy.ImportConnAsyncTimeout;
		}
	}

	protected override bool CheckForProfileSynchronizationRunning()
	{
		return !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed;
	}

	protected override bool CheckForExternalProfileSynchronization()
	{
		return true;
	}

	protected override bool CheckForSyncServiceRunning()
	{
		return !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed;
	}

	private void InitializeComponent()
	{
		if (!((Page)(object)this).IsPostBack)
		{
			if (!ProfileAdminPage.CurrentApplicationProxy.NoILMUsed)
			{
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.ActiveDirectory), 1.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.ActiveDirectoryLogon), 2.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.ActiveDirectoryResource), 3.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.BusinessDataCatalog), 4.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.LdapIBMDirectoryServer), 6.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.LdapEdirectory), 5.ToString(CultureInfo.InvariantCulture.NumberFormat)));
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.LdapIPlanet), 7.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			}
			else
			{
				drpType.Items.Add(new ListItem(AdminUIGlobal.GetLocalizedDSTypeString(ConnectionType.ActiveDirectoryImport), 8.ToString(CultureInfo.InvariantCulture.NumberFormat)));
			}
		}
		txtboxConnName.MaxLength = 155;
		txtboxServerForestName.MaxLength = 1024;
		txtboxDomainControllerName.MaxLength = 1024;
		txtboxProviderName.MaxLength = 255;
		drpType.SelectedIndexChanged += TypeSelection_Changed;
		drpClaimProviderType.SelectedIndexChanged += ClaimProviderTypeSelection_Changed;
		entityViewSpecificFinder = null;
		entityViewFinder = null;
		entityIdentifiers = null;
		if (!((Page)(object)this).IsPostBack)
		{
			TypeSelection_Changed(null, null);
			ClaimProviderTypeSelection_Changed(null, null);
		}
		Help_ExistingContainers.Visible = false;
	}

	private void UserCredentialChanged(object sender, EventArgs e)
	{
		IsUserCredentialChanged = true;
	}

	internal static string GetFirstAttributeValue(SearchResultAttributeCollection attributes, string strAttributeName)
	{
		if (attributes.Values == null)
		{
			return string.Empty;
		}
		foreach (DirectoryAttribute value in attributes.Values)
		{
			if (value.Name.Equals(strAttributeName))
			{
				return GetFirstAttributeValue(value);
			}
		}
		return string.Empty;
	}

	internal static string GetFirstAttributeValue(DirectoryAttribute attribute)
	{
		if (attribute != null && attribute.Count > 0)
		{
			for (int i = 0; i < attribute.Count; i = checked(i + 1))
			{
				if (attribute[i] is string)
				{
					return (string)attribute[i];
				}
			}
		}
		return string.Empty;
	}

	internal static bool DoesAttributeHaveValue(DirectoryAttribute attribute, string strAttributeValue)
	{
		if (attribute != null && attribute.Count > 0)
		{
			for (int i = 0; i < attribute.Count; i = checked(i + 1))
			{
				if (attribute[i] is string && ((string)attribute[i]).Equals(strAttributeValue))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static IList<string> GetAttributeValues(SearchResultAttributeCollection attributes, string strAttributeName, string strPrefix)
	{
		IList<string> list = new List<string>();
		foreach (DirectoryAttribute value in attributes.Values)
		{
			if (!value.Name.Equals(strAttributeName))
			{
				continue;
			}
			for (int i = 0; i < value.Count; i = checked(i + 1))
			{
				if (value[i] is string)
				{
					string text = string.Empty;
					if (!string.IsNullOrEmpty(strPrefix))
					{
						text = strPrefix;
					}
					text += (string)value[i];
					list.Add(text);
				}
			}
		}
		return list;
	}

	internal static Guid GetObjectGuid(SearchResultAttributeCollection attributes)
	{
		if (attributes.Values == null)
		{
			return Guid.Empty;
		}
		foreach (DirectoryAttribute value in attributes.Values)
		{
			if (value.Name.Equals("objectGUID") && value.Count > 0)
			{
				byte[] b = (byte[])value[0];
				return new Guid(b);
			}
		}
		return Guid.Empty;
	}

	private void RegisterJavascript()
	{
		string script = "\r\n\t<Script language=\"javascript\">\r\n\t\tfunction OnSSLChange()\r\n\t\t{\r\n\t\t\tSSLPort = 636;\r\n\t\t\tLDAPPort = 389;\r\n\t\t\ttxtboxPort = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxPort.ClientID) + "');\r\n\t\t\tchkboxUseSSL = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(chkboxUseSSL.ClientID) + "');\r\n\t\t\ttxtboxPort.value = (chkboxUseSSL.checked)?SSLPort:LDAPPort;\r\n\t\t}\r\n\t\t\r\n\t\tfunction PopulateBtnClicked()\r\n\t\t{\r\n\t\t\tbtnPopulate = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(populateButton.ClientID) + "');\r\n\t\t\tbtnPostback = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(populateButtonPostback.ClientID) + "');\r\n\t\t\tbtnPopulate.style.visibility = 'hidden';\r\n\t\t\tbtnPostback.style.display = '';\r\n\t\t\tbtnPostback.disabled = true;\r\n\t\t}\r\n\r\n\t</Script>\r\n";
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), "__PageScript__", script);
	}

	protected override void OnPreRender(EventArgs e)
	{
		RegisterJavascript();
		base.OnPreRender(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		((Control)(object)this).Page.MaintainScrollPositionOnPostBack = true;
		try
		{
			bdc1to1image.ImageUrl = ResourceFilePath.SharedLocImageUrl("bdc1to1.gif");
			bdc1tomimage.ImageUrl = ResourceFilePath.SharedLocImageUrl("bdc1tom.gif");
			if (!((Control)(object)this).Page.IsPostBack)
			{
				_ResetTreeView();
				string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "dn");
				if (value != null && value.Trim().Length > 0)
				{
					_LoadConnectionInfoInForm(value.Trim());
				}
				else
				{
					_InitNewConnectionInForm();
				}
				IsUserCredentialChanged = false;
			}
			else
			{
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "dn");
				if (value2 != null && value2.Trim().Length > 0)
				{
					_LoadConnectionInfoInForm(value2.Trim());
				}
			}
		}
		catch (UIException uie)
		{
			_ProcessUIException(uie, PageLevelError1);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593457u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.OnLoad(): {0}.", ex);
			PageLevelError1.ErrorText = ex.Message;
		}
		if (!m_fIsNewDomain)
		{
			PageTitle1.LocId = (LocStringId)3577;
			PageHeader1.LocId = (LocStringId)3577;
			txtboxConnName.Enabled = false;
			drpType.Enabled = false;
		}
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		labelEntity.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(StringResourceManager.GetString((LocStringId)3596));
		string text = null;
		if (entityPicker != null && !entityPicker.PickedValue.IsEmpty)
		{
			text = ((IMetadataStruct)entityPicker.PickedValue.First).Id + ":" + ((IMetadataStruct)entityPicker.PickedValue.Second).Id;
		}
		bool fReload = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false) != ConnectionType.BusinessDataCatalog || text != (string)((Control)(object)this).ViewState["ViewStateForPickedEntity"];
		if (!m_fIsNewDomain)
		{
			fReload = false;
		}
		LoadAppEntity(fReload);
		txtboxDomainControllerName.Enabled = rbtnSpecifyDC.Checked;
		((LayoutsPageBase)this).OnLoad(e);
	}

	protected void CustomValidatorDomainController(object source, ServerValidateEventArgs args)
	{
		InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)source;
		if (rbtnSpecifyDC.Visible && rbtnSpecifyDC.Checked && string.IsNullOrEmpty(txtboxDomainControllerName.Text.Trim()))
		{
			string errorMessage = StringResourceManager.GetString((LocStringId)3604);
			inputFormCustomValidator.ErrorMessage = errorMessage;
		}
	}

	protected void CustomValidatorPropertyField(object source, ServerValidateEventArgs args)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)source;
		UserProfileManager currentUserProfileManager = ProfileAdminPage.CurrentUserProfileManager;
		ProfileSubtypeProperty propertyByName = currentUserProfileManager.DefaultProfileSubtypeProperties.GetPropertyByName(drpUPPropName1.SelectedValue);
		string type = propertyByName.CoreProperty.Type;
		if (!entityPicker.PickedValue.IsEmpty)
		{
			string name = ((IMetadataStruct)entityPicker.PickedValue.Second).Name;
			string entityNamespace = ((IDataClass)entityPicker.PickedValue.Second).Namespace;
			IEntity entity = BdcUtility.GetEntity(MetadataCatalog, entityNamespace, name);
			IIdentifierCollection identifiers = entity.GetIdentifiers();
			string fullName = ((IReadOnlyCollection<IIdentifier>)(object)identifiers)[0].IdentifierType.FullName;
			args.IsValid = EditProperty.isAllowedMapping(type, fullName);
			if (!args.IsValid)
			{
				string format = StringResourceManager.GetString((LocStringId)3588);
				inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format, new object[2] { fullName, type });
			}
		}
	}

	protected void CustomValidatorPropertyField1(object source, ServerValidateEventArgs args)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		InputFormCustomValidator inputFormCustomValidator = (InputFormCustomValidator)source;
		UserProfileManager currentUserProfileManager = ProfileAdminPage.CurrentUserProfileManager;
		ProfileSubtypeProperty propertyByName = currentUserProfileManager.DefaultProfileSubtypeProperties.GetPropertyByName(drpUPPropName2.SelectedValue);
		string type = propertyByName.CoreProperty.Type;
		if (entityPicker.PickedValue.IsEmpty)
		{
			return;
		}
		string name = ((IMetadataStruct)entityPicker.PickedValue.Second).Name;
		string entityNamespace = ((IDataClass)entityPicker.PickedValue.Second).Namespace;
		IEntity entity = BdcUtility.GetEntity(MetadataCatalog, entityNamespace, name);
		IFilterCollection defaultFinderFilters = entity.GetDefaultFinderFilters();
		string text = string.Empty;
		foreach (UserInputFilter item in (IEnumerable<IFilter>)defaultFinderFilters)
		{
			UserInputFilter val = item;
			if (((FilterBase)val).Name == drpAppFilter.SelectedValue)
			{
				text = val.GetFilterValueTypeDescriptorsType().FullName;
				break;
			}
		}
		args.IsValid = EditProperty.isAllowedMapping(type, text);
		if (!args.IsValid)
		{
			string format = StringResourceManager.GetString((LocStringId)3588);
			inputFormCustomValidator.ErrorMessage = string.Format(CultureInfo.InvariantCulture, format, new object[2] { text, type });
		}
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		//IL_00c6: Expected O, but got Unknown
		populateButton.Enabled = false;
		try
		{
			strPageLevelErrorText = string.Empty;
			if (((Page)(object)this).IsValid)
			{
				bool flag = false;
				_CheckAuthenticationType();
				if (!((!m_fIsNewDomain) ? _CommitUpdatedDC() : _CommitNewDC()))
				{
					return;
				}
			}
			else
			{
				strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3562);
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (UnauthorizedAccessException)
		{
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3572);
		}
		catch (NoJobServerException)
		{
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3571);
		}
		catch (ImportInProgressException)
		{
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3564);
		}
		catch (DuplicateEntryException)
		{
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3670);
		}
		catch (UIException uie)
		{
			_ProcessUIException(uie, PageLevelError1);
		}
		catch (InvalidAccountException ex6)
		{
			InvalidAccountException ex7 = ex6;
			strPageLevelErrorText = ((Exception)(object)ex7).Message;
		}
		catch (Exception ex8)
		{
			ULS.SendTraceTag(929593459u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.ButtonOK_Click(): {0}.", ex8);
			strPageLevelErrorText = (m_fIsNewDomain ? StringResourceManager.GetString((LocStringId)3669) : StringResourceManager.GetString((LocStringId)3668));
		}
		if (!string.IsNullOrEmpty(strPageLevelErrorText))
		{
			PageLevelError1.ErrorText = strPageLevelErrorText;
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		string strFileName = "MgrDSServer.aspx?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", ((SPPersistedObject)ProfileAdminPage.CurrentApplication).Id.ToString());
		SPUtility.Redirect(ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck(strFileName), (SPRedirectFlags)64, HttpContext.Current);
	}

	private void RedirectWithSmartNavigationOff(string url)
	{
		((Control)(object)this).Page.MaintainScrollPositionOnPostBack = false;
		AdminUIGlobal.Redirect((Page)(object)this, url);
	}

	private void ClaimProviderTypeSelection_Changed(object sender, EventArgs e)
	{
		ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
		if (connectionType == ConnectionType.BusinessDataCatalog || drpClaimProviderId == null || drpClaimProviderType == null)
		{
			return;
		}
		bool flag = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false) == ConnectionType.BusinessDataCatalog;
		bool flag2 = !IsAD && !flag;
		drpClaimProviderId.Items.Clear();
		if (drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Trusted)
		{
			IEnumerator<string> enumerator = SPSecurityTokenServiceManager.Local.TrustedLoginProviderNames.GetEnumerator();
			bool flag3 = false;
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					drpClaimProviderId.Items.Add(new ListItem(enumerator.Current, enumerator.Current));
					flag3 = true;
				}
			}
			if (!flag3)
			{
				drpClaimProviderId.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1393), StringResourceManager.GetString((LocStringId)1393)));
			}
			drpClaimProviderId.Enabled = flag3;
			txtboxProviderName.Visible = false;
			ProviderName_RequiredFieldValidator.Enabled = false;
		}
		else if (drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Forms)
		{
			IEnumerable<string> membershipResolversNamesForContext = SPFormsClaimProvider.GetMembershipResolversNamesForContext(SPAlternateUrl.ContextUri);
			bool flag4 = false;
			if (membershipResolversNamesForContext != null)
			{
				foreach (string item in membershipResolversNamesForContext)
				{
					drpClaimProviderId.Items.Add(new ListItem(item, item));
					flag4 = true;
				}
			}
			if (!flag4)
			{
				drpClaimProviderId.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1393), StringResourceManager.GetString((LocStringId)1393)));
			}
			drpClaimProviderId.Enabled = flag4;
			txtboxProviderName.Visible = false;
			ProviderName_RequiredFieldValidator.Enabled = false;
		}
		else
		{
			drpClaimProviderId.Enabled = false;
			txtboxProviderName.Visible = flag2;
			ProviderName_RequiredFieldValidator.Enabled = flag2;
		}
	}

	private void TypeSelection_Changed(object sender, EventArgs e)
	{
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected O, but got Unknown
		bool flag = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false) == ConnectionType.BusinessDataCatalog;
		bool flag2 = !IsAD && !flag;
		AppFilter_FieldValidator.Enabled = flag;
		((Control)(object)entityPicker).Visible = flag;
		labelEntity.Visible = flag;
		drpAppFilter.Visible = flag;
		drpUPPropName1.Visible = flag;
		drpUPPropName2.Visible = flag;
		rbtnOneToOne.Visible = flag;
		rbtnOneToMany.Visible = flag;
		if (IsAD)
		{
			if (IsADResource)
			{
				Help1.TextLocId = (LocStringId)7339;
			}
			else
			{
				Help1.TextLocId = (LocStringId)3580;
			}
		}
		txtboxPort.Visible = !flag;
		Port_RangeValidator.Enabled = !flag;
		rbtnAutodetectDC.Visible = IsAD;
		rbtnSpecifyDC.Visible = IsAD;
		DC_FieldValidator.Visible = IsAD;
		txtboxDomainControllerName.Visible = IsAD;
		DC_FieldValidator.Enabled = rbtnSpecifyDC.Checked;
		txtboxDomainControllerName.Enabled = rbtnSpecifyDC.Checked;
		ClaimProviderTypeSelection_Changed(null, null);
		txtboxUsernameMap.Visible = flag2;
		txtboxUsernameMap.Enabled = flag2;
		UsernameMap_RequiredFieldValidator.Enabled = flag2;
		DomainSettingsSection.Visible = !flag;
		ContainersSection.Visible = !flag;
		BDCSettingsSection.Visible = flag;
		Server_FieldValidator.Enabled = !flag;
		ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
		switch (connectionType)
		{
		case ConnectionType.ActiveDirectory:
		case ConnectionType.ActiveDirectoryLogon:
		case ConnectionType.ActiveDirectoryResource:
		case ConnectionType.LdapEdirectory:
		case ConnectionType.LdapIBMDirectoryServer:
		case ConnectionType.LdapIPlanet:
		case ConnectionType.ActiveDirectoryImport:
			txtboxProviderName.Visible = flag2;
			ProviderName_RequiredFieldValidator.Enabled = flag2;
			txtboxDomainControllerName.Visible = !flag2 && connectionType != ConnectionType.ActiveDirectoryImport;
			rbtnAutodetectDC.Visible = !flag2 && connectionType != ConnectionType.ActiveDirectoryImport;
			rbtnSpecifyDC.Visible = !flag2 && connectionType != ConnectionType.ActiveDirectoryImport;
			Help1.Visible = !flag2;
			if (Help2 != null)
			{
				Help2.Visible = !flag2;
			}
			if (Help3 != null)
			{
				Help3.Visible = flag2;
			}
			if (flag2)
			{
				if (sender != null)
				{
					txtboxUsernameMap.Text = "uid";
				}
				txtboxServerForestName.LabelTextLocId = (LocStringId)3609;
			}
			else if (connectionType == ConnectionType.ActiveDirectoryImport)
			{
				txtboxServerForestName.LabelTextLocId = (LocStringId)8324;
				Help1.TextLocId = (LocStringId)8324;
				chkboxUseDisabledFilter.Visible = true;
			}
			else
			{
				txtboxServerForestName.LabelTextLocId = (LocStringId)3608;
				chkboxUseDisabledFilter.Visible = false;
			}
			txtboxUsername.Text = "";
			txtboxServerForestName.Text = "";
			txtboxPort.Text = 389.ToString();
			drpClaimProviderType.Items.Clear();
			if (!flag2)
			{
				drpClaimProviderType.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1390), ClaimsProviderConstants.Windows));
			}
			drpClaimProviderType.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1391), ClaimsProviderConstants.Forms));
			drpClaimProviderType.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)1392), ClaimsProviderConstants.Trusted));
			txtboxLDAPFilter.Visible = connectionType == ConnectionType.ActiveDirectoryImport;
			txtboxLDAPFilter.Enabled = connectionType == ConnectionType.ActiveDirectoryImport;
			break;
		case ConnectionType.BusinessDataCatalog:
			txtboxLDAPFilter.Visible = false;
			txtboxLDAPFilter.Enabled = false;
			entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateEntitySecurity));
			entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateFindSpecificOrFindFilteredExistence));
			entityPicker.AddBdcAccessorMatchValidator(new Validator(BdcUtility.BdcAccessorMatchValidators.ValidateSingleIdentifierExistence));
			if (((Control)(object)this).Page.IsPostBack)
			{
				LoadAppEntity(fReload: true);
			}
			break;
		}
		if (sender != null && e != null)
		{
			_ResetTreeView();
		}
	}

	private void LoadAppEntity(bool fReload)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		entityViewSpecificFinder = null;
		entityViewFinder = null;
		entityIdentifiers = null;
		if (entityPicker.PickedValue.IsNullOrEmpty)
		{
			rbtnOneToMany.Enabled = false;
			rbtnOneToOne.Enabled = false;
			return;
		}
		string name = ((IMetadataStruct)entityPicker.PickedValue.Second).Name;
		string entityNamespace = ((IDataClass)entityPicker.PickedValue.Second).Namespace;
		IEntity val = null;
		try
		{
			val = BdcUtility.GetEntity(MetadataCatalog, entityNamespace, name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731229042u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.LoadAppEntity(): failed to get Entity View {0}.", ex);
			return;
		}
		if (fReload)
		{
			drpAppFilter.Items.Clear();
			try
			{
				IFilterCollection defaultFinderFilters = val.GetDefaultFinderFilters();
				foreach (FilterBase item in (IEnumerable<IFilter>)defaultFinderFilters)
				{
					FilterBase val2 = item;
					ComparisonFilter val3 = (ComparisonFilter)(object)((val2 is ComparisonFilter) ? val2 : null);
					if (val2 is WildcardFilter || (val3 != null && (int)val3.Operator == 0))
					{
						drpAppFilter.Items.Add(new ListItem(((IMetadataObject)val2.FilterDescriptor).ContainsLocalizedDisplayName() ? ((IMetadataObject)val2.FilterDescriptor).GetLocalizedDisplayName() : ((IMetadataObject)val2.FilterDescriptor).GetDefaultDisplayName(), val2.Name));
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1731229043u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.LoadAppEntity(): failed to get Filters {0}.", ex2);
			}
		}
		try
		{
			entityViewSpecificFinder = val.GetDefaultSpecificFinderView();
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1731229044u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.LoadAppEntity(): failed to get SpecificFinder View {0}.", ex3);
		}
		try
		{
			entityViewFinder = BdcUtility.GetDefaultView(val, (MethodInstanceType)1);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1731229045u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.LoadAppEntity(): failed to get Finder View {0}.", ex4);
		}
		try
		{
			entityIdentifiers = val.GetIdentifiers();
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(1731229046u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.LoadAppEntity(): failed to get Entity Identifiers {0}.", ex5);
			entityViewSpecificFinder = null;
		}
		string interpretedTypeName = string.Empty;
		if (entityIdentifiers != null)
		{
			interpretedTypeName = ((IReadOnlyCollection<IIdentifier>)(object)entityIdentifiers)[0].IdentifierType.FullName;
		}
		if (fReload)
		{
			if (drpAppFilter.Items.Count == 0 && entityViewSpecificFinder == null)
			{
				rbtnOneToMany.Enabled = false;
				rbtnOneToOne.Enabled = false;
			}
			else if (drpAppFilter.Items.Count == 0)
			{
				rbtnOneToOne.Checked = true;
				rbtnOneToMany.Checked = false;
				rbtnOneToMany.Enabled = false;
				rbtnOneToOne.Enabled = true;
			}
			else
			{
				rbtnOneToMany.Enabled = true;
				rbtnOneToOne.Enabled = true;
			}
			drpUPPropName1.Items.Clear();
			drpUPPropName2.Items.Clear();
			UserProfileManager currentUserProfileManager = ProfileAdminPage.CurrentUserProfileManager;
			ProfileSubtypePropertyManager defaultProfileSubtypeProperties = currentUserProfileManager.DefaultProfileSubtypeProperties;
			SortedList sortedList = new SortedList();
			foreach (ProfileSubtypeProperty item2 in defaultProfileSubtypeProperties)
			{
				if (!item2.CoreProperty.IsMultivalued && item2.CoreProperty.TermSet == null && DoesPropertyTypeMatchBDCType(item2, interpretedTypeName))
				{
					sortedList.Add(item2.Name, item2.Name);
				}
			}
			foreach (string key in sortedList.Keys)
			{
				drpUPPropName1.Items.Add(new ListItem(key, key));
				if (drpAppFilter.Items.Count != 0)
				{
					drpUPPropName2.Items.Add(new ListItem(key, key));
				}
			}
		}
		string value = null;
		if (entityPicker != null)
		{
			if (!entityPicker.PickedValue.IsEmpty)
			{
				value = ((IMetadataStruct)entityPicker.PickedValue.First).Id + ":" + ((IMetadataStruct)entityPicker.PickedValue.Second).Id;
			}
			((Control)(object)this).ViewState["ViewStateForPickedEntity"] = value;
		}
	}

	private static bool DoesPropertyTypeMatchBDCType(ProfileSubtypeProperty property, string interpretedTypeName)
	{
		bool flag = false;
		PropertyDataType propertyDataType = property.CoreProperty.DataTypes[property.CoreProperty.Type];
		if (propertyDataType.IsPerson)
		{
			if (interpretedTypeName.Equals("System.String", StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
			return false;
		}
		if (property.Name.Equals("PictureURL") || property.Name.Equals("SPS-LogoURL"))
		{
			return false;
		}
		string type = property.CoreProperty.Type;
		return EditProperty.isAllowedMapping(type, interpretedTypeName);
	}

	private static DSMLSyntax GetDSMLPropertyType(string interpretedTypeName)
	{
		if (!interpretedTypeName.Contains("System.String"))
		{
			if (!interpretedTypeName.Contains("System.DateTime"))
			{
				if (!interpretedTypeName.Contains("System.Boolean"))
				{
					if (!interpretedTypeName.Contains("System.Int32") && !interpretedTypeName.Contains("System.Int64") && !interpretedTypeName.Contains("System.Int16") && !interpretedTypeName.Contains("System.UInt32") && !interpretedTypeName.Contains("System.UInt64") && !interpretedTypeName.Contains("System.UInt16"))
					{
						if (!interpretedTypeName.Contains("System.Byte"))
						{
							return (DSMLSyntax)0;
						}
						return (DSMLSyntax)2;
					}
					return (DSMLSyntax)4;
				}
				return (DSMLSyntax)3;
			}
			return (DSMLSyntax)6;
		}
		return (DSMLSyntax)0;
	}

	private void _LoadConnectionInfoInForm(string strDN)
	{
		m_fIsNewDomain = false;
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
			ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
			Connection connection = connectionManager[strDN];
			if (connection == null)
			{
				_InitNewConnectionInForm();
				throw new UIException("no domain controller is defined for domain [" + strDN + "]", 0);
			}
			_LoadConnectionInfo(connection);
		}
	}

	private void _InitNewConnectionInForm()
	{
		m_fIsNewDomain = true;
		rbtnAutodetectDC.Checked = true;
		txtboxDomainControllerName.Enabled = false;
	}

	private void _LoadConnectionInfo(Connection connectionDataSource)
	{
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081f: Unknown result type (might be due to invalid IL or missing references)
		if (connectionDataSource == null)
		{
			return;
		}
		drpType.SelectedValue = ((int)connectionDataSource.Type).ToString(CultureInfo.InvariantCulture.NumberFormat);
		txtboxConnName.Text = ((connectionDataSource.DisplayName == null) ? "" : connectionDataSource.DisplayName);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			TypeSelection_Changed(null, null);
		}
		if (connectionDataSource.PropertyMapping != null)
		{
			PropertyMap propertyMap = connectionDataSource.PropertyMapping["SPS-ClaimProviderType"];
			if (propertyMap != null && !string.IsNullOrEmpty(propertyMap.DataSourcePropertyName))
			{
				drpClaimProviderType.SelectedValue = propertyMap.DataSourcePropertyName;
			}
			ClaimProviderTypeSelection_Changed(null, null);
			PropertyMap propertyMap2 = connectionDataSource.PropertyMapping["SPS-ClaimProviderID"];
			if (propertyMap2 != null && !string.IsNullOrEmpty(propertyMap2.DataSourcePropertyName))
			{
				drpClaimProviderId.SelectedValue = propertyMap2.DataSourcePropertyName;
			}
		}
		else if (connectionDataSource.Type == ConnectionType.ActiveDirectoryImport)
		{
			ActiveDirectoryImportConnection activeDirectoryImportConnection = connectionDataSource as ActiveDirectoryImportConnection;
			UserProfileADImportPropertyMappingCollection userProfileADImportPropertyMappingCollection = activeDirectoryImportConnection.ADImportPropertyMappings();
			UserProfileADImportPropertyMapping userProfileADImportPropertyMapping = userProfileADImportPropertyMappingCollection["SPS-ClaimProviderType"];
			if (userProfileADImportPropertyMapping != null)
			{
				drpClaimProviderType.SelectedValue = userProfileADImportPropertyMapping.ConstantMappingValue;
			}
			ClaimProviderTypeSelection_Changed(null, null);
			UserProfileADImportPropertyMapping userProfileADImportPropertyMapping2 = userProfileADImportPropertyMappingCollection["SPS-ClaimProviderID"];
			if (userProfileADImportPropertyMapping2 != null)
			{
				drpClaimProviderId.SelectedValue = userProfileADImportPropertyMapping2.ConstantMappingValue;
			}
		}
		switch (connectionDataSource.Type)
		{
		case ConnectionType.ActiveDirectoryImport:
		{
			ActiveDirectoryImportConnection activeDirectoryImportConnection2 = connectionDataSource as ActiveDirectoryImportConnection;
			txtboxLDAPFilter.Visible = true;
			txtboxLDAPFilter.Enabled = true;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				txtboxUsernameMap.Text = "uid";
				txtboxServerForestName.Text = ((activeDirectoryImportConnection2.Server == null) ? string.Empty : activeDirectoryImportConnection2.Server);
				chkboxUseSSL.Checked = activeDirectoryImportConnection2.UseSSL;
				chkboxUseDisabledFilter.Checked = activeDirectoryImportConnection2.UseDisabledFilter;
				bool flag = activeDirectoryImportConnection2.NamingContexts.Count > 0 && activeDirectoryImportConnection2.NamingContexts[0].PreferredDomainControllers != null && activeDirectoryImportConnection2.NamingContexts[0].PreferredDomainControllers.Count > 0 && !string.IsNullOrEmpty(activeDirectoryImportConnection2.NamingContexts[0].PreferredDomainControllers[0]);
				if (flag && activeDirectoryImportConnection2.NamingContexts[0].UseOnlyPreferredDomainControllers)
				{
					rbtnAutodetectDC.Enabled = false;
					rbtnSpecifyDC.Checked = true;
					rbtnSpecifyDC.Enabled = true;
					txtboxDomainControllerName.Enabled = true;
					chkboxUseDisabledFilter.Enabled = false;
					txtboxDomainControllerName.Text = activeDirectoryImportConnection2.NamingContexts[0].PreferredDomainControllers[0];
				}
				else
				{
					rbtnAutodetectDC.Enabled = true;
					rbtnSpecifyDC.Enabled = true;
					rbtnAutodetectDC.Checked = !flag;
					rbtnSpecifyDC.Checked = flag;
					txtboxDomainControllerName.Enabled = flag;
					chkboxUseDisabledFilter.Enabled = true;
					txtboxDomainControllerName.Text = (flag ? activeDirectoryImportConnection2.NamingContexts[0].PreferredDomainControllers[0] : "");
				}
				txtboxUsername.Text = activeDirectoryImportConnection2.AccountDomain + "\\" + activeDirectoryImportConnection2.AccountUsername;
				int num = (activeDirectoryImportConnection2.UseSSL ? 636 : 389);
				txtboxPort.Text = num.ToString(NumberFormatInfo.CurrentInfo);
				txtboxServerForestName.Enabled = false;
				txtboxLDAPFilter.Text = activeDirectoryImportConnection2.LdapFilter;
			}
			else if (activeDirectoryImportConnection2 != null)
			{
				if (rbtnSpecifyDC.Checked)
				{
					txtboxDomainControllerName.Enabled = true;
					chkboxUseDisabledFilter.Enabled = false;
				}
				else
				{
					txtboxDomainControllerName.Text = "";
					txtboxDomainControllerName.Enabled = false;
					chkboxUseDisabledFilter.Enabled = true;
				}
			}
			m_namingContexts = activeDirectoryImportConnection2.NamingContexts;
			Help_ExistingContainers.Visible = true;
			break;
		}
		case ConnectionType.ActiveDirectory:
		case ConnectionType.ActiveDirectoryLogon:
		case ConnectionType.ActiveDirectoryResource:
		case ConnectionType.LdapEdirectory:
		case ConnectionType.LdapIBMDirectoryServer:
		case ConnectionType.LdapIPlanet:
		{
			DirectoryServiceConnection directoryServiceConnection = connectionDataSource as DirectoryServiceConnection;
			ActiveDirectoryConnection activeDirectoryConnection = directoryServiceConnection as ActiveDirectoryConnection;
			chkboxUseDisabledFilter.Enabled = false;
			if (!((Control)(object)this).Page.IsPostBack)
			{
				txtboxUsernameMap.Text = "uid";
				txtboxServerForestName.Text = ((directoryServiceConnection.Server == null) ? string.Empty : directoryServiceConnection.Server);
				chkboxUseSSL.Checked = directoryServiceConnection.UseSSL;
				if (activeDirectoryConnection != null)
				{
					bool flag2 = directoryServiceConnection.NamingContexts.Count > 0 && directoryServiceConnection.NamingContexts[0].PreferredDomainControllers != null && directoryServiceConnection.NamingContexts[0].PreferredDomainControllers.Count > 0 && !string.IsNullOrEmpty(directoryServiceConnection.NamingContexts[0].PreferredDomainControllers[0]);
					if (flag2 && directoryServiceConnection.NamingContexts[0].UseOnlyPreferredDomainControllers)
					{
						rbtnAutodetectDC.Enabled = false;
						rbtnSpecifyDC.Checked = true;
						rbtnSpecifyDC.Enabled = true;
						txtboxDomainControllerName.Enabled = true;
						txtboxDomainControllerName.Text = directoryServiceConnection.NamingContexts[0].PreferredDomainControllers[0];
					}
					else
					{
						rbtnAutodetectDC.Enabled = true;
						rbtnSpecifyDC.Enabled = true;
						rbtnAutodetectDC.Checked = !flag2;
						rbtnSpecifyDC.Checked = flag2;
						txtboxDomainControllerName.Enabled = flag2;
						txtboxDomainControllerName.Text = (flag2 ? directoryServiceConnection.NamingContexts[0].PreferredDomainControllers[0] : "");
					}
					txtboxUsername.Text = activeDirectoryConnection.AccountDomain + "\\" + activeDirectoryConnection.AccountUsername;
					int num2 = (activeDirectoryConnection.UseSSL ? 636 : 389);
					txtboxPort.Text = num2.ToString(NumberFormatInfo.CurrentInfo);
					txtboxServerForestName.Enabled = false;
				}
				else
				{
					LdapDirectoryConnection ldapDirectoryConnection = directoryServiceConnection as LdapDirectoryConnection;
					txtboxUsername.Text = ldapDirectoryConnection.AccountUsername;
					txtboxPort.Text = ldapDirectoryConnection.Port.ToString(NumberFormatInfo.CurrentInfo);
					txtboxProviderName.Text = ldapDirectoryConnection.ProviderName;
					rbtnAutodetectDC.Checked = true;
					rbtnSpecifyDC.Checked = false;
					txtboxDomainControllerName.Enabled = false;
					txtboxDomainControllerName.Text = "";
					txtboxServerForestName.Enabled = true;
					PropertyMap propertyMap3 = ldapDirectoryConnection.PropertyMapping["UserName"];
					if (propertyMap3 != null)
					{
						ldapDirectoryConnection.UserIDAttribute = propertyMap3.DataSourcePropertyName;
					}
					txtboxUsernameMap.Text = ldapDirectoryConnection.UserIDAttribute;
				}
			}
			else if (activeDirectoryConnection != null)
			{
				if (rbtnSpecifyDC.Checked)
				{
					txtboxDomainControllerName.Enabled = true;
				}
				else
				{
					txtboxDomainControllerName.Text = "";
					txtboxDomainControllerName.Enabled = false;
				}
			}
			m_namingContexts = directoryServiceConnection.NamingContexts;
			Help_ExistingContainers.Visible = true;
			break;
		}
		case ConnectionType.BusinessDataCatalog:
		{
			BusinessDataCatalogConnection businessDataCatalogConnection = connectionDataSource as BusinessDataCatalogConnection;
			ILobSystemInstance val = null;
			IEntity val2 = null;
			try
			{
				val = BdcUtility.GetLobSystemInstance(MetadataCatalog, businessDataCatalogConnection.EntityNamespace, businessDataCatalogConnection.EntityName, businessDataCatalogConnection.SystemName);
				val2 = BdcUtility.GetEntity(MetadataCatalog, businessDataCatalogConnection.EntityNamespace, businessDataCatalogConnection.EntityName);
			}
			catch (MetadataObjectNotFoundException)
			{
				throw new UIException(StringResourceManager.GetString((LocStringId)3651), 5);
			}
			entityPicker.PickedValue = new Pair<ILobSystemInstance, IEntity>(val, val2);
			if (((Control)(object)this).Page.IsPostBack)
			{
				break;
			}
			string text2 = ((IMetadataStruct)entityPicker.PickedValue.First).Id + ":" + ((IMetadataStruct)entityPicker.PickedValue.Second).Id;
			bool fReload = text2 != (string)((Control)(object)this).ViewState["ViewStateForPickedEntity"];
			LoadAppEntity(fReload);
			if (string.IsNullOrEmpty(businessDataCatalogConnection.FilterName))
			{
				rbtnOneToOne.Checked = true;
				drpUPPropName1.SelectedValue = businessDataCatalogConnection.ProfilePropertyName;
				break;
			}
			rbtnOneToMany.Checked = true;
			try
			{
				drpAppFilter.SelectedValue = businessDataCatalogConnection.FilterName;
			}
			catch (ArgumentOutOfRangeException)
			{
				if (businessDataCatalogConnection.FilterName.Length > 0)
				{
					AppFilter_FieldValidator.ErrorMessageLocId = (LocStringId)3646;
					AppFilter_FieldValidator.IsValid = false;
				}
			}
			drpUPPropName2.SelectedValue = businessDataCatalogConnection.ProfilePropertyName;
			break;
		}
		default:
		{
			string text = string.Format(CultureInfo.CurrentCulture, "Un-recognized connection type: {0}. Ignored, fall back to AD type.", new object[1] { connectionDataSource.Type.ToString() });
			ULS.SendTraceTag(929593461u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "{0}", text);
			goto case ConnectionType.ActiveDirectory;
		}
		}
	}

	private void _AddPartitionsContainer(string forestName, string serverName, int portNumber, List<DirectoryServiceNamingContext> selectedNamingContexts, List<string> preferredDomainControllers, bool useOnlyPreferredDomainControllers)
	{
		LdapConnection ldapConnection = null;
		try
		{
			ldapConnection = new LdapConnection(new LdapDirectoryIdentifier(serverName, portNumber));
			_LoadLDAPConnection(ref ldapConnection, useOnlyPreferredDomainControllers);
			string configurationNamingContextDN = GetConfigurationNamingContextDN(ldapConnection);
			if (!string.IsNullOrEmpty(configurationNamingContextDN))
			{
				Guid configurationNamingContextObjectGuid = GetConfigurationNamingContextObjectGuid(ldapConnection, configurationNamingContextDN);
				string configurationNamingContextPartitionsDN = GetConfigurationNamingContextPartitionsDN(ldapConnection, configurationNamingContextDN);
				if (!string.IsNullOrEmpty(configurationNamingContextPartitionsDN))
				{
					List<string> list = new List<string>();
					List<string> containersExcluded = new List<string>();
					list.Add(configurationNamingContextPartitionsDN);
					selectedNamingContexts.Add(new DirectoryServiceNamingContext(configurationNamingContextDN, forestName, isDomain: false, configurationNamingContextObjectGuid, list, containersExcluded, preferredDomainControllers, useOnlyPreferredDomainControllers, isConfigurationNamingContext: true));
				}
			}
		}
		finally
		{
			ldapConnection?.Dispose();
		}
	}

	private bool _LoadAndCommitConnectionInfoFromForm(bool fNewConnection)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_07ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bff: Expected O, but got Unknown
		//IL_0933: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Expected O, but got Unknown
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_098d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0994: Expected O, but got Unknown
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f8: Expected O, but got Unknown
		//IL_0ac8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0acf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Expected O, but got Unknown
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Expected O, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Expected O, but got Unknown
		string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
		string text = ResourceFilePath.LayoutsPageUrlWithSubWebAndTenantCheck("MgrDSServer.aspx?" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value));
		SPLongOperation val = new SPLongOperation((Page)(object)this);
		txtboxConnName.Text = txtboxConnName.Text.Trim();
		if (txtboxConnName.Text.Length > 155)
		{
			throw new UIException("Invalid input is detected!", 4);
		}
		bool result = true;
		string text2 = txtboxConnName.Text;
		ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
		try
		{
			int num;
			bool flag;
			bool flag2;
			string text3;
			string text4;
			string userIDAttribute;
			string text5;
			string acctUserName;
			string acctPassword;
			string acctDomain;
			int num2;
			bool flag3;
			bool flag4;
			string empty2;
			UserProfileApplicationProxy proxy2;
			DirectoryServiceConnection directoryServiceConnection;
			switch (connectionType)
			{
			case ConnectionType.ActiveDirectoryImport:
			{
				string empty3 = string.Empty;
				string empty4 = string.Empty;
				_ = string.Empty;
				_ = string.Empty;
				_ = string.Empty;
				string acctUserName2 = string.Empty;
				string acctPassword2 = string.Empty;
				string acctDomain2 = string.Empty;
				_atoiWithDefault(txtboxPort.Text, 389);
				bool useSSL = chkboxUseSSL.Checked;
				bool useDisabledFilter = chkboxUseDisabledFilter.Checked;
				bool flag5 = rbtnSpecifyDC.Checked;
				string ldapFilter = txtboxLDAPFilter.Text.Trim();
				_GetLoginSpecifications(ref acctUserName2, ref acctPassword2, ref acctDomain2);
				empty3 = txtboxServerForestName.Text.Trim();
				if (string.IsNullOrEmpty(empty3) || empty3.Length > 256 || (flag5 && (string.IsNullOrEmpty(empty4) || empty4.Length > 256)))
				{
					throw new UIException("Invalid input is detected!", 4);
				}
				UserProfileApplicationProxy proxy3 = UserProfileApplicationProxy.GetProxy(ProfileAdminPage.CurrentApplication);
				using (DS.getRevertedSecurityContextIfUnderWebContext())
				{
					UserProfileConfigManager userProfileConfigManager3 = new UserProfileConfigManager(proxy3, ProfileAdminPage.CurrentPartitionId);
					ConnectionManager connectionManager3 = userProfileConfigManager3.ConnectionManager;
					SecureString secureString2 = SPSecureString.FromString(acctPassword2);
					val.Begin();
					try
					{
						List<string> list5 = new List<string>();
						bool useOnlyPreferredDomainControllers2 = false;
						if (flag5)
						{
							list5.Add(empty4);
						}
						if (fNewConnection)
						{
							useOnlyPreferredDomainControllers2 = ProfileAdminPage.CurrentApplicationProxy.UseOnlyPreferredDomainControllers;
						}
						List<DirectoryServiceNamingContext> list6 = _GetSelectedNamingContextsForADImportConnection(list5, useOnlyPreferredDomainControllers2);
						if (list6.Count == 0)
						{
							throw new UIException("Connection could not be updated because no valid containers were selected.", 4);
						}
						string text7 = null;
						text7 = ((drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Trusted) ? drpClaimProviderId.SelectedValue : ((!(drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Forms)) ? drpClaimProviderType.SelectedValue : drpClaimProviderId.SelectedValue));
						if (fNewConnection)
						{
							Guid dcId = Guid.NewGuid();
							connectionManager3.AddActiveDirectoryImportConnection(connectionType, dcId, text2, empty3, useSSL, useDisabledFilter, ldapFilter, acctDomain2, acctUserName2, secureString2, list6, drpClaimProviderType.SelectedValue, text7, null);
						}
						else if (connectionManager3[text2] is ActiveDirectoryImportConnection activeDirectoryImportConnection)
						{
							activeDirectoryImportConnection.NamingContexts = list6;
							activeDirectoryImportConnection.FilterOutUnlicensed = null;
							activeDirectoryImportConnection.LdapFilter = ldapFilter;
							activeDirectoryImportConnection.UseSSL = useSSL;
							activeDirectoryImportConnection.UseDisabledFilter = useDisabledFilter;
							activeDirectoryImportConnection._SetCredentials(acctDomain2, acctUserName2, secureString2);
							activeDirectoryImportConnection.Update();
						}
					}
					catch (Exception ex3)
					{
						ErrorUtility.RedirectToStandardErrorPage(ex3.Message);
						val.Dispose();
						val = null;
					}
					finally
					{
						if (val != null)
						{
							val.End(text);
						}
					}
				}
				break;
			}
			case ConnectionType.ActiveDirectory:
			case ConnectionType.ActiveDirectoryLogon:
			case ConnectionType.ActiveDirectoryResource:
			case ConnectionType.LdapEdirectory:
				num = ((connectionType == ConnectionType.LdapEdirectory) ? 1 : 0);
				goto IL_0379;
			case ConnectionType.LdapIBMDirectoryServer:
			case ConnectionType.LdapIPlanet:
				num = 1;
				goto IL_0379;
			case ConnectionType.BusinessDataCatalog:
				{
					Pair<ILobSystemInstance, IEntity> pickedValue = entityPicker.PickedValue;
					string systemName = string.Empty;
					string entityName = string.Empty;
					string filterName = string.Empty;
					string entityNamespace = string.Empty;
					string empty = string.Empty;
					if (!pickedValue.IsNullOrEmpty)
					{
						systemName = ((IMetadataStruct)pickedValue.First).Name;
						entityName = ((IMetadataStruct)pickedValue.Second).Name;
						entityNamespace = ((IDataClass)pickedValue.Second).Namespace;
					}
					else
					{
						result = false;
					}
					if (rbtnOneToOne.Checked)
					{
						filterName = string.Empty;
						empty = drpUPPropName1.SelectedValue;
					}
					else
					{
						if (drpAppFilter.SelectedValue.Length > 0)
						{
							filterName = drpAppFilter.SelectedValue;
						}
						else
						{
							result = false;
							AppFilter_FieldValidator.IsValid = false;
							AppFilter_FieldValidator.ErrorMessageLocId = (LocStringId)3650;
						}
						empty = drpUPPropName2.SelectedValue;
					}
					UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(ProfileAdminPage.CurrentApplication);
					using (DS.getRevertedSecurityContextIfUnderWebContext())
					{
						UserProfileConfigManager userProfileConfigManager = new UserProfileConfigManager(proxy, ProfileAdminPage.CurrentPartitionId);
						ConnectionManager connectionManager = userProfileConfigManager.ConnectionManager;
						string name = ((IMetadataStruct)((IReadOnlyCollection<IIdentifier>)(object)entityIdentifiers)[0]).Name;
						string fullName = ((IReadOnlyCollection<IIdentifier>)(object)entityIdentifiers)[0].IdentifierType.FullName;
						List<string> list = new List<string>();
						List<DSMLAttribute> list2 = new List<DSMLAttribute>();
						if (entityViewFinder != null)
						{
							foreach (IField item in (IEnumerable<IField>)entityViewFinder.Fields)
							{
								if (string.CompareOrdinal(item.Name, name) != 0)
								{
									ITypeDescriptor typeDescriptor = item.TypeDescriptor;
									string typeName = typeDescriptor.TypeName;
									DSMLSyntax dSMLPropertyType = GetDSMLPropertyType(typeName);
									DSMLAttribute val2 = new DSMLAttribute();
									val2.Indexible = false;
									val2.Name = item.Name;
									val2.ID = item.Name;
									val2.SingleValued = true;
									val2.Syntax = dSMLPropertyType;
									list2.Add(val2);
									list.Add(item.Name);
									DSMLAttribute val3 = new DSMLAttribute();
									val3.Indexible = false;
									val3.Name = item.Name + "(M)";
									val3.ID = item.Name + "(M)";
									val3.SingleValued = false;
									val3.Syntax = dSMLPropertyType;
									list2.Add(val3);
									if (string.CompareOrdinal(typeName, fullName) == 0)
									{
										DSMLAttribute val4 = new DSMLAttribute();
										val4.Indexible = false;
										val4.Name = item.Name + "(R)";
										val4.ID = item.Name + "(R)";
										val4.SingleValued = true;
										val4.Syntax = (DSMLSyntax)1;
										list2.Add(val4);
									}
								}
							}
						}
						if (entityViewSpecificFinder != null)
						{
							foreach (IField item2 in (IEnumerable<IField>)entityViewSpecificFinder.Fields)
							{
								if (string.CompareOrdinal(item2.Name, name) != 0 && !list.Contains(item2.Name))
								{
									ITypeDescriptor typeDescriptor2 = item2.TypeDescriptor;
									string typeName2 = typeDescriptor2.TypeName;
									DSMLSyntax dSMLPropertyType2 = GetDSMLPropertyType(typeName2);
									DSMLAttribute val5 = new DSMLAttribute();
									val5.Indexible = false;
									val5.Name = item2.Name;
									val5.ID = item2.Name;
									val5.SingleValued = true;
									val5.Syntax = dSMLPropertyType2;
									list2.Add(val5);
									list.Add(item2.Name);
									DSMLAttribute val6 = new DSMLAttribute();
									val6.Indexible = false;
									val6.Name = item2.Name + "(M)";
									val6.ID = item2.Name + "(M)";
									val6.SingleValued = false;
									val6.Syntax = dSMLPropertyType2;
									list2.Add(val6);
									if (string.CompareOrdinal(typeName2, fullName) == 0)
									{
										DSMLAttribute val7 = new DSMLAttribute();
										val7.Indexible = false;
										val7.Name = item2.Name + "(R)";
										val7.ID = item2.Name + "(R)";
										val7.SingleValued = true;
										val7.Syntax = (DSMLSyntax)1;
										list2.Add(val7);
									}
								}
							}
						}
						DSMLAttribute val8 = new DSMLAttribute();
						val8.Indexible = true;
						val8.Name = "SPS-DistinguishedName";
						val8.ID = "SPS-DistinguishedName";
						val8.SingleValued = true;
						val8.Syntax = (DSMLSyntax)0;
						list2.Add(val8);
						val.Begin();
						try
						{
							if (fNewConnection)
							{
								BusinessDataCatalogConnection businessDataCatalogConnection = connectionManager.AddBusinessDataCatalogConnection(text2, systemName, entityName, entityNamespace, empty, filterName, name, list2);
								break;
							}
							Connection connection = connectionManager[text2];
							if (connection != null && connection is BusinessDataCatalogConnection businessDataCatalogConnection2)
							{
								businessDataCatalogConnection2.FilterName = filterName;
								businessDataCatalogConnection2.ProfilePropertyName = empty;
								businessDataCatalogConnection2.EntityNamespace = entityNamespace;
								connection.Update();
							}
						}
						catch (Exception ex)
						{
							ErrorUtility.RedirectToStandardErrorPage(ex.Message);
							val.Dispose();
							val = null;
						}
						finally
						{
							if (val != null)
							{
								val.End(text);
							}
						}
					}
					break;
				}
				IL_0379:
				flag = (byte)num != 0;
				flag2 = connectionType == ConnectionType.ActiveDirectory || connectionType == ConnectionType.ActiveDirectoryLogon || connectionType == ConnectionType.ActiveDirectoryResource || connectionType == ConnectionType.ActiveDirectoryImport;
				text3 = string.Empty;
				text4 = string.Empty;
				empty2 = string.Empty;
				userIDAttribute = (flag ? txtboxUsernameMap.Text : string.Empty);
				text5 = string.Empty;
				if (flag)
				{
					if (txtboxProviderName.Visible)
					{
						text5 = txtboxProviderName.Text.Trim();
					}
					else if (drpClaimProviderId.Enabled)
					{
						text5 = drpClaimProviderId.SelectedValue.Trim();
					}
				}
				acctUserName = string.Empty;
				acctPassword = string.Empty;
				acctDomain = string.Empty;
				num2 = _atoiWithDefault(txtboxPort.Text, 389);
				flag3 = chkboxUseSSL.Checked;
				flag4 = flag2 && rbtnSpecifyDC.Checked;
				_GetLoginSpecifications(ref acctUserName, ref acctPassword, ref acctDomain);
				if (flag2)
				{
					num2 = (flag3 ? 636 : 389);
					text3 = txtboxServerForestName.Text.Trim();
					if (flag4)
					{
						text4 = txtboxDomainControllerName.Text.Trim();
						empty2 = text4;
					}
					else
					{
						empty2 = text3;
					}
				}
				else
				{
					empty2 = txtboxServerForestName.Text.Trim();
				}
				if ((!flag2) ? (string.IsNullOrEmpty(empty2) || empty2.Length > 256 || string.IsNullOrEmpty(text5) || text5.Length > 255) : (string.IsNullOrEmpty(text3) || text3.Length > 256 || (flag4 && (string.IsNullOrEmpty(text4) || text4.Length > 256))))
				{
					throw new UIException("Invalid input is detected!", 4);
				}
				directoryServiceConnection = null;
				proxy2 = UserProfileApplicationProxy.GetProxy(ProfileAdminPage.CurrentApplication);
				using (DS.getRevertedSecurityContextIfUnderWebContext())
				{
					UserProfileConfigManager userProfileConfigManager2 = new UserProfileConfigManager(proxy2, ProfileAdminPage.CurrentPartitionId);
					ConnectionManager connectionManager2 = userProfileConfigManager2.ConnectionManager;
					SecureString secureString = SPSecureString.FromString(acctPassword);
					List<string> list3 = new List<string>();
					bool useOnlyPreferredDomainControllers = false;
					if (flag2)
					{
						if (flag4)
						{
							list3.Add(text4);
							useOnlyPreferredDomainControllers = ((!fNewConnection) ? (rbtnSpecifyDC.Checked && !rbtnAutodetectDC.Enabled) : ProfileAdminPage.CurrentApplicationProxy.UseOnlyPreferredDomainControllers);
						}
						if (fNewConnection)
						{
							text3 = _GetForestDNSName(text3, empty2, num2, useOnlyPreferredDomainControllers);
							txtboxServerForestName.Text = text3;
						}
					}
					val.Begin();
					try
					{
						List<DirectoryServiceNamingContext> list4 = _GetSelectedNamingContexts(list3, useOnlyPreferredDomainControllers);
						if (list4.Count == 0)
						{
							throw new UIException("Connection could not be updated because no containers were selected.", 4);
						}
						if (flag2)
						{
							_AddPartitionsContainer(text3, empty2, num2, list4, list3, useOnlyPreferredDomainControllers);
						}
						if (fNewConnection)
						{
							string text6 = null;
							text6 = ((drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Trusted) ? drpClaimProviderId.SelectedValue : ((!(drpClaimProviderType.SelectedValue == ClaimsProviderConstants.Forms)) ? drpClaimProviderType.SelectedValue : drpClaimProviderId.SelectedValue));
							if (flag)
							{
								directoryServiceConnection = connectionManager2.AddLdapConnection(connectionType, text2, empty2, num2, flag3, acctUserName, secureString, userIDAttribute, text5, list4, drpClaimProviderType.SelectedValue, text6);
							}
							else
							{
								directoryServiceConnection = connectionManager2.AddActiveDirectoryConnection(connectionType, text2, text3, flag3, acctDomain, acctUserName, secureString, list4, drpClaimProviderType.SelectedValue, text6);
							}
							break;
						}
						Connection connection2 = connectionManager2[text2];
						if (connection2 != null)
						{
							directoryServiceConnection = connection2 as DirectoryServiceConnection;
							directoryServiceConnection.UseSSL = flag3;
							directoryServiceConnection.NamingContexts = list4;
							if (flag2)
							{
								ActiveDirectoryConnection activeDirectoryConnection = (ActiveDirectoryConnection)directoryServiceConnection;
								activeDirectoryConnection.Server = text3;
								activeDirectoryConnection.SetCredentials(acctDomain, acctUserName, secureString);
							}
							else
							{
								LdapDirectoryConnection ldapDirectoryConnection = (LdapDirectoryConnection)directoryServiceConnection;
								ldapDirectoryConnection.Server = empty2;
								ldapDirectoryConnection.ProviderName = text5;
								ldapDirectoryConnection.Port = num2;
								ldapDirectoryConnection.SetCredentials(acctUserName, secureString);
							}
							connection2.Update();
						}
					}
					catch (Exception ex2)
					{
						ErrorUtility.RedirectToStandardErrorPage(ex2.Message);
						val.Dispose();
						val = null;
					}
					finally
					{
						if (val != null)
						{
							val.End(text);
						}
					}
				}
				break;
			}
		}
		catch (UIException uie)
		{
			_ProcessUIException(uie, PageLevelError1);
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(1714643557u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer._LoadAndCommitConnectionInfoFromForm(): {0}.", ex4);
			PageLevelError1.ErrorText = ex4.Message;
		}
		return result;
	}

	private int _atoiWithDefault(string Text, int nDef)
	{
		if (Text.Trim().Length != 0)
		{
			return Convert.ToInt32(Text, NumberFormatInfo.CurrentInfo);
		}
		return nDef;
	}

	private bool _CheckAuthenticationType()
	{
		if (drpClaimProviderType.SelectedValue != ClaimsProviderConstants.Windows && !drpClaimProviderId.Enabled)
		{
			throw new UIException(StringResourceManager.GetString((LocStringId)1393), 15);
		}
		return true;
	}

	private bool _CommitNewDC()
	{
		return _LoadAndCommitConnectionInfoFromForm(fNewConnection: true);
	}

	private bool _CommitUpdatedDC()
	{
		return _LoadAndCommitConnectionInfoFromForm(fNewConnection: false);
	}

	public void SelectAll(object sender, EventArgs args)
	{
		if (treeViewDomainList.Nodes == null)
		{
			return;
		}
		foreach (TreeNode node in treeViewDomainList.Nodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)node;
			domainListTreeNode.Checked = true;
			_ProcessNodeCheckedState(domainListTreeNode, fReCalculateParentCheckedState: false);
		}
	}

	protected void TreeNode_SelectionChange(object sender, EventArgs e)
	{
		if (treeViewDomainList != null && treeViewDomainList.Nodes.Count != 0)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)treeViewDomainList.SelectedNode;
			domainListTreeNode.Checked = !domainListTreeNode.Checked;
			if (domainListTreeNode.ChildNodes.Count == 0)
			{
				_ProcessLeafNodeCheckedState(domainListTreeNode, fReCalculateParentCheckedState: true);
			}
			else
			{
				_ProcessNonLeafNodeCheckedState(domainListTreeNode);
			}
			domainListTreeNode.Selected = false;
		}
	}

	protected void TreeNode_Expanded(object sender, TreeNodeEventArgs e)
	{
		if (e != null && e.Node != null)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)e.Node;
			if (domainListTreeNode != null && !domainListTreeNode.IsExpanded)
			{
				ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
				bool useOnlyPreferredDomainControllers = (connectionType == ConnectionType.ActiveDirectory || connectionType == ConnectionType.ActiveDirectoryImport) && rbtnSpecifyDC.Checked && ProfileAdminPage.CurrentApplicationProxy.UseOnlyPreferredDomainControllers;
				_AddChildren(domainListTreeNode, domainListTreeNode.childBaseQuery, domainListTreeNode.dnsRoot, domainListTreeNode.childLDAPFilter, useOnlyPreferredDomainControllers);
			}
		}
	}

	protected void PopulateContainers(object sender, EventArgs args)
	{
		if (txtboxPassword.Text != txtboxConfirmPassword.Text)
		{
			ContainerTreeError.ErrorText = StringResourceManager.GetString((LocStringId)3684);
			return;
		}
		Help_ExistingContainers.Visible = false;
		_ResetTreeView();
		int portNumber = _atoiWithDefault(txtboxPort.Text, 389);
		string server = ((rbtnSpecifyDC.Visible && rbtnSpecifyDC.Checked) ? txtboxDomainControllerName.Text.Trim() : txtboxServerForestName.Text.Trim());
		try
		{
			ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
			bool flag = connectionType == ConnectionType.ActiveDirectory || connectionType == ConnectionType.ActiveDirectoryImport;
			bool useOnlyPreferredDomainControllers = ((!txtboxConnName.Enabled) ? (rbtnSpecifyDC.Checked && !rbtnAutodetectDC.Enabled) : (flag && rbtnSpecifyDC.Checked && ProfileAdminPage.CurrentApplicationProxy.UseOnlyPreferredDomainControllers));
			LdapConnection ldapConnection = new LdapConnection(new LdapDirectoryIdentifier(server, portNumber));
			_LoadLDAPConnection(ref ldapConnection, useOnlyPreferredDomainControllers);
			_GetContainersAndFillTreeView(ldapConnection, useOnlyPreferredDomainControllers);
			switch (treeViewDomainList.Nodes.Count)
			{
			case 1:
				if (treeViewDomainList.Nodes[0].ChildNodes.Count != 0)
				{
					break;
				}
				goto case 0;
			case 0:
				ContainerTreeError.ErrorText = StringResourceManager.GetString((LocStringId)3671);
				break;
			}
		}
		catch (UIException uie)
		{
			_ProcessUIException(uie, ContainerTreeError);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634023029u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer.PopulateContainers(): {0}.", ex);
			ContainerTreeError.ErrorText = ex.Message;
		}
	}

	internal static string GetForestDNSNameFromDN(string forestDistinguishedName)
	{
		MatchCollection matchCollection = regEx.Matches(forestDistinguishedName);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Match item in matchCollection)
		{
			string value = item.Groups[1].ToString();
			stringBuilder.Insert(0, ".");
			stringBuilder.Insert(0, value);
		}
		if (stringBuilder.Length == 0)
		{
			return string.Empty;
		}
		stringBuilder.Remove(checked(stringBuilder.Length - 1), 1);
		return stringBuilder.ToString();
	}

	internal static string GetForestDNSName(LdapConnection ldapConnection)
	{
		SearchRequest request = new SearchRequest(string.Empty, "(cn=RootDSE)", SearchScope.Base, "rootDomainNamingContext");
		SearchResponse searchResponse = (SearchResponse)ldapConnection.SendRequest(request);
		if (searchResponse.Entries.Count > 0)
		{
			DirectoryAttribute directoryAttribute = searchResponse.Entries[0].Attributes["rootDomainNamingContext"];
			object[] values = directoryAttribute.GetValues(typeof(string));
			if (values.Length > 0)
			{
				return GetForestDNSNameFromDN(directoryAttribute.GetValues(typeof(string)).GetValue(0).ToString());
			}
		}
		return string.Empty;
	}

	private string _GetForestDNSName(string forestName, string serverName, int portNumber, bool useOnlyPreferredDomainControllers)
	{
		LdapConnection ldapConnection = null;
		try
		{
			ldapConnection = new LdapConnection(new LdapDirectoryIdentifier(serverName, portNumber));
			_LoadLDAPConnection(ref ldapConnection, useOnlyPreferredDomainControllers);
			string forestDNSName = GetForestDNSName(ldapConnection);
			if (!string.IsNullOrEmpty(forestDNSName))
			{
				return forestDNSName;
			}
			return forestName;
		}
		finally
		{
			ldapConnection?.Dispose();
		}
	}

	private static string GetConfigurationNamingContextDN(LdapConnection ldapConnection)
	{
		SearchRequest request = new SearchRequest(string.Empty, "(cn=RootDSE)", SearchScope.Base, "configurationNamingContext");
		SearchResponse searchResponse = (SearchResponse)ldapConnection.SendRequest(request);
		if (searchResponse.Entries.Count > 0)
		{
			DirectoryAttribute directoryAttribute = searchResponse.Entries[0].Attributes["configurationNamingContext"];
			object[] values = directoryAttribute.GetValues(typeof(string));
			if (values.Length > 0)
			{
				return directoryAttribute.GetValues(typeof(string)).GetValue(0).ToString();
			}
		}
		return string.Empty;
	}

	private static Guid GetConfigurationNamingContextObjectGuid(LdapConnection ldapConnection, string configurationNamingContextDN)
	{
		if (!string.IsNullOrEmpty(configurationNamingContextDN))
		{
			SearchRequest request = new SearchRequest(configurationNamingContextDN, "(objectClass=*)", SearchScope.Base, "objectGuid");
			SearchResponse searchResponse = (SearchResponse)ldapConnection.SendRequest(request);
			if (searchResponse.Entries.Count > 0)
			{
				return GetObjectGuid(searchResponse.Entries[0].Attributes);
			}
		}
		return Guid.Empty;
	}

	private static string GetConfigurationNamingContextPartitionsDN(LdapConnection ldapConnection)
	{
		return GetConfigurationNamingContextPartitionsDN(ldapConnection, GetConfigurationNamingContextDN(ldapConnection));
	}

	private static string GetConfigurationNamingContextPartitionsDN(LdapConnection ldapConnection, string configurationNamingContextDN)
	{
		if (!string.IsNullOrEmpty(configurationNamingContextDN))
		{
			SearchRequest request = new SearchRequest(configurationNamingContextDN, "(objectClass=crossRefContainer)", SearchScope.OneLevel, "distinguishedName");
			SearchResponse searchResponse = (SearchResponse)ldapConnection.SendRequest(request);
			if (searchResponse.Entries.Count > 0)
			{
				DirectoryAttribute directoryAttribute = searchResponse.Entries[0].Attributes["distinguishedName"];
				object[] values = directoryAttribute.GetValues(typeof(string));
				if (values.Length > 0)
				{
					return directoryAttribute.GetValues(typeof(string)).GetValue(0).ToString();
				}
			}
		}
		return string.Empty;
	}

	private void _GetContainersAndFillTreeView(LdapConnection ldapConnection, bool useOnlyPreferredDomainControllers)
	{
		ConnectionType connectionType = ConnectionType;
		bool isAD = IsAD;
		if (ldapConnection == null)
		{
			return;
		}
		SearchResponse searchResponse = null;
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			SearchScope searchScope;
			if (isAD)
			{
				empty = "(objectClass=*)";
				empty2 = GetConfigurationNamingContextPartitionsDN(ldapConnection);
				searchScope = SearchScope.OneLevel;
			}
			else if (connectionType == ConnectionType.LdapEdirectory)
			{
				empty = "(objectClass=*)";
				empty2 = string.Empty;
				searchScope = SearchScope.OneLevel;
			}
			else
			{
				empty = "(objectClass=*)";
				empty2 = string.Empty;
				searchScope = SearchScope.Base;
			}
			SearchRequest searchRequest = new SearchRequest(empty2, empty, searchScope, (string[])null);
			searchRequest.SizeLimit = 1000;
			searchResponse = (SearchResponse)ldapConnection.SendRequest(searchRequest);
		}
		catch (DirectoryOperationException ex)
		{
			searchResponse = (SearchResponse)ex.Response;
			if (searchResponse == null || searchResponse.Entries.Count < 1)
			{
				throw new UIException(ex.Message, 4);
			}
		}
		catch (LdapException ex2)
		{
			throw new UIException(ex2.Message, 4);
		}
		finally
		{
			if (searchResponse != null && searchResponse.Entries != null && searchResponse.Entries.Count > 0)
			{
				if (isAD)
				{
					_AddADTopLevelNodeToTreeView(searchResponse.Entries, useOnlyPreferredDomainControllers);
				}
				else
				{
					_AddLDapTopLevelNodesToTreeView(searchResponse.Entries[0], connectionType, useOnlyPreferredDomainControllers);
				}
			}
		}
		treeViewDomainList.CollapseAll();
		ldapConnection?.Dispose();
	}

	private void _ResetTreeView()
	{
		treeViewDomainList.Nodes.Clear();
	}

	private void _GetLoginSpecifications(ref string acctUserName, ref string acctPassword, ref string acctDomain)
	{
		acctUserName = string.Empty;
		acctPassword = string.Empty;
		acctDomain = string.Empty;
		acctUserName = txtboxUsername.Text;
		acctPassword = txtboxPassword.Text;
		if (IsAD)
		{
			if (!acctUserName.Contains("\\"))
			{
				throw new ArgumentException("account");
			}
			acctDomain = acctUserName.Substring(0, acctUserName.IndexOf('\\'));
			acctUserName = acctUserName.Substring(checked(acctUserName.IndexOf('\\') + 1));
		}
	}

	private void _LoadLDAPConnection(ref LdapConnection ldapConnection, bool useOnlyPreferredDomainControllers)
	{
		bool flag = chkboxUseSSL.Checked;
		try
		{
			if (ldapConnection != null)
			{
				string acctUserName = string.Empty;
				string acctPassword = string.Empty;
				string acctDomain = string.Empty;
				_GetLoginSpecifications(ref acctUserName, ref acctPassword, ref acctDomain);
				NetworkCredential credential;
				if (string.IsNullOrEmpty(acctDomain))
				{
					credential = new NetworkCredential(acctUserName, acctPassword);
					ldapConnection.AuthType = AuthType.Basic;
				}
				else
				{
					credential = new NetworkCredential(acctUserName, acctPassword, acctDomain);
				}
				ldapConnection.Credential = credential;
				ldapConnection.SessionOptions.ProtocolVersion = 3;
				UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
				ldapConnection.Timeout = new TimeSpan(0, 0, currentApplicationProxy.LdapConnectionTimeout);
				if (useOnlyPreferredDomainControllers)
				{
					ldapConnection.SessionOptions.ReferralChasing = ReferralChasingOptions.None;
				}
				if (flag)
				{
					ldapConnection.SessionOptions.SecureSocketLayer = true;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(929593462u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditDSServer._LoadLDAPConnection(): {0}.", ex);
			throw new UIException("Fail to discover domain controller for specified domain!", 6, ex);
		}
	}

	private void _AddADTopLevelNodeToTreeView(SearchResultEntryCollection responseEntries, bool useOnlyPreferredDomainControllers)
	{
		if (responseEntries == null)
		{
			return;
		}
		foreach (SearchResultEntry responseEntry in responseEntries)
		{
			SearchResultAttributeCollection attributes = responseEntry.Attributes;
			bool flag = true;
			string text = responseEntry.DistinguishedName;
			string text2 = responseEntry.DistinguishedName;
			string childLDAPFilter = "(objectClass=*)";
			string text3 = txtboxServerForestName.Text.Trim();
			DirectoryAttribute attribute = attributes["systemFlags"];
			string firstAttributeValue = GetFirstAttributeValue(attribute);
			if (firstAttributeValue.Length < 1 || !firstAttributeValue.Equals("3"))
			{
				flag = false;
			}
			else
			{
				string firstAttributeValue2 = GetFirstAttributeValue(attributes, "nCName");
				if (firstAttributeValue2.Length > 0)
				{
					text = firstAttributeValue2;
				}
				string firstAttributeValue3 = GetFirstAttributeValue(attributes, "name");
				if (firstAttributeValue3.Length > 0)
				{
					text2 = firstAttributeValue3;
				}
				string firstAttributeValue4 = GetFirstAttributeValue(attributes, "dnsRoot");
				if (firstAttributeValue4.Length > 0)
				{
					text3 = firstAttributeValue4;
				}
				ConnectionType connectionType = ConnectionType;
				if (connectionType == ConnectionType.ActiveDirectoryImport && !text3.Equals(txtboxServerForestName.Text.Trim(), StringComparison.CurrentCultureIgnoreCase))
				{
					flag = false;
				}
				childLDAPFilter = "(|(objectClass=OrganizationalUnit)(objectClass=OrganizationalPerson)(objectClass=container))";
			}
			if (flag)
			{
				DomainListTreeNode domainListTreeNode = new DomainListTreeNode(text2, text, text, text);
				domainListTreeNode.childLDAPFilter = childLDAPFilter;
				domainListTreeNode.dnsRoot = text3;
				domainListTreeNode.rootServer = ((rbtnSpecifyDC.Visible && rbtnSpecifyDC.Checked) ? txtboxDomainControllerName.Text.Trim() : txtboxServerForestName.Text.Trim());
				domainListTreeNode.domainName = text2;
				_AddBaseEntryObjects(domainListTreeNode, useOnlyPreferredDomainControllers);
				treeViewDomainList.Nodes.Add(domainListTreeNode);
				_AddFirstChild(domainListTreeNode, responseEntry);
				if (_IsNodeIsParentOfSelectedNamingContexts(domainListTreeNode.namingContext, domainListTreeNode.containerName))
				{
					domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Partial;
					_AddChildren(domainListTreeNode, domainListTreeNode.childBaseQuery, domainListTreeNode.dnsRoot, domainListTreeNode.childLDAPFilter, useOnlyPreferredDomainControllers);
					_SetParentNodeState(domainListTreeNode);
				}
			}
		}
	}

	private void _AddLDapTopLevelNodesToTreeView(SearchResultEntry entry, ConnectionType type, bool useOnlyPreferredDomainControllers)
	{
		if (entry == null)
		{
			return;
		}
		IList<string> list;
		if (type == ConnectionType.LdapEdirectory)
		{
			list = new List<string>();
			list.Add(entry.DistinguishedName);
			if (list.Count == 0)
			{
				list = GetAttributeValues(entry.Attributes, "o", "o=");
			}
		}
		else
		{
			list = GetAttributeValues(entry.Attributes, "namingContexts", null);
			if (list.Count == 0)
			{
				list = GetAttributeValues(entry.Attributes, "namingcontexts", null);
			}
		}
		foreach (string item in list)
		{
			DomainListTreeNode domainListTreeNode = new DomainListTreeNode(item, item, item, item);
			domainListTreeNode.childLDAPFilter = "(objectClass=*)";
			domainListTreeNode.dnsRoot = txtboxServerForestName.Text.Trim();
			domainListTreeNode.rootServer = ((rbtnSpecifyDC.Visible && rbtnSpecifyDC.Checked) ? txtboxDomainControllerName.Text.Trim() : txtboxServerForestName.Text.Trim());
			domainListTreeNode.domainName = item;
			_AddBaseEntryObjects(domainListTreeNode, useOnlyPreferredDomainControllers);
			treeViewDomainList.Nodes.Add(domainListTreeNode);
			_AddFirstChild(domainListTreeNode, entry);
			if (_IsNodeIsParentOfSelectedNamingContexts(domainListTreeNode.namingContext, domainListTreeNode.containerName))
			{
				domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Partial;
				_AddChildren(domainListTreeNode, domainListTreeNode.childBaseQuery, domainListTreeNode.dnsRoot, domainListTreeNode.childLDAPFilter, useOnlyPreferredDomainControllers);
				_SetParentNodeState(domainListTreeNode);
			}
		}
	}

	private void _AddFirstChild(DomainListTreeNode node, SearchResultEntry entry)
	{
		string text = GetFirstAttributeValue(entry.Attributes, "name");
		string text2 = entry.DistinguishedName;
		if (string.IsNullOrEmpty(text2))
		{
			text2 = node.containerName;
		}
		if (string.IsNullOrEmpty(text))
		{
			text = text2;
		}
		DomainListTreeNode domainListTreeNode = new DomainListTreeNode(text, "", node.containerName, node.namingContext);
		node.ChildNodes.Add(domainListTreeNode);
		if (node.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked || _IsNodeInSelectedNamingContexts(domainListTreeNode.namingContext, domainListTreeNode.containerName))
		{
			domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
		}
		domainListTreeNode.IsExpandable = false;
		if (ProfileAdminPage.CurrentApplicationProxy.NoILMUsed)
		{
			domainListTreeNode.SelectAction = TreeNodeSelectAction.None;
		}
	}

	private void _DoLdapDirectorySearch(string parentQueryBase, string serverName, string rootServer, int nPortNumber, string filter, int nSearchResultsSize, bool fUsingRootServer, SearchScope scope, bool useOnlyPreferredDomainControllers, ref SearchResponse searchResponse, ref string serverToUse)
	{
		string server = (useOnlyPreferredDomainControllers ? rootServer : serverName);
		LdapConnection ldapConnection = new LdapConnection(new LdapDirectoryIdentifier(server, nPortNumber));
		_LoadLDAPConnection(ref ldapConnection, useOnlyPreferredDomainControllers);
		serverToUse = (useOnlyPreferredDomainControllers ? rootServer : serverName);
		if (ldapConnection == null)
		{
			return;
		}
		SearchRequest searchRequest = new SearchRequest(parentQueryBase, filter, scope, (string[])null);
		searchRequest.SizeLimit = nSearchResultsSize;
		bool flag = false;
		try
		{
			searchResponse = (SearchResponse)ldapConnection.SendRequest(searchRequest);
		}
		catch (DirectoryOperationException ex)
		{
			searchResponse = (SearchResponse)ex.Response;
			if (searchResponse == null || searchResponse.Entries.Count < 1)
			{
				throw new UIException(ex.Message, 4);
			}
		}
		catch (LdapException ex2)
		{
			if (fUsingRootServer)
			{
				throw new UIException(ex2.Message, 4);
			}
			flag = true;
		}
		finally
		{
			if (flag && !string.IsNullOrEmpty(rootServer))
			{
				_DoLdapDirectorySearch(parentQueryBase, rootServer, rootServer, nPortNumber, filter, nSearchResultsSize, fUsingRootServer: true, scope, useOnlyPreferredDomainControllers, ref searchResponse, ref serverToUse);
			}
			ldapConnection?.Dispose();
		}
	}

	private void _AddBaseEntryObjects(DomainListTreeNode node, bool useOnlyPreferredDomainControllers)
	{
		if (node == null)
		{
			return;
		}
		int nPortNumber = _atoiWithDefault(txtboxPort.Text, 389);
		SearchResponse searchResponse = null;
		string serverToUse = string.Empty;
		_DoLdapDirectorySearch(node.childBaseQuery, node.dnsRoot, node.rootServer, nPortNumber, "(objectClass=*)", 1000, fUsingRootServer: false, SearchScope.Base, useOnlyPreferredDomainControllers, ref searchResponse, ref serverToUse);
		if (searchResponse != null && searchResponse.Entries != null && searchResponse.Entries.Count > 0)
		{
			SearchResultEntry searchResultEntry = searchResponse.Entries[0];
			if (searchResultEntry != null)
			{
				DirectoryAttribute attribute = searchResultEntry.Attributes["objectClass"];
				node.IsDomain = DoesAttributeHaveValue(attribute, "domain");
				node.objectGuid = GetObjectGuid(searchResultEntry.Attributes);
			}
		}
	}

	private void _AddChildren(DomainListTreeNode node, string parentQueryBase, string serverName, string filter, bool useOnlyPreferredDomainControllers)
	{
		if (node == null)
		{
			return;
		}
		int nPortNumber = _atoiWithDefault(txtboxPort.Text, 389);
		SearchResponse searchResponse = null;
		string serverToUse = serverName;
		bool flag = node.DomainChecked != DomainListTreeNode.DomainNodeCheckState.UnChecked;
		_DoLdapDirectorySearch(parentQueryBase, serverName, node.rootServer, nPortNumber, filter, 1000, fUsingRootServer: false, SearchScope.OneLevel, useOnlyPreferredDomainControllers, ref searchResponse, ref serverToUse);
		if (searchResponse == null || searchResponse.Entries == null || searchResponse.Entries.Count <= 0)
		{
			return;
		}
		foreach (SearchResultEntry entry in searchResponse.Entries)
		{
			string text = GetFirstAttributeValue(entry.Attributes, "name");
			if (text.Length == 0)
			{
				text = entry.DistinguishedName;
			}
			DomainListTreeNode domainListTreeNode = new DomainListTreeNode(text, entry.DistinguishedName, entry.DistinguishedName, node.namingContext);
			domainListTreeNode.childLDAPFilter = "(objectClass=*)";
			domainListTreeNode.dnsRoot = serverToUse;
			node.ChildNodes.Add(domainListTreeNode);
			_AddFirstChild(domainListTreeNode, entry);
			if (node.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
			{
				domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
			}
			else if (_IsNodeAndAllChildrenSelected(domainListTreeNode.containerName))
			{
				domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
			}
			else if (_IsNodeIsParentOfSelectedNamingContexts(domainListTreeNode.namingContext, domainListTreeNode.containerName))
			{
				domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Partial;
			}
			else if (flag && !ProfileAdminPage.CurrentApplicationProxy.NoILMUsed && !IsNodeInExcludedContainers(domainListTreeNode.namingContext, domainListTreeNode.containerName))
			{
				domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
			}
		}
		node.IsExpanded = true;
	}

	private void _ProcessNodeCheckedState(DomainListTreeNode node, bool fReCalculateParentCheckedState)
	{
		if (node.ChildNodes.Count == 0)
		{
			_ProcessLeafNodeCheckedState(node, fReCalculateParentCheckedState);
		}
		else
		{
			_ProcessNonLeafNodeCheckedState(node);
		}
	}

	private void _ProcessNonLeafNodeCheckedState(DomainListTreeNode node)
	{
		if (node == null)
		{
			return;
		}
		if (node.Checked && node.DomainChecked != DomainListTreeNode.DomainNodeCheckState.Checked)
		{
			_CheckNonLeafNode(node);
		}
		else if (!node.Checked && node.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
		{
			_UnCheckNonLeafNode(node);
		}
		else
		{
			foreach (TreeNode childNode in node.ChildNodes)
			{
				DomainListTreeNode node2 = (DomainListTreeNode)childNode;
				_ProcessNodeCheckedState(node2, fReCalculateParentCheckedState: false);
			}
		}
		_SetParentNodeState(node);
	}

	private void _ProcessLeafNodeCheckedState(DomainListTreeNode node, bool fReCalculateParentCheckedState)
	{
		if (node != null)
		{
			node.DomainChecked = (node.Checked ? DomainListTreeNode.DomainNodeCheckState.Checked : DomainListTreeNode.DomainNodeCheckState.UnChecked);
			if (fReCalculateParentCheckedState)
			{
				_SetParentNodeState((DomainListTreeNode)node.Parent);
			}
		}
	}

	private void _CheckNonLeafNode(DomainListTreeNode node)
	{
		if (node == null)
		{
			return;
		}
		foreach (TreeNode childNode in node.ChildNodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)childNode;
			if (domainListTreeNode.ChildNodes.Count > 0)
			{
				_CheckNonLeafNode(domainListTreeNode);
			}
			domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
		}
		node.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
	}

	private void _UnCheckNonLeafNode(DomainListTreeNode node)
	{
		if (node == null)
		{
			return;
		}
		foreach (TreeNode childNode in node.ChildNodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)childNode;
			if (domainListTreeNode.ChildNodes.Count > 0)
			{
				_UnCheckNonLeafNode(domainListTreeNode);
			}
			domainListTreeNode.DomainChecked = DomainListTreeNode.DomainNodeCheckState.UnChecked;
		}
		node.DomainChecked = DomainListTreeNode.DomainNodeCheckState.UnChecked;
	}

	private void _SetParentNodeState(DomainListTreeNode node)
	{
		if (node == null || node.ChildNodes.Count == 0)
		{
			return;
		}
		bool flag = true;
		bool flag2 = false;
		foreach (TreeNode childNode in node.ChildNodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)childNode;
			DomainListTreeNode.DomainNodeCheckState domainChecked = domainListTreeNode.DomainChecked;
			flag = flag && domainChecked == DomainListTreeNode.DomainNodeCheckState.Checked;
			flag2 = flag2 || domainChecked != DomainListTreeNode.DomainNodeCheckState.UnChecked;
		}
		if (flag)
		{
			node.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Checked;
		}
		else if (flag2)
		{
			node.DomainChecked = DomainListTreeNode.DomainNodeCheckState.Partial;
		}
		else
		{
			node.DomainChecked = DomainListTreeNode.DomainNodeCheckState.UnChecked;
		}
		_SetParentNodeState((DomainListTreeNode)node.Parent);
	}

	private List<string> GetAllChildContainers(DomainListTreeNode node, string filter, bool useOnlyPreferredDomainControllers)
	{
		List<string> list = new List<string>();
		if (node == null)
		{
			return list;
		}
		string childBaseQuery = node.childBaseQuery;
		string dnsRoot = node.dnsRoot;
		int nPortNumber = _atoiWithDefault(txtboxPort.Text, 389);
		SearchResponse searchResponse = null;
		string serverToUse = dnsRoot;
		ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
		SearchScope scope = SearchScope.OneLevel;
		if (connectionType == ConnectionType.LdapIBMDirectoryServer || connectionType == ConnectionType.LdapIPlanet)
		{
			scope = SearchScope.Base;
		}
		_DoLdapDirectorySearch(childBaseQuery, dnsRoot, node.rootServer, nPortNumber, filter, 1000, fUsingRootServer: false, scope, useOnlyPreferredDomainControllers, ref searchResponse, ref serverToUse);
		if (searchResponse != null && searchResponse.Entries != null && searchResponse.Entries.Count > 0)
		{
			foreach (SearchResultEntry entry in searchResponse.Entries)
			{
				list.Add(entry.DistinguishedName);
			}
		}
		return list;
	}

	private List<DirectoryServiceNamingContext> _GetSelectedNamingContexts(List<string> preferredDomainControllers, bool useOnlyPreferredDomainControllers)
	{
		List<DirectoryServiceNamingContext> list = new List<DirectoryServiceNamingContext>();
		foreach (TreeNode node in treeViewDomainList.Nodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)node;
			List<string> allChildContainers = GetAllChildContainers(domainListTreeNode, "(objectClass=*)", useOnlyPreferredDomainControllers);
			if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.UnChecked)
			{
				continue;
			}
			List<string> containersExcluded = new List<string>();
			List<string> containersIncluded;
			if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
			{
				containersIncluded = GetAllChildContainers(domainListTreeNode, domainListTreeNode.childLDAPFilter, useOnlyPreferredDomainControllers);
				containersIncluded.Add(domainListTreeNode.containerName);
			}
			else
			{
				containersIncluded = new List<string>();
				foreach (TreeNode childNode in domainListTreeNode.ChildNodes)
				{
					DomainListTreeNode domainListTreeNode2 = (DomainListTreeNode)childNode;
					if (!domainListTreeNode2.IsExpandable)
					{
						if (domainListTreeNode2.DomainChecked != DomainListTreeNode.DomainNodeCheckState.UnChecked)
						{
							containersIncluded.Add(domainListTreeNode2.containerName);
							if (allChildContainers.Contains(domainListTreeNode2.containerName))
							{
								allChildContainers.Remove(domainListTreeNode2.containerName);
							}
						}
					}
					else if (domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.UnChecked)
					{
						containersExcluded.Add(domainListTreeNode2.containerName);
						if (allChildContainers.Contains(domainListTreeNode2.containerName))
						{
							allChildContainers.Remove(domainListTreeNode2.containerName);
						}
					}
					else if (domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
					{
						containersIncluded.Add(domainListTreeNode2.containerName);
						if (allChildContainers.Contains(domainListTreeNode2.containerName))
						{
							allChildContainers.Remove(domainListTreeNode2.containerName);
						}
					}
					else if (domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Partial)
					{
						containersIncluded.Add(domainListTreeNode2.containerName);
						if (allChildContainers.Contains(domainListTreeNode2.containerName))
						{
							allChildContainers.Remove(domainListTreeNode2.containerName);
						}
						_AddExcludedContainersToList(domainListTreeNode2, ref containersExcluded, ref containersIncluded);
					}
				}
			}
			foreach (string item2 in allChildContainers)
			{
				if (!containersExcluded.Contains(item2) && !containersIncluded.Contains(item2))
				{
					containersExcluded.Add(item2);
				}
			}
			DirectoryServiceNamingContext item = new DirectoryServiceNamingContext(domainListTreeNode.containerName, domainListTreeNode.dnsRoot, domainListTreeNode.IsDomain, domainListTreeNode.objectGuid, containersIncluded, containersExcluded, preferredDomainControllers, useOnlyPreferredDomainControllers);
			list.Add(item);
		}
		return list;
	}

	private List<DirectoryServiceNamingContext> _GetSelectedNamingContextsForADImportConnection(List<string> preferredDomainControllers, bool useOnlyPreferredDomainControllers)
	{
		List<DirectoryServiceNamingContext> list = new List<DirectoryServiceNamingContext>();
		bool flag = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)ProfileAdminPage.CurrentApplication) != SPPartitionOptions.UnPartitioned;
		foreach (TreeNode node in treeViewDomainList.Nodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)node;
			GetAllChildContainers(domainListTreeNode, "(objectClass=*)", useOnlyPreferredDomainControllers);
			if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.UnChecked)
			{
				continue;
			}
			List<string> containersIncluded = new List<string>();
			List<string> containersExcluded = new List<string>();
			if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
			{
				containersIncluded.Add(domainListTreeNode.containerName);
			}
			else
			{
				foreach (TreeNode childNode in domainListTreeNode.ChildNodes)
				{
					DomainListTreeNode domainListTreeNode2 = (DomainListTreeNode)childNode;
					if (!domainListTreeNode2.IsExpandable)
					{
						continue;
					}
					if (domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Checked)
					{
						if (flag)
						{
							string oUName = GetOUName(domainListTreeNode2.containerName);
							if (!string.IsNullOrEmpty(oUName))
							{
								containersIncluded.Add(GetOUName(oUName));
							}
						}
						else
						{
							containersIncluded.Add(domainListTreeNode2.containerName);
						}
					}
					else if (domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Partial || domainListTreeNode2.DomainChecked == DomainListTreeNode.DomainNodeCheckState.UnChecked)
					{
						_AddExcludedContainersToList(domainListTreeNode2, ref containersExcluded, ref containersIncluded);
					}
				}
			}
			DirectoryServiceNamingContext item = new DirectoryServiceNamingContext(domainListTreeNode.containerName, domainListTreeNode.dnsRoot, domainListTreeNode.IsDomain, domainListTreeNode.objectGuid, containersIncluded, containersExcluded, preferredDomainControllers, useOnlyPreferredDomainControllers);
			list.Add(item);
		}
		return list;
	}

	private static string GetOUName(string containerName)
	{
		string[] array = containerName.Split(',');
		if (!array[0].StartsWith("OU=", StringComparison.OrdinalIgnoreCase))
		{
			return string.Empty;
		}
		return array[0].Substring(3);
	}

	private void _AddExcludedContainersToList(DomainListTreeNode nodeParent, ref List<string> containersExcluded, ref List<string> containersIncluded)
	{
		bool flag = SPServiceApplicationUtilities.GetPartitionOptions((SPServiceApplication)(object)ProfileAdminPage.CurrentApplication) != SPPartitionOptions.UnPartitioned;
		if (nodeParent.IsExpandable && !nodeParent.IsExpanded)
		{
			ConnectionType connectionType = (ConnectionType)Enum.Parse(typeof(ConnectionType), drpType.SelectedValue, ignoreCase: false);
			bool useOnlyPreferredDomainControllers = (connectionType == ConnectionType.ActiveDirectory || connectionType == ConnectionType.ActiveDirectoryImport) && rbtnSpecifyDC.Checked && ProfileAdminPage.CurrentApplicationProxy.UseOnlyPreferredDomainControllers;
			_AddChildren(nodeParent, nodeParent.childBaseQuery, nodeParent.dnsRoot, nodeParent.childLDAPFilter, useOnlyPreferredDomainControllers);
		}
		foreach (TreeNode childNode in nodeParent.ChildNodes)
		{
			DomainListTreeNode domainListTreeNode = (DomainListTreeNode)childNode;
			if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.UnChecked)
			{
				containersExcluded.Add(domainListTreeNode.containerName);
			}
			else if (domainListTreeNode.DomainChecked == DomainListTreeNode.DomainNodeCheckState.Partial)
			{
				_AddExcludedContainersToList(domainListTreeNode, ref containersExcluded, ref containersIncluded);
			}
			else if (flag)
			{
				string oUName = GetOUName(domainListTreeNode.containerName);
				if (!string.IsNullOrEmpty(oUName))
				{
					containersIncluded.Add(GetOUName(oUName));
				}
			}
			else
			{
				containersIncluded.Add(domainListTreeNode.containerName);
			}
		}
	}

	internal static bool DoesListContain(List<string> stringList, string findString)
	{
		foreach (string @string in stringList)
		{
			if (@string.Equals(findString, StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private bool _IsNodeInSelectedNamingContexts(string namingContext, string container)
	{
		if (m_namingContexts == null)
		{
			return false;
		}
		foreach (DirectoryServiceNamingContext namingContext2 in m_namingContexts)
		{
			if (namingContext2.DistinguishedName.Equals(namingContext) && DoesListContain(namingContext2.ContainersIncluded, container) && !DoesListContain(namingContext2.ContainersExcluded, container))
			{
				return true;
			}
		}
		return false;
	}

	private bool _IsNodeAndAllChildrenSelected(string namingContext)
	{
		if (m_namingContexts == null)
		{
			return false;
		}
		foreach (DirectoryServiceNamingContext namingContext2 in m_namingContexts)
		{
			if (!DoesListContain(namingContext2.ContainersIncluded, namingContext))
			{
				continue;
			}
			foreach (string item in namingContext2.ContainersExcluded)
			{
				if (item.Contains(namingContext))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private bool IsNodeInExcludedContainers(string namingContext, string container)
	{
		if (m_namingContexts == null)
		{
			return false;
		}
		foreach (DirectoryServiceNamingContext namingContext2 in m_namingContexts)
		{
			if (!namingContext2.DistinguishedName.Equals(namingContext))
			{
				continue;
			}
			foreach (string item in namingContext2.ContainersExcluded)
			{
				if (item.Contains(container))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private bool _IsNodeIsParentOfSelectedNamingContexts(string namingContext, string container)
	{
		if (m_namingContexts == null)
		{
			return false;
		}
		foreach (DirectoryServiceNamingContext namingContext2 in m_namingContexts)
		{
			if (!namingContext2.DistinguishedName.Equals(namingContext))
			{
				continue;
			}
			if (DoesListContain(namingContext2.ContainersIncluded, container))
			{
				return true;
			}
			foreach (string item in namingContext2.ContainersIncluded)
			{
				if (item.ToUpper(CultureInfo.CurrentCulture).Contains(container.ToUpper(CultureInfo.CurrentCulture)))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void _ProcessUIException(UIException uie, PageLevelError errorControl)
	{
		switch (uie.ErrorCode)
		{
		case 3:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3653);
			break;
		case 0:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3652) + SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "dn");
			break;
		case 4:
			Server_FieldValidator.IsValid = false;
			Server_FieldValidator.ErrorMessage = uie.Message;
			strPageLevelErrorText = uie.Message;
			break;
		case 5:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3651);
			break;
		case 2:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3655);
			break;
		case 6:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3659);
			break;
		case 8:
			Server_FieldValidator.IsValid = false;
			Server_FieldValidator.ErrorMessageLocId = (LocStringId)3657;
			strPageLevelErrorText = uie.Message;
			break;
		case 9:
			Server_FieldValidator.IsValid = false;
			Server_FieldValidator.ErrorMessageLocId = (LocStringId)3658;
			strPageLevelErrorText = uie.Message;
			break;
		case 13:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3665);
			break;
		case 14:
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3662);
			break;
		}
		if (16 != uie.ErrorCode && strPageLevelErrorText.Length == 0)
		{
			strPageLevelErrorText = StringResourceManager.GetString((LocStringId)3562);
		}
		errorControl.ErrorText = strPageLevelErrorText;
	}

	internal static string _jsConfirmSave()
	{
		StringBuilder stringBuilder = new StringBuilder(1024);
		stringBuilder.Append("\r\n                <script language=\"javascript\">\r\n                \r\n                //\r\n                // If there is warning message,pop up confirmation dialog with that message\r\n                // When user click OK, it will submit page with page OK click.\r\n                // Otherwise stay in the page.\r\n                //\r\n                wrnMsg = document.all.item('WrnMsg');\r\n                \r\n                if (null != wrnMsg && wrnMsg.value.length > 0)\r\n                {\r\n                    if (confirm(wrnMsg.value))\r\n                    {\r\n                        document.all.item('Bypass').value = 'Yes';\r\n                        document.all.item('btnOK').click();\r\n                    }\r\n                }\r\n\r\n                </script>\r\n                ");
		return stringBuilder.ToString();
	}
}
