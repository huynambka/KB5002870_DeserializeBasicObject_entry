using System;
using System.ComponentModel;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F89 RID: 3977
	[Designer(typeof(UserControlContainerDesigner))]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class RegisterAccountControl : UserControl
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600A225 RID: 41509 RVA: 0x00419814 File Offset: 0x00417A14
		// (remove) Token: 0x0600A226 RID: 41510 RVA: 0x0041984C File Offset: 0x00417A4C
		public event AccountCreatedEventHandler AccountCreated;

		// Token: 0x0600A227 RID: 41511 RVA: 0x00419884 File Offset: 0x00417A84
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!base.IsPostBack)
			{
				this.txtPreExpiry.Text = 2.ToString();
				this.txtEmail.Text = "5";
				this.spChangeSchedule.Schedule = SPSchedule.FromString("monthly between 7 02:00:00 and 7 03:00:00");
				string value = SPRequestParameterUtility.GetValue<string>(base.Request, "Source");
				Uri uri;
				if (!string.IsNullOrEmpty(value))
				{
					uri = new Uri(value);
				}
				else
				{
					uri = base.Request.UrlReferrer;
				}
				if (null != uri)
				{
					this.ViewState["UrlReferrer"] = uri.ToString();
				}
			}
		}

		// Token: 0x1700317E RID: 12670
		// (get) Token: 0x0600A228 RID: 41512 RVA: 0x0041992C File Offset: 0x00417B2C
		internal string UrlReferrer
		{
			get
			{
				object obj = this.ViewState["UrlReferrer"];
				return obj as string;
			}
		}

		// Token: 0x0600A229 RID: 41513 RVA: 0x00419950 File Offset: 0x00417B50
		public void Validate()
		{
			bool @checked = this.cbEnable.Checked;
			this.reqvalPreExpiry.Enabled = @checked;
			this.reqvalEmail.Enabled = @checked && this.cbEmail.Checked;
			this.spChangeSchedule.Enabled = this.cbEnable.Checked;
		}

		// Token: 0x0600A22A RID: 41514 RVA: 0x004199A8 File Offset: 0x00417BA8
		private static bool IsValidUserLogon(string username, SecureString password)
		{
			bool flag;
			try
			{
				SPFarm.ValidateLogonAccount(ref username, password);
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600A22B RID: 41515 RVA: 0x004199D8 File Offset: 0x00417BD8
		protected void ValidateUserLogon(object sender, ServerValidateEventArgs e)
		{
			bool flag = true;
			string text = this.txtUserName.Text.Trim();
			int num = 0;
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					num = SPManagedAccount.GetUserAccountControl(text);
				}
			}
			catch (IdentityNotMappedException ex)
			{
				flag = false;
				string text2 = SPResource.GetString("UserCouldNotBeFound", new object[] { text }) + " " + ex.Message;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(text2);
			}
			catch (Exception ex2)
			{
				flag = false;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(ex2.Message);
			}
			if (!flag)
			{
				e.IsValid = flag;
				return;
			}
			if (SPServerRole.SingleServer != SPServer.LocalServerRole && SPUserUtility.IsLocalAccount(text))
			{
				e.IsValid = false;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("NoLocalAccountsForMultipleMachines", new object[] { text }));
				return;
			}
			if ((2L & (long)num) != 0L)
			{
				flag = false;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountDisabled", new object[] { text }));
			}
			else if ((8388608L & (long)num) != 0L)
			{
				flag = false;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("AccountPasswordExpired", new object[] { text }));
			}
			else if (!RegisterAccountControl.IsValidUserLogon(text, this.txtPassword.SecurePassword))
			{
				flag = false;
				this.ValUserLogon.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("PasswordIncorrect", new object[] { text }));
			}
			e.IsValid = flag;
		}

		// Token: 0x0600A22C RID: 41516 RVA: 0x00419BA0 File Offset: 0x00417DA0
		protected void BtnSubmit_Click(object sender, EventArgs args)
		{
			if (!this.Page.IsValid)
			{
				return;
			}
			string text = this.txtUserName.Text.Trim();
			SPFarm local = SPFarm.Local;
			SPFarmManagedAccountCollection spfarmManagedAccountCollection = new SPFarmManagedAccountCollection(local);
			try
			{
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					bool flag;
					SPManagedAccount spmanagedAccount = spfarmManagedAccountCollection.FindOrCreateAccount(text, out flag);
					if (flag)
					{
						throw new InvalidOperationException(SPResource.GetString("AccountAlreadyRegistered", new object[] { text }));
					}
					spmanagedAccount.SetPassword(this.txtPassword.SecurePassword);
					if (this.cbEnable.Checked)
					{
						spmanagedAccount.AutomaticChange = true;
						spmanagedAccount.DaysBeforeExpiryToChange = int.Parse(this.txtPreExpiry.Text.Trim());
						spmanagedAccount.Update();
						spmanagedAccount.ChangeSchedule = this.spChangeSchedule.Schedule;
					}
					if (this.cbEmail.Checked)
					{
						spmanagedAccount.EnableEmailBeforePasswordChange = true;
						spmanagedAccount.DaysBeforeChangeToEmail = int.Parse(this.txtEmail.Text.Trim());
					}
					spmanagedAccount.Update();
				}
			}
			catch
			{
				throw;
			}
			if (this.AccountCreated != null)
			{
				this.AccountCreated();
			}
		}

		// Token: 0x04005D25 RID: 23845
		protected TextBox txtUserName;

		// Token: 0x04005D26 RID: 23846
		protected PasswordTextBox txtPassword;

		// Token: 0x04005D27 RID: 23847
		protected TextBox txtPreExpiry;

		// Token: 0x04005D28 RID: 23848
		protected TextBox txtEmail;

		// Token: 0x04005D29 RID: 23849
		protected RequiredFieldValidator reqvalPreExpiry;

		// Token: 0x04005D2A RID: 23850
		protected RequiredFieldValidator reqvalEmail;

		// Token: 0x04005D2B RID: 23851
		protected InputFormCustomValidator ValUserLogon;

		// Token: 0x04005D2C RID: 23852
		protected CheckBox cbEnable;

		// Token: 0x04005D2D RID: 23853
		protected CheckBox cbEmail;

		// Token: 0x04005D2E RID: 23854
		protected SchedulePicker spChangeSchedule;

		// Token: 0x04005D2F RID: 23855
		protected Button BtnSubmit;
	}
}
