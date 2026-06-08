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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ContentDatabaseSection : UserControl
{
	private bool m_IncludeSearchServer;

	private bool m_IncludeFailoverDatabaseServer = true;

	private bool m_IncludeContentDatabase = true;

	protected InputFormSection ContentDatabaseFormSection;

	protected InputFormSection FailoverServerFormSection;

	protected InputFormSection SearchServerFormSection;

	protected Label DescriptionLabel;

	protected Label FailoverServerDescriptionLabel;

	protected InputFormRadioButton RadWindowsAuth;

	protected InputFormRadioButton RadSqlAuth;

	protected TextBox TxtDatabaseServer;

	protected TextBox TxtFailoverDatabaseServer;

	protected TextBox TxtDatabaseName;

	protected TextBox TxtDatabaseAccount;

	protected TextBox TxtDatabasePassword;

	protected InputFormControl IfcSearchServer;

	protected DropDownList DdlSearchServer;

	protected Label SearchServerDescriptionLabel;

	protected Label SearchServerLabel;

	protected RequiredFieldValidator ReqValDatabaseServer;

	protected RequiredFieldValidator ReqValDatabaseName;

	protected RequiredFieldValidator ReqValDatabaseAccount;

	protected RequiredFieldValidator ReqValDatabasePassword;

	protected CustomValidator DatabaseValidator;

	private short m_tabIndex;

	public string Title
	{
		get
		{
			return ContentDatabaseFormSection.Title;
		}
		set
		{
			ContentDatabaseFormSection.Title = value;
		}
	}

	public string Description
	{
		get
		{
			return DescriptionLabel.Text.Trim();
		}
		set
		{
			DescriptionLabel.Text = value;
		}
	}

	public string FailoverServerDescription
	{
		get
		{
			return FailoverServerDescriptionLabel.Text.Trim();
		}
		set
		{
			FailoverServerDescriptionLabel.Text = value;
		}
	}

	public bool Collapsible
	{
		get
		{
			return ContentDatabaseFormSection.Collapsible;
		}
		set
		{
			ContentDatabaseFormSection.Collapsible = value;
		}
	}

	public bool Collapsed
	{
		get
		{
			return ContentDatabaseFormSection.Collapsed;
		}
		set
		{
			ContentDatabaseFormSection.Collapsed = value;
		}
	}

	public string AccessKey
	{
		get
		{
			return TxtDatabaseServer.AccessKey;
		}
		set
		{
			TxtDatabaseServer.AccessKey = value;
		}
	}

	public short TabIndex
	{
		get
		{
			return m_tabIndex;
		}
		set
		{
			m_tabIndex = value;
		}
	}

	public bool ReadOnly
	{
		get
		{
			return TxtDatabaseServer.ReadOnly;
		}
		set
		{
			TxtDatabaseServer.ReadOnly = value;
			TxtDatabaseName.ReadOnly = value;
			RadWindowsAuth.Enabled = !value;
			RadSqlAuth.Enabled = !value;
			TxtDatabaseAccount.ReadOnly = value;
			TxtDatabasePassword.ReadOnly = value;
		}
	}

	public bool UseWindowsAuthentication
	{
		get
		{
			return RadWindowsAuth.Checked;
		}
		set
		{
			RadWindowsAuth.Checked = value;
			RadSqlAuth.Checked = !RadWindowsAuth.Checked;
		}
	}

	public string DatabaseServer
	{
		get
		{
			return TxtDatabaseServer.Text.Trim();
		}
		set
		{
			TxtDatabaseServer.Text = value;
		}
	}

	public string FailoverDatabaseServer
	{
		get
		{
			if (!IncludeFailoverDatabaseServer)
			{
				return string.Empty;
			}
			return TxtFailoverDatabaseServer.Text.Trim();
		}
		set
		{
			TxtFailoverDatabaseServer.Text = value;
		}
	}

	public string DatabaseName
	{
		get
		{
			return TxtDatabaseName.Text.Trim();
		}
		set
		{
			TxtDatabaseName.Text = value;
		}
	}

	public string DatabaseUserName
	{
		get
		{
			if (UseWindowsAuthentication)
			{
				return string.Empty;
			}
			return TxtDatabaseAccount.Text.Trim();
		}
		set
		{
			if (!UseWindowsAuthentication)
			{
				TxtDatabaseAccount.Text = value;
			}
		}
	}

	public string DatabasePassword
	{
		get
		{
			if (UseWindowsAuthentication)
			{
				return string.Empty;
			}
			return TxtDatabasePassword.Text.Trim();
		}
	}

	public SPSearchServiceInstance SearchServiceInstance
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Expected O, but got Unknown
			if (!IncludeSearchServer)
			{
				return null;
			}
			string selectedValue = DdlSearchServer.SelectedValue;
			if (string.IsNullOrEmpty(selectedValue))
			{
				return null;
			}
			Guid id = new Guid(selectedValue);
			return (SPSearchServiceInstance)SPFarm.Local.GetObject(id);
		}
	}

	public string ConnectionString
	{
		get
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.DataSource = DatabaseServer;
			sqlConnectionStringBuilder.InitialCatalog = DatabaseName;
			sqlConnectionStringBuilder.IntegratedSecurity = UseWindowsAuthentication;
			if (!UseWindowsAuthentication)
			{
				sqlConnectionStringBuilder.UserID = DatabaseUserName;
				sqlConnectionStringBuilder.Password = DatabasePassword;
			}
			return sqlConnectionStringBuilder.ConnectionString;
		}
		set
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(value);
			DatabaseServer = sqlConnectionStringBuilder.DataSource;
			DatabaseName = sqlConnectionStringBuilder.InitialCatalog;
			UseWindowsAuthentication = sqlConnectionStringBuilder.IntegratedSecurity;
			if (!sqlConnectionStringBuilder.IntegratedSecurity)
			{
				DatabaseUserName = sqlConnectionStringBuilder.UserID;
			}
		}
	}

	public bool IncludeSearchServer
	{
		get
		{
			return m_IncludeSearchServer;
		}
		set
		{
			m_IncludeSearchServer = value;
		}
	}

	public bool IncludeFailoverDatabaseServer
	{
		get
		{
			return m_IncludeFailoverDatabaseServer;
		}
		set
		{
			m_IncludeFailoverDatabaseServer = value;
		}
	}

	public bool IncludeContentDatabase
	{
		get
		{
			return m_IncludeContentDatabase;
		}
		set
		{
			m_IncludeContentDatabase = value;
		}
	}

	public string DatabaseErrorMessage
	{
		get
		{
			return DatabaseValidator.ErrorMessage;
		}
		set
		{
			DatabaseValidator.ErrorMessage = value;
		}
	}

	public bool RequiredValidatorsEnabled
	{
		get
		{
			return ReqValDatabaseServer.Enabled;
		}
		set
		{
			ReqValDatabaseServer.Enabled = value;
			ReqValDatabaseName.Enabled = value;
		}
	}

	public ContentDatabaseSectionMode DisplayMode
	{
		get
		{
			object obj = ViewState["DisplayMode"];
			if (obj == null)
			{
				return ContentDatabaseSectionMode.Default;
			}
			return (ContentDatabaseSectionMode)obj;
		}
		set
		{
			ViewState["DisplayMode"] = value;
			switch (value)
			{
			case ContentDatabaseSectionMode.Default:
				TxtDatabaseServer.Enabled = true;
				TxtDatabaseName.Enabled = true;
				RadWindowsAuth.Enabled = true;
				RadSqlAuth.Enabled = true;
				TxtDatabaseAccount.Enabled = !UseWindowsAuthentication;
				TxtDatabasePassword.Enabled = !UseWindowsAuthentication;
				ReqValDatabaseServer.Enabled = true;
				ReqValDatabaseName.Enabled = true;
				ReqValDatabaseAccount.Enabled = !UseWindowsAuthentication;
				ReqValDatabasePassword.Enabled = !UseWindowsAuthentication;
				TxtFailoverDatabaseServer.Enabled = true;
				break;
			case ContentDatabaseSectionMode.Disabled:
				TxtDatabaseServer.Enabled = false;
				TxtDatabaseName.Enabled = false;
				RadWindowsAuth.Enabled = false;
				RadSqlAuth.Enabled = false;
				TxtDatabaseAccount.Enabled = false;
				TxtDatabasePassword.Enabled = false;
				ReqValDatabaseServer.Enabled = false;
				ReqValDatabaseName.Enabled = false;
				ReqValDatabaseAccount.Enabled = false;
				ReqValDatabasePassword.Enabled = false;
				TxtFailoverDatabaseServer.Enabled = false;
				break;
			case ContentDatabaseSectionMode.AuthenticationEdit:
				TxtDatabaseServer.Enabled = false;
				TxtDatabaseName.Enabled = false;
				RadWindowsAuth.Enabled = true;
				RadSqlAuth.Enabled = true;
				TxtDatabaseAccount.Enabled = !UseWindowsAuthentication;
				TxtDatabasePassword.Enabled = !UseWindowsAuthentication;
				ReqValDatabaseServer.Enabled = false;
				ReqValDatabaseName.Enabled = false;
				ReqValDatabaseAccount.Enabled = !UseWindowsAuthentication;
				ReqValDatabasePassword.Enabled = !UseWindowsAuthentication;
				TxtFailoverDatabaseServer.Enabled = false;
				break;
			}
		}
	}

	public event ServerValidateEventHandler DatabaseSubmitted;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (m_tabIndex > 0)
		{
			TxtDatabaseServer.TabIndex = m_tabIndex;
			TxtDatabaseName.TabIndex = m_tabIndex;
			RadWindowsAuth.TabIndex = m_tabIndex;
			RadSqlAuth.TabIndex = m_tabIndex;
			TxtDatabaseAccount.TabIndex = m_tabIndex;
			TxtDatabasePassword.TabIndex = m_tabIndex;
		}
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
		TxtDatabaseServer.Focus();
	}

	protected void ValidateDatabase(object sender, ServerValidateEventArgs e)
	{
		if (this.DatabaseSubmitted != null)
		{
			this.DatabaseSubmitted(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			RadWindowsAuth.Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + ClientID + "()";
			RadSqlAuth.Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + ClientID + "()";
			SPWebService contentService = SPWebService.ContentService;
			TxtDatabasePassword.TextMode = TextBoxMode.Password;
			if (string.IsNullOrEmpty(DatabaseServer))
			{
				DatabaseServer = contentService.DefaultDatabaseInstance.NormalizedDataSource;
			}
			if (string.IsNullOrEmpty(DatabaseUserName))
			{
				DatabaseUserName = SPHttpUtility.NoEncode(contentService.DefaultDatabaseUsername);
				TxtDatabaseAccount.Enabled = false;
				TxtDatabasePassword.Enabled = false;
				ReqValDatabaseAccount.Enabled = false;
				ReqValDatabasePassword.Enabled = false;
			}
			if (IncludeSearchServer)
			{
				SPSearchService value = ((SPPersistedObjectCollection<SPService>)SPFarm.Local.Services).GetValue<SPSearchService>("SPSearch4");
				if ((SPPersistedObject)(object)value != null)
				{
					string text = null;
					if (((SPPersistedObject)(object)value).Properties.Contains(SPConstants.SearchProviderNamePropertyName))
					{
						object obj = ((SPPersistedObject)(object)value).Properties[SPConstants.SearchProviderNamePropertyName];
						if (obj != null && obj is string text2 && text2.Trim().Length > 0)
						{
							text = text2.Trim();
						}
					}
					if (text == null)
					{
						InitializeSearchServerOptions(DdlSearchServer);
					}
					else
					{
						SearchServerLabel.Text = SPResource.GetString("multipagesExistingSearchServer", text);
						SearchServerDescriptionLabel.Visible = false;
						IfcSearchServer.Visible = false;
						SearchServerLabel.Visible = true;
					}
				}
			}
			else
			{
				SearchServerFormSection.Visible = false;
			}
			FailoverServerFormSection.Visible = IncludeFailoverDatabaseServer;
			ContentDatabaseFormSection.Visible = IncludeContentDatabase;
		}
		else
		{
			bool enabled = !UseWindowsAuthentication;
			TxtDatabaseAccount.Enabled = enabled;
			TxtDatabasePassword.Enabled = enabled;
			ReqValDatabaseAccount.Enabled = enabled;
			ReqValDatabasePassword.Enabled = enabled;
		}
	}

	internal static void InitializeSearchServerOptions(DropDownList DdlSearchServer)
	{
		SPSearchService value = ((SPPersistedObjectCollection<SPService>)SPFarm.Local.Services).GetValue<SPSearchService>("SPSearch4");
		int num = 0;
		if ((SPPersistedObject)(object)value != null)
		{
			SPServiceInstanceDependencyCollection instances = ((SPService)(object)value).Instances;
			foreach (SPServiceInstance item in instances)
			{
				if (!(((item is SPSearchServiceInstance) ? item : null) == null) && item.Status == SPObjectStatus.Online)
				{
					num++;
					DdlSearchServer.Items.Add(new ListItem(item.Server.Address, item.Id.ToString()));
				}
			}
			if (num > 0)
			{
				DdlSearchServer.Items.Insert(0, new ListItem(SPResource.GetString("SelectOne"), string.Empty));
				DdlSearchServer.SelectedIndex = 0;
			}
		}
		DdlSearchServer.Enabled = num > 0;
	}
}
