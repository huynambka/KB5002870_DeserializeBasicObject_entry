using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class TopologyAppSettings : SearchConfigWizardBase
{
	protected AccountPickerAndLink searchServiceCredentialAccountPicker;

	protected TextBox newSSANameTextBox;

	protected InputFormCustomValidator newSSANameValidator;

	protected EncodedLiteral existedSSANameLabel;

	protected CheckBox cloudSSACheckBox;

	protected IisWebServiceApplicationPoolSection searchAdminWebServiceApplicationPoolSection;

	protected IisWebServiceApplicationPoolSection searchMgrWebServiceApplicationPoolSection;

	protected string NewSSAName
	{
		get
		{
			if (SearchAdminUtils.IsNullOrEmptyString(newSSANameTextBox.Text))
			{
				return string.Empty;
			}
			return newSSANameTextBox.Text.Trim();
		}
		set
		{
			newSSANameTextBox.Text = value;
		}
	}

	protected string ExistedSSAName
	{
		get
		{
			return ((Literal)(object)existedSSANameLabel).Text;
		}
		set
		{
			((Literal)(object)existedSSANameLabel).Text = value;
		}
	}

	private string SearchServiceAccountUsername
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Invalid comparison between Unknown and I4
			string text = ((ListControl)(object)searchServiceCredentialAccountPicker.Picker).SelectedValue;
			if ((int)SearchAdminUtils.GetIdentityType(text) == 3)
			{
				text = searchServiceCredentialAccountPicker.Picker.ManagedAccount.Username;
			}
			return text;
		}
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected I4, but got Unknown
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Invalid comparison between Unknown and I4
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value");
			}
			ListItem listItem = null;
			IdentityType identityType = SearchAdminUtils.GetIdentityType(value);
			switch (identityType - 1)
			{
			case 0:
				if ((int)SPServer.Local.Role == 3)
				{
					ULS.SendTraceTag(7905477u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
					listItem = ((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.FindByValue(value);
					if (listItem == null)
					{
						string text2 = (string)HttpContext.GetGlobalResourceObject("spadmin", "multipages_apppool_credentials_account_LocalService");
						listItem = new ListItem(text2, value);
						((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.Insert(0, listItem);
					}
					break;
				}
				return;
			case 1:
				listItem = ((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.FindByValue(value);
				if (listItem == null)
				{
					string text = (string)HttpContext.GetGlobalResourceObject("spadmin", "multipages_apppool_credentials_account_NetworkService");
					listItem = new ListItem(text, value);
					((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.Insert(0, listItem);
				}
				break;
			}
			listItem = ((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.FindByValue(value);
			if (listItem == null)
			{
				string paramName = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchServiceAccount_NotFoundInManagedAccountPicker), new object[1] { value });
				throw new ArgumentOutOfRangeException(paramName);
			}
			int selectedIndex = ((ListControl)(object)searchServiceCredentialAccountPicker.Picker).Items.IndexOf(listItem);
			((ListControl)(object)searchServiceCredentialAccountPicker.Picker).SelectedIndex = selectedIndex;
		}
	}

	protected override void OnInit()
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (SearchAdminUtils.IsSPFSKU() && base.IsNewSSA)
		{
			throw new InvalidOperationException(StringResourceManager.GetString(LocStringId.TopologyAppSettings_Exception_SPFNotSupported));
		}
		base.OnInit();
		if (!base.IsPostBack)
		{
			InitializeControls();
		}
		if (BtnOkBottom != null)
		{
			BtnOkBottom.Visible = false;
		}
		if (BtnCancelBottom != null)
		{
			BtnCancelBottom.Visible = false;
		}
		((DialogMaster)Page.Master).OkButton.Click += BtnOk_Click;
		((Control)(object)searchMgrWebServiceApplicationPoolSection).Visible = true;
	}

	protected override void OnOkButtonClicked()
	{
		base.OnOkButtonClicked();
		PersistData();
		SetNextPageUrl("/_admin/search/TopologyConfigFinish.aspx");
	}

	protected override void OnGetPage()
	{
		base.OnGetPage();
		if (newSSANameTextBox.Visible)
		{
			newSSANameTextBox.Focus();
		}
		else if (searchServiceCredentialAccountPicker.Enabled)
		{
			((Control)(object)searchServiceCredentialAccountPicker).Focus();
		}
		else
		{
			((Control)(object)searchAdminWebServiceApplicationPoolSection).Focus();
		}
	}

	protected void ValidateNewSSAName(object sender, ServerValidateEventArgs e)
	{
		if (sender == null)
		{
			throw new ArgumentNullException("sender");
		}
		if (e == null)
		{
			throw new ArgumentNullException("e");
		}
		e.IsValid = true;
		if (!(base.CurrentSearchApplicationGuid == Guid.Empty))
		{
			return;
		}
		if (SearchAdminUtils.IsNullOrEmptyString(NewSSAName))
		{
			((BaseValidator)(object)newSSANameValidator).ErrorMessage = StringResourceManager.GetString(LocStringId.SearchConfigWizard_NewSSAName_Empty_Error);
			e.IsValid = false;
			return;
		}
		((BaseValidator)(object)newSSANameValidator).ErrorMessage = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.SearchConfigWizard_NewSSAName_Duplication_Error), new object[1] { NewSSAName });
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			SearchServiceApplication searchServiceApplication = item as SearchServiceApplication;
			if ((SPPersistedObject)(object)searchServiceApplication != (SPPersistedObject)null && string.Equals(((SPPersistedObject)searchServiceApplication).Name, NewSSAName, StringComparison.OrdinalIgnoreCase))
			{
				e.IsValid = false;
			}
		}
	}

	private void InitializeControls()
	{
		if (base.CurrentSearchApplicationGuid != Guid.Empty)
		{
			if ((SPPersistedObject)(object)base.CurrentSearchApplication == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("CurrentSearchApplication");
			}
			((Literal)(object)pageTitle).Text = StringResourceManager.GetString(LocStringId.TopologyAppSettings_EditMode_Title);
			SearchAdminWebServiceApplication application = SearchAdminWebService.GetApplication(base.CurrentSearchApplication);
			SPIisWebServiceApplicationPool val = null;
			if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
			{
				val = ((SPIisWebServiceApplication)application).ApplicationPool;
			}
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				searchAdminWebServiceApplicationPoolSection.SetSelectedApplicationPool(val);
			}
			if ((SPPersistedObject)(object)((SPIisWebServiceApplication)base.CurrentSearchApplication).ApplicationPool != (SPPersistedObject)null)
			{
				searchMgrWebServiceApplicationPoolSection.SetSelectedApplicationPool(((SPIisWebServiceApplication)base.CurrentSearchApplication).ApplicationPool);
			}
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			throw new ArgumentNullException("web");
		}
		bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
		try
		{
			if (!allowUnsafeUpdates)
			{
				contextWeb.AllowUnsafeUpdates = true;
			}
			newSSANameTextBox.Visible = base.IsNewSSA;
			((Control)(object)existedSSANameLabel).Visible = !base.IsNewSSA;
			if (base.IsNewSSA)
			{
				NewSSAName = SearchAdminUtils.SuggestNewSSAName();
			}
			else
			{
				ExistedSSAName = ((SPPersistedObject)base.CurrentSearchApplication).Name;
				cloudSSACheckBox.Checked = base.CurrentSearchApplication.CloudIndex;
				cloudSSACheckBox.Enabled = false;
			}
			SearchServiceAccountUsername = SearchConfigWizard.CurrentSearchAccountUsername;
			if ((SPPersistedObject)(object)SearchService.Local == (SPPersistedObject)null)
			{
				throw new ArgumentNullException("SearchService.Local");
			}
			if (((SPService)SearchService.Local).Applications == null)
			{
				throw new ArgumentNullException("SearchService.Local.Applications");
			}
			bool isEmpty = ((SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Local.SearchApplications).IsEmpty;
			searchServiceCredentialAccountPicker.Enabled = isEmpty;
		}
		finally
		{
			if (!allowUnsafeUpdates)
			{
				contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
	}

	private void PersistData()
	{
		if (!base.IsValid)
		{
			return;
		}
		SPIisWebServiceApplicationPool searchAdminApplicationPool = searchAdminWebServiceApplicationPoolSection.GetOrCreateApplicationPool();
		if ((SPPersistedObject)(object)searchAdminApplicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchAdminApplicationPool");
		}
		SPIisWebServiceApplicationPool mgrApplicationPool = null;
		mgrApplicationPool = searchMgrWebServiceApplicationPoolSection.GetOrCreateApplicationPool();
		if ((SPPersistedObject)(object)mgrApplicationPool == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("mgrApplicationPool");
		}
		base.CurrentSearchConfigWizard.UpdateIgnoreSPUpdatedConcurrencyException("TopologyAppSettings.PersistData", delegate
		{
			if (base.IsNewSSA)
			{
				base.CurrentSearchConfigWizard.NewSSAName = NewSSAName;
				base.CurrentSearchConfigWizard.NewSSACloudIndex = cloudSSACheckBox.Checked;
				if (searchServiceCredentialAccountPicker.Enabled && SearchConfigWizard.CurrentSearchAccountUsername != SearchServiceAccountUsername)
				{
					base.CurrentSearchConfigWizard.OSearchAccountUsername = SearchServiceAccountUsername;
				}
				base.CurrentSearchConfigWizard.ActionType = SearchConfigWizardActionType.CreateNewSSA;
			}
			else
			{
				base.CurrentSearchConfigWizard.ActionType = SearchConfigWizardActionType.UpdateProperty;
			}
			if (SearchAdminUtils.IsMOSSEnterpriseSKU() && base.IsNewSSA)
			{
				base.CurrentSearchConfigWizard.SSAType = SearchConfigWizardSSAType.Default;
			}
			if (base.IsNewSSA || (SPPersistedObject)(object)((SPIisWebServiceApplication)base.CurrentSearchApplication).ApplicationPool == (SPPersistedObject)null || ((SPIisWebServiceApplication)base.CurrentSearchApplication).ApplicationPool.Name != mgrApplicationPool.Name)
			{
				base.CurrentSearchConfigWizard.SearchManagerWebServiceApplicationPool = mgrApplicationPool;
			}
			SPIisWebServiceApplicationPool val = null;
			if (!base.IsNewSSA)
			{
				SearchAdminWebServiceApplication application = SearchAdminWebService.GetApplication(base.CurrentSearchApplication);
				if ((SPPersistedObject)(object)application != (SPPersistedObject)null)
				{
					val = ((SPIisWebServiceApplication)application).ApplicationPool;
				}
			}
			if (base.IsNewSSA || (SPPersistedObject)(object)val == (SPPersistedObject)null || val.Name != searchAdminApplicationPool.Name)
			{
				base.CurrentSearchConfigWizard.SearchAdminWebServiceApplicationPool = searchAdminApplicationPool;
			}
		});
	}
}
