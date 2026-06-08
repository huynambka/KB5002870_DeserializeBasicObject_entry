using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IdentityProviderSettingSection : UserControl
{
	private const string providerNameColumn = "Name";

	private const string providerIndexColumn = "Index";

	private const string providerSelectedColumn = "Selected";

	private const string providerNameKey = "ProviderName";

	private const string ntlmType = "ntlm";

	private const string negotiateType = "negotiate";

	private const string providerNamesKey = "ProviderNames";

	protected internal InputFormCheckBox ChkWindowsAuth;

	protected internal InputFormCheckBox ChkAspMembershipAuth;

	protected internal InputFormCheckBox ChkTrustedProvider;

	protected internal DropDownList DdlAuthenticationType;

	protected internal InputFormCheckBox ChkIntegratedAuthentication;

	protected internal InputFormCheckBox ChkBasicAuthentication;

	protected TextBox TxtMembershipProviderName;

	protected TextBox TxtRoleManagerName;

	protected TextBox TxtCustomUrl;

	protected RequiredFieldValidator ReqValMembershipProviderName;

	protected internal SPGridView TrustedProviderGridView;

	protected internal RadioButton RadUseDefaultSignInUrl;

	protected internal RadioButton RadUseCustomUrl;

	protected internal RequiredFieldValidator ReqValCustomUrl;

	protected internal CustomValidator CustValCustomUrl;

	protected internal CustomValidator CustValTrustedIdentityProviderSelection;

	protected internal CustomValidator ReqChkAuthMethodSelection;

	protected internal CustomValidator CusValMembershipProviderName;

	protected HtmlInputHidden SelectedProviderIndex;

	private bool hasInitialized;

	protected string[] TrustedProviderNameArray
	{
		get
		{
			return ViewState["ProviderNames"] as string[];
		}
		set
		{
			ViewState["ProviderNames"] = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!hasInitialized)
		{
			InitializeTrustedProviderGridView(null);
		}
		SetValidatorsState();
	}

	protected void CustomValidatorCustomUrl(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (string.IsNullOrEmpty(args.Value))
		{
			args.IsValid = false;
		}
		args.IsValid = SPUrlUtility.IsUrlRelative(args.Value);
	}

	protected void MembershipProviderValidate(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		args.IsValid = true;
		try
		{
			SPIisSettings.ValidateProviderName(TxtMembershipProviderName.Text.Trim());
		}
		catch (ArgumentException)
		{
			args.IsValid = false;
		}
	}

	protected void CustomValidatorChkTrustedProvider(object sender, ServerValidateEventArgs args)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		if (ChkTrustedProvider.Checked && string.IsNullOrEmpty(SelectedProviderIndex.Value))
		{
			args.IsValid = false;
		}
		else
		{
			args.IsValid = true;
		}
	}

	internal void InitializeIdentityProviderSettings(SPIisSettings iisSettings)
	{
		if (iisSettings == null)
		{
			throw new ArgumentNullException("iisSettings");
		}
		HashSet<string> hashSet = new HashSet<string>();
		bool flag = false;
		foreach (SPAuthenticationProvider claimsAuthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
		{
			if (claimsAuthenticationProvider is SPWindowsAuthenticationProvider sPWindowsAuthenticationProvider)
			{
				flag = true;
				ChkBasicAuthentication.Checked = sPWindowsAuthenticationProvider.UseBasicAuthentication;
				ChkIntegratedAuthentication.Checked = sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication;
				if (sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication)
				{
					if (sPWindowsAuthenticationProvider.DisableKerberos)
					{
						DdlAuthenticationType.SelectedValue = "ntlm";
					}
					else
					{
						DdlAuthenticationType.SelectedValue = "negotiate";
					}
				}
			}
			else if (claimsAuthenticationProvider is SPFormsAuthenticationProvider sPFormsAuthenticationProvider)
			{
				ChkAspMembershipAuth.Checked = true;
				TxtMembershipProviderName.Text = sPFormsAuthenticationProvider.MembershipProvider;
				TxtRoleManagerName.Text = sPFormsAuthenticationProvider.RoleProvider;
			}
			else if (claimsAuthenticationProvider is SPTrustedAuthenticationProvider sPTrustedAuthenticationProvider)
			{
				ChkTrustedProvider.Checked = true;
				hashSet.Add(sPTrustedAuthenticationProvider.LoginProviderName);
			}
		}
		ChkWindowsAuth.Checked = flag;
		if (!flag)
		{
			ChkIntegratedAuthentication.Checked = false;
		}
		InitializeTrustedProviderGridView(hashSet);
		hasInitialized = true;
		if (hashSet.Count > 0)
		{
			string[] array = new string[hashSet.Count];
			hashSet.CopyTo(array);
			TrustedProviderNameArray = array;
		}
		Uri claimsAuthenticationRedirectionUrl = iisSettings.ClaimsAuthenticationRedirectionUrl;
		if (claimsAuthenticationRedirectionUrl != null)
		{
			RadUseCustomUrl.Checked = true;
			TxtCustomUrl.Text = claimsAuthenticationRedirectionUrl.ToString();
		}
		else
		{
			RadUseDefaultSignInUrl.Checked = true;
		}
	}

	internal void InitializeTrustedProviderGridView(HashSet<string> selectedProviderNames)
	{
		bool flag = selectedProviderNames != null;
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", typeof(string));
		dataTable.Columns.Add("Index", typeof(int));
		dataTable.Columns.Add("Selected", typeof(bool));
		SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
		List<string> list = new List<string>();
		if (null != local)
		{
			IEnumerable<string> trustedLoginProviderNames = local.TrustedLoginProviderNames;
			if (trustedLoginProviderNames != null)
			{
				foreach (string item in trustedLoginProviderNames)
				{
					list.Add(item);
				}
				if (list.Count > 0)
				{
					list.Sort(StringComparer.CurrentCulture);
					int num = 0;
					string text = string.Empty;
					bool flag2 = false;
					bool flag3 = false;
					foreach (string item2 in list)
					{
						DataRow dataRow = dataTable.NewRow();
						dataRow["Name"] = item2;
						dataRow["Index"] = num;
						if (flag && selectedProviderNames.Count > 0)
						{
							flag3 = selectedProviderNames.Contains(item2);
							dataRow["Selected"] = flag3;
							if (flag3)
							{
								if (flag2)
								{
									text = text + "," + num.ToString(CultureInfo.InvariantCulture);
								}
								else
								{
									text += num.ToString(CultureInfo.InvariantCulture);
									flag2 = true;
								}
							}
						}
						else
						{
							dataRow["Selected"] = false;
						}
						num++;
						dataTable.Rows.Add(dataRow);
					}
					if (flag)
					{
						SelectedProviderIndex.Value = text;
					}
				}
			}
		}
		TrustedProviderNameArray = new string[list.Count];
		list.CopyTo(TrustedProviderNameArray);
		DataView dataView = new DataView(dataTable);
		dataView.Sort = "Name";
		dataView.ApplyDefaultSort = true;
		TrustedProviderGridView.DataSource = dataView;
		TrustedProviderGridView.DataBind();
		if (dataTable.Rows.Count == 0)
		{
			ChkTrustedProvider.Enabled = false;
		}
	}

	protected internal void SetValidatorsState()
	{
		ReqValMembershipProviderName.Enabled = ChkAspMembershipAuth.Checked;
		CusValMembershipProviderName.Enabled = ChkAspMembershipAuth.Checked;
		ReqValCustomUrl.Enabled = RadUseCustomUrl.Checked;
		CustValCustomUrl.Enabled = RadUseCustomUrl.Checked;
	}

	internal void ApplySettings(SPIisSettings iisSettings)
	{
		if (iisSettings == null)
		{
			throw new ArgumentNullException("iisSettings");
		}
		iisSettings.ClaimsAuthenticationEnabled = true;
		List<SPAuthenticationProvider> list = new List<SPAuthenticationProvider>();
		if (ChkWindowsAuth.Checked)
		{
			SPWindowsAuthenticationProvider sPWindowsAuthenticationProvider = new SPWindowsAuthenticationProvider();
			sPWindowsAuthenticationProvider.UseBasicAuthentication = ChkBasicAuthentication.Checked;
			sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication = ChkIntegratedAuthentication.Checked;
			if (sPWindowsAuthenticationProvider.UseWindowsIntegratedAuthentication)
			{
				if (DdlAuthenticationType.SelectedValue.Equals("ntlm", StringComparison.OrdinalIgnoreCase))
				{
					sPWindowsAuthenticationProvider.DisableKerberos = true;
				}
				else
				{
					sPWindowsAuthenticationProvider.DisableKerberos = false;
				}
			}
			list.Add(sPWindowsAuthenticationProvider);
		}
		if (ChkAspMembershipAuth.Checked)
		{
			SPFormsAuthenticationProvider item = new SPFormsAuthenticationProvider(TxtMembershipProviderName.Text.Trim(), TxtRoleManagerName.Text.Trim());
			list.Add(item);
		}
		if (ChkTrustedProvider.Checked && !string.IsNullOrEmpty(SelectedProviderIndex.Value))
		{
			string[] array = SelectedProviderIndex.Value.Split(',');
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length; i++)
				{
					string providerName = TrustedProviderNameArray[int.Parse(array[i], CultureInfo.InvariantCulture)];
					SPTrustedAuthenticationProvider item2 = new SPTrustedAuthenticationProvider(providerName);
					list.Add(item2);
				}
			}
		}
		iisSettings.ReplaceClaimsAuthenticationProviders(list);
		Uri claimsAuthenticationRedirectionUrl = null;
		if (RadUseCustomUrl.Checked)
		{
			claimsAuthenticationRedirectionUrl = new Uri(TxtCustomUrl.Text.Trim(), UriKind.Relative);
		}
		iisSettings.ClaimsAuthenticationRedirectionUrl = claimsAuthenticationRedirectionUrl;
	}
}
