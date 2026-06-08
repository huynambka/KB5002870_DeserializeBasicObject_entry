using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IisWebServiceApplicationPoolSection : UserControl
{
	protected internal InputFormRadioButton RadUseExistingAppPool;

	protected internal InputFormRadioButton RadCreateNewAppPool;

	protected internal DropDownList DdlAppPoolIds;

	protected TextBox TxtAppPoolId;

	protected DropDownList DdlAppPoolAccounts;

	protected AccountPickerAndLink AccountPickerPlusLink;

	protected RequiredFieldValidator ReqValAppPoolIds;

	protected RequiredFieldValidator ReqValAppPoolId;

	protected RegularExpressionValidator RegValAppPoolId;

	protected PlaceHolder PlaceHolderApplicationPoolSectionTitle;

	protected PlaceHolder PlaceHolderApplicationPoolSectionDescription;

	[Obsolete("This member has been deprecated.")]
	protected InputFormRadioButton RadPredefinedAppPoolAccount;

	[Obsolete("This member has been deprecated.")]
	protected InputFormRadioButton RadConfigurableAppPoolAccount;

	[Obsolete("This member has been deprecated.")]
	protected RequiredFieldValidator ReqValAppPoolAccounts;

	private SPIisWebServiceApplicationPool _ApplicationPool;

	private string _SelectedApplicationPoolName;

	private ITemplate _Template_Title;

	private ITemplate _Template_Description;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Title
	{
		get
		{
			return _Template_Title;
		}
		set
		{
			_Template_Title = value;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(UserControl))]
	[TemplateInstance(TemplateInstance.Single)]
	public ITemplate Template_Description
	{
		get
		{
			return _Template_Description;
		}
		set
		{
			_Template_Description = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Template_Title != null)
		{
			PlaceHolderApplicationPoolSectionTitle.Controls.Clear();
			Template_Title.InstantiateIn(PlaceHolderApplicationPoolSectionTitle);
		}
		if (Template_Description != null)
		{
			PlaceHolderApplicationPoolSectionDescription.Controls.Clear();
			Template_Description.InstantiateIn(PlaceHolderApplicationPoolSectionDescription);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			RadUseExistingAppPool.Attributes["onclick"] = "IisWebServiceApplicationPoolSection_CreateNewOptionChanged_" + ClientID + "(false)";
			RadCreateNewAppPool.Attributes["onclick"] = "IisWebServiceApplicationPoolSection_CreateNewOptionChanged_" + ClientID + "(true)";
			PopulateApplicationPoolDropDownList(_SelectedApplicationPoolName, DdlAppPoolIds);
			if (_SelectedApplicationPoolName != null)
			{
				RadUseExistingAppPool.Checked = true;
				RadCreateNewAppPool.Checked = false;
			}
			else
			{
				RadUseExistingAppPool.Checked = false;
				RadCreateNewAppPool.Checked = true;
			}
		}
		SetControlsState();
		SetValidatorsState();
	}

	internal static void PopulateApplicationPoolDropDownList(string selectedApplicationPool, DropDownList applicationPoolIds)
	{
		if (applicationPoolIds == null)
		{
			throw new ArgumentNullException("applicationPoolIds");
		}
		SortedList<string, ListItem> sortedList = new SortedList<string, ListItem>(StringComparer.CurrentCultureIgnoreCase);
		SPIisWebServiceSettings sPIisWebServiceSettings = SPIisWebServiceSettings.Default;
		if (null != sPIisWebServiceSettings)
		{
			foreach (SPIisWebServiceApplicationPool applicationPool in sPIisWebServiceSettings.ApplicationPools)
			{
				if (null != applicationPool)
				{
					ListItem listItem = new ListItem(applicationPool.Name, applicationPool.Name);
					listItem.Selected = string.Equals(applicationPool.Name, selectedApplicationPool, StringComparison.Ordinal);
					sortedList.Add(applicationPool.Name, listItem);
				}
			}
		}
		applicationPoolIds.Items.Clear();
		foreach (ListItem value in sortedList.Values)
		{
			applicationPoolIds.Items.Add(value);
		}
	}

	protected internal void SetValidatorsState()
	{
		ReqValAppPoolIds.Enabled = RadUseExistingAppPool.Checked;
		ReqValAppPoolId.Enabled = !RadUseExistingAppPool.Checked;
		RegValAppPoolId.Enabled = !RadUseExistingAppPool.Checked;
	}

	protected internal void SetControlsState()
	{
		DdlAppPoolIds.Enabled = RadUseExistingAppPool.Checked;
		RadCreateNewAppPool.Checked = !RadUseExistingAppPool.Checked;
		TxtAppPoolId.Enabled = !RadUseExistingAppPool.Checked;
		AccountPickerPlusLink.Enabled = !RadUseExistingAppPool.Checked;
	}

	public void SetSelectedApplicationPool(SPIisWebServiceApplicationPool applicationPool)
	{
		if (null == applicationPool)
		{
			throw new ArgumentNullException("applicationPool");
		}
		_SelectedApplicationPoolName = applicationPool.Name;
	}

	public SPIisWebServiceApplicationPool GetOrCreateApplicationPool()
	{
		if (null != _ApplicationPool)
		{
			return _ApplicationPool;
		}
		if (RadUseExistingAppPool.Checked)
		{
			_ApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.Local, DdlAppPoolIds.SelectedValue);
		}
		else
		{
			SPProcessAccount sPProcessAccount = null;
			NTAccount nTAccount = new NTAccount(AccountPickerPlusLink.Picker.ManagedAccount.Username);
			sPProcessAccount = SPProcessAccount.LookupManagedAccount((SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier)));
			_ApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.Local, TxtAppPoolId.Text, sPProcessAccount);
			_ApplicationPool.Update();
		}
		return _ApplicationPool;
	}
}
