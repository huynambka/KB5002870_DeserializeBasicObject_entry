using System;
using System.Collections;
using System.Collections.Generic;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public class ApplicationPoolSection : UserControl
{
	protected internal InputFormRadioButton RadUseExistingAppPool;

	protected internal InputFormRadioButton RadCreateNewAppPool;

	protected internal DropDownList DdlAppPoolIds;

	protected TextBox TxtAppPoolId;

	protected AccountPickerAndLink AccountPickerPlusLink;

	protected RequiredFieldValidator ReqValAppPoolIds;

	protected RequiredFieldValidator ReqValAppPoolId;

	protected RegularExpressionValidator RegValAppPoolId;

	protected PlaceHolder PlaceHolderApplicationPoolSectionTitle;

	protected PlaceHolder PlaceHolderApplicationPoolSectionDescription;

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

	public bool CreateNewAppPool => !((CheckBox)(object)RadUseExistingAppPool).Checked;

	public SPProcessAccount ProcessAccount
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected O, but got Unknown
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Expected O, but got Unknown
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			if ((int)IdentityType == 3)
			{
				if (CreateNewAppPool)
				{
					return new SPProcessAccount(AccountPickerPlusLink.Picker.ManagedAccount);
				}
				SPIisApplicationPool val = new SPIisApplicationPool(Name);
				try
				{
					return new SPProcessAccount(UserName, val.Password);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			SecurityIdentifier securityIdentifier = SPProcessIdentity.IdentityTypeToWellKnownSecurityIdentifier(IdentityType);
			return new SPProcessAccount(securityIdentifier, (SecureString)null);
		}
	}

	public IdentityType IdentityType
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (CreateNewAppPool)
			{
				return (IdentityType)3;
			}
			SPIisApplicationPool val = new SPIisApplicationPool(Name);
			try
			{
				return val.CurrentIdentityType;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	public string Name
	{
		get
		{
			if (CreateNewAppPool)
			{
				return TxtAppPoolId.Text.Trim();
			}
			return DdlAppPoolIds.SelectedItem.Value;
		}
	}

	public string UserName
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if (CreateNewAppPool)
			{
				if ((int)IdentityType == 3)
				{
					return ((ListControl)(object)AccountPickerPlusLink.Picker).SelectedValue;
				}
				return null;
			}
			SPIisApplicationPool val = new SPIisApplicationPool(Name);
			try
			{
				return val.Username;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	[Obsolete("Use the ProcessAccount property instead.")]
	public SecureString Password
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Invalid comparison between Unknown and I4
			if (CreateNewAppPool)
			{
				if ((int)IdentityType == 3)
				{
					throw new NotSupportedException(SPResource.GetString("AccessDenied", new object[0]));
				}
				return null;
			}
			SPIisApplicationPool val = new SPIisApplicationPool(Name);
			try
			{
				return val.Password;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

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

	protected override void OnLoad(EventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			PopulateApplicationPoolDropDownList(new SPGlobalAdmin(), string.Empty, DdlAppPoolIds);
		}
		SetControlsState();
		SetValidatorsState();
	}

	internal static void PopulateApplicationPoolDropDownList(SPGlobalAdmin globalAdmin, string strSelectedAppPool, DropDownList ddlAppPoolIds)
	{
		SortedList sortedList = new SortedList(new CaseInsensitiveComparer(SPGlobalAdmin.ServerCulture));
		IDictionary applicationPools = globalAdmin.ApplicationPools;
		List<string> list = new List<string>();
		foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services)
		{
			SPIisWebService val = (SPIisWebService)(object)((item is SPIisWebService) ? item : null);
			if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
			{
				continue;
			}
			SPIisWebServiceSettings settings = val.Settings;
			if (!((SPPersistedObject)(object)settings != (SPPersistedObject)null))
			{
				continue;
			}
			if (!list.Contains(settings.IisRootApplicationPoolName))
			{
				list.Add(settings.IisRootApplicationPoolName);
			}
			foreach (SPIisWebServiceApplicationPool item2 in (SPPersistedObjectCollection<SPIisWebServiceApplicationPool>)(object)settings.ApplicationPools)
			{
				if ((SPPersistedObject)(object)item2 != (SPPersistedObject)null && !list.Contains(item2.IisObjectName))
				{
					list.Add(item2.IisObjectName);
				}
			}
		}
		IDictionaryEnumerator enumerator3 = applicationPools.GetEnumerator();
		while (enumerator3.MoveNext())
		{
			if (!SPUtility.StsCompareStrings(enumerator3.Key.ToString(), ((SPPersistedObject)((SPWebApplication)SPAdministrationWebApplication.Local).ApplicationPool).Name) && !list.Contains(enumerator3.Key.ToString()))
			{
				ListItem listItem = new ListItem(SPHttpUtility.NoEncode(enumerator3.Key.ToString() + " (" + enumerator3.Value.ToString() + ")"), SPHttpUtility.NoEncode(enumerator3.Key));
				listItem.Selected = strSelectedAppPool == enumerator3.Key.ToString();
				sortedList.Add(enumerator3.Key.ToString(), listItem);
			}
		}
		ddlAppPoolIds.Items.Clear();
		for (int i = 0; i < sortedList.Count; i++)
		{
			ddlAppPoolIds.Items.Add((ListItem)sortedList.GetByIndex(i));
		}
	}

	protected internal void SetValidatorsState()
	{
		ReqValAppPoolIds.Enabled = ((CheckBox)(object)RadUseExistingAppPool).Checked;
		ReqValAppPoolId.Enabled = !((CheckBox)(object)RadUseExistingAppPool).Checked;
		RegValAppPoolId.Enabled = !((CheckBox)(object)RadUseExistingAppPool).Checked;
	}

	protected internal void SetControlsState()
	{
		DdlAppPoolIds.Enabled = ((CheckBox)(object)RadUseExistingAppPool).Checked;
		((CheckBox)(object)RadCreateNewAppPool).Checked = !((CheckBox)(object)RadUseExistingAppPool).Checked;
		TxtAppPoolId.Enabled = !((CheckBox)(object)RadUseExistingAppPool).Checked;
		AccountPickerPlusLink.Enabled = !((CheckBox)(object)RadUseExistingAppPool).Checked;
	}

	internal void InitializeApplicationPoolName(string applicationPoolName)
	{
		TxtAppPoolId.Text = SPHttpUtility.NoEncode(applicationPoolName);
	}
}
