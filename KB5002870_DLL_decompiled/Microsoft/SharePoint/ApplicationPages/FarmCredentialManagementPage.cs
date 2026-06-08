using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationPages;

public class FarmCredentialManagementPage : OperationsPage
{
	protected DropDownList ddlServicesAppPoolsEtc;

	protected InputFormCustomValidator selectionValidator;

	protected TextBox tbFarmComponents;

	protected ManagedAccountPicker mapAccountPicker;

	protected override bool AccessibleBySharePointAdminGroup => false;

	private SPPersistedObject GetSelectedServiceAppPoolEtc()
	{
		DropDownList dropDownList = ddlServicesAppPoolsEtc;
		SPPersistedObject val = null;
		try
		{
			if (dropDownList.SelectedItem == null || dropDownList.SelectedIndex <= 0)
			{
				return null;
			}
			return SPConfigurationDatabase.Local.GetObject(new Guid(dropDownList.SelectedItem.Value));
		}
		catch
		{
			return null;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			DropDownList dropDownList = ddlServicesAppPoolsEtc;
			dropDownList.Items.Clear();
			ListItem listItem = new ListItem(SPHttpUtility.NoEncode(GetResource("farmcredmgmt_credmgmt_selectone")), SPHttpUtility.NoEncode((object)Guid.Empty));
			listItem.Selected = true;
			dropDownList.Items.Add(listItem);
			SortedList sortedList = new SortedList();
			AddObjectToList(GetResource("farmcredmgmt_credmgmt_comp_farm"), (SPPersistedObject)(object)SPFarm.Local, sortedList);
			PopulateServicesAppPoolsEtc(sortedList);
			PopulateWindowsServices();
			PopulateWebServices();
			PopulateIisWebServices();
			HandleLocalAccounts();
		}
	}

	protected void ServicesAppPoolsEtcSelectionChanged(object sender, EventArgs args)
	{
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between I4 and Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		HandleLocalAccounts();
		tbFarmComponents.Text = "";
		SPPersistedObject selectedServiceAppPoolEtc = GetSelectedServiceAppPoolEtc();
		if ((SPPersistedObject)null == selectedServiceAppPoolEtc)
		{
			return;
		}
		SPFarm val = (SPFarm)(object)((selectedServiceAppPoolEtc is SPFarm) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
		{
			SPTimerService timerService = val.TimerService;
			PopulateAccount(((SPWindowsService)timerService).ProcessIdentity);
			tbFarmComponents.Text = ddlServicesAppPoolsEtc.SelectedItem.Text;
			return;
		}
		SPWindowsService val2 = (SPWindowsService)(object)((selectedServiceAppPoolEtc is SPWindowsService) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val2)
		{
			PopulateAccount(val2.ProcessIdentity);
			tbFarmComponents.Text += ddlServicesAppPoolsEtc.SelectedItem.Text;
			return;
		}
		SPApplicationPool val3 = (SPApplicationPool)(object)((selectedServiceAppPoolEtc is SPApplicationPool) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val3)
		{
			PopulateAccount((SPProcessIdentity)(object)val3);
			tbFarmComponents.Text += ddlServicesAppPoolsEtc.SelectedItem.Text;
			return;
		}
		SPIisWebServiceApplicationPool val4 = (SPIisWebServiceApplicationPool)(object)((selectedServiceAppPoolEtc is SPIisWebServiceApplicationPool) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val4)
		{
			IdentityType currentIdentityType = val4.CurrentIdentityType;
			string username = "";
			if (3 == (int)currentIdentityType)
			{
				username = val4.ManagedAccount.Username;
			}
			PopulateAccount(currentIdentityType, username);
			ShowAffectedComponents(val4);
			return;
		}
		throw new SPDeletedConcurrencyException();
	}

	private void ShowAffectedComponents(SPIisWebServiceApplicationPool iisAppPool)
	{
		SPPersistedDependencyCollection<SPIisWebServiceApplication> val = new SPPersistedDependencyCollection<SPIisWebServiceApplication>((SPPersistedObject)(object)iisAppPool);
		ArrayList arrayList = new ArrayList(((SPPersistedObjectCollection<SPIisWebServiceApplication>)(object)val).Count);
		foreach (SPIisWebServiceApplication item in (SPPersistedObjectCollection<SPIisWebServiceApplication>)(object)val)
		{
			arrayList.Add(Utility.BidiConcat(((SPPersistedObject)item).DisplayName, " (" + ((SPPersistedObject)item).TypeName + ") "));
		}
		arrayList.Sort(new CaseInsensitiveComparer(SPGlobalAdmin.ServerCulture));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < arrayList.Count; i++)
		{
			stringBuilder.Append(arrayList[i]);
			stringBuilder.Append("\n");
		}
		tbFarmComponents.Text = stringBuilder.ToString();
	}

	public bool ShouldPopUpKerberosWarning()
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		SPApplicationPool val = null;
		SPWebService val2 = null;
		SPProcessIdentity val3 = null;
		try
		{
			SPPersistedObject selectedServiceAppPoolEtc = GetSelectedServiceAppPoolEtc();
			val = (SPApplicationPool)(object)((selectedServiceAppPoolEtc is SPApplicationPool) ? selectedServiceAppPoolEtc : null);
			if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
			{
				return false;
			}
			SPPersistedObject parent = ((SPPersistedObject)val).Parent;
			val2 = (SPWebService)(object)((parent is SPWebService) ? parent : null);
			val3 = (SPProcessIdentity)(object)val;
			if (!("NetworkService" != ((ListControl)(object)mapAccountPicker).SelectedValue) || !("LocalService" != ((ListControl)(object)mapAccountPicker).SelectedValue) || !("LocalSystem" != ((ListControl)(object)mapAccountPicker).SelectedValue) || !(val3.Username != ((ListControl)(object)mapAccountPicker).SelectedValue))
			{
				return false;
			}
			if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null && (SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				foreach (SPWebApplication item in (SPPersistedObjectCollection<SPWebApplication>)(object)val2.WebApplications)
				{
					if (!(((SPPersistedObject)item.ApplicationPool).Id == ((SPPersistedObject)val).Id))
					{
						continue;
					}
					foreach (SPUrlZone key in item.IisSettings.Keys)
					{
						if (item.IisSettings[key].AuthenticationMode == AuthenticationMode.Windows && !item.IisSettings[key].DisableKerberos)
						{
							return true;
						}
					}
				}
			}
		}
		catch
		{
		}
		return false;
	}

	public bool NeedIisReset()
	{
		return GetSelectedServiceAppPoolEtc() is SPApplicationPool;
	}

	protected void IsValidSelection(object sender, ServerValidateEventArgs e)
	{
		bool flag = ddlServicesAppPoolsEtc.SelectedItem != null && ddlServicesAppPoolsEtc.SelectedIndex > 0;
		if (flag)
		{
			((BaseValidator)(object)selectionValidator).ErrorMessage = null;
		}
		else
		{
			((BaseValidator)(object)selectionValidator).ErrorMessage = SPHttpUtility.HtmlEncode(GetResource("farmcredmgmt_credmgmt_badselection"));
		}
		if (e != null)
		{
			e.IsValid = flag;
		}
	}

	protected void BtnSubmit_Click(object sender, EventArgs args)
	{
		if (base.IsValid)
		{
			ProcessSubmit();
			RedirectToOperationsPage();
		}
	}

	protected void ProcessSubmit()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		SPPersistedObject selectedServiceAppPoolEtc = GetSelectedServiceAppPoolEtc();
		if (selectedServiceAppPoolEtc is SPFarm)
		{
			SubmitFarmAccount();
			return;
		}
		SPIisWebServiceApplicationPool val = (SPIisWebServiceApplicationPool)(object)((selectedServiceAppPoolEtc is SPIisWebServiceApplicationPool) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val)
		{
			SubmitIisWebServiceApplicationPool(val);
			return;
		}
		SPWindowsService val2 = (SPWindowsService)(object)((selectedServiceAppPoolEtc is SPWindowsService) ? selectedServiceAppPoolEtc : null);
		if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null && val2 is SPDistributedCacheService)
		{
			throw new SPException(GetResource("farmcredmgmt_credmgmt_opnotsupported"));
		}
		SubmitProcessIdentity(selectedServiceAppPoolEtc);
	}

	private void SubmitFarmAccount()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		IdentityType val;
		switch (((ListControl)(object)mapAccountPicker).SelectedValue)
		{
		case "NetworkService":
			val = (IdentityType)2;
			break;
		case "LocalService":
			val = (IdentityType)1;
			break;
		default:
			val = (IdentityType)3;
			text = ((ListControl)(object)mapAccountPicker).SelectedValue;
			break;
		}
		SPCredentialDeployment.UpdateFarmUser(val, text, false);
	}

	private void SubmitProcessIdentity(SPPersistedObject objSelected)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		SPProcessIdentity val = null;
		SPWindowsService val2 = (SPWindowsService)(object)((objSelected is SPWindowsService) ? objSelected : null);
		if ((SPPersistedObject)null != (SPPersistedObject)(object)val2)
		{
			val = val2.ProcessIdentity;
		}
		else
		{
			SPApplicationPool val3 = (SPApplicationPool)(object)((objSelected is SPApplicationPool) ? objSelected : null);
			if ((SPPersistedObject)(object)val3 == (SPPersistedObject)null)
			{
				throw new SPDeletedConcurrencyException();
			}
			val = (SPProcessIdentity)(object)val3;
		}
		switch (((ListControl)(object)mapAccountPicker).SelectedValue)
		{
		case "NetworkService":
			val.CurrentIdentityType = (IdentityType)2;
			break;
		case "LocalService":
			val.CurrentIdentityType = (IdentityType)1;
			break;
		case "LocalSystem":
			val.CurrentIdentityType = (IdentityType)0;
			break;
		default:
			val.CurrentIdentityType = (IdentityType)3;
			val.Username = ((ListControl)(object)mapAccountPicker).SelectedValue;
			break;
		}
		((SPPersistedObject)val).Update();
		val.Deploy();
	}

	private void SubmitIisWebServiceApplicationPool(SPIisWebServiceApplicationPool iisAppPool)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		switch (((ListControl)(object)mapAccountPicker).SelectedValue)
		{
		case "NetworkService":
			iisAppPool.ProcessAccount = SPProcessAccount.NetworkService;
			break;
		case "LocalService":
			iisAppPool.ProcessAccount = SPProcessAccount.LocalService;
			break;
		case "LocalSystem":
			iisAppPool.ProcessAccount = SPProcessAccount.LocalSystem;
			break;
		default:
			iisAppPool.ProcessAccount = new SPProcessAccount(mapAccountPicker.ManagedAccount);
			break;
		}
		((SPPersistedObject)iisAppPool).Update();
		iisAppPool.BeginProvision((SPIisWebServiceApplicationPoolProvisioningOptions)1);
	}

	private void PopulateWindowsServices()
	{
		SortedList sortedList = new SortedList(new CaseInsensitiveComparer(SPGlobalAdmin.ServerCulture));
		SPServiceCollection services = SPFarm.Local.Services;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)services)
		{
			SPWindowsService val = (SPWindowsService)(object)((item is SPWindowsService) ? item : null);
			if (!((SPPersistedObject)(object)val == (SPPersistedObject)null) && !(val is SPDatabaseService) && val.ProcessIdentity.IsCredentialUpdateEnabled && val.ProcessIdentity.IsCredentialDeploymentEnabled)
			{
				AddObjectToList(AdminUtil.GetResource("farmcredmgmt_credmgmt_comp_winservice", ((SPPersistedObject)val).TypeName), (SPPersistedObject)(object)val, sortedList);
			}
		}
		PopulateServicesAppPoolsEtc(sortedList);
	}

	private void PopulateWebServices()
	{
		SortedList sortedList = new SortedList(new CaseInsensitiveComparer(SPGlobalAdmin.ServerCulture));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPServiceCollection services = SPFarm.Local.Services;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)services)
		{
			SPWebService val = (SPWebService)(object)((item is SPWebService) ? item : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				continue;
			}
			SPApplicationPoolCollection applicationPools = val.ApplicationPools;
			foreach (SPApplicationPool item2 in (SPPersistedObjectCollection<SPApplicationPool>)(object)applicationPools)
			{
				if (((SPProcessIdentity)item2).IsCredentialUpdateEnabled && ((SPProcessIdentity)item2).IsCredentialDeploymentEnabled && !dictionary.ContainsKey(((SPPersistedObject)item2).Name))
				{
					dictionary[((SPPersistedObject)item2).Name] = item2;
				}
			}
		}
		foreach (string key in dictionary.Keys)
		{
			string resource = AdminUtil.GetResource("farmcredmgmt_credmgmt_comp_webapppool", key);
			object obj = dictionary[key];
			AddObjectToList(resource, (SPPersistedObject)((obj is SPApplicationPool) ? obj : null), sortedList);
		}
		PopulateServicesAppPoolsEtc(sortedList);
	}

	private void PopulateIisWebServices()
	{
		SortedList sortedList = new SortedList(new CaseInsensitiveComparer(SPGlobalAdmin.ServerCulture));
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPServiceCollection services = SPFarm.Local.Services;
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)services)
		{
			SPIisWebService val = (SPIisWebService)(object)((item is SPIisWebService) ? item : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				continue;
			}
			SPServiceApplicationCollection applications = ((SPService)val).Applications;
			foreach (SPServiceApplication item2 in (SPPersistedObjectCollection<SPServiceApplication>)(object)applications)
			{
				SPIisWebServiceApplication val2 = (SPIisWebServiceApplication)(object)((item2 is SPIisWebServiceApplication) ? item2 : null);
				if (!((SPPersistedObject)null == (SPPersistedObject)(object)val2))
				{
					SPIisWebServiceApplicationPool applicationPool = val2.ApplicationPool;
					if (!((SPPersistedObject)null == (SPPersistedObject)(object)applicationPool) && !dictionary.ContainsKey(((SPPersistedObject)applicationPool).DisplayName))
					{
						dictionary[((SPPersistedObject)applicationPool).DisplayName] = applicationPool;
					}
				}
			}
		}
		foreach (string key in dictionary.Keys)
		{
			string resource = AdminUtil.GetResource("farmcredmgmt_credmgmt_comp_serviceapppool", key);
			object obj = dictionary[key];
			AddObjectToList(resource, (SPPersistedObject)((obj is SPIisWebServiceApplicationPool) ? obj : null), sortedList);
		}
		PopulateServicesAppPoolsEtc(sortedList);
	}

	private void AddObjectToList(string displayName, SPPersistedObject objectToAdd, SortedList list)
	{
		ListItem listItem = new ListItem((displayName.Length == 0) ? GetResource("farmcredmgmt_credmgmt_emptyname") : displayName, objectToAdd.Id.ToString());
		list.Add(listItem.Text + listItem.Value, listItem);
	}

	private void PopulateServicesAppPoolsEtc(SortedList itemsToAdd)
	{
		DropDownList dropDownList = ddlServicesAppPoolsEtc;
		for (int i = 0; i < itemsToAdd.Count; i++)
		{
			dropDownList.Items.Add((ListItem)itemsToAdd.GetByIndex(i));
		}
	}

	private void PopulateAccount(SPProcessIdentity pi)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between I4 and Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IdentityType currentIdentityType = pi.CurrentIdentityType;
		string username = "";
		if (3 == (int)currentIdentityType)
		{
			username = pi.Username;
		}
		PopulateAccount(currentIdentityType, username);
	}

	private void HandleLocalAccounts()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between I4 and Unknown
		if (3 == (int)SPServer.LocalServerRole)
		{
			ULS.SendTraceTag(7905483u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Topology, (ULSTraceLevel)10, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			return;
		}
		List<ListItem> list = new List<ListItem>();
		foreach (ListItem item in ((ListControl)(object)mapAccountPicker).Items)
		{
			if (item.Value == "NetworkService" || item.Value == "LocalService" || item.Value == "LocalSystem" || SPUserUtility.IsLocalAccount(item.Value))
			{
				list.Add(item);
			}
		}
		foreach (ListItem item2 in list)
		{
			((ListControl)(object)mapAccountPicker).Items.Remove(item2);
		}
	}

	private void PopulateAccount(IdentityType currentIdentityType, string username)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between I4 and Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected I4, but got Unknown
		if (0 < ((ListControl)(object)mapAccountPicker).Items.Count && ((ListControl)(object)mapAccountPicker).Items[0].Value == "LocalSystem")
		{
			((ListControl)(object)mapAccountPicker).Items.RemoveAt(0);
		}
		HandleLocalAccounts();
		bool flag = 3 == (int)SPServer.LocalServerRole;
		switch ((int)currentIdentityType)
		{
		case 2:
			PopulateAccount(!flag, SPResource.GetString("NetworkService", new object[0]), "NetworkService");
			break;
		case 1:
			PopulateAccount(!flag, SPResource.GetString("LocalService", new object[0]), "LocalService");
			break;
		case 0:
			PopulateAccount(needToAdd: true, SPResource.GetString("LocalSystem", new object[0]), "LocalSystem");
			break;
		default:
			PopulateAccount(!flag && SPUserUtility.IsLocalAccount(username), username, username);
			break;
		}
	}

	private void PopulateAccount(bool needToAdd, string displayName, string value)
	{
		if (needToAdd)
		{
			((ListControl)(object)mapAccountPicker).Items.Insert(0, new ListItem(displayName, value));
		}
		((ListControl)(object)mapAccountPicker).SelectedValue = value;
	}
}
