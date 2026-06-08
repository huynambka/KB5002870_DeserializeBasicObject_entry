using System;
using System.Data.SqlClient;
using System.Net;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
public class InputDatabase : UserControl
{
	protected InputFormSection AccessDatabaseFormSection;

	protected InputFormSection FailoverServerFormSection;

	protected InputFormControl DatabaseServerControl;

	protected InputFormControl DatabaseNameControl;

	protected InputFormControl DatabaseAuthControl;

	protected Label DescriptionLabel;

	protected Label FailoverServerDescriptionLabel;

	protected InputFormRadioButton RadWindowsAuth;

	protected InputFormRadioButton RadSqlAuth;

	protected InputFormCheckBox ChkValidateServer;

	protected TextBox TxtDatabaseServer;

	protected TextBox TxtFailoverDatabaseServer;

	protected TextBox TxtDatabaseName;

	protected TextBox TxtDatabaseAccount;

	protected TextBox TxtDatabasePassword;

	protected RequiredFieldValidator ReqValDatabaseServer;

	protected RequiredFieldValidator ReqValDatabaseName;

	protected RequiredFieldValidator ReqValDatabaseAccount;

	protected RequiredFieldValidator ReqValDatabasePassword;

	protected InputFormCustomValidator DatabaseValidator;

	protected InputFormCustomValidator DatabaseServerValidator;

	private short m_tabIndex;

	public string Title { get; set; }

	public string Description { get; set; }

	public string DatabaseServerDescription { get; set; }

	public string DatabaseNameDescription { get; set; }

	public string DatabaseAuthenticationDescription { get; set; }

	public string FailoverServerDescription { get; set; }

	public bool Collapsible
	{
		get
		{
			return AccessDatabaseFormSection.Collapsible;
		}
		set
		{
			AccessDatabaseFormSection.Collapsible = value;
		}
	}

	public bool Collapsed
	{
		get
		{
			return AccessDatabaseFormSection.Collapsed;
		}
		set
		{
			AccessDatabaseFormSection.Collapsed = value;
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
			((WebControl)(object)RadWindowsAuth).Enabled = !value;
			((WebControl)(object)RadSqlAuth).Enabled = !value;
			TxtDatabaseAccount.ReadOnly = value;
			TxtDatabasePassword.ReadOnly = value;
			((WebControl)(object)ChkValidateServer).Enabled = !value;
		}
	}

	public bool UseDefaultServer { get; set; }

	public bool UseWindowsAuthentication
	{
		get
		{
			return ((CheckBox)(object)RadWindowsAuth).Checked;
		}
		set
		{
			((CheckBox)(object)RadWindowsAuth).Checked = value;
			((CheckBox)(object)RadSqlAuth).Checked = !((CheckBox)(object)RadWindowsAuth).Checked;
			((WebControl)(object)ChkValidateServer).Enabled = ((CheckBox)(object)RadWindowsAuth).Checked;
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
			if (!IncludeDatabaseName)
			{
				return string.Empty;
			}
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

	public NetworkCredential DatabaseCredentials
	{
		get
		{
			if (UseWindowsAuthentication)
			{
				return null;
			}
			return new NetworkCredential(DatabaseUserName, DatabasePassword);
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

	public bool ShouldValidateDatabaseServer
	{
		get
		{
			if (!((CheckBox)(object)RadSqlAuth).Checked)
			{
				return ((CheckBox)(object)ChkValidateServer).Checked;
			}
			return true;
		}
	}

	public bool IncludeFailoverDatabaseServer { get; set; }

	public bool IncludeDatabaseName { get; set; }

	public string DatabaseServerErrorMessage
	{
		get
		{
			return ((BaseValidator)(object)DatabaseServerValidator).ErrorMessage;
		}
		set
		{
			((BaseValidator)(object)DatabaseServerValidator).ErrorMessage = value;
		}
	}

	public string DatabaseErrorMessage
	{
		get
		{
			return ((BaseValidator)(object)DatabaseValidator).ErrorMessage;
		}
		set
		{
			((BaseValidator)(object)DatabaseValidator).ErrorMessage = value;
		}
	}

	public bool RequiredValidatorsEnabled { get; set; }

	public AccessDatabaseSectionMode DisplayMode
	{
		get
		{
			object obj = ViewState["DisplayMode"];
			if (obj == null)
			{
				return AccessDatabaseSectionMode.Default;
			}
			return (AccessDatabaseSectionMode)obj;
		}
		set
		{
			ViewState["DisplayMode"] = value;
			switch (value)
			{
			case AccessDatabaseSectionMode.Default:
				TxtDatabaseServer.Enabled = true;
				TxtDatabaseName.Enabled = true;
				((WebControl)(object)RadWindowsAuth).Enabled = true;
				((WebControl)(object)RadSqlAuth).Enabled = true;
				TxtDatabaseAccount.Enabled = !UseWindowsAuthentication;
				TxtDatabasePassword.Enabled = !UseWindowsAuthentication;
				((WebControl)(object)ChkValidateServer).Enabled = true;
				ReqValDatabaseServer.Enabled = true;
				ReqValDatabaseName.Enabled = IncludeDatabaseName;
				ReqValDatabaseAccount.Enabled = !UseWindowsAuthentication;
				ReqValDatabasePassword.Enabled = !UseWindowsAuthentication;
				TxtFailoverDatabaseServer.Enabled = true;
				break;
			case AccessDatabaseSectionMode.Disabled:
				TxtDatabaseServer.Enabled = false;
				TxtDatabaseName.Enabled = false;
				((WebControl)(object)RadWindowsAuth).Enabled = false;
				((WebControl)(object)RadSqlAuth).Enabled = false;
				TxtDatabaseAccount.Enabled = false;
				TxtDatabasePassword.Enabled = false;
				((WebControl)(object)ChkValidateServer).Enabled = false;
				ReqValDatabaseServer.Enabled = false;
				ReqValDatabaseName.Enabled = false;
				ReqValDatabaseAccount.Enabled = false;
				ReqValDatabasePassword.Enabled = false;
				TxtFailoverDatabaseServer.Enabled = false;
				break;
			case AccessDatabaseSectionMode.AuthenticationEdit:
				TxtDatabaseServer.Enabled = false;
				TxtDatabaseName.Enabled = false;
				((WebControl)(object)RadWindowsAuth).Enabled = true;
				((WebControl)(object)RadSqlAuth).Enabled = true;
				TxtDatabaseAccount.Enabled = !UseWindowsAuthentication;
				TxtDatabasePassword.Enabled = !UseWindowsAuthentication;
				((WebControl)(object)ChkValidateServer).Enabled = UseWindowsAuthentication;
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

	public event ServerValidateEventHandler DatabaseServerSubmitted;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (m_tabIndex > 0)
		{
			TxtDatabaseServer.TabIndex = m_tabIndex;
			TxtDatabaseName.TabIndex = m_tabIndex;
			((WebControl)(object)RadWindowsAuth).TabIndex = m_tabIndex;
			((WebControl)(object)RadSqlAuth).TabIndex = m_tabIndex;
			TxtDatabaseAccount.TabIndex = m_tabIndex;
			TxtDatabasePassword.TabIndex = m_tabIndex;
			((WebControl)(object)ChkValidateServer).TabIndex = m_tabIndex;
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

	protected void ValidateDatabaseServer(object sender, ServerValidateEventArgs e)
	{
		if (this.DatabaseServerSubmitted != null && ShouldValidateDatabaseServer)
		{
			this.DatabaseServerSubmitted(this, e);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			((WebControl)(object)RadWindowsAuth).Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + ClientID + "()";
			((WebControl)(object)RadSqlAuth).Attributes["onclick"] = "javascript:AuthenticationOptionChanged_" + ClientID + "()";
			SPWebService contentService = SPWebService.ContentService;
			TxtDatabasePassword.TextMode = TextBoxMode.Password;
			if (UseDefaultServer)
			{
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
			}
			((Control)(object)FailoverServerFormSection).Visible = IncludeFailoverDatabaseServer;
			((Control)(object)DatabaseNameControl).Visible = IncludeDatabaseName;
			ReqValDatabaseServer.Enabled = RequiredValidatorsEnabled;
			ReqValDatabaseName.Enabled = IncludeDatabaseName && RequiredValidatorsEnabled;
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

	protected override void OnInit(EventArgs e)
	{
		base.PreRender += InputDatabase_PreRender;
	}

	private void InputDatabase_PreRender(object sender, EventArgs e)
	{
		AccessDatabaseFormSection.Title = Title;
		AccessDatabaseFormSection.Collapsible = Collapsible;
		AccessDatabaseFormSection.Collapsed = Collapsed;
		DescriptionLabel.Text = Description;
		DatabaseServerControl.LabelText = DatabaseServerDescription;
		DatabaseNameControl.LabelText = DatabaseNameDescription;
		DatabaseAuthControl.LabelText = DatabaseAuthenticationDescription;
		FailoverServerDescriptionLabel.Text = FailoverServerDescription;
	}
}
