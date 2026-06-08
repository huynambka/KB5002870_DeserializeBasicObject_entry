using System;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Search.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F5F RID: 3935
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class ContentDatabaseSection : UserControl
	{
		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06009FBB RID: 40891 RVA: 0x0040EFA8 File Offset: 0x0040D1A8
		// (remove) Token: 0x06009FBC RID: 40892 RVA: 0x0040EFE0 File Offset: 0x0040D1E0
		public event ServerValidateEventHandler DatabaseSubmitted;

		// Token: 0x170030A5 RID: 12453
		// (get) Token: 0x06009FBD RID: 40893 RVA: 0x0040F015 File Offset: 0x0040D215
		// (set) Token: 0x06009FBE RID: 40894 RVA: 0x0040F022 File Offset: 0x0040D222
		public string Title
		{
			get
			{
				return this.ContentDatabaseFormSection.Title;
			}
			set
			{
				this.ContentDatabaseFormSection.Title = value;
			}
		}

		// Token: 0x170030A6 RID: 12454
		// (get) Token: 0x06009FBF RID: 40895 RVA: 0x0040F030 File Offset: 0x0040D230
		// (set) Token: 0x06009FC0 RID: 40896 RVA: 0x0040F042 File Offset: 0x0040D242
		public string Description
		{
			get
			{
				return this.DescriptionLabel.Text.Trim();
			}
			set
			{
				this.DescriptionLabel.Text = value;
			}
		}

		// Token: 0x170030A7 RID: 12455
		// (get) Token: 0x06009FC1 RID: 40897 RVA: 0x0040F050 File Offset: 0x0040D250
		// (set) Token: 0x06009FC2 RID: 40898 RVA: 0x0040F062 File Offset: 0x0040D262
		public string FailoverServerDescription
		{
			get
			{
				return this.FailoverServerDescriptionLabel.Text.Trim();
			}
			set
			{
				this.FailoverServerDescriptionLabel.Text = value;
			}
		}

		// Token: 0x170030A8 RID: 12456
		// (get) Token: 0x06009FC3 RID: 40899 RVA: 0x0040F070 File Offset: 0x0040D270
		// (set) Token: 0x06009FC4 RID: 40900 RVA: 0x0040F07D File Offset: 0x0040D27D
		public bool Collapsible
		{
			get
			{
				return this.ContentDatabaseFormSection.Collapsible;
			}
			set
			{
				this.ContentDatabaseFormSection.Collapsible = value;
			}
		}

		// Token: 0x170030A9 RID: 12457
		// (get) Token: 0x06009FC5 RID: 40901 RVA: 0x0040F08B File Offset: 0x0040D28B
		// (set) Token: 0x06009FC6 RID: 40902 RVA: 0x0040F098 File Offset: 0x0040D298
		public bool Collapsed
		{
			get
			{
				return this.ContentDatabaseFormSection.Collapsed;
			}
			set
			{
				this.ContentDatabaseFormSection.Collapsed = value;
			}
		}

		// Token: 0x170030AA RID: 12458
		// (get) Token: 0x06009FC7 RID: 40903 RVA: 0x0040F0A6 File Offset: 0x0040D2A6
		// (set) Token: 0x06009FC8 RID: 40904 RVA: 0x0040F0B3 File Offset: 0x0040D2B3
		public string AccessKey
		{
			get
			{
				return this.TxtDatabaseServer.AccessKey;
			}
			set
			{
				this.TxtDatabaseServer.AccessKey = value;
			}
		}

		// Token: 0x170030AB RID: 12459
		// (get) Token: 0x06009FC9 RID: 40905 RVA: 0x0040F0C1 File Offset: 0x0040D2C1
		// (set) Token: 0x06009FCA RID: 40906 RVA: 0x0040F0C9 File Offset: 0x0040D2C9
		public short TabIndex
		{
			get
			{
				return this.m_tabIndex;
			}
			set
			{
				this.m_tabIndex = value;
			}
		}

		// Token: 0x06009FCB RID: 40907 RVA: 0x0040F0D4 File Offset: 0x0040D2D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.m_tabIndex > 0)
			{
				this.TxtDatabaseServer.TabIndex = this.m_tabIndex;
				this.TxtDatabaseName.TabIndex = this.m_tabIndex;
				this.RadWindowsAuth.TabIndex = this.m_tabIndex;
				this.RadSqlAuth.TabIndex = this.m_tabIndex;
				this.TxtDatabaseAccount.TabIndex = this.m_tabIndex;
				this.TxtDatabasePassword.TabIndex = this.m_tabIndex;
			}
			base.OnPreRender(e);
		}

		// Token: 0x170030AC RID: 12460
		// (get) Token: 0x06009FCC RID: 40908 RVA: 0x0040F157 File Offset: 0x0040D357
		// (set) Token: 0x06009FCD RID: 40909 RVA: 0x0040F164 File Offset: 0x0040D364
		public bool ReadOnly
		{
			get
			{
				return this.TxtDatabaseServer.ReadOnly;
			}
			set
			{
				this.TxtDatabaseServer.ReadOnly = value;
				this.TxtDatabaseName.ReadOnly = value;
				this.RadWindowsAuth.Enabled = !value;
				this.RadSqlAuth.Enabled = !value;
				this.TxtDatabaseAccount.ReadOnly = value;
				this.TxtDatabasePassword.ReadOnly = value;
			}
		}

		// Token: 0x170030AD RID: 12461
		// (get) Token: 0x06009FCE RID: 40910 RVA: 0x0040F1BF File Offset: 0x0040D3BF
		// (set) Token: 0x06009FCF RID: 40911 RVA: 0x0040F1CC File Offset: 0x0040D3CC
		public bool UseWindowsAuthentication
		{
			get
			{
				return this.RadWindowsAuth.Checked;
			}
			set
			{
				this.RadWindowsAuth.Checked = value;
				this.RadSqlAuth.Checked = !this.RadWindowsAuth.Checked;
			}
		}

		// Token: 0x170030AE RID: 12462
		// (get) Token: 0x06009FD0 RID: 40912 RVA: 0x0040F1F3 File Offset: 0x0040D3F3
		// (set) Token: 0x06009FD1 RID: 40913 RVA: 0x0040F205 File Offset: 0x0040D405
		public string DatabaseServer
		{
			get
			{
				return this.TxtDatabaseServer.Text.Trim();
			}
			set
			{
				this.TxtDatabaseServer.Text = value;
			}
		}

		// Token: 0x170030AF RID: 12463
		// (get) Token: 0x06009FD2 RID: 40914 RVA: 0x0040F213 File Offset: 0x0040D413
		// (set) Token: 0x06009FD3 RID: 40915 RVA: 0x0040F233 File Offset: 0x0040D433
		public string FailoverDatabaseServer
		{
			get
			{
				if (!this.IncludeFailoverDatabaseServer)
				{
					return string.Empty;
				}
				return this.TxtFailoverDatabaseServer.Text.Trim();
			}
			set
			{
				this.TxtFailoverDatabaseServer.Text = value;
			}
		}

		// Token: 0x170030B0 RID: 12464
		// (get) Token: 0x06009FD4 RID: 40916 RVA: 0x0040F241 File Offset: 0x0040D441
		// (set) Token: 0x06009FD5 RID: 40917 RVA: 0x0040F253 File Offset: 0x0040D453
		public string DatabaseName
		{
			get
			{
				return this.TxtDatabaseName.Text.Trim();
			}
			set
			{
				this.TxtDatabaseName.Text = value;
			}
		}

		// Token: 0x170030B1 RID: 12465
		// (get) Token: 0x06009FD6 RID: 40918 RVA: 0x0040F261 File Offset: 0x0040D461
		// (set) Token: 0x06009FD7 RID: 40919 RVA: 0x0040F281 File Offset: 0x0040D481
		public string DatabaseUserName
		{
			get
			{
				if (this.UseWindowsAuthentication)
				{
					return string.Empty;
				}
				return this.TxtDatabaseAccount.Text.Trim();
			}
			set
			{
				if (!this.UseWindowsAuthentication)
				{
					this.TxtDatabaseAccount.Text = value;
				}
			}
		}

		// Token: 0x170030B2 RID: 12466
		// (get) Token: 0x06009FD8 RID: 40920 RVA: 0x0040F297 File Offset: 0x0040D497
		public string DatabasePassword
		{
			get
			{
				if (this.UseWindowsAuthentication)
				{
					return string.Empty;
				}
				return this.TxtDatabasePassword.Text.Trim();
			}
		}

		// Token: 0x170030B3 RID: 12467
		// (get) Token: 0x06009FD9 RID: 40921 RVA: 0x0040F2B8 File Offset: 0x0040D4B8
		public SPSearchServiceInstance SearchServiceInstance
		{
			get
			{
				if (!this.IncludeSearchServer)
				{
					return null;
				}
				string selectedValue = this.DdlSearchServer.SelectedValue;
				if (string.IsNullOrEmpty(selectedValue))
				{
					return null;
				}
				Guid guid = new Guid(selectedValue);
				return (SPSearchServiceInstance)SPFarm.Local.GetObject(guid);
			}
		}

		// Token: 0x170030B4 RID: 12468
		// (get) Token: 0x06009FDA RID: 40922 RVA: 0x0040F300 File Offset: 0x0040D500
		// (set) Token: 0x06009FDB RID: 40923 RVA: 0x0040F360 File Offset: 0x0040D560
		public string ConnectionString
		{
			get
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
				sqlConnectionStringBuilder.DataSource = this.DatabaseServer;
				sqlConnectionStringBuilder.InitialCatalog = this.DatabaseName;
				sqlConnectionStringBuilder.IntegratedSecurity = this.UseWindowsAuthentication;
				if (!this.UseWindowsAuthentication)
				{
					sqlConnectionStringBuilder.UserID = this.DatabaseUserName;
					sqlConnectionStringBuilder.Password = this.DatabasePassword;
				}
				return sqlConnectionStringBuilder.ConnectionString;
			}
			set
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(value);
				this.DatabaseServer = sqlConnectionStringBuilder.DataSource;
				this.DatabaseName = sqlConnectionStringBuilder.InitialCatalog;
				this.UseWindowsAuthentication = sqlConnectionStringBuilder.IntegratedSecurity;
				if (!sqlConnectionStringBuilder.IntegratedSecurity)
				{
					this.DatabaseUserName = sqlConnectionStringBuilder.UserID;
				}
			}
		}

		// Token: 0x170030B5 RID: 12469
		// (get) Token: 0x06009FDC RID: 40924 RVA: 0x0040F3AC File Offset: 0x0040D5AC
		// (set) Token: 0x06009FDD RID: 40925 RVA: 0x0040F3B4 File Offset: 0x0040D5B4
		public bool IncludeSearchServer
		{
			get
			{
				return this.m_IncludeSearchServer;
			}
			set
			{
				this.m_IncludeSearchServer = value;
			}
		}

		// Token: 0x170030B6 RID: 12470
		// (get) Token: 0x06009FDE RID: 40926 RVA: 0x0040F3BD File Offset: 0x0040D5BD
		// (set) Token: 0x06009FDF RID: 40927 RVA: 0x0040F3C5 File Offset: 0x0040D5C5
		public bool IncludeFailoverDatabaseServer
		{
			get
			{
				return this.m_IncludeFailoverDatabaseServer;
			}
			set
			{
				this.m_IncludeFailoverDatabaseServer = value;
			}
		}

		// Token: 0x170030B7 RID: 12471
		// (get) Token: 0x06009FE0 RID: 40928 RVA: 0x0040F3CE File Offset: 0x0040D5CE
		// (set) Token: 0x06009FE1 RID: 40929 RVA: 0x0040F3D6 File Offset: 0x0040D5D6
		public bool IncludeContentDatabase
		{
			get
			{
				return this.m_IncludeContentDatabase;
			}
			set
			{
				this.m_IncludeContentDatabase = value;
			}
		}

		// Token: 0x170030B8 RID: 12472
		// (get) Token: 0x06009FE2 RID: 40930 RVA: 0x0040F3DF File Offset: 0x0040D5DF
		// (set) Token: 0x06009FE3 RID: 40931 RVA: 0x0040F3EC File Offset: 0x0040D5EC
		public string DatabaseErrorMessage
		{
			get
			{
				return this.DatabaseValidator.ErrorMessage;
			}
			set
			{
				this.DatabaseValidator.ErrorMessage = value;
			}
		}

		// Token: 0x170030B9 RID: 12473
		// (get) Token: 0x06009FE4 RID: 40932 RVA: 0x0040F3FA File Offset: 0x0040D5FA
		// (set) Token: 0x06009FE5 RID: 40933 RVA: 0x0040F407 File Offset: 0x0040D607
		public bool RequiredValidatorsEnabled
		{
			get
			{
				return this.ReqValDatabaseServer.Enabled;
			}
			set
			{
				this.ReqValDatabaseServer.Enabled = value;
				this.ReqValDatabaseName.Enabled = value;
			}
		}

		// Token: 0x170030BA RID: 12474
		// (get) Token: 0x06009FE6 RID: 40934 RVA: 0x0040F424 File Offset: 0x0040D624
		// (set) Token: 0x06009FE7 RID: 40935 RVA: 0x0040F450 File Offset: 0x0040D650
		public ContentDatabaseSectionMode DisplayMode
		{
			get
			{
				object obj = this.ViewState["DisplayMode"];
				if (obj == null)
				{
					return ContentDatabaseSectionMode.Default;
				}
				return (ContentDatabaseSectionMode)obj;
			}
			set
			{
				this.ViewState["DisplayMode"] = value;
				switch (value)
				{
				case ContentDatabaseSectionMode.Default:
					this.TxtDatabaseServer.Enabled = true;
					this.TxtDatabaseName.Enabled = true;
					this.RadWindowsAuth.Enabled = true;
					this.RadSqlAuth.Enabled = true;
					this.TxtDatabaseAccount.Enabled = !this.UseWindowsAuthentication;
					this.TxtDatabasePassword.Enabled = !this.UseWindowsAuthentication;
					this.ReqValDatabaseServer.Enabled = true;
					this.ReqValDatabaseName.Enabled = true;
					this.ReqValDatabaseAccount.Enabled = !this.UseWindowsAuthentication;
					this.ReqValDatabasePassword.Enabled = !this.UseWindowsAuthentication;
					this.TxtFailoverDatabaseServer.Enabled = true;
					return;
				case ContentDatabaseSectionMode.Disabled:
					this.TxtDatabaseServer.Enabled = false;
					this.TxtDatabaseName.Enabled = false;
					this.RadWindowsAuth.Enabled = false;
					this.RadSqlAuth.Enabled = false;
					this.TxtDatabaseAccount.Enabled = false;
					this.TxtDatabasePassword.Enabled = false;
					this.ReqValDatabaseServer.Enabled = false;
					this.ReqValDatabaseName.Enabled = false;
					this.ReqValDatabaseAccount.Enabled = false;
					this.ReqValDatabasePassword.Enabled = false;
					this.TxtFailoverDatabaseServer.Enabled = false;
					return;
				case ContentDatabaseSectionMode.AuthenticationEdit:
					this.TxtDatabaseServer.Enabled = false;
					this.TxtDatabaseName.Enabled = false;
					this.RadWindowsAuth.Enabled = true;
					this.RadSqlAuth.Enabled = true;
					this.TxtDatabaseAccount.Enabled = !this.UseWindowsAuthentication;
					this.TxtDatabasePassword.Enabled = !this.UseWindowsAuthentication;
					this.ReqValDatabaseServer.Enabled = false;
					this.ReqValDatabaseName.Enabled = false;
					this.ReqValDatabaseAccount.Enabled = !this.UseWindowsAuthentication;
					this.ReqValDatabasePassword.Enabled = !this.UseWindowsAuthentication;
					this.TxtFailoverDatabaseServer.Enabled = false;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06009FE8 RID: 40936 RVA: 0x0040F656 File Offset: 0x0040D856
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Focus()
		{
			this.TxtDatabaseServer.Focus();
		}

		// Token: 0x06009FE9 RID: 40937 RVA: 0x0040F663 File Offset: 0x0040D863
		protected void ValidateDatabase(object sender, ServerValidateEventArgs e)
		{
			if (this.DatabaseSubmitted != null)
			{
				this.DatabaseSubmitted(this, e);
			}
		}

		// Token: 0x06009FEA RID: 40938 RVA: 0x0040F67C File Offset: 0x0040D87C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!base.IsPostBack)
			{
				this.RadWindowsAuth.Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + this.ClientID + "()";
				this.RadSqlAuth.Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + this.ClientID + "()";
				SPWebService contentService = SPWebService.ContentService;
				this.TxtDatabasePassword.TextMode = TextBoxMode.Password;
				if (string.IsNullOrEmpty(this.DatabaseServer))
				{
					this.DatabaseServer = contentService.DefaultDatabaseInstance.NormalizedDataSource;
				}
				if (string.IsNullOrEmpty(this.DatabaseUserName))
				{
					this.DatabaseUserName = SPHttpUtility.NoEncode(contentService.DefaultDatabaseUsername);
					this.TxtDatabaseAccount.Enabled = false;
					this.TxtDatabasePassword.Enabled = false;
					this.ReqValDatabaseAccount.Enabled = false;
					this.ReqValDatabasePassword.Enabled = false;
				}
				if (this.IncludeSearchServer)
				{
					SPSearchService value = SPFarm.Local.Services.GetValue<SPSearchService>("SPSearch4");
					if (value != null)
					{
						string text = null;
						if (value.Properties.Contains(SPConstants.SearchProviderNamePropertyName))
						{
							object obj = value.Properties[SPConstants.SearchProviderNamePropertyName];
							if (obj != null)
							{
								string text2 = obj as string;
								if (text2 != null && text2.Trim().Length > 0)
								{
									text = text2.Trim();
								}
							}
						}
						if (text == null)
						{
							ContentDatabaseSection.InitializeSearchServerOptions(this.DdlSearchServer);
						}
						else
						{
							this.SearchServerLabel.Text = SPResource.GetString("multipagesExistingSearchServer", new object[] { text });
							this.SearchServerDescriptionLabel.Visible = false;
							this.IfcSearchServer.Visible = false;
							this.SearchServerLabel.Visible = true;
						}
					}
				}
				else
				{
					this.SearchServerFormSection.Visible = false;
				}
				this.FailoverServerFormSection.Visible = this.IncludeFailoverDatabaseServer;
				this.ContentDatabaseFormSection.Visible = this.IncludeContentDatabase;
				return;
			}
			bool flag = !this.UseWindowsAuthentication;
			this.TxtDatabaseAccount.Enabled = flag;
			this.TxtDatabasePassword.Enabled = flag;
			this.ReqValDatabaseAccount.Enabled = flag;
			this.ReqValDatabasePassword.Enabled = flag;
		}

		// Token: 0x06009FEB RID: 40939 RVA: 0x0040F8AC File Offset: 0x0040DAAC
		internal static void InitializeSearchServerOptions(DropDownList DdlSearchServer)
		{
			SPSearchService value = SPFarm.Local.Services.GetValue<SPSearchService>("SPSearch4");
			int num = 0;
			if (value != null)
			{
				SPServiceInstanceDependencyCollection instances = value.Instances;
				foreach (SPServiceInstance spserviceInstance in instances)
				{
					if (!(spserviceInstance as SPSearchServiceInstance == null) && spserviceInstance.Status == SPObjectStatus.Online)
					{
						num++;
						DdlSearchServer.Items.Add(new ListItem(spserviceInstance.Server.Address, spserviceInstance.Id.ToString()));
					}
				}
				if (num > 0)
				{
					DdlSearchServer.Items.Insert(0, new ListItem(SPResource.GetString("SelectOne", new object[0]), string.Empty));
					DdlSearchServer.SelectedIndex = 0;
				}
			}
			DdlSearchServer.Enabled = num > 0;
		}

		// Token: 0x04005BC5 RID: 23493
		private bool m_IncludeSearchServer;

		// Token: 0x04005BC6 RID: 23494
		private bool m_IncludeFailoverDatabaseServer = true;

		// Token: 0x04005BC7 RID: 23495
		private bool m_IncludeContentDatabase = true;

		// Token: 0x04005BC8 RID: 23496
		protected InputFormSection ContentDatabaseFormSection;

		// Token: 0x04005BC9 RID: 23497
		protected InputFormSection FailoverServerFormSection;

		// Token: 0x04005BCA RID: 23498
		protected InputFormSection SearchServerFormSection;

		// Token: 0x04005BCB RID: 23499
		protected Label DescriptionLabel;

		// Token: 0x04005BCC RID: 23500
		protected Label FailoverServerDescriptionLabel;

		// Token: 0x04005BCD RID: 23501
		protected InputFormRadioButton RadWindowsAuth;

		// Token: 0x04005BCE RID: 23502
		protected InputFormRadioButton RadSqlAuth;

		// Token: 0x04005BCF RID: 23503
		protected TextBox TxtDatabaseServer;

		// Token: 0x04005BD0 RID: 23504
		protected TextBox TxtFailoverDatabaseServer;

		// Token: 0x04005BD1 RID: 23505
		protected TextBox TxtDatabaseName;

		// Token: 0x04005BD2 RID: 23506
		protected TextBox TxtDatabaseAccount;

		// Token: 0x04005BD3 RID: 23507
		protected TextBox TxtDatabasePassword;

		// Token: 0x04005BD4 RID: 23508
		protected InputFormControl IfcSearchServer;

		// Token: 0x04005BD5 RID: 23509
		protected DropDownList DdlSearchServer;

		// Token: 0x04005BD6 RID: 23510
		protected Label SearchServerDescriptionLabel;

		// Token: 0x04005BD7 RID: 23511
		protected Label SearchServerLabel;

		// Token: 0x04005BD8 RID: 23512
		protected RequiredFieldValidator ReqValDatabaseServer;

		// Token: 0x04005BD9 RID: 23513
		protected RequiredFieldValidator ReqValDatabaseName;

		// Token: 0x04005BDA RID: 23514
		protected RequiredFieldValidator ReqValDatabaseAccount;

		// Token: 0x04005BDB RID: 23515
		protected RequiredFieldValidator ReqValDatabasePassword;

		// Token: 0x04005BDC RID: 23516
		protected CustomValidator DatabaseValidator;

		// Token: 0x04005BDE RID: 23518
		private short m_tabIndex;
	}
}
