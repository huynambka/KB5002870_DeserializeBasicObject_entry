using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F66 RID: 3942
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class IisWebServiceApplicationPoolSection : UserControl
	{
		// Token: 0x170030D2 RID: 12498
		// (get) Token: 0x0600A041 RID: 41025 RVA: 0x00412335 File Offset: 0x00410535
		// (set) Token: 0x0600A042 RID: 41026 RVA: 0x0041233D File Offset: 0x0041053D
		[TemplateInstance(TemplateInstance.Single)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		public ITemplate Template_Title
		{
			get
			{
				return this._Template_Title;
			}
			set
			{
				this._Template_Title = value;
			}
		}

		// Token: 0x170030D3 RID: 12499
		// (get) Token: 0x0600A043 RID: 41027 RVA: 0x00412346 File Offset: 0x00410546
		// (set) Token: 0x0600A044 RID: 41028 RVA: 0x0041234E File Offset: 0x0041054E
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(UserControl))]
		[TemplateInstance(TemplateInstance.Single)]
		public ITemplate Template_Description
		{
			get
			{
				return this._Template_Description;
			}
			set
			{
				this._Template_Description = value;
			}
		}

		// Token: 0x0600A045 RID: 41029 RVA: 0x00412358 File Offset: 0x00410558
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (this.Template_Title != null)
			{
				this.PlaceHolderApplicationPoolSectionTitle.Controls.Clear();
				this.Template_Title.InstantiateIn(this.PlaceHolderApplicationPoolSectionTitle);
			}
			if (this.Template_Description != null)
			{
				this.PlaceHolderApplicationPoolSectionDescription.Controls.Clear();
				this.Template_Description.InstantiateIn(this.PlaceHolderApplicationPoolSectionDescription);
			}
		}

		// Token: 0x0600A046 RID: 41030 RVA: 0x004123C0 File Offset: 0x004105C0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!base.IsPostBack)
			{
				this.RadUseExistingAppPool.Attributes["onclick"] = "IisWebServiceApplicationPoolSection_CreateNewOptionChanged_" + this.ClientID + "(false)";
				this.RadCreateNewAppPool.Attributes["onclick"] = "IisWebServiceApplicationPoolSection_CreateNewOptionChanged_" + this.ClientID + "(true)";
				IisWebServiceApplicationPoolSection.PopulateApplicationPoolDropDownList(this._SelectedApplicationPoolName, this.DdlAppPoolIds);
				if (this._SelectedApplicationPoolName != null)
				{
					this.RadUseExistingAppPool.Checked = true;
					this.RadCreateNewAppPool.Checked = false;
				}
				else
				{
					this.RadUseExistingAppPool.Checked = false;
					this.RadCreateNewAppPool.Checked = true;
				}
			}
			this.SetControlsState();
			this.SetValidatorsState();
		}

		// Token: 0x0600A047 RID: 41031 RVA: 0x0041248C File Offset: 0x0041068C
		internal static void PopulateApplicationPoolDropDownList(string selectedApplicationPool, DropDownList applicationPoolIds)
		{
			if (applicationPoolIds == null)
			{
				throw new ArgumentNullException("applicationPoolIds");
			}
			SortedList<string, ListItem> sortedList = new SortedList<string, ListItem>(StringComparer.CurrentCultureIgnoreCase);
			SPIisWebServiceSettings @default = SPIisWebServiceSettings.Default;
			if (null != @default)
			{
				foreach (SPIisWebServiceApplicationPool spiisWebServiceApplicationPool in @default.ApplicationPools)
				{
					if (null != spiisWebServiceApplicationPool)
					{
						ListItem listItem = new ListItem(spiisWebServiceApplicationPool.Name, spiisWebServiceApplicationPool.Name);
						listItem.Selected = string.Equals(spiisWebServiceApplicationPool.Name, selectedApplicationPool, StringComparison.Ordinal);
						sortedList.Add(spiisWebServiceApplicationPool.Name, listItem);
					}
				}
			}
			applicationPoolIds.Items.Clear();
			foreach (ListItem listItem2 in sortedList.Values)
			{
				applicationPoolIds.Items.Add(listItem2);
			}
		}

		// Token: 0x0600A048 RID: 41032 RVA: 0x00412590 File Offset: 0x00410790
		protected internal void SetValidatorsState()
		{
			this.ReqValAppPoolIds.Enabled = this.RadUseExistingAppPool.Checked;
			this.ReqValAppPoolId.Enabled = !this.RadUseExistingAppPool.Checked;
			this.RegValAppPoolId.Enabled = !this.RadUseExistingAppPool.Checked;
		}

		// Token: 0x0600A049 RID: 41033 RVA: 0x004125E8 File Offset: 0x004107E8
		protected internal void SetControlsState()
		{
			this.DdlAppPoolIds.Enabled = this.RadUseExistingAppPool.Checked;
			this.RadCreateNewAppPool.Checked = !this.RadUseExistingAppPool.Checked;
			this.TxtAppPoolId.Enabled = !this.RadUseExistingAppPool.Checked;
			this.AccountPickerPlusLink.Enabled = !this.RadUseExistingAppPool.Checked;
		}

		// Token: 0x0600A04A RID: 41034 RVA: 0x00412656 File Offset: 0x00410856
		public void SetSelectedApplicationPool(SPIisWebServiceApplicationPool applicationPool)
		{
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			this._SelectedApplicationPoolName = applicationPool.Name;
		}

		// Token: 0x0600A04B RID: 41035 RVA: 0x00412678 File Offset: 0x00410878
		public SPIisWebServiceApplicationPool GetOrCreateApplicationPool()
		{
			if (null != this._ApplicationPool)
			{
				return this._ApplicationPool;
			}
			if (this.RadUseExistingAppPool.Checked)
			{
				this._ApplicationPool = SPIisWebServiceApplicationPool.GetInstance(SPFarm.Local, this.DdlAppPoolIds.SelectedValue);
			}
			else
			{
				NTAccount ntaccount = new NTAccount(this.AccountPickerPlusLink.Picker.ManagedAccount.Username);
				SPProcessAccount spprocessAccount = SPProcessAccount.LookupManagedAccount((SecurityIdentifier)ntaccount.Translate(typeof(SecurityIdentifier)));
				this._ApplicationPool = SPIisWebServiceApplicationPool.Create(SPFarm.Local, this.TxtAppPoolId.Text, spprocessAccount);
				this._ApplicationPool.Update();
			}
			return this._ApplicationPool;
		}

		// Token: 0x04005C15 RID: 23573
		protected internal InputFormRadioButton RadUseExistingAppPool;

		// Token: 0x04005C16 RID: 23574
		protected internal InputFormRadioButton RadCreateNewAppPool;

		// Token: 0x04005C17 RID: 23575
		protected internal DropDownList DdlAppPoolIds;

		// Token: 0x04005C18 RID: 23576
		protected TextBox TxtAppPoolId;

		// Token: 0x04005C19 RID: 23577
		protected DropDownList DdlAppPoolAccounts;

		// Token: 0x04005C1A RID: 23578
		protected AccountPickerAndLink AccountPickerPlusLink;

		// Token: 0x04005C1B RID: 23579
		protected RequiredFieldValidator ReqValAppPoolIds;

		// Token: 0x04005C1C RID: 23580
		protected RequiredFieldValidator ReqValAppPoolId;

		// Token: 0x04005C1D RID: 23581
		protected RegularExpressionValidator RegValAppPoolId;

		// Token: 0x04005C1E RID: 23582
		protected PlaceHolder PlaceHolderApplicationPoolSectionTitle;

		// Token: 0x04005C1F RID: 23583
		protected PlaceHolder PlaceHolderApplicationPoolSectionDescription;

		// Token: 0x04005C20 RID: 23584
		[Obsolete("This member has been deprecated.")]
		protected InputFormRadioButton RadPredefinedAppPoolAccount;

		// Token: 0x04005C21 RID: 23585
		[Obsolete("This member has been deprecated.")]
		protected InputFormRadioButton RadConfigurableAppPoolAccount;

		// Token: 0x04005C22 RID: 23586
		[Obsolete("This member has been deprecated.")]
		protected RequiredFieldValidator ReqValAppPoolAccounts;

		// Token: 0x04005C23 RID: 23587
		private SPIisWebServiceApplicationPool _ApplicationPool;

		// Token: 0x04005C24 RID: 23588
		private string _SelectedApplicationPoolName;

		// Token: 0x04005C25 RID: 23589
		private ITemplate _Template_Title;

		// Token: 0x04005C26 RID: 23590
		private ITemplate _Template_Description;
	}
}
