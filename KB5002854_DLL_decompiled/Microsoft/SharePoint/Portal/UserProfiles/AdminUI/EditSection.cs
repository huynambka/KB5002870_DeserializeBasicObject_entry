using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Portal.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.UserProfiles.AdminUI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditSection : ProfileAdminPage
{
	internal const string QueryString_PropName = "Name";

	private const string c_PropertyDisplayNamesHiddenFieldId = "PropDisplayNamesXml";

	private const string csReferrer = "Referrer";

	protected InputForm InputForm1;

	protected InputFormTextBox txtboxName;

	protected InputFormTextBox txtboxDisplayName;

	protected InputFormRequiredFieldValidator Name_RequiredFieldValidator;

	protected InputFormRequiredFieldValidator DisplayName_RequiredFieldValidator;

	protected InputFormRadioButtonList rbtnDefault;

	protected InputFormButtonAtBottom btnOK;

	protected InputFormButtonAtBottom btnCancel;

	protected InputFormButton btnDisplayNames;

	protected PageLevelError PageLevelError1;

	protected InputFormSectionHelpText SelectSubtypeSectionHelpText;

	protected CheckBoxList subTypesList;

	private UserProfileConfigManager m_upcm;

	private ProfilePropertyManager m_propManager;

	private CoreProperty m_Section;

	private bool m_fIsConfigObjectsLoaded;

	private ProfileType m_propProfileType;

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

	private ICollection SubtypeCollection
	{
		get
		{
			if (m_propProfileType == ProfileType.Organization)
			{
				return m_orgSubtypeCollection;
			}
			return m_userSubtypeCollection;
		}
	}

	public EditSection()
	{
		m_fIsConfigObjectsLoaded = false;
		m_Section = null;
		m_upcm = null;
		m_propManager = null;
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
		btnOK.Click += ButtonOK_Click;
		btnCancel.Click += ButtonCancel_Click;
		Name_RequiredFieldValidator.ErrorMessageLocId = (LocStringId)3735;
		DisplayName_RequiredFieldValidator.ErrorMessageLocId = (LocStringId)3865;
		string text = "\r\nfunction EditLanguageTextHandleReturnVal(dialogResult, retval) {\r\n\tvar formField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDisplayNamesXml") + "');\r\n    if (retval && retval != '')\r\n    {\r\n\t    formField.value = retval;\r\n    }\r\n}\r\nfunction EditLanguageText(mode) {\r\n    var formField = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode("PropDisplayNamesXml") + "');\r\n    var txbDisplayName = document.getElementById('" + SPHttpUtility.EcmaScriptStringLiteralEncode(txtboxDisplayName.ClientID) + "');\r\n\r\n    var args = new Array();\r\n    args[0] = formField.value;\r\n    args[1] = txbDisplayName.value;\r\n\r\n    var qry = window.location.search;\r\n    if (qry == null || qry == '' || qry.substring(0,1) != '?')\r\n        qry = '?';\r\n    qry += '&Mode=' + mode;\r\n\r\n    currentMode = mode;\r\n    EnsureScriptFunc('sp.ui.dialog.js', 'SP.UI.ModalDialog', function () {\r\n                    var features = {width:680, height:600};\r\n                    SP.UI.ModalDialog.commonModalDialogOpen('EditPropertyNames.aspx' + qry, features, EditLanguageTextHandleReturnVal, args);\r\n     });\r\n}";
		btnDisplayNames.UseSubmitBehavior = false;
		btnDisplayNames.OnClientClick = "EditLanguageText(0);return false;";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "__PropDisplayNamesScript__", text);
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "PropDisplayNamesXml", SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDisplayNamesXml", (SPRequestParameterSource)1));
	}

	protected override void OnLoad(EventArgs e)
	{
		try
		{
			m_propProfileType = ProfileType.User;
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
			if (value == "Organization")
			{
				m_propProfileType = ProfileType.Organization;
			}
			if (!((Control)(object)this).Page.IsPostBack)
			{
				if (string.IsNullOrEmpty(m_strReferrer))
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
				string value2 = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name");
				if (value2 != null && value2.Trim().Length > 0)
				{
					_LoadSection(value2.Trim());
				}
				else
				{
					_InitNewSection();
				}
				if (m_fIsNew)
				{
					if (m_propProfileType == ProfileType.Organization)
					{
						PageTitle1.LocId = (LocStringId)3838;
						PageHeader1.LocId = (LocStringId)3838;
						InputForm1.DescriptionLocId = (LocStringId)3857;
					}
					else
					{
						PageTitle1.LocId = (LocStringId)3837;
						PageHeader1.LocId = (LocStringId)3837;
						InputForm1.DescriptionLocId = (LocStringId)3856;
					}
				}
				else
				{
					txtboxName.Enabled = false;
					InputForm1.DescriptionLocId = (LocStringId)3858;
					if (m_propProfileType == ProfileType.Organization)
					{
						PageTitle1.LocId = (LocStringId)3855;
						PageHeader1.LocId = (LocStringId)3855;
					}
					else
					{
						PageTitle1.LocId = (LocStringId)3854;
						PageHeader1.LocId = (LocStringId)3854;
					}
				}
				if (m_propProfileType == ProfileType.Organization)
				{
					SelectSubtypeSectionHelpText.TextLocId = (LocStringId)3863;
				}
				else
				{
					SelectSubtypeSectionHelpText.TextLocId = (LocStringId)3862;
				}
				rbtnDefault.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3868), true.ToString()));
				rbtnDefault.Items.Add(new ListItem(StringResourceManager.GetString((LocStringId)3869), false.ToString()));
				rbtnDefault.Visible = false;
				_FillSubtypesCheckBoxList();
				_FillForm();
			}
		}
		catch (Exception ex)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3561;
			ULS.SendTraceTag(929593651u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditSection.OnLoad(): {0}.", ex);
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void _FillSubtypesCheckBoxList()
	{
		subTypesList.Items.Clear();
		if (m_userSubtypeCollection == null || m_orgSubtypeCollection == null)
		{
			_FillSubtypeCollections();
		}
		ICollection subtypeCollection = SubtypeCollection;
		foreach (ProfileSubtype item in subtypeCollection)
		{
			ListItem listItem = new ListItem(item.DisplayName, item.Name.ToString(CultureInfo.InvariantCulture));
			listItem.Selected = false;
			if (!m_fIsNew)
			{
				if (item.Properties.GetSectionById(m_Section.PropertyID) != null)
				{
					listItem.Selected = true;
				}
			}
			else if (subTypesList.Items.Count == 0)
			{
				listItem.Selected = true;
			}
			subTypesList.Items.Add(listItem);
		}
	}

	private void ButtonOK_Click(object sender, EventArgs e)
	{
		try
		{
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
					_CommitNewSection();
				}
				else
				{
					_CommitUpdatedSection();
				}
				_Redirect();
			}
			else
			{
				PageLevelError1.ErrorTextLocId = (LocStringId)3562;
			}
		}
		catch (DuplicateEntryException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3866;
		}
		catch (UnauthorizedAccessException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3572;
		}
		catch (InvalidValueException)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)3829;
		}
		catch (Exception ex4)
		{
			PageLevelError1.ErrorTextLocId = (LocStringId)(m_fIsNew ? 3870 : 3871);
			ULS.SendTraceTag(929593652u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "EditSection.ButtonOK_Click(): {0}.", ex4);
		}
	}

	private void ButtonCancel_Click(object sender, EventArgs e)
	{
		_Redirect();
	}

	private void _LoadConfigObjects()
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		using (DS.getRevertedSecurityContextIfUnderWebContext())
		{
			m_upcm = new UserProfileConfigManager(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
			m_propManager = m_upcm.ProfilePropertyManager;
			m_fIsConfigObjectsLoaded = true;
		}
	}

	private void _LoadSection(string strName)
	{
		m_fIsNew = false;
		if (!m_fIsConfigObjectsLoaded)
		{
			_LoadConfigObjects();
		}
		m_Section = m_propManager.GetCoreProperties().GetSectionByName(strName);
		if (m_Section == null)
		{
			_InitNewSection();
			PageLevelError1.ErrorTextLocId = (LocStringId)3824;
		}
	}

	private void _InitNewSection()
	{
		m_fIsNew = true;
		if (!m_fIsConfigObjectsLoaded)
		{
			_LoadConfigObjects();
		}
		CorePropertyManager coreProperties = m_propManager.GetCoreProperties();
		m_Section = coreProperties.Create(isSection: true);
	}

	private void _FillForm()
	{
		if (m_Section != null)
		{
			txtboxName.Text = Microsoft.Office.Server.WebControls.UserProfileHelper.AdminUIGlobal.GetString(m_Section.Name, fHttpEncode: false);
			txtboxDisplayName.Text = m_Section.DisplayName;
			rbtnDefault.SelectedIndex = ((!m_Section.IsExpanded) ? 1 : 0);
		}
	}

	private void _CommitNewSection()
	{
		if (!m_fIsConfigObjectsLoaded)
		{
			_LoadConfigObjects();
		}
		CorePropertyManager coreProperties = m_propManager.GetCoreProperties();
		CoreProperty section = coreProperties.Create(isSection: true);
		ProfileTypeProperty profileTypeProperty = m_propManager.GetProfileTypeProperties(m_propProfileType).Create(section);
		_LoadValueFromForm(ref section);
		coreProperties.Add(section);
		m_propManager.GetProfileTypeProperties(m_propProfileType).Add(profileTypeProperty);
		_MakeTypeChangesToSection(section, profileTypeProperty);
	}

	private void _CommitUpdatedSection()
	{
		if (!m_fIsConfigObjectsLoaded)
		{
			_LoadConfigObjects();
		}
		CoreProperty section = m_propManager.GetCoreProperties().GetSectionByName(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "Name"));
		ProfileTypeProperty sectionById = m_propManager.GetProfileTypeProperties(m_propProfileType).GetSectionById(section.PropertyID);
		_LoadValueFromForm(ref section);
		_MakeTypeChangesToSection(section, sectionById);
		section.Commit();
	}

	private void _LoadValueFromForm(ref CoreProperty section)
	{
		if (m_fIsNew)
		{
			section.Name = txtboxName.Text;
		}
		section.DisplayName = txtboxDisplayName.Text;
		string text = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "PropDisplayNamesXml", (SPRequestParameterSource)1);
		if (text != null && text.Equals("undefined", StringComparison.OrdinalIgnoreCase))
		{
			text = null;
		}
		if (!string.IsNullOrEmpty(text))
		{
			Dictionary<int, string> dictionary = LocalizedStringManager.DeserializeLocalizedStrings(text);
			section.DisplayNameLocalized.ClearAllButDefaultLanguage();
			foreach (int key in dictionary.Keys)
			{
				section.DisplayNameLocalized[key] = dictionary[key];
			}
		}
		section.DisplayName = txtboxDisplayName.Text;
	}

	private void _MakeTypeChangesToSection(CoreProperty section, ProfileTypeProperty sectionTypeProperty)
	{
		UserProfileApplicationProxy currentApplicationProxy = ProfileAdminPage.CurrentApplicationProxy;
		ProfileSubtypeManager profileSubtypeManager = ProfileSubtypeManager.Get(currentApplicationProxy, ProfileAdminPage.CurrentPartitionId);
		if (profileSubtypeManager == null)
		{
			return;
		}
		IList<ProfileSubtype> list = new List<ProfileSubtype>();
		for (int i = 0; i < subTypesList.Items.Count; i = checked(i + 1))
		{
			ProfileSubtype profileSubtype = profileSubtypeManager.GetProfileSubtype(subTypesList.Items[i].Value);
			if (profileSubtype == null)
			{
				continue;
			}
			bool flag = profileSubtype.Properties.GetSectionByName(section.Name) != null;
			if (subTypesList.Items[i].Selected)
			{
				if (flag)
				{
					continue;
				}
				ProfileSubtypePropertyManager profileSubtypeProperties = m_propManager.GetProfileSubtypeProperties(profileSubtype.Name);
				if (profileSubtypeProperties != null)
				{
					ProfileSubtypeProperty profileSubtypeProperty = profileSubtypeProperties.Create(sectionTypeProperty);
					if (profileSubtypeProperty != null)
					{
						profileSubtype.Properties.Add(profileSubtypeProperty);
					}
				}
			}
			else if (flag)
			{
				list.Add(profileSubtype);
			}
		}
		foreach (ProfileSubtype item in list)
		{
			item.Properties.RemoveSectionByName(section.Name);
		}
	}

	private void _Redirect()
	{
		string text = "";
		if (m_strReferrer == null || m_strReferrer.Length == 0)
		{
			string value = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ApplicationID");
			text = Microsoft.SharePoint.Portal.WebControls.UserProfileHelper.AdminUIGlobal.GetPageUrl("MgrProperty.aspx") + "?FocusOn=" + SPHttpUtility.UrlKeyValueEncode(ManageProfileProperty.GeneratePropCtlID(txtboxName.Text, fIsSection: true)) + "&" + SPHttpUtility.UrlKeyValueEncode("ApplicationID", value);
		}
		else
		{
			text = m_strReferrer;
		}
		SPUtility.Redirect(text, (SPRedirectFlags)64, HttpContext.Current);
	}
}
