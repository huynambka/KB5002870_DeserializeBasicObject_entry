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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F65 RID: 3941
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class IdentityProviderSettingSection : UserControl
	{
		// Token: 0x170030D1 RID: 12497
		// (get) Token: 0x0600A036 RID: 41014 RVA: 0x00411BF8 File Offset: 0x0040FDF8
		// (set) Token: 0x0600A037 RID: 41015 RVA: 0x00411C0F File Offset: 0x0040FE0F
		protected string[] TrustedProviderNameArray
		{
			get
			{
				return this.ViewState["ProviderNames"] as string[];
			}
			set
			{
				this.ViewState["ProviderNames"] = value;
			}
		}

		// Token: 0x0600A038 RID: 41016 RVA: 0x00411C22 File Offset: 0x0040FE22
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.hasInitialized)
			{
				this.InitializeTrustedProviderGridView(null);
			}
			this.SetValidatorsState();
		}

		// Token: 0x0600A039 RID: 41017 RVA: 0x00411C40 File Offset: 0x0040FE40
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

		// Token: 0x0600A03A RID: 41018 RVA: 0x00411C78 File Offset: 0x0040FE78
		protected void MembershipProviderValidate(object sender, ServerValidateEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.IsValid = true;
			try
			{
				SPIisSettings.ValidateProviderName(this.TxtMembershipProviderName.Text.Trim());
			}
			catch (ArgumentException)
			{
				args.IsValid = false;
			}
		}

		// Token: 0x0600A03B RID: 41019 RVA: 0x00411CCC File Offset: 0x0040FECC
		protected void CustomValidatorChkTrustedProvider(object sender, ServerValidateEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (this.ChkTrustedProvider.Checked && string.IsNullOrEmpty(this.SelectedProviderIndex.Value))
			{
				args.IsValid = false;
				return;
			}
			args.IsValid = true;
		}

		// Token: 0x0600A03C RID: 41020 RVA: 0x00411D0C File Offset: 0x0040FF0C
		internal void InitializeIdentityProviderSettings(SPIisSettings iisSettings)
		{
			if (iisSettings == null)
			{
				throw new ArgumentNullException("iisSettings");
			}
			HashSet<string> hashSet = new HashSet<string>();
			bool flag = false;
			foreach (SPAuthenticationProvider spauthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
			{
				SPWindowsAuthenticationProvider spwindowsAuthenticationProvider = spauthenticationProvider as SPWindowsAuthenticationProvider;
				if (spwindowsAuthenticationProvider != null)
				{
					flag = true;
					this.ChkBasicAuthentication.Checked = spwindowsAuthenticationProvider.UseBasicAuthentication;
					this.ChkIntegratedAuthentication.Checked = spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication;
					if (spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication)
					{
						if (spwindowsAuthenticationProvider.DisableKerberos)
						{
							this.DdlAuthenticationType.SelectedValue = "ntlm";
						}
						else
						{
							this.DdlAuthenticationType.SelectedValue = "negotiate";
						}
					}
				}
				else
				{
					SPFormsAuthenticationProvider spformsAuthenticationProvider = spauthenticationProvider as SPFormsAuthenticationProvider;
					if (spformsAuthenticationProvider != null)
					{
						this.ChkAspMembershipAuth.Checked = true;
						this.TxtMembershipProviderName.Text = spformsAuthenticationProvider.MembershipProvider;
						this.TxtRoleManagerName.Text = spformsAuthenticationProvider.RoleProvider;
					}
					else
					{
						SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = spauthenticationProvider as SPTrustedAuthenticationProvider;
						if (sptrustedAuthenticationProvider != null)
						{
							this.ChkTrustedProvider.Checked = true;
							hashSet.Add(sptrustedAuthenticationProvider.LoginProviderName);
						}
					}
				}
			}
			this.ChkWindowsAuth.Checked = flag;
			if (!flag)
			{
				this.ChkIntegratedAuthentication.Checked = false;
			}
			this.InitializeTrustedProviderGridView(hashSet);
			this.hasInitialized = true;
			if (hashSet.Count > 0)
			{
				string[] array = new string[hashSet.Count];
				hashSet.CopyTo(array);
				this.TrustedProviderNameArray = array;
			}
			Uri claimsAuthenticationRedirectionUrl = iisSettings.ClaimsAuthenticationRedirectionUrl;
			if (claimsAuthenticationRedirectionUrl != null)
			{
				this.RadUseCustomUrl.Checked = true;
				this.TxtCustomUrl.Text = claimsAuthenticationRedirectionUrl.ToString();
				return;
			}
			this.RadUseDefaultSignInUrl.Checked = true;
		}

		// Token: 0x0600A03D RID: 41021 RVA: 0x00411EC8 File Offset: 0x004100C8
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
					foreach (string text in trustedLoginProviderNames)
					{
						list.Add(text);
					}
					if (list.Count > 0)
					{
						list.Sort(StringComparer.CurrentCulture);
						int num = 0;
						string text2 = string.Empty;
						bool flag2 = false;
						foreach (string text3 in list)
						{
							DataRow dataRow = dataTable.NewRow();
							dataRow["Name"] = text3;
							dataRow["Index"] = num;
							if (flag && selectedProviderNames.Count > 0)
							{
								bool flag3 = selectedProviderNames.Contains(text3);
								dataRow["Selected"] = flag3;
								if (flag3)
								{
									if (flag2)
									{
										text2 = text2 + "," + num.ToString(CultureInfo.InvariantCulture);
									}
									else
									{
										text2 += num.ToString(CultureInfo.InvariantCulture);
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
							this.SelectedProviderIndex.Value = text2;
						}
					}
				}
			}
			this.TrustedProviderNameArray = new string[list.Count];
			list.CopyTo(this.TrustedProviderNameArray);
			DataView dataView = new DataView(dataTable);
			dataView.Sort = "Name";
			dataView.ApplyDefaultSort = true;
			this.TrustedProviderGridView.DataSource = dataView;
			this.TrustedProviderGridView.DataBind();
			if (dataTable.Rows.Count == 0)
			{
				this.ChkTrustedProvider.Enabled = false;
			}
		}

		// Token: 0x0600A03E RID: 41022 RVA: 0x00412140 File Offset: 0x00410340
		protected internal void SetValidatorsState()
		{
			this.ReqValMembershipProviderName.Enabled = this.ChkAspMembershipAuth.Checked;
			this.CusValMembershipProviderName.Enabled = this.ChkAspMembershipAuth.Checked;
			this.ReqValCustomUrl.Enabled = this.RadUseCustomUrl.Checked;
			this.CustValCustomUrl.Enabled = this.RadUseCustomUrl.Checked;
		}

		// Token: 0x0600A03F RID: 41023 RVA: 0x004121A8 File Offset: 0x004103A8
		internal void ApplySettings(SPIisSettings iisSettings)
		{
			if (iisSettings == null)
			{
				throw new ArgumentNullException("iisSettings");
			}
			iisSettings.ClaimsAuthenticationEnabled = true;
			List<SPAuthenticationProvider> list = new List<SPAuthenticationProvider>();
			if (this.ChkWindowsAuth.Checked)
			{
				SPWindowsAuthenticationProvider spwindowsAuthenticationProvider = new SPWindowsAuthenticationProvider();
				spwindowsAuthenticationProvider.UseBasicAuthentication = this.ChkBasicAuthentication.Checked;
				spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication = this.ChkIntegratedAuthentication.Checked;
				if (spwindowsAuthenticationProvider.UseWindowsIntegratedAuthentication)
				{
					if (this.DdlAuthenticationType.SelectedValue.Equals("ntlm", StringComparison.OrdinalIgnoreCase))
					{
						spwindowsAuthenticationProvider.DisableKerberos = true;
					}
					else
					{
						spwindowsAuthenticationProvider.DisableKerberos = false;
					}
				}
				list.Add(spwindowsAuthenticationProvider);
			}
			if (this.ChkAspMembershipAuth.Checked)
			{
				SPFormsAuthenticationProvider spformsAuthenticationProvider = new SPFormsAuthenticationProvider(this.TxtMembershipProviderName.Text.Trim(), this.TxtRoleManagerName.Text.Trim());
				list.Add(spformsAuthenticationProvider);
			}
			if (this.ChkTrustedProvider.Checked && !string.IsNullOrEmpty(this.SelectedProviderIndex.Value))
			{
				string[] array = this.SelectedProviderIndex.Value.Split(new char[] { ',' });
				if (array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						string text = this.TrustedProviderNameArray[int.Parse(array[i], CultureInfo.InvariantCulture)];
						SPTrustedAuthenticationProvider sptrustedAuthenticationProvider = new SPTrustedAuthenticationProvider(text);
						list.Add(sptrustedAuthenticationProvider);
					}
				}
			}
			iisSettings.ReplaceClaimsAuthenticationProviders(list);
			Uri uri = null;
			if (this.RadUseCustomUrl.Checked)
			{
				uri = new Uri(this.TxtCustomUrl.Text.Trim(), UriKind.Relative);
			}
			iisSettings.ClaimsAuthenticationRedirectionUrl = uri;
		}

		// Token: 0x04005BFA RID: 23546
		private const string providerNameColumn = "Name";

		// Token: 0x04005BFB RID: 23547
		private const string providerIndexColumn = "Index";

		// Token: 0x04005BFC RID: 23548
		private const string providerSelectedColumn = "Selected";

		// Token: 0x04005BFD RID: 23549
		private const string providerNameKey = "ProviderName";

		// Token: 0x04005BFE RID: 23550
		private const string ntlmType = "ntlm";

		// Token: 0x04005BFF RID: 23551
		private const string negotiateType = "negotiate";

		// Token: 0x04005C00 RID: 23552
		private const string providerNamesKey = "ProviderNames";

		// Token: 0x04005C01 RID: 23553
		protected internal InputFormCheckBox ChkWindowsAuth;

		// Token: 0x04005C02 RID: 23554
		protected internal InputFormCheckBox ChkAspMembershipAuth;

		// Token: 0x04005C03 RID: 23555
		protected internal InputFormCheckBox ChkTrustedProvider;

		// Token: 0x04005C04 RID: 23556
		protected internal DropDownList DdlAuthenticationType;

		// Token: 0x04005C05 RID: 23557
		protected internal InputFormCheckBox ChkIntegratedAuthentication;

		// Token: 0x04005C06 RID: 23558
		protected internal InputFormCheckBox ChkBasicAuthentication;

		// Token: 0x04005C07 RID: 23559
		protected TextBox TxtMembershipProviderName;

		// Token: 0x04005C08 RID: 23560
		protected TextBox TxtRoleManagerName;

		// Token: 0x04005C09 RID: 23561
		protected TextBox TxtCustomUrl;

		// Token: 0x04005C0A RID: 23562
		protected RequiredFieldValidator ReqValMembershipProviderName;

		// Token: 0x04005C0B RID: 23563
		protected internal SPGridView TrustedProviderGridView;

		// Token: 0x04005C0C RID: 23564
		protected internal RadioButton RadUseDefaultSignInUrl;

		// Token: 0x04005C0D RID: 23565
		protected internal RadioButton RadUseCustomUrl;

		// Token: 0x04005C0E RID: 23566
		protected internal RequiredFieldValidator ReqValCustomUrl;

		// Token: 0x04005C0F RID: 23567
		protected internal CustomValidator CustValCustomUrl;

		// Token: 0x04005C10 RID: 23568
		protected internal CustomValidator CustValTrustedIdentityProviderSelection;

		// Token: 0x04005C11 RID: 23569
		protected internal CustomValidator ReqChkAuthMethodSelection;

		// Token: 0x04005C12 RID: 23570
		protected internal CustomValidator CusValMembershipProviderName;

		// Token: 0x04005C13 RID: 23571
		protected HtmlInputHidden SelectedProviderIndex;

		// Token: 0x04005C14 RID: 23572
		private bool hasInitialized;
	}
}
