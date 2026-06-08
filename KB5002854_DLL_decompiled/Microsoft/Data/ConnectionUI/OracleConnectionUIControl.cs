using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Data.ConnectionUI;

public class OracleConnectionUIControl : UserControl, IDataConnectionUIControl
{
	private bool _loading;

	private IDataConnectionProperties _connectionProperties;

	private IContainer components;

	private Label serverLabel;

	private TextBox serverTextBox;

	private GroupBox logonGroupBox;

	private TableLayoutPanel loginTableLayoutPanel;

	private Label userNameLabel;

	private TextBox userNameTextBox;

	private Label passwordLabel;

	private TextBox passwordTextBox;

	private CheckBox savePasswordCheckBox;

	private string ServerProperty
	{
		get
		{
			if (!(Properties is OdbcConnectionProperties))
			{
				return "Data Source";
			}
			return "SERVER";
		}
	}

	private string UserNameProperty
	{
		get
		{
			if (!(Properties is OdbcConnectionProperties))
			{
				return "User ID";
			}
			return "UID";
		}
	}

	private string PasswordProperty
	{
		get
		{
			if (!(Properties is OdbcConnectionProperties))
			{
				return "Password";
			}
			return "PWD";
		}
	}

	private IDataConnectionProperties Properties => _connectionProperties;

	public OracleConnectionUIControl()
	{
		InitializeComponent();
		RightToLeft = RightToLeft.Inherit;
	}

	public void Initialize(IDataConnectionProperties connectionProperties)
	{
		if (connectionProperties == null)
		{
			throw new ArgumentNullException("connectionProperties");
		}
		if (!(connectionProperties is OracleConnectionProperties) && !(connectionProperties is OleDBOracleConnectionProperties))
		{
			throw new ArgumentException(SR.GetString("OracleConnectionUIControl_InvalidConnectionProperties"));
		}
		if (connectionProperties is OdbcConnectionProperties)
		{
			savePasswordCheckBox.Enabled = false;
		}
		_connectionProperties = connectionProperties;
	}

	public void LoadProperties()
	{
		_loading = true;
		serverTextBox.Text = Properties[ServerProperty] as string;
		userNameTextBox.Text = Properties[UserNameProperty] as string;
		passwordTextBox.Text = Properties[PasswordProperty] as string;
		if (!(Properties is OdbcConnectionProperties))
		{
			savePasswordCheckBox.Checked = (bool)Properties["Persist Security Info"];
		}
		else
		{
			savePasswordCheckBox.Checked = false;
		}
		_loading = false;
	}

	protected override void OnRightToLeftChanged(EventArgs e)
	{
		base.OnRightToLeftChanged(e);
		if (base.ParentForm != null && base.ParentForm.RightToLeftLayout && RightToLeft == RightToLeft.Yes)
		{
			LayoutUtils.MirrorControl(serverLabel, serverTextBox);
		}
		else
		{
			LayoutUtils.UnmirrorControl(serverLabel, serverTextBox);
		}
	}

	protected override void ScaleControl(SizeF factor, BoundsSpecified specified)
	{
		Size size = base.Size;
		MinimumSize = Size.Empty;
		base.ScaleControl(factor, specified);
		MinimumSize = new Size((int)Math.Round((float)size.Width * factor.Width), (int)Math.Round((float)size.Height * factor.Height));
	}

	protected override void OnParentChanged(EventArgs e)
	{
		base.OnParentChanged(e);
		if (base.Parent == null)
		{
			OnFontChanged(e);
		}
	}

	private void SetServer(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties[ServerProperty] = ((serverTextBox.Text.Trim().Length > 0) ? serverTextBox.Text.Trim() : null);
		}
	}

	private void SetUserName(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties[UserNameProperty] = ((userNameTextBox.Text.Trim().Length > 0) ? userNameTextBox.Text.Trim() : null);
		}
	}

	private void SetPassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties[PasswordProperty] = ((passwordTextBox.Text.Length > 0) ? passwordTextBox.Text : null);
			passwordTextBox.Text = passwordTextBox.Text;
		}
	}

	private void SetSavePassword(object sender, EventArgs e)
	{
		if (!_loading)
		{
			Properties["Persist Security Info"] = savePasswordCheckBox.Checked;
		}
	}

	private void TrimControlText(object sender, EventArgs e)
	{
		Control control = sender as Control;
		control.Text = control.Text.Trim();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Microsoft.Data.ConnectionUI.OracleConnectionUIControl));
		this.serverLabel = new System.Windows.Forms.Label();
		this.serverTextBox = new System.Windows.Forms.TextBox();
		this.logonGroupBox = new System.Windows.Forms.GroupBox();
		this.loginTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
		this.userNameLabel = new System.Windows.Forms.Label();
		this.userNameTextBox = new System.Windows.Forms.TextBox();
		this.passwordLabel = new System.Windows.Forms.Label();
		this.passwordTextBox = new System.Windows.Forms.TextBox();
		this.savePasswordCheckBox = new System.Windows.Forms.CheckBox();
		this.logonGroupBox.SuspendLayout();
		this.loginTableLayoutPanel.SuspendLayout();
		base.SuspendLayout();
		resources.ApplyResources(this.serverLabel, "serverLabel");
		this.serverLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.serverLabel.Name = "serverLabel";
		resources.ApplyResources(this.serverTextBox, "serverTextBox");
		this.serverTextBox.Name = "serverTextBox";
		this.serverTextBox.Leave += new System.EventHandler(TrimControlText);
		this.serverTextBox.TextChanged += new System.EventHandler(SetServer);
		resources.ApplyResources(this.logonGroupBox, "logonGroupBox");
		this.logonGroupBox.Controls.Add(this.loginTableLayoutPanel);
		this.logonGroupBox.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.logonGroupBox.Name = "logonGroupBox";
		this.logonGroupBox.TabStop = false;
		resources.ApplyResources(this.loginTableLayoutPanel, "loginTableLayoutPanel");
		this.loginTableLayoutPanel.Controls.Add(this.userNameLabel, 0, 0);
		this.loginTableLayoutPanel.Controls.Add(this.userNameTextBox, 1, 0);
		this.loginTableLayoutPanel.Controls.Add(this.passwordLabel, 0, 1);
		this.loginTableLayoutPanel.Controls.Add(this.passwordTextBox, 1, 1);
		this.loginTableLayoutPanel.Controls.Add(this.savePasswordCheckBox, 1, 2);
		this.loginTableLayoutPanel.Name = "loginTableLayoutPanel";
		resources.ApplyResources(this.userNameLabel, "userNameLabel");
		this.userNameLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.userNameLabel.Name = "userNameLabel";
		resources.ApplyResources(this.userNameTextBox, "userNameTextBox");
		this.userNameTextBox.Name = "userNameTextBox";
		this.userNameTextBox.Leave += new System.EventHandler(TrimControlText);
		this.userNameTextBox.TextChanged += new System.EventHandler(SetUserName);
		resources.ApplyResources(this.passwordLabel, "passwordLabel");
		this.passwordLabel.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.passwordLabel.Name = "passwordLabel";
		resources.ApplyResources(this.passwordTextBox, "passwordTextBox");
		this.passwordTextBox.Name = "passwordTextBox";
		this.passwordTextBox.UseSystemPasswordChar = true;
		this.passwordTextBox.TextChanged += new System.EventHandler(SetPassword);
		resources.ApplyResources(this.savePasswordCheckBox, "savePasswordCheckBox");
		this.savePasswordCheckBox.Name = "savePasswordCheckBox";
		this.savePasswordCheckBox.CheckedChanged += new System.EventHandler(SetSavePassword);
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.Controls.Add(this.logonGroupBox);
		base.Controls.Add(this.serverTextBox);
		base.Controls.Add(this.serverLabel);
		this.MinimumSize = new System.Drawing.Size(300, 146);
		base.Name = "OracleConnectionUIControl";
		this.logonGroupBox.ResumeLayout(false);
		this.logonGroupBox.PerformLayout();
		this.loginTableLayoutPanel.ResumeLayout(false);
		this.loginTableLayoutPanel.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
